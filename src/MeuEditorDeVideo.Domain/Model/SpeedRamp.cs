// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;

namespace MeuEditorDeVideo.Domain.Model;

/// <summary>Ponto da curva de velocidade: posição em fração da duração do clipe (0…1) e multiplicador relativo (&gt; 0).</summary>
public sealed record SpeedPoint(double Position, double Speed);

/// <summary>
/// Curvas de velocidade (speed ramping e Time Warp). Entre os pontos a velocidade varia linearmente ou, no modo suave
/// (<c>smooth</c>), por uma curva em S (smoothstep: 3u² − 2u³, derivada nula nos pontos); antes do primeiro e depois do
/// último fica constante. A curva é normalizada pela média, então o clipe consome o mesmo trecho de origem e mantém a duração.
/// O tempo de origem é a integral da velocidade, calculada em forma fechada (exata para os dois modos); só a fração
/// adimensional 0…1 usa <c>double</c>, e o resultado é arredondado em ticks (flicks) uma única vez em <c>Clip.SourceTimeAt</c>.
/// </summary>
public static class SpeedRamps
{
    /// <summary>Velocidade mínima relativa de um ponto (evita parar a imagem por completo).</summary>
    public const double MinSpeed = 0.1;

    public const double MaxSpeed = 10;

    /// <summary>Curvas prontas (nome, pontos e se a interpolação é suave), como nos editores populares.</summary>
    public static IReadOnlyList<(string Name, ImmutableList<SpeedPoint> Points, bool Smooth)> Presets { get; } =
    [
        ("Montagem", [new(0, 1.6), new(0.3, 1.6), new(0.4, 0.3), new(0.6, 0.3), new(0.7, 1.6), new(1, 1.6)], false),
        ("Herói", [new(0, 1.2), new(0.35, 1.2), new(0.45, 0.2), new(0.65, 0.2), new(0.75, 1.2), new(1, 1.2)], false),
        ("Bala", [new(0, 2.5), new(0.4, 2.5), new(0.5, 0.15), new(0.6, 2.5), new(1, 2.5)], false),
        ("Pulo", [new(0, 0.5), new(0.45, 0.5), new(0.5, 3), new(0.55, 0.5), new(1, 0.5)], false),
        ("Acelerar", [new(0, 0.4), new(1, 2.5)], false),
        ("Desacelerar", [new(0, 2.5), new(1, 0.4)], false),
        ("Lenta no meio", [new(0, 1.6), new(0.5, 0.2), new(1, 1.6)], true),
        ("Acelera no fim", [new(0, 0.4), new(0.55, 0.6), new(1, 3)], true),
        ("Pulso", [new(0, 1), new(0.25, 2.5), new(0.5, 0.3), new(0.75, 2.5), new(1, 1)], true),
    ];

    /// <summary>Pontos ordenados e válidos (posição 0…1, velocidade entre <see cref="MinSpeed"/> e <see cref="MaxSpeed"/>).</summary>
    public static ImmutableList<SpeedPoint> Normalize(IEnumerable<SpeedPoint> points) =>
        points.Select(p => new SpeedPoint(Math.Clamp(p.Position, 0, 1), Math.Clamp(p.Speed, MinSpeed, MaxSpeed)))
              .OrderBy(p => p.Position).ToImmutableList();

    /// <summary>Peso da interpolação em <paramref name="u"/> (0…1): linear ou em S.</summary>
    private static double Shape(double u, bool smooth) => smooth ? u * u * (3 - 2 * u) : u;

    /// <summary>Velocidade bruta (sem normalizar) na fração <paramref name="f"/>.</summary>
    public static double Raw(IReadOnlyList<SpeedPoint> points, double f, bool smooth = false)
    {
        if (points.Count == 0) return 1;
        if (f <= points[0].Position) return points[0].Speed;
        for (var i = 0; i < points.Count - 1; i++)
        {
            var a = points[i];
            var b = points[i + 1];
            if (f <= b.Position)
                return b.Position <= a.Position ? b.Speed : a.Speed + (b.Speed - a.Speed) * Shape((f - a.Position) / (b.Position - a.Position), smooth);
        }
        return points[^1].Speed;
    }

    /// <summary>Integral da velocidade bruta de 0 a <paramref name="f"/> (forma fechada por trecho).</summary>
    private static double Integral(IReadOnlyList<SpeedPoint> points, double f, bool smooth)
    {
        f = Math.Clamp(f, 0, 1);
        if (points.Count == 0) return f;
        var sum = Math.Min(f, points[0].Position) * points[0].Speed;
        for (var i = 0; i < points.Count - 1 && f > points[i].Position; i++)
        {
            var a = points[i];
            var b = points[i + 1];
            var length = b.Position - a.Position;
            if (length <= 0) continue;
            var u = (Math.Min(f, b.Position) - a.Position) / length;
            // ∫₀ᵘ shape: linear u²/2; suave u³ − u⁴/2.
            var area = smooth ? u * u * u - u * u * u * u / 2 : u * u / 2;
            sum += length * (a.Speed * u + (b.Speed - a.Speed) * area);
        }
        if (f > points[^1].Position) sum += (f - points[^1].Position) * points[^1].Speed;
        return sum;
    }

    /// <summary>Fração do trecho de origem já reproduzida na fração <paramref name="f"/> do clipe (0…1, crescente).</summary>
    public static double Progress(IReadOnlyList<SpeedPoint> points, double f, bool smooth = false)
    {
        if (points.Count < 2) return Math.Clamp(f, 0, 1);
        var total = Integral(points, 1, smooth);
        return total <= 0 ? Math.Clamp(f, 0, 1) : Math.Clamp(Integral(points, f, smooth) / total, 0, 1);
    }

    /// <summary>Velocidade relativa à do clipe na fração <paramref name="f"/> (1 = velocidade base).</summary>
    public static double RelativeAt(IReadOnlyList<SpeedPoint> points, double f, bool smooth = false)
    {
        if (points.Count < 2) return 1;
        var mean = Integral(points, 1, smooth);
        return mean <= 0 ? 1 : Raw(points, f, smooth) / mean;
    }
}
