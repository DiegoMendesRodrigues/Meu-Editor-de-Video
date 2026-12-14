// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using SkiaSharp;
using Svg.Skia;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Acessórios 2D embutidos (<c>resources/accessories/*.svg</c>): lê o SVG do assembly e o rasteriza por tamanho, com
/// cache (o desenho é refeito só quando a largura pedida muda de faixa de 16 px).
/// </summary>
public static class AccessorySvgs
{
    private const int MaxCache = 48;
    private const int MaxWidth = 2048;

    private static readonly Lock Gate = new();
    private static readonly Dictionary<string, SKPicture?> Pictures = new(StringComparer.Ordinal);
    private static readonly Dictionary<(string Id, int Width), Raster> Rasters = [];
    private static readonly LinkedList<(string Id, int Width)> Order = new();

    static AccessorySvgs()
    {
        // Os mesmos limites do SvgRenderer: o SVG não busca nada fora dele.
        Svg.SvgDocument.ResolveExternalImages = Svg.ExternalType.None;
        Svg.SvgDocument.ResolveExternalElements = Svg.ExternalType.None;
        Svg.SvgDocument.ResolveExternalXmlEntites = Svg.ExternalType.None;
        Svg.SvgDocument.DisableDtdProcessing = true;
    }

    /// <summary>Desenho pré-multiplicado do acessório em <see cref="Width"/> × <see cref="Height"/> px.</summary>
    public sealed class Raster(SKBitmap bitmap, SKImage image)
    {
        public SKBitmap Bitmap { get; } = bitmap;
        public SKImage Image { get; } = image;
        public int Width => Bitmap.Width;
        public int Height => Bitmap.Height;
    }

    /// <summary>Texto SVG embutido do acessório, ou null se o id não existe.</summary>
    public static string? Source(string id)
    {
        using var stream = typeof(AccessorySvgs).Assembly.GetManifestResourceStream($"accessories/{id}.svg");
        if (stream is null) return null;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>Faixa de largura (múltiplo de 16 px) usada no cache para a largura pedida.</summary>
    public static int Bucket(double width) => Math.Clamp((int)Math.Ceiling(Math.Max(1, width) / 16.0) * 16, 16, MaxWidth);

    /// <summary>Razão largura/altura natural do desenho, ou null se o id não existe.</summary>
    public static double? Aspect(string id)
    {
        lock (Gate)
        {
            if (GetPicture(id) is not { } pic) return null;
            var r = pic.CullRect;
            return r.Width > 0 && r.Height > 0 ? r.Width / r.Height : 1;
        }
    }

    /// <summary>Rasteriza (ou pega do cache) o acessório numa largura da faixa de <paramref name="width"/>.</summary>
    public static Raster? Get(string id, double width)
    {
        var key = (id, Bucket(width));
        lock (Gate)
        {
            if (Rasters.TryGetValue(key, out var hit))
            {
                Order.Remove(key);
                Order.AddFirst(key);
                return hit;
            }
            if (GetPicture(id) is not { } picture) return null;
            var rect = picture.CullRect;
            if (rect.Width <= 0 || rect.Height <= 0) return null;
            var w = key.Item2;
            var h = Math.Max(1, (int)Math.Round(w * rect.Height / rect.Width));
            var bitmap = new SKBitmap(new SKImageInfo(w, h, SKColorType.Bgra8888, SKAlphaType.Premul));
            using (var canvas = new SKCanvas(bitmap))
            {
                canvas.Clear(SKColors.Transparent);
                canvas.Scale(w / rect.Width, h / rect.Height);
                canvas.Translate(-rect.Left, -rect.Top);
                canvas.DrawPicture(picture);
            }
            var raster = new Raster(bitmap, SKImage.FromBitmap(bitmap));
            Rasters[key] = raster;
            Order.AddFirst(key);
            while (Order.Count > MaxCache)
            {
                var last = Order.Last!.Value;
                Order.RemoveLast();
                // Não libera o bitmap: um quadro em desenho em outra thread ainda pode estar usando-o (o coletor cuida).
                Rasters.Remove(last);
            }
            return raster;
        }
    }

    /// <summary>Miniatura do acessório (BGRA, alfa reto) dentro de <paramref name="width"/> × <paramref name="height"/>, centralizado sobre um fundo neutro.</summary>
    public static BgraImage? Thumbnail(string id, int width, int height)
    {
        var aspect = Aspect(id);
        if (aspect is null) return null;
        var inner = Math.Min(width * 0.84, height * 0.84 * aspect.Value);
        if (Get(id, inner) is not { } raster) return null;
        using var surface = new SKBitmap(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul));
        using (var canvas = new SKCanvas(surface))
        {
            canvas.Clear(new SKColor(0xE9, 0xEC, 0xF2));
            var w = (float)inner;
            var h = w * raster.Height / raster.Width;
            canvas.DrawImage(raster.Image, new SKRect((width - w) / 2, (height - h) / 2, (width + w) / 2, (height + h) / 2),
                new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
        }
        var px = new byte[width * height * 4];
        surface.GetPixelSpan().CopyTo(px);
        for (var i = 3; i < px.Length; i += 4) px[i] = 255;
        return new BgraImage(width, height, px);
    }

    private static SKPicture? GetPicture(string id)
    {
        if (Pictures.TryGetValue(id, out var cached)) return cached;
        SKPicture? picture = null;
        try
        {
            if (Source(id) is { } text)
            {
                var svg = new SKSvg();
                picture = svg.FromSvg(text);
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            picture = null;
        }
        Pictures[id] = picture;
        return picture;
    }
}
