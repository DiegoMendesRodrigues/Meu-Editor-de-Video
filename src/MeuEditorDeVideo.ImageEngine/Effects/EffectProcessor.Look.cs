// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;
using static MeuEditorDeVideo.Domain.Effects.EffectCatalog;

namespace MeuEditorDeVideo.ImageEngine.Effects;

/// <summary>Efeitos de cor e imagem do catálogo visual: duotone, isolar cor, tilt-shift e foco suave.</summary>
public static partial class EffectProcessor
{
    /// <summary>Duotone: a luminância (com contraste opcional) escolhe uma cor entre a das sombras e a dos realces.</summary>
    private static void DuotoneFx(byte[] px, EffectInstance e)
    {
        var amount = (float)(Value(e, "amount") / 100);
        var (sr, sg, sb) = ColorValue(e, "shadow");
        var (lr, lg, lb) = ColorValue(e, "light");
        var contrast = (float)(Value(e, "contrast") / 100);
        var k = contrast >= 0 ? 1 + 2 * contrast : 1 + contrast;

        // Tabela por luminância 0–255 → cor (a luminância já passa pelo contraste).
        var lut = new byte[256 * 3];
        for (var i = 0; i < 256; i++)
        {
            var t = Math.Clamp((i / 255f - 0.5f) * k + 0.5f, 0, 1);
            lut[i * 3] = ToByte((float)(sb + (lb - sb) * t));
            lut[i * 3 + 1] = ToByte((float)(sg + (lg - sg) * t));
            lut[i * 3 + 2] = ToByte((float)(sr + (lr - sr) * t));
        }
        Rows(px, i =>
        {
            var y = (int)(0.0722f * px[i] + 0.7152f * px[i + 1] + 0.2126f * px[i + 2] + 0.5f);
            var o = Math.Min(255, y) * 3;
            px[i] = (byte)(px[i] + (lut[o] - px[i]) * amount);
            px[i + 1] = (byte)(px[i + 1] + (lut[o + 1] - px[i + 1]) * amount);
            px[i + 2] = (byte)(px[i + 2] + (lut[o + 2] - px[i + 2]) * amount);
        });
    }

    /// <summary>Isolar cor: pixels com matiz dentro da faixa ficam como estão; os demais vão para tons de cinza.</summary>
    private static void ColorIsolateFx(byte[] px, EffectInstance e)
    {
        var hue = (float)Value(e, "hue");
        var range = (float)Value(e, "range");
        var soft = (float)(Value(e, "softness") / 100);
        var amount = (float)(Value(e, "amount") / 100);
        var inner = range * (1 - 0.95f * soft);
        Rows(px, i =>
        {
            float b = px[i] / 255f, g = px[i + 1] / 255f, r = px[i + 2] / 255f;
            var (h, s, _) = ToHsl(r, g, b);
            var d = MathF.Abs(h - hue);
            if (d > 180) d = 360 - d;
            // Cores pouco saturadas não têm matiz confiável: contam como "fora" (já são quase cinza).
            var inside = (1 - SmoothStepF(inner, range + 1e-3f, d)) * Math.Clamp(s * 4, 0, 1);
            var keep = 1 - amount * (1 - inside);
            var y = 0.2126f * r + 0.7152f * g + 0.0722f * b;
            px[i] = ToByte(y + (b - y) * keep);
            px[i + 1] = ToByte(y + (g - y) * keep);
            px[i + 2] = ToByte(y + (r - y) * keep);
        });
    }

    private static float SmoothStepF(float e0, float e1, float x)
    {
        var t = Math.Clamp((x - e0) / (e1 - e0), 0, 1);
        return t * t * (3 - 2 * t);
    }

    /// <summary>Tilt-shift: mistura a imagem nítida com uma versão desfocada conforme a distância à faixa nítida.</summary>
    private static void TiltShiftFx(byte[] px, int w, int h, EffectInstance e, double scale)
    {
        var radius = Value(e, "blur") * scale;
        if (radius < 0.5) return;
        var blurred = (byte[])px.Clone();
        BlurFx(blurred, w, h, radius);

        var angle = Value(e, "angle") * Math.PI / 180;
        float nx = (float)-Math.Sin(angle), ny = (float)Math.Cos(angle);
        float cx = w / 2f, cy = (float)(Value(e, "position") / 100 * h);
        var half = (float)(Value(e, "size") / 100 / 2);
        var boost = (float)(Value(e, "saturation") / 100 * 0.6);
        float inv = 1f / h;
        Parallel.For(0, h, y =>
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                var d = MathF.Abs(((x - cx) * nx + (y - cy) * ny) * inv);
                var t = SmoothStepF(half, half + 0.28f, d);
                float b = px[i] + (blurred[i] - px[i]) * t, g = px[i + 1] + (blurred[i + 1] - px[i + 1]) * t, r = px[i + 2] + (blurred[i + 2] - px[i + 2]) * t;
                if (boost > 0)
                {
                    var l = 0.2126f * r + 0.7152f * g + 0.0722f * b;
                    var k = 1 + boost;
                    r = l + (r - l) * k; g = l + (g - l) * k; b = l + (b - l) * k;
                }
                px[i] = (byte)Math.Clamp(b + 0.5f, 0, 255);
                px[i + 1] = (byte)Math.Clamp(g + 0.5f, 0, 255);
                px[i + 2] = (byte)Math.Clamp(r + 0.5f, 0, 255);
            }
        });
    }

    /// <summary>Foco suave: mistura a imagem com sua versão desfocada e soma um véu de luz (tela) para clarear os realces.</summary>
    private static void SoftFocusFx(byte[] px, int w, int h, double amount, double radius)
    {
        var blurred = (byte[])px.Clone();
        BlurFx(blurred, w, h, Math.Max(1, radius));
        var mix = (float)(amount * 0.6);
        var veil = (float)(amount * 0.35);
        Rows(px, i =>
        {
            for (var c = 0; c < 3; c++)
            {
                var o = px[i + c] / 255f;
                var bl = blurred[i + c] / 255f;
                var v = o + (bl - o) * mix;
                px[i + c] = ToByte(1 - (1 - v) * (1 - bl * veil));
            }
        });
    }
}
