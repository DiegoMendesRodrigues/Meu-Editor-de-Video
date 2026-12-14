// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.Presentation.Media;

/// <summary>
/// Lógica pura do editor da curva de velocidade (Time Warp): conversão entre a curva (posição 0…1, velocidade 0,1×…10×) e pixels,
/// busca do ponto sob o cursor e edição dos pontos (mover, inserir, remover, empurrar com o teclado). Sem Avalonia, para testar.
/// O eixo vertical é logarítmico: 1× fica no meio, 0,5× e 2× à mesma distância dele.
/// </summary>
public static class SpeedRampEditing
{
    /// <summary>Distância mínima entre dois pontos vizinhos (fração da duração do clipe).</summary>
    public const double MinGap = 0.005;

    private static readonly double LogMin = Math.Log10(SpeedRamps.MinSpeed);
    private static readonly double LogMax = Math.Log10(SpeedRamps.MaxSpeed);

    /// <summary>Posição vertical normalizada (0 = embaixo, 1 = em cima) da velocidade, em escala logarítmica.</summary>
    public static double SpeedToUnit(double speed) =>
        Math.Clamp((Math.Log10(Math.Clamp(speed, SpeedRamps.MinSpeed, SpeedRamps.MaxSpeed)) - LogMin) / (LogMax - LogMin), 0, 1);

    public static double UnitToSpeed(double unit) =>
        Math.Pow(10, LogMin + Math.Clamp(unit, 0, 1) * (LogMax - LogMin));

    /// <summary>Ponto da curva em pixels, numa área <paramref name="width"/> × <paramref name="height"/> (origem no canto superior esquerdo).</summary>
    public static PointD ToPixel(SpeedPoint p, double width, double height) =>
        new(Math.Clamp(p.Position, 0, 1) * width, (1 - SpeedToUnit(p.Speed)) * height);

    /// <summary>Pixel para a curva: posição 0…1 e velocidade entre o mínimo e o máximo.</summary>
    public static SpeedPoint FromPixel(double x, double y, double width, double height) =>
        new(width <= 0 ? 0 : Math.Clamp(x / width, 0, 1), UnitToSpeed(height <= 0 ? 0.5 : 1 - y / height));

    /// <summary>Índice do ponto mais próximo de (<paramref name="x"/>, <paramref name="y"/>) dentro de <paramref name="radius"/> pixels, ou −1.</summary>
    public static int HitTest(IReadOnlyList<SpeedPoint> points, double x, double y, double width, double height, double radius)
    {
        var best = -1;
        var bestDistance = radius;
        for (var i = 0; i < points.Count; i++)
        {
            var p = ToPixel(points[i], width, height);
            var d = Math.Sqrt((p.X - x) * (p.X - x) + (p.Y - y) * (p.Y - y));
            if (d <= bestDistance)
            {
                best = i;
                bestDistance = d;
            }
        }
        return best;
    }

    /// <summary>
    /// Move o ponto <paramref name="index"/> para (<paramref name="position"/>, <paramref name="speed"/>). O primeiro e o último ficam
    /// nas bordas (só a velocidade muda); os de dentro não passam dos vizinhos. A velocidade fica entre o mínimo e o máximo.
    /// </summary>
    public static ImmutableList<SpeedPoint> Move(IReadOnlyList<SpeedPoint> points, int index, double position, double speed)
    {
        if (index < 0 || index >= points.Count) return [.. points];
        var s = Math.Clamp(speed, SpeedRamps.MinSpeed, SpeedRamps.MaxSpeed);
        double x;
        if (index == 0) x = 0;
        else if (index == points.Count - 1) x = 1;
        else
        {
            var lo = points[index - 1].Position + MinGap;
            var hi = points[index + 1].Position - MinGap;
            x = hi < lo ? points[index].Position : Math.Clamp(position, lo, hi);
        }
        return points.Select((p, i) => i == index ? new SpeedPoint(x, s) : p).ToImmutableList();
    }

    /// <summary>Insere um ponto em (<paramref name="position"/>, <paramref name="speed"/>); devolve a nova lista e o índice dele (−1 se já há um ponto colado).</summary>
    public static (ImmutableList<SpeedPoint> Points, int Index) Insert(IReadOnlyList<SpeedPoint> points, double position, double speed)
    {
        var x = Math.Clamp(position, 0, 1);
        if (points.Any(p => Math.Abs(p.Position - x) < MinGap)) return ([.. points], -1);
        var added = new SpeedPoint(x, Math.Clamp(speed, SpeedRamps.MinSpeed, SpeedRamps.MaxSpeed));
        var list = points.Append(added).OrderBy(p => p.Position).ToImmutableList();
        return (list, list.IndexOf(added));
    }

    /// <summary>Remove um ponto de dentro da curva. O primeiro, o último e qualquer remoção que deixe menos de dois pontos são ignorados.</summary>
    public static ImmutableList<SpeedPoint> Remove(IReadOnlyList<SpeedPoint> points, int index) =>
        index <= 0 || index >= points.Count - 1 || points.Count <= 2
            ? [.. points]
            : points.Where((_, i) => i != index).ToImmutableList();

    /// <summary>Empurra o ponto com o teclado: <paramref name="positionStep"/> na posição (0…1) e <paramref name="speedFactor"/> multiplicando a velocidade.</summary>
    public static ImmutableList<SpeedPoint> Nudge(IReadOnlyList<SpeedPoint> points, int index, double positionStep, double speedFactor)
    {
        if (index < 0 || index >= points.Count) return [.. points];
        return Move(points, index, points[index].Position + positionStep, points[index].Speed * speedFactor);
    }

    /// <summary>Texto de leitura do ponto selecionado: posição no clipe e velocidade (formato pt-BR, como no restante do inspetor).</summary>
    public static string Describe(IReadOnlyList<SpeedPoint> points, int index, System.Globalization.CultureInfo culture)
    {
        if (index < 0 || index >= points.Count) return "";
        var p = points[index];
        return Localization.Translator.F("Ponto {0} de {1}: {2} % do clipe, {3}×", index + 1, points.Count,
            (p.Position * 100).ToString("0.#", culture), p.Speed.ToString("0.##", culture));
    }
}
