// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.ImageEngine.Effects;

/// <summary>
/// Correção automática de cor (RF: "Corrigir cor automaticamente"). Analisa alguns quadros (histograma de luminância,
/// médias por canal, saturação) e devolve um efeito "Ajustes de cor" com valores moderados, editáveis na aba Cor.
/// É análise clássica de imagem: roda neste computador, sem modelo de IA e sem rede.
/// </summary>
/// <remarks>
/// As fórmulas seguem as do efeito <c>color.adjust</c> (<c>EffectProcessor.Adjust</c>): temperatura multiplica R por 1+0,3·t e B
/// por 1−0,3·t; tonalidade multiplica G por 1−0,25·t; exposição é um ganho 2^EV; contraste pivota em 0,5. Cada correção é
/// amortecida (a cena pode ser quente ou escura de propósito) e tem zona morta, para não mexer em imagem já boa.
/// </remarks>
public static class AutoColorCorrection
{
    private const double TargetMedian = 0.45;
    private const double TargetSpread = 0.88;
    private const double TargetSaturation = 0.38;

    /// <summary>Estatísticas medidas nos quadros (todas em 0…1, no espaço do vídeo, sem efeitos).</summary>
    public sealed record Measurements(double MeanR, double MeanG, double MeanB, double Median, double P1, double P2, double P98, double P99, double Saturation, int Pixels);

    /// <summary>Mede os quadros; ignora pixels transparentes. Sem pixels, devolve valores neutros.</summary>
    public static Measurements Measure(IReadOnlyList<BgraImage> frames)
    {
        var hist = new long[256];
        double sr = 0, sg = 0, sb = 0, sat = 0;
        long n = 0, nSat = 0;
        foreach (var frame in frames)
        {
            var p = frame.Pixels;
            for (var i = 0; i + 3 < p.Length; i += 4)
            {
                if (p[i + 3] == 0) continue;
                double b = p[i] / 255.0, g = p[i + 1] / 255.0, r = p[i + 2] / 255.0;
                sr += r; sg += g; sb += b;
                var luma = 0.2126 * r + 0.7152 * g + 0.0722 * b;
                hist[(int)Math.Clamp(luma * 255 + 0.5, 0, 255)]++;
                var max = Math.Max(r, Math.Max(g, b));
                if (max > 0.1)
                {
                    sat += (max - Math.Min(r, Math.Min(g, b))) / max;
                    nSat++;
                }
                n++;
            }
        }
        if (n == 0) return new Measurements(0.5, 0.5, 0.5, TargetMedian, 0, 0, 1, 1, TargetSaturation, 0);
        double Percentile(double q)
        {
            var target = q * n;
            long acc = 0;
            for (var i = 0; i < 256; i++)
            {
                acc += hist[i];
                if (acc >= target) return i / 255.0;
            }
            return 1;
        }
        return new Measurements(sr / n, sg / n, sb / n, Percentile(0.5), Percentile(0.01), Percentile(0.02), Percentile(0.98), Percentile(0.99),
            nSat > 0 ? sat / nSat : TargetSaturation, (int)Math.Min(n, int.MaxValue));
    }

    /// <summary>Efeito "Ajustes de cor" que corrige os quadros; todos os valores em zero quando a imagem já está equilibrada.</summary>
    public static EffectInstance Analyze(IReadOnlyList<BgraImage> frames) => ToEffect(Measure(frames));

    public static EffectInstance ToEffect(Measurements m)
    {
        var effect = EffectCatalog.Create(EffectCatalog.ColorAdjust);
        if (m.Pixels == 0) return effect;

        // Dominante de cor (cinza médio): a temperatura equilibra R×B e a tonalidade leva o G à média de R e B.
        var temperature = Dead(Math.Clamp((m.MeanB - m.MeanR) / (0.3 * Math.Max(1e-3, m.MeanB + m.MeanR)) * 0.5, -0.4, 0.4), 0.03);
        var targetG = (m.MeanR * (1 + 0.3 * temperature) + m.MeanB * (1 - 0.3 * temperature)) / 2;
        var tint = Dead(Math.Clamp((1 - targetG / Math.Max(1e-3, m.MeanG)) / 0.25 * 0.4, -0.3, 0.3), 0.03);

        // Exposição: leva a mediana da luminância perto de 0,45, com 60 % do caminho.
        var ev = Dead(Math.Clamp(Math.Log2(TargetMedian / Math.Max(0.02, m.Median)) * 0.6, -1.2, 1.2), 0.1);
        var gain = Math.Pow(2, ev);

        // Contraste: só aumenta quando a faixa de tons (1 % a 99 %) é estreita (imagem "lavada").
        var spread = Math.Max(0.1, (m.P99 - m.P1) * gain);
        var contrast = spread < TargetSpread - 0.03 ? (Math.Min(1.5, TargetSpread / spread) - 1) / 2 : 0;

        // Saturação: aproxima a média de 0,38, sem passar de +35 / −25.
        var saturation = m.Saturation < 0.03 ? 0 // imagem sem cor (preto e branco): não inventa saturação
            : Dead(Math.Clamp((TargetSaturation / Math.Max(0.05, m.Saturation) - 1) * 0.5, -0.25, 0.35), 0.05);

        // Recupera pretos esmagados e brancos estourados.
        var shadows = m.P2 < 0.03 && m.Median > 0.15 ? 0.2 : 0;
        var highlights = m.P98 > 0.985 ? -0.2 : 0;

        effect = Set(effect, "exposure", Math.Round(ev, 2));
        effect = Set(effect, "contrast", Math.Round(contrast * 100));
        effect = Set(effect, "saturation", Math.Round(saturation * 100));
        effect = Set(effect, "temperature", Math.Round(temperature * 100));
        effect = Set(effect, "tint", Math.Round(tint * 100));
        effect = Set(effect, "shadows", Math.Round(shadows * 100));
        return Set(effect, "highlights", Math.Round(highlights * 100));
    }

    private static double Dead(double value, double zone) => Math.Abs(value) < zone ? 0 : value;

    private static EffectInstance Set(EffectInstance effect, string key, double value) => EffectCatalog.WithValue(effect, key, value);
}
