// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Pontos de âncora do rosto sobre os 478 pontos do Face Mesh (índices do MediaPipe; "esquerdo" = lado esquerdo da TELA, que é o
/// lado direito da pessoa). Sem tocar em imagem: pontos entram, uma <see cref="FaceSample"/> normalizada sai.
/// </summary>
public static class FaceAnchorSampling
{
    private const int MinPoints = 468;

    /// <summary>Amostra do quadro (<paramref name="width"/> × <paramref name="height"/> px), ou nula com pontos de menos ou rosto minúsculo.</summary>
    public static FaceSample? From(FaceLandmarks f, int width, int height, MediaTime sourceTime)
    {
        if (f.Count < MinPoints || width <= 0 || height <= 0) return null;
        (double X, double Y) Avg(params int[] idx) => (idx.Average(i => (double)f.X[i]), idx.Average(i => (double)f.Y[i]));
        var eyeDist = Math.Sqrt(Math.Pow(f.X[263] - f.X[33], 2) + Math.Pow(f.Y[263] - f.Y[33], 2));
        if (eyeDist < 6) return null;
        var roll = Math.Atan2(f.Y[263] - f.Y[33], f.X[263] - f.X[33]) * 180 / Math.PI;

        var points = new List<(double U, double V)>();
        foreach (var anchor in Enum.GetValues<FaceAnchorPoint>())
        {
            var (x, y) = anchor switch
            {
                FaceAnchorPoint.EyesCenter => Avg(33, 133, 263, 362),
                FaceAnchorPoint.LeftEye => Avg(33, 133),
                FaceAnchorPoint.RightEye => Avg(263, 362),
                FaceAnchorPoint.Nose => Avg(1),
                FaceAnchorPoint.Mouth => Avg(13, 14),
                FaceAnchorPoint.Forehead => Avg(10, 9),
                FaceAnchorPoint.Chin => Avg(152),
                FaceAnchorPoint.LeftCheek => Avg(205),
                FaceAnchorPoint.RightCheek => Avg(425),
                _ => Avg(1),
            };
            points.Add((x / width, y / height));
        }
        return FaceAnchorMath.Found(sourceTime, eyeDist / width, roll, points);
    }
}

/// <summary>Mede o rosto principal do clipe a cada 1/15 s do trecho de origem usado, com o mesmo modelo do retoque (cache de quadros incluído).</summary>
public sealed class FaceAnchorService(IFaceLandmarkService landmarks, IVideoFrameSourceFactory frames) : IFaceAnchorService
{
    /// <summary>Intervalo entre amostras, em segundos de origem.</summary>
    public const double StepSeconds = 1.0 / 15;
    private const int AnalysisSize = 960;

    public bool IsAvailable => landmarks.IsAvailable;

    public Task<FaceTrack> AnalyzeAsync(Project project, Clip clip, IReadOnlyDictionary<Guid, string> paths,
        IProgress<double>? progress = null, CancellationToken cancellationToken = default) => Task.Run(() =>
    {
        if (!landmarks.IsAvailable) throw new InvalidOperationException("O modelo de pontos do rosto não está instalado.");
        if (clip.MediaAssetId is not { } id || project.FindMedia(id) is not { HasVideo: true } asset)
            throw new InvalidOperationException("O clipe não tem imagem.");
        if (!paths.TryGetValue(id, out var path)) throw new InvalidOperationException("O arquivo do clipe não foi encontrado.");

        var times = SampleTimes(asset, clip);
        var samples = new List<FaceSample>(times.Count);
        using var source = frames.Create(false);
        for (var i = 0; i < times.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var t = times[i];
            var sample = source.GetFrame(asset, path, t, AnalysisSize, AnalysisSize) is { } frame
                && landmarks.Detect(asset, path, t, frame) is { } face
                ? FaceAnchorSampling.From(face, frame.Width, frame.Height, t)
                : null;
            samples.Add(sample ?? FaceSample.Missing(t));
            progress?.Report((i + 1.0) / times.Count);
        }
        return new FaceTrack { Samples = [.. samples] };
    }, cancellationToken);

    /// <summary>Instantes de origem a medir: o trecho usado pelo clipe (com meio segundo de folga) a cada <see cref="StepSeconds"/>; imagem parada = um só.</summary>
    public static List<MediaTime> SampleTimes(MediaAsset asset, Clip clip)
    {
        if (asset.Kind == MediaKind.Image || asset.Duration <= MediaTime.Zero) return [MediaTime.Zero];
        var margin = MediaTime.FromSecondsApprox(FaceAnchorMath.HoldSeconds);
        var a = clip.SourceTimeAt(clip.Start);
        var b = clip.SourceTimeAt(clip.End);
        var from = MediaTime.Max(MediaTime.Zero, MediaTime.Min(a, b) - margin);
        var to = MediaTime.Min(asset.Duration, MediaTime.Max(a, b) + margin);
        if (clip.FreezeAt is { } freeze) (from, to) = (freeze, freeze);
        var step = MediaTime.FromSecondsApprox(StepSeconds);
        var list = new List<MediaTime>();
        for (var t = from; t <= to; t += step) list.Add(t);
        if (list.Count == 0 || list[^1] < to) list.Add(to);
        return list;
    }
}
