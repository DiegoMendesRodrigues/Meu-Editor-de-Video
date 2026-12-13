// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.AIEngine.Runtime;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Seleção inteligente de objetos com o SAM 2.1 Tiny. As sessões do codificador e do decodificador abrem uma vez (a primeira
/// abertura pesa: o codificador tem ~134 MB) e ficam em uso até o modelo ser removido ou trocado.
/// </summary>
public sealed class SmartMaskService : IInteractiveSegmentationService, IDisposable
{
    private const string EncoderFile = "vision_encoder.onnx", DecoderFile = "mask_decoder.onnx";
    private readonly IModelRegistry _registry;
    private readonly OnnxSessionFactory _sessions;
    private readonly Lock _gate = new();
    private OnnxModelSession? _encoder, _decoder, _memoryEncoder, _memoryAttention, _pointerTpos;
    private Sam2Segmenter? _segmenter;
    private Sam2VideoTracker? _tracker;
    private (string Id, string Version, AiDevice Device)? _key;

    public SmartMaskService(IModelRegistry registry, OnnxSessionFactory sessions)
    {
        _registry = registry;
        _sessions = sessions;
        registry.Changed += (_, _) => Reset();
    }

    public bool IsAvailable => _registry.IsAvailable(ModelCapability.InteractiveSegmentation);

    public bool UsesGpu => _registry.Find(ModelCapability.InteractiveSegmentation) is { } m && m.Manifest.Gpu && _sessions.Effective == AiDevice.Gpu;

    public Task<ISmartMaskSession> OpenAsync(BgraImage frame, CancellationToken cancellationToken = default) =>
        Task.Run<ISmartMaskSession>(() =>
        {
            var segmenter = Get() ?? throw new InvalidOperationException("O modelo de seleção inteligente não está instalado.");
            cancellationToken.ThrowIfCancellationRequested();
            return new Session(segmenter, segmenter.Encode(frame));
        }, cancellationToken);

    public Task<IReadOnlyList<SmartTrackedFrame>> TrackAsync(SmartTrackRequest request, IProgress<double>? progress = null,
        CancellationToken cancellationToken = default) =>
        Task.Run<IReadOnlyList<SmartTrackedFrame>>(() =>
        {
            var tracker = GetTracker() ?? throw new InvalidOperationException("O modelo de seleção inteligente não está instalado.");
            return tracker.Track(request, progress, cancellationToken);
        }, cancellationToken);

    /// <summary>Rastreador com os grafos de memória: abertos só na primeira vez que alguém acompanha um objeto.</summary>
    private Sam2VideoTracker? GetTracker()
    {
        var segmenter = Get();
        lock (_gate)
        {
            if (segmenter is null || _registry.Find(ModelCapability.InteractiveSegmentation) is not { } model) return null;
            if (_tracker is not null) return _tracker;
            _memoryEncoder = _sessions.Create(model, "memory_encoder.onnx");
            _memoryAttention = _sessions.Create(model, "memory_attention.onnx");
            _pointerTpos = _sessions.Create(model, "pointer_tpos.onnx");
            _tracker = new Sam2VideoTracker(segmenter, _memoryEncoder.Session, _memoryAttention.Session, _pointerTpos.Session,
                Path.Combine(model.Directory, "constants.json"));
            return _tracker;
        }
    }

    private Sam2Segmenter? Get()
    {
        lock (_gate)
        {
            if (_registry.Find(ModelCapability.InteractiveSegmentation) is not { } model || !_registry.IsAvailable(ModelCapability.InteractiveSegmentation))
            {
                ResetLocked();
                return null;
            }
            var key = (model.Manifest.Id, model.Manifest.Version, _sessions.Effective);
            if (_segmenter is not null && _key == key) return _segmenter;
            ResetLocked();
            _encoder = _sessions.Create(model, EncoderFile);
            _decoder = _sessions.Create(model, DecoderFile);
            _segmenter = new Sam2Segmenter(_encoder.Session, _decoder.Session);
            _key = key;
            return _segmenter;
        }
    }

    private void Reset()
    {
        lock (_gate) ResetLocked();
    }

    private void ResetLocked()
    {
        _segmenter = null;
        _tracker = null;
        _encoder?.Dispose();
        _decoder?.Dispose();
        _memoryEncoder?.Dispose();
        _memoryAttention?.Dispose();
        _pointerTpos?.Dispose();
        _encoder = _decoder = _memoryEncoder = _memoryAttention = _pointerTpos = null;
        _key = null;
    }

    public void Dispose() => Reset();

    private sealed class Session(Sam2Segmenter segmenter, Sam2Segmenter.Features features) : ISmartMaskSession
    {
        public SmartMaskOutline? Segment(IReadOnlyList<SmartPrompt> prompts)
        {
            if (prompts.Count == 0 || prompts.All(p => !p.Positive)) return null;
            var (mask, score) = segmenter.Decode(features, prompts);
            return MaskContour.FromLogits(mask, Sam2Segmenter.Size, score);
        }

        public void Dispose()
        {
        }
    }
}
