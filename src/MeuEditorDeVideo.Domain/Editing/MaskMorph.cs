// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Domain.Editing;

/// <summary>
/// Contornos de máscara que mudam de forma ao longo do vídeo: para interpolar entre duas formas-chave elas precisam ter o
/// mesmo número de pontos, e o ponto N de uma deve corresponder ao ponto N da outra. Aqui o contorno é reamostrado com um
/// número fixo de pontos (distribuídos pelo comprimento do contorno), alinhado ao anterior e suavizado no tempo.
/// </summary>
public static class MaskMorph
{
    /// <summary>
    /// Contorno da máscara como polígono (normalizado 0…1) no instante pedido: o contorno livre como está; retângulo e elipse viram
    /// 4 e 48 vértices. Serve às análises e ao preenchimento, que trabalham com o polígono em vez do tipo da forma.
    /// </summary>
    public static IReadOnlyList<MaskPoint> PolygonAt(Mask mask, MediaTime offset)
    {
        var p = CompositionMath.ShapeAt(mask, offset);
        if (mask.Kind == MaskKind.Path || p.Count < 2) return p;
        double x0 = Math.Min(p[0].X, p[1].X), x1 = Math.Max(p[0].X, p[1].X), y0 = Math.Min(p[0].Y, p[1].Y), y1 = Math.Max(p[0].Y, p[1].Y);
        if (mask.Kind == MaskKind.Rectangle) return [new(x0, y0), new(x1, y0), new(x1, y1), new(x0, y1)];
        double cx = (x0 + x1) / 2, cy = (y0 + y1) / 2, rx = (x1 - x0) / 2, ry = (y1 - y0) / 2;
        return [.. Enumerable.Range(0, 48).Select(i => new MaskPoint(cx + rx * Math.Cos(2 * Math.PI * i / 48), cy + ry * Math.Sin(2 * Math.PI * i / 48)))];
    }

    /// <summary>Quantidade de pontos de cada forma-chave de um objeto acompanhado.</summary>
    public const int TrackedPoints = 96;

    /// <summary>
    /// Contorno fechado reamostrado em <paramref name="count"/> pontos igualmente espaçados pelo comprimento, mantendo o sentido
    /// e o ponto de partida do original.
    /// </summary>
    public static ImmutableList<MaskPoint> Resample(IReadOnlyList<MaskPoint> polygon, int count = TrackedPoints)
    {
        if (polygon.Count == 0 || count < 3) return [.. polygon];
        if (polygon.Count == 1) return [.. Enumerable.Repeat(polygon[0], count)];
        var n = polygon.Count;
        var cumulative = new double[n + 1];
        for (var i = 0; i < n; i++)
        {
            var a = polygon[i];
            var b = polygon[(i + 1) % n];
            cumulative[i + 1] = cumulative[i] + Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
        }
        var total = cumulative[n];
        if (total < 1e-12) return [.. Enumerable.Repeat(polygon[0], count)];
        var result = new List<MaskPoint>(count);
        var segment = 0;
        for (var k = 0; k < count; k++)
        {
            var target = total * k / count;
            while (segment < n - 1 && cumulative[segment + 1] < target) segment++;
            var a = polygon[segment];
            var b = polygon[(segment + 1) % n];
            var length = cumulative[segment + 1] - cumulative[segment];
            var t = length < 1e-12 ? 0 : (target - cumulative[segment]) / length;
            result.Add(new MaskPoint(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t));
        }
        return [.. result];
    }

    /// <summary>
    /// Gira a lista de pontos de <paramref name="candidate"/> (mesma quantidade que <paramref name="reference"/>) para que cada
    /// ponto fique o mais perto possível do ponto de mesmo índice da referência; só o ponto de partida muda, não a forma.
    /// </summary>
    public static ImmutableList<MaskPoint> AlignTo(IReadOnlyList<MaskPoint> reference, IReadOnlyList<MaskPoint> candidate)
    {
        var n = candidate.Count;
        if (n == 0 || n != reference.Count) return [.. candidate];
        var bestShift = 0;
        var best = double.MaxValue;
        for (var shift = 0; shift < n; shift++)
        {
            double sum = 0;
            for (var i = 0; i < n; i++)
            {
                var p = reference[i];
                var q = candidate[(i + shift) % n];
                sum += (p.X - q.X) * (p.X - q.X) + (p.Y - q.Y) * (p.Y - q.Y);
            }
            if (sum < best)
            {
                best = sum;
                bestShift = shift;
            }
        }
        return [.. Enumerable.Range(0, n).Select(i => candidate[(i + bestShift) % n])];
    }

    /// <summary>
    /// Suaviza a sequência no tempo (média móvel de 3 quadros, pesos ¼ · ½ · ¼) para tirar o tremor do contorno entre
    /// quadros. Os índices em <paramref name="keep"/> (a forma que o usuário desenhou) não mudam.
    /// </summary>
    public static IReadOnlyList<ImmutableList<MaskPoint>> Smooth(IReadOnlyList<ImmutableList<MaskPoint>> shapes, IReadOnlySet<int>? keep = null)
    {
        if (shapes.Count < 3) return shapes;
        var result = new ImmutableList<MaskPoint>[shapes.Count];
        for (var i = 0; i < shapes.Count; i++)
        {
            var edge = i == 0 || i == shapes.Count - 1;
            var cur = shapes[i];
            if (edge || (keep?.Contains(i) ?? false) || shapes[i - 1].Count != cur.Count || shapes[i + 1].Count != cur.Count)
            {
                result[i] = cur;
                continue;
            }
            var prev = shapes[i - 1];
            var next = shapes[i + 1];
            result[i] = [.. cur.Select((p, k) => new MaskPoint(0.25 * prev[k].X + 0.5 * p.X + 0.25 * next[k].X, 0.25 * prev[k].Y + 0.5 * p.Y + 0.25 * next[k].Y))];
        }
        return result;
    }
}
