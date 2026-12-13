// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Buffers;
using MeuEditorDeVideo.Domain.Model;
using static MeuEditorDeVideo.Domain.Effects.EffectCatalog;
using V = MeuEditorDeVideo.Domain.Effects.VideoEffects;

namespace MeuEditorDeVideo.ImageEngine.Effects;

/// <summary>Utilidades do catálogo visual ampliado (cinema, iluminação, sinal digital, ambiente, câmera, composição e estilos).</summary>
internal static partial class VideoFx
{
    /// <summary>Semente gravada no efeito (0–999): muda o sorteio, mantendo o resultado idêntico entre prévia e exportação.</summary>
    private static int Seed(EffectInstance e) => (int)Math.Round(Value(e, "seed"));

    /// <summary>O estilo atual do efeito deixa partes do quadro transparentes (cantos arredondados).</summary>
    public static bool MakesTransparent(EffectInstance e) =>
        e.Type == V.Compose && (int)Math.Round(Value(e, "style")) == 0 && Value(e, "amount") > 0;

    private static double Frac(double v) => v - Math.Floor(v);

    private static double Lerp(double a, double b, double t) => a + (b - a) * t;

    private static Rgb Mix(Rgb a, Rgb b, double t) => new(Lerp(a.R, b.R, t), Lerp(a.G, b.G, t), Lerp(a.B, b.B, t));

    /// <summary>Um canal (0 = B, 1 = G, 2 = R) com interpolação bilinear; fora da imagem repete a borda.</summary>
    private static double SampleChannel(byte[] s, int w, int h, double x, double y, int c)
    {
        x = Math.Clamp(x, 0, w - 1);
        y = Math.Clamp(y, 0, h - 1);
        int x0 = (int)x, y0 = (int)y, x1 = Math.Min(x0 + 1, w - 1), y1 = Math.Min(y0 + 1, h - 1);
        double fx = x - x0, fy = y - y0;
        double top = s[(y0 * w + x0) * 4 + c] + (s[(y0 * w + x1) * 4 + c] - s[(y0 * w + x0) * 4 + c]) * fx;
        double bottom = s[(y1 * w + x0) * 4 + c] + (s[(y1 * w + x1) * 4 + c] - s[(y1 * w + x0) * 4 + c]) * fx;
        return top + (bottom - top) * fy;
    }

    /// <summary>
    /// Campo escalar calculado numa grade grossa (um valor a cada <c>step</c> pixels) e lido com interpolação bilinear:
    /// ruídos fractais (névoa, fumaça, queima de filme) ficam baratos mesmo em quadros grandes.
    /// </summary>
    private sealed class LowField
    {
        private readonly float[] _v;
        private readonly int _lw, _lh, _step;

        public LowField(int w, int h, int step, Func<double, double, double> f)
        {
            _step = step;
            _lw = w / step + 3;
            _lh = h / step + 3;
            _v = new float[_lw * _lh];
            Parallel.For(0, _lh, j =>
            {
                for (var i = 0; i < _lw; i++) _v[j * _lw + i] = (float)f(i * step, j * step);
            });
        }

        public double At(int x, int y)
        {
            double gx = (double)x / _step, gy = (double)y / _step;
            int i = (int)gx, j = (int)gy;
            double fx = gx - i, fy = gy - j;
            var a = _v[j * _lw + i];
            var b = _v[j * _lw + i + 1];
            var c = _v[(j + 1) * _lw + i];
            var d = _v[(j + 1) * _lw + i + 1];
            var top = a + (b - a) * fx;
            return top + (c + (d - c) * fx - top) * fy;
        }
    }

    // ------------------------------------------------------------------ análise de imagem (estilos artísticos)

    /// <summary>Luminância 0–1 de cada pixel; devolva com <see cref="ReturnF"/>.</summary>
    private static float[] Luma(byte[] px, int w, int h)
    {
        var l = ArrayPool<float>.Shared.Rent(w * h);
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                l[y * w + x] = (0.0722f * px[i] + 0.7152f * px[i + 1] + 0.2126f * px[i + 2]) / 255f;
            }
        });
        return l;
    }

    private static void ReturnF(float[] a) => ArrayPool<float>.Shared.Return(a);

    /// <summary>Magnitude do gradiente de Sobel (0 = plano; bordas fortes passam de 1); devolva com <see cref="ReturnF"/>.</summary>
    private static float[] Sobel(float[] l, int w, int h)
    {
        var m = ArrayPool<float>.Shared.Rent(w * h);
        Rows(h, y =>
        {
            int ym = Math.Max(0, y - 1), yp = Math.Min(h - 1, y + 1);
            for (var x = 0; x < w; x++)
            {
                int xm = Math.Max(0, x - 1), xp = Math.Min(w - 1, x + 1);
                var gx = l[ym * w + xp] + 2 * l[y * w + xp] + l[yp * w + xp] - l[ym * w + xm] - 2 * l[y * w + xm] - l[yp * w + xm];
                var gy = l[yp * w + xm] + 2 * l[yp * w + x] + l[yp * w + xp] - l[ym * w + xm] - 2 * l[ym * w + x] - l[ym * w + xp];
                m[y * w + x] = MathF.Sqrt(gx * gx + gy * gy);
            }
        });
        return m;
    }

    /// <summary>
    /// Filtro de Kuwahara (pinceladas): cada pixel recebe a cor média da vizinhança (de 4 quadrantes) de menor variação.
    /// Médias e variâncias saem de imagens integrais (custo constante por pixel, qualquer que seja o raio).
    /// </summary>
    private static byte[] Kuwahara(byte[] src, int w, int h, int r)
    {
        r = Math.Max(1, r);
        var w1 = w + 1;
        var n1 = w1 * (h + 1);
        var pi = ArrayPool<int>.Shared;
        var sr = pi.Rent(n1);
        var sg = pi.Rent(n1);
        var sb = pi.Rent(n1);
        var sl = pi.Rent(n1);
        var sl2 = ArrayPool<long>.Shared.Rent(n1);
        try
        {
            for (var x = 0; x <= w; x++) sr[x] = sg[x] = sb[x] = sl[x] = 0;
            for (var x = 0; x <= w; x++) sl2[x] = 0;
            for (var y = 1; y <= h; y++)
            {
                int rr = 0, rg = 0, rb = 0, rl = 0;
                long rl2 = 0;
                var o = y * w1;
                sr[o] = sg[o] = sb[o] = sl[o] = 0;
                sl2[o] = 0;
                for (var x = 1; x <= w; x++)
                {
                    var i = ((y - 1) * w + x - 1) * 4;
                    int b = src[i], g = src[i + 1], rd = src[i + 2];
                    var l = (int)(0.2126f * rd + 0.7152f * g + 0.0722f * b);
                    rr += rd; rg += g; rb += b; rl += l; rl2 += l * l;
                    sr[o + x] = sr[o - w1 + x] + rr;
                    sg[o + x] = sg[o - w1 + x] + rg;
                    sb[o + x] = sb[o - w1 + x] + rb;
                    sl[o + x] = sl[o - w1 + x] + rl;
                    sl2[o + x] = sl2[o - w1 + x] + rl2;
                }
            }

            var dst = new byte[src.Length];
            Parallel.For(0, h, y =>
            {
                for (var x = 0; x < w; x++)
                {
                    var best = double.MaxValue;
                    double bestR = 0, bestG = 0, bestB = 0;
                    for (var q = 0; q < 4; q++)
                    {
                        var x0 = Math.Max(0, (q & 1) == 0 ? x - r : x);
                        var x1 = Math.Min(w - 1, (q & 1) == 0 ? x : x + r);
                        var y0 = Math.Max(0, q < 2 ? y - r : y);
                        var y1 = Math.Min(h - 1, q < 2 ? y : y + r);
                        double area = (x1 - x0 + 1) * (y1 - y0 + 1);
                        int a = y1 + 1, b = y0, c = x1 + 1, d = x0;
                        var mean = (double)(sl[a * w1 + c] - sl[a * w1 + d] - sl[b * w1 + c] + sl[b * w1 + d]) / area;
                        var m2 = (double)(sl2[a * w1 + c] - sl2[a * w1 + d] - sl2[b * w1 + c] + sl2[b * w1 + d]) / area;
                        var variance = m2 - mean * mean;
                        if (variance >= best) continue;
                        best = variance;
                        bestR = (sr[a * w1 + c] - sr[a * w1 + d] - sr[b * w1 + c] + sr[b * w1 + d]) / area;
                        bestG = (sg[a * w1 + c] - sg[a * w1 + d] - sg[b * w1 + c] + sg[b * w1 + d]) / area;
                        bestB = (sb[a * w1 + c] - sb[a * w1 + d] - sb[b * w1 + c] + sb[b * w1 + d]) / area;
                    }
                    var o = (y * w + x) * 4;
                    dst[o] = ToByte(bestB);
                    dst[o + 1] = ToByte(bestG);
                    dst[o + 2] = ToByte(bestR);
                    dst[o + 3] = src[o + 3];
                }
            });
            return dst;
        }
        finally
        {
            pi.Return(sr);
            pi.Return(sg);
            pi.Return(sb);
            pi.Return(sl);
            ArrayPool<long>.Shared.Return(sl2);
        }
    }

    /// <summary>Mistura o resultado de um estilo com o quadro original (intensidade 0–1); o alfa original é mantido.</summary>
    private static byte[] MixResult(byte[] original, byte[] result, double a)
    {
        if (a >= 0.999)
        {
            for (var i = 3; i < result.Length; i += 4) result[i] = original[i];
            return result;
        }
        var k = (float)a;
        Rows(original.Length / 4 / 256 + 1, blk =>
        {
            var end = Math.Min(original.Length, (blk + 1) * 1024);
            for (var i = blk * 1024; i < end; i += 4)
            {
                for (var c = 0; c < 3; c++) result[i + c] = (byte)(original[i + c] + (result[i + c] - original[i + c]) * k + 0.5f);
                result[i + 3] = original[i + 3];
            }
        });
        return result;
    }
}
