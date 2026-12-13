// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.ImageEngine.Effects;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Análise de mídia (etiquetas para a busca da biblioteca) e "Combinar cor" entre clipes. Tudo local: fala pelo modelo de
/// detecção de voz, cenas pela detecção de cortes, pessoa pelo modelo de segmentação (quando instalados).
/// </summary>
public sealed class MediaAnalysisService(
    IVoiceActivityService vad,
    ISceneDetectionService scenes,
    ISegmentationService segmentation,
    IVideoFrameSourceFactory frames) : IMediaAnalysisService
{
    public async Task<ImmutableList<string>> AnalyzeAsync(Project project, MediaAsset asset, IReadOnlyDictionary<Guid, string> paths,
        IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        var tags = new List<string>(MediaTags.Basic(asset));
        if (!paths.TryGetValue(asset.Id, out var path)) return [.. tags];
        var clip = new Clip { Id = Guid.NewGuid(), MediaAssetId = asset.Id, Start = MediaTime.Zero, Duration = asset.Duration };
        var timed = asset.Duration > MediaTime.Zero;

        if (timed && asset.HasAudio && vad.IsAvailable)
        {
            var speech = await vad.DetectSpeechAsync(project, clip, paths, 0.5, Part(progress, 0, 0.4), cancellationToken);
            var seconds = speech.Sum(r => (r.End - r.Start).TotalSeconds);
            tags.Add(seconds >= Math.Min(2, asset.Duration.TotalSeconds * 0.1) ? "fala" : "sem fala");
        }
        if (timed && asset.Kind == MediaKind.Video)
        {
            var result = await scenes.DetectAsync(project, clip, paths, 0.5, Part(progress, 0.4, 0.4), cancellationToken);
            var count = result.Cuts.Count + 1;
            tags.Add(count == 1 ? "1 cena" : $"{count} cenas");
        }
        if (asset.HasVideo && segmentation.IsAvailable)
        {
            var person = await Task.Run(() => HasPerson(asset, path, cancellationToken), cancellationToken);
            tags.Add(person ? "pessoa" : "sem pessoas");
        }
        progress?.Report(1);
        return [.. tags.Distinct()];
    }

    /// <summary>Há uma pessoa em pelo menos um de três quadros (máscara cobrindo mais de 3 % da imagem).</summary>
    private bool HasPerson(MediaAsset asset, string path, CancellationToken ct)
    {
        using var source = frames.Create(false);
        foreach (var f in new[] { 0.2, 0.5, 0.8 })
        {
            ct.ThrowIfCancellationRequested();
            var t = new MediaTime((long)(asset.Duration.Ticks * f));
            if (source.GetFrame(asset, path, t, 384, 384) is not { } frame) continue;
            if (segmentation.GetMatte(asset, path, t, frame) is not { } matte) continue;
            var covered = matte.Alpha.Count(a => a > 128);
            if (covered > matte.Alpha.Length * 0.03) return true;
        }
        return false;
    }

    public Task<(double Gain, double Offset)[]> MatchColorAsync(Project project, Clip target, Clip reference, IReadOnlyDictionary<Guid, string> paths,
        CancellationToken cancellationToken = default) => Task.Run(() =>
    {
        var a = Stats(project, target, paths, cancellationToken);
        var b = Stats(project, reference, paths, cancellationToken);
        return EffectProcessor.MatchColor(a, b);
    }, cancellationToken);

    public Task<EffectInstance> AutoColorAsync(Project project, Clip clip, IReadOnlyDictionary<Guid, string> paths,
        CancellationToken cancellationToken = default) => Task.Run(
        () => AutoColorCorrection.Analyze(SampleFrames(project, clip, paths, [0.1, 0.3, 0.5, 0.7, 0.9], cancellationToken)), cancellationToken);

    public Task<EffectInstance> AutoColorOfRegionAsync(Project project, Clip clip, Mask region, IReadOnlyDictionary<Guid, string> paths,
        CancellationToken cancellationToken = default) => Task.Run(() =>
    {
        var positions = new[] { 0.1, 0.3, 0.5, 0.7, 0.9 };
        var frames = SampleFrames(project, clip, paths, positions, cancellationToken);
        // Cada quadro fica transparente fora da máscara na posição dele: o Measure ignora os pixels transparentes.
        var masked = new List<BgraImage>();
        for (var i = 0; i < frames.Count; i++)
        {
            var polygon = MaskMorph.PolygonAt(region, new MediaTime((long)(clip.Duration.Ticks * positions[Math.Min(i, positions.Length - 1)])));
            if (polygon.Count < 3) continue;
            var f = frames[i];
            var px = (byte[])f.Pixels.Clone();
            for (var y = 0; y < f.Height; y++)
                for (var x = 0; x < f.Width; x++)
                    if (!Contains(polygon, (x + 0.5) / f.Width, (y + 0.5) / f.Height)) px[(y * f.Width + x) * 4 + 3] = 0;
            masked.Add(f with { Pixels = px });
        }
        if (masked.Count == 0) throw new InvalidOperationException("A máscara não cobre nenhum pixel do clipe.");
        return AutoColorCorrection.Analyze(masked);
    }, cancellationToken);

    /// <summary>Ponto dentro do polígono (regra par-ímpar), em coordenadas normalizadas.</summary>
    private static bool Contains(IReadOnlyList<MaskPoint> polygon, double x, double y)
    {
        var inside = false;
        for (int i = 0, j = polygon.Count - 1; i < polygon.Count; j = i++)
        {
            var a = polygon[i];
            var b = polygon[j];
            if ((a.Y > y) != (b.Y > y) && x < (b.X - a.X) * (y - a.Y) / (b.Y - a.Y) + a.X) inside = !inside;
        }
        return inside;
    }

    /// <summary>Estatística média de três quadros do clipe (sem os efeitos).</summary>
    private (double[] Mean, double[] Std) Stats(Project project, Clip clip, IReadOnlyDictionary<Guid, string> paths, CancellationToken ct)
    {
        var mean = new double[3];
        var std = new double[3];
        var frames = SampleFrames(project, clip, paths, [0.25, 0.5, 0.75], ct);
        foreach (var frame in frames)
        {
            var (m, s) = EffectProcessor.ColorStats(frame);
            for (var c = 0; c < 3; c++) { mean[c] += m[c]; std[c] += s[c]; }
        }
        var n = frames.Count;
        return (mean.Select(v => v / n).ToArray(), std.Select(v => v / n).ToArray());
    }

    /// <summary>Quadros do clipe (sem os efeitos) nas posições relativas dadas, reduzidos a 256 × 256.</summary>
    private List<BgraImage> SampleFrames(Project project, Clip clip, IReadOnlyDictionary<Guid, string> paths, double[] positions, CancellationToken ct)
    {
        if (clip.MediaAssetId is not { } id || project.FindMedia(id) is not { HasVideo: true } asset || !paths.TryGetValue(id, out var path))
            throw new InvalidOperationException("O clipe não tem imagem.");
        using var source = frames.Create(false);
        var result = new List<BgraImage>();
        foreach (var f in positions)
        {
            ct.ThrowIfCancellationRequested();
            var t = clip.FreezeAt ?? clip.SourceTimeAt(clip.Start + new MediaTime((long)(clip.Duration.Ticks * f)));
            if (source.GetFrame(asset, path, t, 256, 256) is { } frame) result.Add(frame);
        }
        if (result.Count == 0) throw new InvalidOperationException("Não foi possível ler os quadros do clipe.");
        return result;
    }

    private static Progress<double>? Part(IProgress<double>? progress, double from, double size) =>
        progress is null ? null : new Progress<double>(p => progress.Report(from + p * size));
}
