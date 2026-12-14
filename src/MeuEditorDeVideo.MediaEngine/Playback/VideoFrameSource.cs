// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using FFmpeg.AutoGen;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.MediaEngine.Native;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.MediaEngine.Playback;

public sealed class VideoFrameSourceFactory(ILoggerFactory loggers) : IVideoFrameSourceFactory
{
    public IVideoFrameSource Create(bool hardwareDecoding) =>
        new VideoFrameSource(hardwareDecoding, loggers.CreateLogger<VideoFrameSource>());
}

/// <summary>
/// Quadros para a pré-visualização: um decodificador aberto por mídia, reaproveitado entre quadros
/// (leitura sequencial sem busca durante a reprodução) e o último quadro convertido em cache.
/// </summary>
public sealed class VideoFrameSource(bool hardwareDecoding, ILogger<VideoFrameSource> logger) : IVideoFrameSource
{
    private readonly Dictionary<Guid, Entry> _entries = [];
    private readonly HashSet<Guid> _failed = [];

    public (string Media, Exception Error)? Failure { get; private set; }

    /// <summary>Quantas mídias estão sendo decodificadas pela GPU (diagnóstico).</summary>
    public int HardwareDecoders => _entries.Values.Count(e => e.Reader?.UsesHardware == true);

    private string? _svgPath;
    private int _svgWidth, _svgHeight;
    private BgraImage? _svgImage;

    public BgraImage? GetFrame(MediaAsset asset, string path, MediaTime sourceTime, int maxWidth, int maxHeight)
    {
        if (SvgRenderer.IsSvg(path)) return SvgFrame(path, maxWidth, maxHeight);
        if (!asset.HasVideo || _failed.Contains(asset.Id)) return null;
        try
        {
            if (!_entries.TryGetValue(asset.Id, out var entry) || entry.Path != path)
            {
                entry?.Dispose();
                entry = new Entry(path);
                _entries[asset.Id] = entry;
            }

            return asset.Kind switch
            {
                MediaKind.Image => entry.Still(path, maxWidth, maxHeight),
                MediaKind.ImageSequence when asset.Sequence is { } seq => entry.SequenceFrame(seq, asset.FrameRate ?? FrameRate.Fps30, sourceTime, maxWidth, maxHeight),
                _ => entry.VideoFrame(sourceTime, maxWidth, maxHeight, hardwareDecoding, (asset.FrameRate ?? FrameRate.Fps30).FrameDuration),
            };
        }
        catch (Exception ex) when (ex is FFmpegException or DecoderNotFoundException or InvalidOperationException or IOException)
        {
            // Mídia problemática não deve travar a reprodução: registra e passa a ignorá-la nesta sessão.
            logger.LogWarning(ex, "Falha ao decodificar {Name} para a pré-visualização.", asset.Name);
            _failed.Add(asset.Id);
            Failure ??= (asset.Name, ex);
            if (_entries.Remove(asset.Id, out var broken)) broken.Dispose();
            return null;
        }
    }

    /// <summary>SVG é rasterizado pelo Skia (sem FFmpeg); o último render fica em cache enquanto caminho e tamanho não mudarem.</summary>
    private BgraImage? SvgFrame(string path, int maxWidth, int maxHeight)
    {
        if (_svgImage is not null && _svgPath == path && _svgWidth == maxWidth && _svgHeight == maxHeight) return _svgImage;
        _svgImage = SvgRenderer.Render(path, maxWidth, maxHeight);
        _svgPath = path;
        _svgWidth = maxWidth;
        _svgHeight = maxHeight;
        return _svgImage;
    }

    public void Trim(IReadOnlySet<Guid> inUse)
    {
        foreach (var id in _entries.Keys.Where(k => !inUse.Contains(k)).ToList())
        {
            _entries[id].Dispose();
            _entries.Remove(id);
        }
        _failed.IntersectWith(inUse);
    }

    public void Dispose()
    {
        foreach (var e in _entries.Values) e.Dispose();
        _entries.Clear();
    }

    private sealed class Entry(string path) : IDisposable
    {
        public string Path { get; } = path;
        public VideoFrameReader? Reader { get; private set; }
        private MediaFile? _file;
        private int _rotation;
        private BgraImage? _image;
        private (int W, int H) _imageSize;
        private int _sequenceIndex = -1;

        // Reprodução ao contrário (clipe invertido): decodificar para trás quadro a quadro exigiria uma busca ao quadro-chave
        // a cada quadro (custo de um GOP inteiro por quadro). Em vez disso, ao detectar passos para trás, decodifica o trecho
        // anterior em bloco (do quadro-chave até o instante pedido), guarda os quadros já convertidos e os serve em ordem inversa.
        // O bloco é limitado por ReverseCacheBytes (por mídia) e por ReverseMaxFrames; é descartado ao voltar a avançar.
        private readonly List<(MediaTime Start, MediaTime End, BgraImage Image)> _reverse = [];
        private MediaTime _lastAt = MediaTime.Zero;
        private bool _hasLast;
        private static readonly MediaTime MaxBackwardStep = MediaTime.FromSeconds(3);

        public BgraImage? VideoFrame(MediaTime at, int maxW, int maxH, bool hardware, MediaTime frameDuration)
        {
            var previous = _lastAt;
            var hadPrevious = _hasLast;
            _lastAt = at;
            _hasLast = true;

            if (_reverse.Count > 0)
            {
                if (_imageSize != (maxW, maxH)) _reverse.Clear();
                else if (_reverse.Find(f => at >= f.Start && at < f.End) is { Image: { } hit }) return hit;
            }

            var backward = hadPrevious && at < previous && previous - at <= MaxBackwardStep;
            if (!backward)
            {
                _reverse.Clear();
                return ForwardFrame(at, maxW, maxH, hardware);
            }

            // Passo para trás sem quadro em cache: decodifica o bloco que termina em 'at'.
            _reverse.Clear();
            var perFrame = Math.Max(1L, (long)maxW * maxH * 4);
            var frames = (int)Math.Clamp(ReverseCacheBytes / perFrame, 4, ReverseMaxFrames);
            var from = MediaTime.Max(MediaTime.Zero, at - new MediaTime(frameDuration.Ticks * frames));
            if (Reader is null) Open(Path, hardware);
            var reader = Reader!;
            var cursor = from;
            for (var i = 0; i < frames + 2; i++)
            {
                if (!reader.Position(cursor, out _) || reader.CurrentSpan is not { } span) break;
                if (_reverse.Count > 0 && span.Start <= _reverse[^1].Start) break; // não avançou (fim do arquivo)
                _reverse.Add((span.Start, span.End, reader.ToBgraFit(maxW, maxH, _rotation)));
                if (span.End > at) break;
                cursor = span.End;
            }
            _imageSize = (maxW, maxH);
            if (_reverse.Find(f => at >= f.Start && at < f.End) is { Image: { } found }) { _image = found; return found; }
            return _reverse.Count > 0 ? _reverse[^1].Image : ForwardFrame(at, maxW, maxH, hardware);
        }

        /// <summary>Memória máxima do bloco de quadros da decodificação reversa, por mídia (BGRA já reduzido ao tamanho da visualização).</summary>
        public const long ReverseCacheBytes = 192L * 1024 * 1024;

        /// <summary>Máximo de quadros do bloco reverso (cerca de 4 s a 30 fps), mesmo com quadros pequenos.</summary>
        public const int ReverseMaxFrames = 120;

        private BgraImage? ForwardFrame(MediaTime at, int maxW, int maxH, bool hardware)
        {
            if (Reader is null) Open(Path, hardware);
            var reader = Reader!;
            bool positioned, changed;
            try
            {
                positioned = reader.Position(at, out changed);
            }
            catch (FFmpegException) when (reader.UsesHardware)
            {
                // A GPU recusou este fluxo (perfil/resolução): volta para decodificação por software.
                Close();
                Open(Path, hardware: false);
                reader = Reader!;
                positioned = reader.Position(at, out changed);
            }
            if (!positioned) return _image;
            if (!changed && _image is not null && _imageSize == (maxW, maxH)) return _image;
            _image = reader.ToBgraFit(maxW, maxH, _rotation);
            _imageSize = (maxW, maxH);
            return _image;
        }

        public BgraImage? Still(string path, int maxW, int maxH)
        {
            if (_image is not null && _imageSize == (maxW, maxH)) return _image;
            Close();
            Open(path, hardware: false);
            _image = Reader!.Position(MediaTime.Zero, out _) ? Reader.ToBgraFit(maxW, maxH, _rotation) : null;
            _imageSize = (maxW, maxH);
            Close(); // imagem estática: não precisa manter o arquivo aberto
            return _image;
        }

        public BgraImage? SequenceFrame(ImageSequenceInfo seq, FrameRate rate, MediaTime at, int maxW, int maxH)
        {
            var index = (int)Math.Clamp(rate.TimeToFrame(at), 0, seq.FrameCount - 1);
            if (index == _sequenceIndex && _image is not null && _imageSize == (maxW, maxH)) return _image;
            var file = seq.PathOf(seq.FirstNumber + index);
            if (!File.Exists(file)) return _image;
            _image = null;
            var image = Still(file, maxW, maxH);
            _sequenceIndex = index;
            return image;
        }

        private unsafe void Open(string path, bool hardware)
        {
            _file = MediaFile.Open(path);
            var stream = _file.BestStream(AVMediaType.AVMEDIA_TYPE_VIDEO);
            if (stream < 0) throw new InvalidOperationException("A mídia não tem faixa de vídeo.");
            _rotation = Av.RotationOf(_file.Stream(stream));
            try
            {
                Reader = new VideoFrameReader(_file, stream, threads: 0, hardware);
            }
            catch (FFmpegException) when (hardware)
            {
                Reader = new VideoFrameReader(_file, stream, threads: 0, hardware: false);
            }
        }

        private void Close()
        {
            _reverse.Clear();
            Reader?.Dispose();
            Reader = null;
            _file?.Dispose();
            _file = null;
        }

        public void Dispose() => Close();
    }
}
