// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using SkiaSharp;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Efeito "Acessórios no rosto" (<see cref="EffectCatalog.Accessory"/>): ancora o SVG do acessório nos pontos do rosto,
/// com a pose suavizada entre quadros. Sem rosto no quadro, devolve a imagem como veio.
/// </summary>
public sealed class AccessoryRenderer
{
    private readonly AccessorySmoother _smoother = new();

    public BgraImage Apply(BgraImage image, FaceLandmarks? face, EffectInstance e, Guid assetId, double timeSeconds)
    {
        if (face is null) return image;
        var def = AccessoryCatalog.FromIndex(EffectCatalog.Value(e, "accessory"));
        if (AccessoryAnchors.Pose(face, def.Anchor) is not { } raw) return image;
        var pose = _smoother.Smooth(e.Id, assetId, timeSeconds, raw);
        var placement = AccessoryAnchors.Place(pose, def,
            EffectCatalog.Value(e, "scale") / 100, EffectCatalog.Value(e, "offsetX") / 100, EffectCatalog.Value(e, "offsetY") / 100,
            EffectCatalog.Value(e, "rotation"), EffectCatalog.Value(e, "follow") < 0.5);
        return Draw(image, def, placement, Math.Clamp(EffectCatalog.Value(e, "opacity") / 100, 0, 1));
    }

    /// <summary>Desenha o acessório sobre a imagem (alfa reto) na posição calculada; fora do quadro, devolve a imagem.</summary>
    public static BgraImage Draw(BgraImage image, AccessoryDefinition def, AccessoryPlacement pl, double opacity)
    {
        if (opacity <= 0 || pl.Width < 2 || AccessorySvgs.Get(def.Id, pl.Width) is not { } raster) return image;
        var w = (float)pl.Width;
        var h = w * raster.Height / raster.Width;

        // Retângulo girado em torno do pivô → caixa que o contém, dentro do quadro.
        var rad = pl.RotationDegrees * Math.PI / 180;
        double cos = Math.Cos(rad), sin = Math.Sin(rad);
        double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
        foreach (var (cx, cy) in new[] { (-w / 2.0, -def.PivotY * h), (w / 2.0, -def.PivotY * h), (w / 2.0, (1 - def.PivotY) * h), (-w / 2.0, (1 - def.PivotY) * h) })
        {
            var px = pl.X + cx * cos - cy * sin;
            var py = pl.Y + cx * sin + cy * cos;
            minX = Math.Min(minX, px); maxX = Math.Max(maxX, px);
            minY = Math.Min(minY, py); maxY = Math.Max(maxY, py);
        }
        var x0 = Math.Max(0, (int)Math.Floor(minX) - 2);
        var y0 = Math.Max(0, (int)Math.Floor(minY) - 2);
        var x1 = Math.Min(image.Width, (int)Math.Ceiling(maxX) + 2);
        var y1 = Math.Min(image.Height, (int)Math.Ceiling(maxY) + 2);
        if (x1 - x0 < 1 || y1 - y0 < 1) return image;

        using var layer = new SKBitmap(new SKImageInfo(x1 - x0, y1 - y0, SKColorType.Bgra8888, SKAlphaType.Premul));
        using (var canvas = new SKCanvas(layer))
        {
            canvas.Clear(SKColors.Transparent);
            canvas.Translate((float)(pl.X - x0), (float)(pl.Y - y0));
            canvas.RotateDegrees((float)pl.RotationDegrees);
            canvas.Translate(-w / 2f, (float)(-def.PivotY * h));
            using var paint = new SKPaint { IsAntialias = true, Color = new SKColor(255, 255, 255, (byte)Math.Round(255 * opacity)) };
            canvas.DrawImage(raster.Image, new SKRect(0, 0, w, h), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear), paint);
        }

        // Composição "por cima" (alfa reto no quadro, pré-multiplicado na camada).
        var src = layer.GetPixelSpan();
        var px2 = (byte[])image.Pixels.Clone();
        var lw = layer.Width;
        for (var y = 0; y < layer.Height; y++)
        {
            for (var x = 0; x < lw; x++)
            {
                var si = (y * lw + x) * 4;
                var sa = src[si + 3];
                if (sa == 0) continue;
                var di = ((y0 + y) * image.Width + x0 + x) * 4;
                var a = sa / 255f;
                var da = px2[di + 3] / 255f;
                var outA = a + da * (1 - a);
                for (var c = 0; c < 3; c++)
                {
                    var v = (src[si + c] + px2[di + c] * da * (1 - a)) / outA;
                    px2[di + c] = (byte)Math.Clamp((int)(v + 0.5f), 0, 255);
                }
                px2[di + 3] = (byte)Math.Clamp((int)(outA * 255 + 0.5f), 0, 255);
            }
        }
        return new BgraImage(image.Width, image.Height, px2);
    }
}
