// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Domain.Editing;

/// <summary>Rosto num instante de origem, já interpolado e suavizado: ponto em coordenadas da imagem (0…1), tamanho (fração da largura) e inclinação.</summary>
public readonly record struct FacePose(double U, double V, double Size, double RollDegrees);

/// <summary>Resultado da ancoragem no instante: o elemento aparece (deslocamento, escala e giro) ou fica oculto.</summary>
public readonly record struct FaceAnchorResult(bool Visible, double X, double Y, double Scale, double RotationDegrees)
{
    public static FaceAnchorResult Hidden => new(false, 0, 0, 1, 0);
}

/// <summary>
/// Geometria da ancoragem ao rosto, sem tocar em imagem: amostras do Face Mesh entram, posição, escala e giro do elemento saem.
/// Regra sem rosto: no quadro sem rosto o elemento mantém a última posição conhecida por <see cref="HoldSeconds"/> segundos
/// e depois desaparece; quando o rosto volta, ele reaparece (entre dois quadros com rosto separados por até
/// <see cref="HoldSeconds"/> a posição é interpolada). Tudo é função do instante, então preview e exportação coincidem.
/// </summary>
public static class FaceAnchorMath
{
    /// <summary>Quanto tempo a última posição é mantida sem rosto, em segundos de origem.</summary>
    public const double HoldSeconds = 0.5;

    /// <summary>Raio máximo da suavização (Smoothing = 1), em segundos de origem.</summary>
    public const double MaxSmoothingRadius = 0.4;

    private const int Taps = 5;

    /// <summary>Número de valores por amostra encontrada: x e y de cada <see cref="FaceAnchorPoint"/>.</summary>
    public static int PointValues { get; } = Enum.GetValues<FaceAnchorPoint>().Length * 2;

    /// <summary>Amostra com rosto, validando o tamanho da lista de pontos.</summary>
    public static FaceSample Found(MediaTime sourceTime, double size, double rollDegrees, IEnumerable<(double U, double V)> points)
    {
        var list = points.SelectMany(p => new[] { p.U, p.V }).ToImmutableList();
        if (list.Count != PointValues) throw new ArgumentException("Faltam pontos do rosto.", nameof(points));
        return new FaceSample(sourceTime, true, size, rollDegrees, list);
    }

    /// <summary>Rosto no instante de origem (sem suavizar): interpolado, mantido por <see cref="HoldSeconds"/> ou nulo (sem rosto).</summary>
    public static FacePose? RawPoseAt(FaceTrack track, FaceAnchorPoint point, MediaTime sourceTime)
    {
        var s = track.Samples;
        if (s.Count == 0) return null;
        // Último índice com tempo <= t.
        int lo = 0, hi = s.Count - 1;
        if (sourceTime < s[0].SourceTime) { lo = -1; }
        else if (sourceTime >= s[^1].SourceTime) { lo = hi; }
        else
        {
            while (hi - lo > 1)
            {
                var mid = (lo + hi) / 2;
                if (s[mid].SourceTime <= sourceTime) lo = mid;
                else hi = mid;
            }
        }
        // Duas amostras seguidas com rosto: o rosto esteve presente entre elas, qualquer que seja o intervalo.
        if (lo >= 0 && lo + 1 < s.Count && s[lo].Found && s[lo + 1].Found && s[lo + 1].SourceTime > s[lo].SourceTime)
            return Blend(s[lo], s[lo + 1], point, (sourceTime - s[lo].SourceTime).Ticks / (double)(s[lo + 1].SourceTime - s[lo].SourceTime).Ticks);
        var hold = MediaTime.FromSecondsApprox(HoldSeconds);
        FaceSample? prev = null, next = null;
        for (var i = lo; i >= 0; i--)
        {
            if (sourceTime - s[i].SourceTime > hold) break;
            if (s[i].Found) { prev = s[i]; break; }
        }
        for (var i = lo + 1; i < s.Count; i++)
        {
            if (s[i].SourceTime - sourceTime > hold) break;
            if (s[i].Found) { next = s[i]; break; }
        }
        if (prev is null) return null;
        if (next is not null && next.SourceTime > prev.SourceTime && next.SourceTime - prev.SourceTime <= hold)
        {
            var f = (sourceTime - prev.SourceTime).Ticks / (double)(next.SourceTime - prev.SourceTime).Ticks;
            return Blend(prev, next, point, f);
        }
        return Blend(prev, prev, point, 0);
    }

    private static FacePose Blend(FaceSample a, FaceSample b, FaceAnchorPoint point, double f)
    {
        var i = (int)point * 2;
        double L(double x, double y) => x + (y - x) * f;
        var dRoll = ((b.RollDegrees - a.RollDegrees + 540) % 360) - 180;
        return new FacePose(L(a.Points[i], b.Points[i]), L(a.Points[i + 1], b.Points[i + 1]), L(a.Size, b.Size), a.RollDegrees + dRoll * f);
    }

    /// <summary>Rosto suavizado: média de alguns instantes em torno de <paramref name="sourceTime"/> (janela proporcional a <paramref name="smoothing"/>).</summary>
    public static FacePose? PoseAt(FaceTrack track, FaceAnchorPoint point, MediaTime sourceTime, double smoothing)
    {
        var raw = RawPoseAt(track, point, sourceTime);
        if (raw is null) return null;
        var radius = Math.Clamp(smoothing, 0, 1) * MaxSmoothingRadius;
        if (radius <= 1e-6) return raw;
        double u = 0, v = 0, size = 0, sinR = 0, cosR = 0;
        var n = 0;
        for (var k = 0; k < Taps; k++)
        {
            var offset = radius * (2.0 * k / (Taps - 1) - 1);
            if (RawPoseAt(track, point, sourceTime + MediaTime.FromSecondsApprox(offset)) is not { } p) continue;
            u += p.U; v += p.V; size += p.Size;
            var r = p.RollDegrees * Math.PI / 180;
            sinR += Math.Sin(r); cosR += Math.Cos(r);
            n++;
        }
        if (n == 0) return raw;
        return new FacePose(u / n, v / n, size / n, Math.Atan2(sinR, cosR) * 180 / Math.PI);
    }

    /// <summary>Primeiro rosto encontrado a partir de <paramref name="sourceTime"/> (ou antes dele), para a referência quando não há rosto no instante.</summary>
    private static FacePose? ReferencePose(FaceTrack track, FaceAnchorPoint point, MediaTime sourceTime)
    {
        if (RawPoseAt(track, point, sourceTime) is { } p) return p;
        var first = track.Samples.FirstOrDefault(s => s.Found && s.SourceTime >= sourceTime) ?? track.Samples.LastOrDefault(s => s.Found);
        return first is null ? null : RawPoseAt(track, point, first.SourceTime);
    }

    /// <summary>
    /// Posição (pixels do projeto, deslocamento a somar à do clipe, relativa ao centro do quadro), escala e giro do elemento
    /// ancorado no instante <paramref name="t"/> da timeline. Nulo se o vínculo é inválido (clipe de origem ausente, sem
    /// rosto analisado): o elemento fica como está. <see cref="FaceAnchorResult.Visible"/> falso = sem rosto além do tempo de espera.
    /// </summary>
    public static FaceAnchorResult? Resolve(Project project, Sequence sequence, FaceLink link, MediaTime t)
    {
        Clip? source = null;
        foreach (var t2 in sequence.Tracks)
            if (t2.Clips.Find(c => c.Id == link.ClipId) is { } c) { source = c; break; }
        if (source?.MediaAssetId is not { } id || project.FindMedia(id) is not { } asset) return null;
        if (source.FaceTrack is not { Samples.Count: > 0 } track) return null;
        if (asset.Width <= 0 || asset.Height <= 0) return null;

        var clamped = MediaTime.Max(source.Start, MediaTime.Min(source.End, t));
        var src = source.FreezeAt ?? source.SourceTimeAt(clamped);
        var transform = ClipAnimation.TransformAt(source, clamped - source.Start);
        var (pw, ph) = (project.Settings.Width, project.Settings.Height);
        var fit = CompositionMath.FitScale(asset.Width, asset.Height, pw, ph);

        if (PoseAt(track, link.Point, src, link.Smoothing) is not { } now) return FaceAnchorResult.Hidden;
        var referenceTime = MediaTime.Max(source.Start, MediaTime.Min(source.End, link.ReferenceTime));
        var referenceSource = source.FreezeAt ?? source.SourceTimeAt(referenceTime);
        var reference = ReferencePose(track, link.Point, referenceSource) ?? now;

        // Tamanho do rosto na tela: a escala do clipe de vídeo (zoom animado) também conta.
        var referenceScale = Math.Abs(ClipAnimation.TransformAt(source, referenceTime - source.Start).ScaleX);
        var screenScale = Math.Abs(transform.ScaleX);
        var sizeNow = now.Size * screenScale;
        var sizeReference = reference.Size * referenceScale;
        var scale = link.FollowScale && sizeReference > 1e-9 ? sizeNow / sizeReference : 1;
        var rotation = link.FollowRotation ? now.RollDegrees - reference.RollDegrees : 0;
        var rad = rotation * Math.PI / 180;
        var (cos, sin) = (Math.Cos(rad), Math.Sin(rad));
        var ox = (link.OffsetX * cos - link.OffsetY * sin) * scale;
        var oy = (link.OffsetX * sin + link.OffsetY * cos) * scale;
        var (x, y) = CompositionMath.ToProject(transform, now.U, now.V, asset.Width, asset.Height, fit);
        return new FaceAnchorResult(true, x + ox, y + oy, scale, rotation);
    }
}
