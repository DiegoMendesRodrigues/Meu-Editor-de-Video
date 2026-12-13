// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.ImageEngine.Effects;

/// <summary>Famílias Partículas e ambiente e Movimento e câmera do catálogo visual.</summary>
internal static partial class VideoFx
{
    // ------------------------------------------------------------------ partículas e ambiente

    /// <summary>
    /// Cada partícula é função pura do índice, da semente e do tempo (posição = base + deriva · t), então a prévia e a
    /// exportação desenham exatamente o mesmo quadro. <paramref name="wind"/> (−1…1) empurra tudo para um lado.
    /// </summary>
    private static byte[] Ambient(byte[] px, int w, int h, int style, double a, double size, double ts, double wind, double opacity, int seed)
    {
        if (opacity <= 0) return px;
        var m = (double)Math.Min(w, h);
        var baseR = m * 0.026 * size;
        var s7 = seed * 7;
        switch (style)
        {
            case 0: // poeira flutuante
            {
                var n = 16 + (int)(a * 150);
                for (var i = 0; i < n; i++)
                {
                    var hs = Hash(i, 303 + s7);
                    var x = Frac(Hash(i, 101 + s7) + wind * ts * 0.03 * (0.4 + hs) + 0.01 * Math.Sin(ts * 0.7 + i)) * w;
                    var y = Frac(Hash(i, 202 + s7) - ts * 0.012 * (0.3 + hs) + 0.02 * Math.Sin(ts * 0.5 + i * 1.3)) * h;
                    var r = baseR * (0.18 + 0.9 * hs * hs);
                    var tw = 0.55 + 0.45 * Math.Sin(ts * 1.2 + i * 2.1);
                    Stamp(px, w, h, x, y, r, hs > 0.7 ? BokehDisc : SoftDisc, new Rgb(255, 244, 220), opacity * (0.2 + 0.5 * (1 - hs * 0.6)) * tw, screen: true);
                }
                return px;
            }
            case 1: // névoa
            {
                var drift = ts * 0.05;
                var field = new LowField(w, h, Math.Max(12, w / 64), (x, y) => Fbm(x / m * 1.6 + drift + wind * ts * 0.25 + seed * 0.37, y / m * 1.6 - drift * 0.3, 5 + seed));
                var fog = new Rgb(222, 230, 238);
                Rows(h, y =>
                {
                    var low = 0.5 + 0.5 * y / h;
                    for (var x = 0; x < w; x++)
                    {
                        var d = SmoothStep(0.28, 0.62, field.At(x, y)) * low * a * 0.95 * opacity;
                        if (d > 0.004) Blend(px, (y * w + x) * 4, fog, d);
                    }
                });
                return px;
            }
            case 2: // fumaça subindo
            {
                var field = new LowField(w, h, Math.Max(10, w / 80), (x, y) =>
                {
                    double u = x / m * 1.8, v = y / m * 1.8;
                    var warp = Fbm(u + 3.1 + wind * ts * 0.2, v - ts * 0.35, 9 + seed);
                    return Fbm(u + wind * ts * 0.15 + (warp - 0.5) * 1.3, v - ts * 0.28 + (warp - 0.5) * 0.8, 3 + seed);
                });
                Rows(h, y =>
                {
                    var fy = (double)y / h;
                    var bottom = 0.2 + 0.8 * Math.Pow(fy, 1.2);
                    var smoke = new Rgb(70 + 70 * (1 - fy), 70 + 70 * (1 - fy), 76 + 70 * (1 - fy));
                    for (var x = 0; x < w; x++)
                    {
                        var d = SmoothStep(0.33, 0.62, field.At(x, y)) * bottom * a * 0.95 * opacity;
                        if (d > 0.004) Blend(px, (y * w + x) * 4, smoke, d);
                    }
                });
                return px;
            }
            case 3: // faíscas
            {
                var n = 8 + (int)(a * 60);
                for (var i = 0; i < n; i++)
                {
                    var per = 0.9 + 1.1 * Hash(i, 303 + s7);
                    var phase = ts / per + Hash(i, 404 + s7);
                    var cycle = (int)Math.Floor(phase);
                    var u = phase - cycle;
                    var key = i * 13 + cycle;
                    double x0 = Hash(key, 101 + s7) * w, y0 = h * (0.7 + 0.35 * Hash(key, 202 + s7));
                    var vx = ((Hash(key, 505 + s7) * 2 - 1) * 0.22 + wind * 0.3) * w;
                    var vy = (0.5 + 0.5 * Hash(key, 606 + s7)) * h;
                    var g = 0.85 * h;
                    double X(double uu) => x0 + vx * uu;
                    double Y(double uu) => y0 - vy * uu + g * uu * uu;
                    var fade = (1 - u) * opacity;
                    var c = u < 0.4 ? Mix(new Rgb(255, 250, 220), new Rgb(255, 190, 60), u / 0.4) : Mix(new Rgb(255, 190, 60), new Rgb(230, 70, 20), (u - 0.4) / 0.6);
                    var up = Math.Max(0, u - 0.045);
                    Line(px, w, h, X(up), Y(up), X(u), Y(u), Math.Max(1.2, baseR * 0.14), c, fade, screen: true);
                    Stamp(px, w, h, X(u), Y(u), Math.Max(2, baseR * 0.22), SoftDisc, new Rgb(255, 245, 210), fade, screen: true);
                }
                return px;
            }
            case 4: // brasas
            {
                var n = 10 + (int)(a * 80);
                for (var i = 0; i < n; i++)
                {
                    var hs = Hash(i, 303 + s7);
                    var per = 4 + 4 * hs;
                    var u = Frac(ts / per + Hash(i, 404 + s7));
                    var y = (1.05 - u * 1.15) * h;
                    var x = Frac(Hash(i, 101 + s7) + wind * u * 0.25 + 0.04 * Math.Sin(ts * 1.3 + i * 2.7 + u * 6)) * w;
                    var flick = 0.55 + 0.45 * Math.Sin(ts * 9 * (0.5 + hs) + i);
                    var fade = Math.Pow(Math.Sin(Math.PI * u), 0.7) * flick * opacity;
                    var r = baseR * 0.22 * (0.5 + hs);
                    Stamp(px, w, h, x, y, r * 2.6, SoftDisc, new Rgb(255, 90, 20), fade * 0.4, screen: true);
                    Stamp(px, w, h, x, y, r, SoftDisc, Mix(new Rgb(255, 170, 70), new Rgb(255, 230, 160), flick), fade, screen: true);
                }
                return px;
            }
            case 5: // glitter
            {
                Rgb[] palette = [new(255, 255, 255), new(255, 224, 140), new(255, 170, 220), new(170, 220, 255)];
                var n = 30 + (int)(a * 220);
                for (var i = 0; i < n; i++)
                {
                    var hs = Hash(i, 303 + s7);
                    var x = Frac(Hash(i, 101 + s7) + wind * ts * 0.01) * w;
                    var y = (Hash(i, 202 + s7) + 0.01 * Math.Sin(ts * 0.6 + i)) * h;
                    var phase = ts * (1.2 + 3 * Hash(i, 505 + s7)) + Hash(i, 404 + s7) * 6.28;
                    var tw = Math.Pow(Math.Max(0, Math.Sin(phase)), 10);
                    if (tw < 0.03) continue;
                    Stamp(px, w, h, x, y, baseR * (0.3 + 0.7 * hs), Sparkle, palette[i % palette.Length], tw * opacity, screen: true);
                }
                return px;
            }
            default: // folhas caindo
            {
                Rgb[] leaves = [new(205, 80, 25), new(235, 150, 35), new(160, 60, 25), new(120, 150, 45), new(215, 110, 30)];
                var n = 3 + (int)(a * 26);
                for (var i = 0; i < n; i++)
                {
                    var hs = Hash(i, 303 + s7);
                    var per = 5 + 4 * hs;
                    var u = Frac(ts / per + Hash(i, 404 + s7));
                    var y = (u * 1.25 - 0.12) * h;
                    var x = Frac(Hash(i, 101 + s7) + wind * u * 0.35 + 0.05 * Math.Sin(u * Math.PI * 2 * (2 + hs * 2) + i)) * w;
                    var ang = u * Math.PI * 2 * (1 + 2 * hs) * (i % 2 == 0 ? 1 : -1) + i;
                    double cos = Math.Cos(ang), sin = Math.Sin(ang);
                    var r = baseR * (0.7 + 0.9 * hs);
                    Stamp(px, w, h, x, y, r, (uu, vv) => Leaf(uu * cos + vv * sin, -uu * sin + vv * cos), leaves[i % leaves.Length], 0.95 * opacity);
                }
                return px;
            }
        }
    }

    private static double Leaf(double u, double v)
    {
        if (Math.Abs(u) > 1) return 0;
        var lim = 0.5 * Math.Pow(1 - u * u, 0.8);
        return Math.Clamp((lim - Math.Abs(v)) * 8, 0, 1);
    }

    // ------------------------------------------------------------------ movimento e câmera

    private static byte[] Camera(byte[] px, int w, int h, int style, double a, double ts, double angle, double cx, double cy, int seed)
    {
        var m = (double)Math.Min(w, h);
        double dirX = Math.Cos(angle), dirY = Math.Sin(angle);
        switch (style)
        {
            case 0: // desfoque de movimento direcional
            {
                var len = a * 0.08 * m * (0.6 + 0.4 * Math.Sin(ts * 2));
                if (len < 1.5) return px;
                var n = Math.Clamp((int)(len / 2) + 2, 3, 28);
                var dst = new byte[px.Length];
                Rows(h, y =>
                {
                    for (var x = 0; x < w; x++)
                    {
                        int sb = 0, sg = 0, sr = 0;
                        for (var k = 0; k < n; k++)
                        {
                            var t = (k / (n - 1.0) - 0.5) * len;
                            int sx = Math.Clamp((int)Math.Round(x + dirX * t), 0, w - 1), sy = Math.Clamp((int)Math.Round(y + dirY * t), 0, h - 1);
                            var s = (sy * w + sx) * 4;
                            sb += px[s]; sg += px[s + 1]; sr += px[s + 2];
                        }
                        var i = (y * w + x) * 4;
                        dst[i] = (byte)(sb / n); dst[i + 1] = (byte)(sg / n); dst[i + 2] = (byte)(sr / n); dst[i + 3] = px[i + 3];
                    }
                });
                return dst;
            }
            case 1: // desfoque de zoom (radial)
            {
                var s = a * 0.3 * (0.65 + 0.35 * Math.Sin(ts * 1.7));
                if (s < 0.003) return px;
                const int N = 16;
                double ox = cx * w, oy = cy * h;
                var dst = new byte[px.Length];
                Rows(h, y =>
                {
                    for (var x = 0; x < w; x++)
                    {
                        int sb = 0, sg = 0, sr = 0;
                        for (var k = 0; k < N; k++)
                        {
                            var f = 1 - s * k / (N - 1.0);
                            int sx = Math.Clamp((int)(ox + (x - ox) * f), 0, w - 1), sy = Math.Clamp((int)(oy + (y - oy) * f), 0, h - 1);
                            var q = (sy * w + sx) * 4;
                            sb += px[q]; sg += px[q + 1]; sr += px[q + 2];
                        }
                        var i = (y * w + x) * 4;
                        dst[i] = (byte)(sb / N); dst[i + 1] = (byte)(sg / N); dst[i + 2] = (byte)(sr / N); dst[i + 3] = px[i + 3];
                    }
                });
                return dst;
            }
            case 2: // dolly zoom: o centro fica e a periferia se estica
            {
                var k = a * 0.9 * (0.5 - 0.5 * Math.Cos(ts * 1.2));
                if (k < 0.002) return px;
                double ox = cx * w, oy = cy * h;
                var reach = Math.Sqrt(Math.Max(ox, w - ox) * Math.Max(ox, w - ox) + Math.Max(oy, h - oy) * Math.Max(oy, h - oy));
                return Warp(px, w, h, (x, y) =>
                {
                    double dx = x - ox, dy = y - oy;
                    var rn = Math.Sqrt(dx * dx + dy * dy) / reach;
                    var f = 1 / (1 + k * 1.6 * rn);
                    return (ox + dx * f, oy + dy * f);
                });
            }
            case 3: // câmera na mão
            {
                var sd = 1 + seed;
                var t = ts * 1.0;
                var dx = (Smooth(t * 1.1, sd) * 0.7 + Smooth(t * 2.3, sd + 1) * 0.3) * 0.012 * w * a;
                var dy = (Smooth(t * 0.9, sd + 2) * 0.7 + Smooth(t * 2.1, sd + 3) * 0.3) * 0.012 * h * a;
                var rot = (Smooth(t * 0.8, sd + 4) * 0.6 + Smooth(t * 1.9, sd + 5) * 0.4) * 0.012 * a;
                var breathe = 1 + 0.004 * a * Math.Sin(t * 1.6);
                var cover = 1 + 0.03 * a + 0.02 * a;
                return Affine(px, w, h, dx, dy, cover * breathe, rot);
            }
            case 4: // rastros de movimento (ecos)
            {
                var dist = a * 0.022 * m * (0.6 + 0.4 * Math.Sin(ts * 1.3));
                if (dist < 0.5) return px;
                const int K = 6;
                var wt = new double[K + 1];
                var sum = 0.0;
                for (var g = 0; g <= K; g++) { wt[g] = Math.Pow(0.66, g); sum += wt[g]; }
                var dst = new byte[px.Length];
                Rows(h, y =>
                {
                    for (var x = 0; x < w; x++)
                    {
                        double sb = 0, sg = 0, sr = 0;
                        for (var g = 0; g <= K; g++)
                        {
                            int sx = Math.Clamp((int)Math.Round(x - dirX * dist * g), 0, w - 1), sy = Math.Clamp((int)Math.Round(y - dirY * dist * g), 0, h - 1);
                            var q = (sy * w + sx) * 4;
                            sb += px[q] * wt[g]; sg += px[q + 1] * wt[g]; sr += px[q + 2] * wt[g];
                        }
                        var i = (y * w + x) * 4;
                        dst[i] = ToByte(sb / sum); dst[i + 1] = ToByte(sg / sum); dst[i + 2] = ToByte(sr / sum); dst[i + 3] = px[i + 3];
                    }
                });
                return dst;
            }
            default: // linhas de velocidade
            {
                const int M = 96;
                var step = (int)Math.Floor(ts * 14);
                double ox = cx * w, oy = cy * h;
                var rin = (0.18 + 0.34 * (1 - a)) * Math.Max(w, h) * 0.6;
                Rows(h, y =>
                {
                    for (var x = 0; x < w; x++)
                    {
                        double dx = x - ox, dy = y - oy;
                        var r = Math.Sqrt(dx * dx + dy * dy);
                        if (r < rin) continue;
                        var pos = (Math.Atan2(dy, dx) + Math.PI) / (2 * Math.PI) * M;
                        var sector = (int)pos;
                        var hv = Hash(sector, step * 7 + seed * 131);
                        if (hv < 0.42) continue;
                        var width = (hv - 0.42) / 0.58;
                        var cov = Math.Clamp(1 - Math.Abs(Frac(pos) - 0.5) * 2 / (0.1 + 0.9 * width), 0, 1);
                        if (cov <= 0) continue;
                        var alpha = cov * SmoothStep(rin, rin * 1.7, r) * a * 0.95;
                        Blend(px, (y * w + x) * 4, White, alpha);
                    }
                });
                return px;
            }
        }
    }
}
