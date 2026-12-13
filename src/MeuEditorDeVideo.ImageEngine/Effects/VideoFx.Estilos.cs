// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.ImageEngine.Effects;

/// <summary>Famílias Composição e Transformação visual (estilos artísticos) do catálogo visual.</summary>
internal static partial class VideoFx
{
    // ------------------------------------------------------------------ composição

    private static byte[] Compose(byte[] px, int w, int h, int style, double a, double size, Rgb color, double t)
    {
        var m = (double)Math.Min(w, h);
        switch (style)
        {
            case 0: // cantos arredondados com transparência
            {
                var radius = a * 0.3 * m;
                Rows(h, y =>
                {
                    for (var x = 0; x < w; x++)
                    {
                        var d = SdRoundBox(x + 0.5 - w / 2.0, y + 0.5 - h / 2.0, w / 2.0, h / 2.0, radius);
                        if (d <= -0.5) continue;
                        var i = (y * w + x) * 4;
                        px[i + 3] = (byte)(px[i + 3] * Math.Clamp(0.5 - d, 0, 1));
                    }
                });
                return px;
            }
            case 1: // reflexo na água
            {
                var rh = Math.Max(4, (int)(Math.Clamp(size * 1.4, 0.05, 0.9) * h));
                var y0 = h - rh;
                var dst = (byte[])px.Clone();
                var opacity = 0.25 + 0.75 * a;
                var water = new Rgb(25, 60, 95);
                Rows(h, y =>
                {
                    if (y < y0) return;
                    var dyr = y - y0;
                    var k = dyr / (double)rh;
                    var amp = (0.002 + 0.008 * k) * w;
                    var sy = Math.Max(0, y0 - 1 - dyr);
                    for (var x = 0; x < w; x++)
                    {
                        var sx = Math.Clamp(x + (int)(Math.Sin(dyr * 0.5 + t * 2.5 + x * 0.012) * amp), 0, w - 1);
                        var i = (y * w + x) * 4;
                        var s = (sy * w + sx) * 4;
                        var fade = 0.85 - 0.6 * k;
                        double b = px[s] * fade, g = px[s + 1] * fade, r = px[s + 2] * fade;
                        b = Lerp(b, water.B, 0.25); g = Lerp(g, water.G, 0.25); r = Lerp(r, water.R, 0.25);
                        dst[i] = ToByte(Lerp(px[i], b, opacity));
                        dst[i + 1] = ToByte(Lerp(px[i + 1], g, opacity));
                        dst[i + 2] = ToByte(Lerp(px[i + 2], r, opacity));
                    }
                });
                // Linha d'água.
                FillRect(dst, w, h, 0, y0, w, y0 + Math.Max(1, h / 400.0), White, 0.35);
                return dst;
            }
            default: // moldura dupla
            {
                var bw = Math.Max(2, size * 0.16 * m);
                var gap = bw * 0.8;
                var line = Math.Max(1, bw * 0.25);
                var alpha = 0.3 + 0.7 * a;
                Rows(h, y =>
                {
                    for (var x = 0; x < w; x++)
                    {
                        var d = Math.Min(Math.Min(x, y), Math.Min(w - 1 - x, h - 1 - y));
                        if (d < bw || (d >= bw + gap && d < bw + gap + line)) Blend(px, (y * w + x) * 4, color, alpha);
                    }
                });
                return px;
            }
        }
    }

    // ------------------------------------------------------------------ transformação visual

    private static byte[] Artistic(byte[] px, int w, int h, int style, double a, double size, Rgb color, double t)
    {
        var scale = h / 1080.0;
        switch (style)
        {
            case 0: return Cartoon(px, w, h, a, size);
            case 1: return Sketch(px, w, h, a, size);
            case 2: return Comic(px, w, h, a);
            case 3: return NeonOutline(px, w, h, a, size, color);
            case 4: return Silhouette(px, w, h, a, size, color);
            case 5: return Thermal(px, w, h, a);
            case 6: return Hologram(px, w, h, a, color, t);
            case 7: return XRay(px, w, h, a);
            case 8: return Watercolor(px, w, h, a, size, scale);
            default: return OilPaint(px, w, h, a, size, scale);
        }
    }

    private static byte[] Cartoon(byte[] px, int w, int h, double a, double size)
    {
        var smooth = Kuwahara(px, w, h, Math.Max(2, (int)Math.Round(1 + size * 0.006 * h)));
        var lum = Luma(smooth, w, h);
        var edge = Sobel(lum, w, h);
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                double b = smooth[i], g = smooth[i + 1], r = smooth[i + 2];
                var l = lum[y * w + x];
                var q = Math.Round(l * 5) / 5;
                var k = Math.Clamp(q / Math.Max(l, 0.04), 0.4, 1.8);
                var gray = (0.0722 * b + 0.7152 * g + 0.2126 * r) * k;
                const double Sat = 1.3;
                r = gray + (r * k - gray) * Sat; g = gray + (g * k - gray) * Sat; b = gray + (b * k - gray) * Sat;
                var line = Math.Clamp((edge[y * w + x] - 0.2) / 0.5, 0, 1);
                var ink = 1 - 0.92 * line;
                smooth[i] = ToByte(b * ink); smooth[i + 1] = ToByte(g * ink); smooth[i + 2] = ToByte(r * ink);
            }
        });
        ReturnF(lum);
        ReturnF(edge);
        return MixResult(px, smooth, a);
    }

    private static byte[] Sketch(byte[] px, int w, int h, double a, double size)
    {
        var inv = new byte[px.Length];
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                var v = (byte)(255 - (int)(0.0722 * px[i] + 0.7152 * px[i + 1] + 0.2126 * px[i + 2]));
                inv[i] = inv[i + 1] = inv[i + 2] = v;
                inv[i + 3] = 255;
            }
        });
        EffectProcessor.BlurFx(inv, w, h, Math.Max(1, (0.004 + 0.016 * size) * h));
        var dst = new byte[px.Length];
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                var g = 0.0722 * px[i] + 0.7152 * px[i + 1] + 0.2126 * px[i + 2];
                var v = Math.Min(255, g * 255 / (255.0 - inv[i] + 1));
                v = Math.Pow(v / 255, 1.35) * 255;
                dst[i] = ToByte(v * 0.94); dst[i + 1] = ToByte(v * 0.98); dst[i + 2] = ToByte(v);
                dst[i + 3] = px[i + 3];
            }
        });
        return MixResult(px, dst, a);
    }

    private static byte[] Comic(byte[] px, int w, int h, double a)
    {
        var smooth = Kuwahara(px, w, h, 2);
        var lum = Luma(smooth, w, h);
        var edge = Sobel(lum, w, h);
        var cell = Math.Max(4.0, h / 80.0);
        const double Sin45 = 0.70710678;
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                double b = smooth[i], g = smooth[i + 1], r = smooth[i + 2];
                var l = lum[y * w + x];
                var gray = (0.0722 * b + 0.7152 * g + 0.2126 * r);
                r = Math.Round(Math.Pow(Math.Clamp((gray + (r - gray) * 1.4) / 255, 0, 1), 0.75) * 4) / 4 * 255;
                g = Math.Round(Math.Pow(Math.Clamp((gray + (g - gray) * 1.4) / 255, 0, 1), 0.75) * 4) / 4 * 255;
                b = Math.Round(Math.Pow(Math.Clamp((gray + (b - gray) * 1.4) / 255, 0, 1), 0.75) * 4) / 4 * 255;
                // Pontos de retícula (grade a 45°) nas sombras.
                double u = (x + y) * Sin45, v = (x - y) * Sin45;
                double fu = u - Math.Floor(u / cell) * cell - cell / 2, fv = v - Math.Floor(v / cell) * cell - cell / 2;
                var d = Math.Sqrt(fu * fu + fv * fv) / (cell * 0.7071);
                var dot = (0.45 - l) * 1.4;
                if (l < 0.45 && d < dot) { r *= 0.45; g *= 0.45; b *= 0.45; }
                var line = Math.Clamp((edge[y * w + x] - 0.4) / 0.5, 0, 1);
                var ink = 1 - 0.95 * line;
                smooth[i] = ToByte(b * ink); smooth[i + 1] = ToByte(g * ink); smooth[i + 2] = ToByte(r * ink);
            }
        });
        ReturnF(lum);
        ReturnF(edge);
        return MixResult(px, smooth, a);
    }

    private static byte[] NeonOutline(byte[] px, int w, int h, double a, double size, Rgb color)
    {
        var blurSrc = (byte[])px.Clone();
        EffectProcessor.BlurFx(blurSrc, w, h, Math.Max(0.8, 0.0015 * h));
        var lum = Luma(blurSrc, w, h);
        var edge = Sobel(lum, w, h);
        var sharp = new byte[px.Length];
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                var e = (byte)(Math.Clamp((edge[y * w + x] - 0.22) / 0.5, 0, 1) * 255);
                sharp[i] = sharp[i + 1] = sharp[i + 2] = e;
                sharp[i + 3] = 255;
            }
        });
        ReturnF(lum);
        ReturnF(edge);
        var glow = (byte[])sharp.Clone();
        EffectProcessor.BlurFx(glow, w, h, Math.Max(2, (0.004 + 0.012 * size) * h));
        var dst = new byte[px.Length];
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                double s = sharp[i] / 255.0, g = glow[i] / 255.0;
                var halo = Math.Min(1.4, g * 2.2);
                dst[i] = ToByte(px[i] * 0.06 + color.B * halo + 255 * s * 0.7);
                dst[i + 1] = ToByte(px[i + 1] * 0.06 + color.G * halo + 255 * s * 0.7);
                dst[i + 2] = ToByte(px[i + 2] * 0.06 + color.R * halo + 255 * s * 0.7);
                dst[i + 3] = px[i + 3];
            }
        });
        return MixResult(px, dst, a);
    }

    private static byte[] Silhouette(byte[] px, int w, int h, double a, double size, Rgb color)
    {
        var thr = 0.25 + 0.5 * size;
        var dst = new byte[px.Length];
        var ink = new Rgb(8, 8, 14);
        Rows(h, y =>
        {
            var k = (double)y / h;
            var bg = Mix(color, new Rgb(255, 255, 255), 0.2 + 0.55 * k);
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                var l = (0.0722 * px[i] + 0.7152 * px[i + 1] + 0.2126 * px[i + 2]) / 255;
                var t = SmoothStep(thr - 0.08, thr + 0.08, l);
                dst[i] = ToByte(Lerp(ink.B, bg.B, t));
                dst[i + 1] = ToByte(Lerp(ink.G, bg.G, t));
                dst[i + 2] = ToByte(Lerp(ink.R, bg.R, t));
                dst[i + 3] = px[i + 3];
            }
        });
        return MixResult(px, dst, a);
    }

    private static readonly Lazy<byte[]> IronPalette = new(() =>
    {
        (double P, Rgb C)[] stops = [(0, new(0, 0, 25)), (0.2, new(70, 0, 130)), (0.4, new(190, 25, 100)), (0.6, new(245, 100, 20)), (0.8, new(255, 205, 45)), (1, new(255, 255, 230))];
        var lut = new byte[256 * 3];
        for (var i = 0; i < 256; i++)
        {
            var t = i / 255.0;
            var k = 1;
            while (k < stops.Length - 1 && t > stops[k].P) k++;
            var c = Mix(stops[k - 1].C, stops[k].C, Math.Clamp((t - stops[k - 1].P) / (stops[k].P - stops[k - 1].P), 0, 1));
            lut[i * 3] = ToByte(c.B); lut[i * 3 + 1] = ToByte(c.G); lut[i * 3 + 2] = ToByte(c.R);
        }
        return lut;
    });

    private static byte[] Thermal(byte[] px, int w, int h, double a)
    {
        var src = (byte[])px.Clone();
        EffectProcessor.BlurFx(src, w, h, Math.Max(1, 0.004 * h));
        var lut = IronPalette.Value;
        var dst = new byte[px.Length];
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                var l = (0.0722 * src[i] + 0.7152 * src[i + 1] + 0.2126 * src[i + 2]) / 255;
                var o = (int)(Math.Clamp((l - 0.08) / 0.84, 0, 1) * 255) * 3;
                dst[i] = lut[o]; dst[i + 1] = lut[o + 1]; dst[i + 2] = lut[o + 2];
                dst[i + 3] = px[i + 3];
            }
        });
        return MixResult(px, dst, a);
    }

    private static byte[] Hologram(byte[] px, int w, int h, double a, Rgb color, double t)
    {
        var lum = Luma(px, w, h);
        var edge = Sobel(lum, w, h);
        var dst = new byte[px.Length];
        var period = Math.Max(3, h / 110);
        var ghost = (int)(0.012 * w * (1 + 0.5 * Math.Sin(t * 3)));
        var flick = 0.9 + 0.1 * Math.Sin(t * 47) * Math.Sin(t * 13);
        var bandY = (t * 0.4 % 1.2 - 0.1) * h;
        Rows(h, y =>
        {
            var scan = (y + (int)(t * 40)) % period < period / 2 ? 1.0 : 0.55;
            var band = Math.Exp(-Math.Pow((y - bandY) / (0.04 * h), 2)) * 0.5;
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                var l = 0.65 * lum[y * w + x] + 0.35 * lum[y * w + Math.Max(0, x - ghost)];
                var e = Math.Clamp((edge[y * w + x] - 0.1) / 0.5, 0, 1);
                var v = (0.2 + 0.95 * l) * scan * flick + band * 0.4;
                dst[i] = ToByte(color.B * v + 255 * e * 0.5);
                dst[i + 1] = ToByte(color.G * v + 255 * e * 0.5);
                dst[i + 2] = ToByte(color.R * v + 255 * e * 0.5);
                dst[i + 3] = px[i + 3];
            }
        });
        ReturnF(lum);
        ReturnF(edge);
        return MixResult(px, dst, a);
    }

    private static byte[] XRay(byte[] px, int w, int h, double a)
    {
        var src = (byte[])px.Clone();
        EffectProcessor.BlurFx(src, w, h, Math.Max(0.8, 0.0015 * h));
        var wide = (byte[])px.Clone();
        EffectProcessor.BlurFx(wide, w, h, Math.Max(2, 0.014 * h));
        var lum = Luma(src, w, h);
        var local = Luma(wide, w, h);
        var edge = Sobel(lum, w, h);
        var dst = new byte[px.Length];
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                // Negativo com detalhe local reforçado (a diferença para a média da vizinhança), como numa chapa de raio-X.
                double baseInv = 1 - lum[y * w + x], localInv = 1 - local[y * w + x];
                var v = Math.Clamp(0.12 + 0.7 * (baseInv - 0.5) + 3.0 * (baseInv - localInv) + 0.25 * Math.Pow(baseInv, 3), 0, 1);
                var e = Math.Clamp((edge[y * w + x] - 0.1) * 0.9, 0, 1) * 0.6;
                var k = Math.Min(1, v + e);
                dst[i] = ToByte(18 + 237 * k);
                dst[i + 1] = ToByte(12 + 228 * k * 0.96);
                dst[i + 2] = ToByte(6 + 170 * k * 0.82);
                dst[i + 3] = px[i + 3];
            }
        });
        ReturnF(lum);
        ReturnF(local);
        ReturnF(edge);
        return MixResult(px, dst, a);
    }

    private static byte[] Watercolor(byte[] px, int w, int h, double a, double size, double scale)
    {
        var dst = Kuwahara(px, w, h, Math.Max(2, (int)Math.Round(2 + size * 0.008 * h)));
        var lum = Luma(dst, w, h);
        var edge = Sobel(lum, w, h);
        var grain = Math.Max(1.5, 3 * scale);
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                double b = dst[i], g = dst[i + 1], r = dst[i + 2];
                var gray = 0.0722 * b + 0.7152 * g + 0.2126 * r;
                const double Sat = 0.85;
                r = gray + (r - gray) * Sat; g = gray + (g - gray) * Sat; b = gray + (b - gray) * Sat;
                var pigment = 0.9 + 0.2 * Value2(x / (grain * 14), y / (grain * 14), 5);
                var paper = 0.96 + 0.08 * Value2(x / grain, y / grain, 9);
                var e = Math.Clamp((edge[y * w + x] - 0.1) / 0.8, 0, 1) * 0.45;
                var k = pigment * paper * (1 - e);
                dst[i] = ToByte(Lerp(b * k, 240, 0.24));
                dst[i + 1] = ToByte(Lerp(g * k, 247, 0.24));
                dst[i + 2] = ToByte(Lerp(r * k, 252, 0.24));
            }
        });
        ReturnF(lum);
        ReturnF(edge);
        return MixResult(px, dst, a);
    }

    private static byte[] OilPaint(byte[] px, int w, int h, double a, double size, double scale)
    {
        var dst = Kuwahara(px, w, h, Math.Max(2, (int)Math.Round(2 + size * 0.012 * h)));
        var cell = Math.Max(1.0, 2 * scale);
        Rows(h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                double b = dst[i], g = dst[i + 1], r = dst[i + 2];
                var gray = 0.0722 * b + 0.7152 * g + 0.2126 * r;
                const double Sat = 1.2;
                r = gray + (r - gray) * Sat; g = gray + (g - gray) * Sat; b = gray + (b - gray) * Sat;
                // Textura de cerdas: ruído esticado na horizontal.
                var bump = (Value2(x / (cell * 7), y / (cell * 1.6), 4) - 0.5) * 0.34;
                var k = 1 + bump;
                dst[i] = ToByte(b * k); dst[i + 1] = ToByte(g * k); dst[i + 2] = ToByte(r * k);
            }
        });
        return MixResult(px, dst, a);
    }
}
