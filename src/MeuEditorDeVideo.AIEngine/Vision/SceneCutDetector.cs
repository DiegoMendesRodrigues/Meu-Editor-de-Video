// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Detecta corte de cena entre dois quadros: compara o histograma de luminância e a luminância de uma grade pequena. O movimento
/// do objeto ou da câmera muda pouco as duas medidas; um corte muda as duas ao mesmo tempo.
/// </summary>
public static class SceneCutDetector
{
    private const int Grid = 16, Bins = 32, Samples = 64;

    public sealed record ShotSignature(float[] Histogram, float[] Blocks);

    public static ShotSignature Signature(BgraImage image)
    {
        var hist = new float[Bins];
        var sum = new float[Grid * Grid];
        var cnt = new int[Grid * Grid];
        for (var j = 0; j < Samples; j++)
        {
            var y = (int)((j + 0.5) * image.Height / Samples);
            for (var i = 0; i < Samples; i++)
            {
                var x = (int)((i + 0.5) * image.Width / Samples);
                var p = (y * image.Width + x) * 4;
                var luma = (0.114f * image.Pixels[p] + 0.587f * image.Pixels[p + 1] + 0.299f * image.Pixels[p + 2]) / 255f;
                hist[Math.Min(Bins - 1, (int)(luma * Bins))]++;
                var cell = (j * Grid / Samples) * Grid + i * Grid / Samples;
                sum[cell] += luma;
                cnt[cell]++;
            }
        }
        for (var b = 0; b < Bins; b++) hist[b] /= Samples * Samples;
        for (var c = 0; c < sum.Length; c++) sum[c] = cnt[c] == 0 ? 0 : sum[c] / cnt[c];
        return new ShotSignature(hist, sum);
    }

    /// <summary>Distância dos histogramas (0 = iguais, 1 = disjuntos) e diferença média da grade (0…1).</summary>
    public static (double Histogram, double Blocks) Distance(ShotSignature a, ShotSignature b)
    {
        double h = 0, g = 0;
        for (var i = 0; i < Bins; i++) h += Math.Abs(a.Histogram[i] - b.Histogram[i]);
        for (var i = 0; i < a.Blocks.Length; i++) g += Math.Abs(a.Blocks[i] - b.Blocks[i]);
        return (h / 2, g / a.Blocks.Length);
    }

    public static bool IsCut(ShotSignature before, ShotSignature after)
    {
        var (h, g) = Distance(before, after);
        // Limiares medidos em filmagem real escura (cortes: grade ≥ 0,09; movimento do objeto e da câmera: grade ≤ 0,07).
        return g > 0.085 || (h > 0.3 && g > 0.05);
    }
}
