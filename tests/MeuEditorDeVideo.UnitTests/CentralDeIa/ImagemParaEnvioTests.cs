// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Presentation.Media;
using SkiaSharp;

namespace MeuEditorDeVideo.UnitTests.CentralDeIa;

/// <summary>Cópia enxuta da imagem para envio à nuvem: só imagens grandes são reduzidas e o original nunca muda.</summary>
public sealed class ImagemParaEnvioTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "med-envio-" + Guid.NewGuid().ToString("N"));

    public ImagemParaEnvioTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string Write(string name, int width, int height, SKEncodedImageFormat format, bool noisy)
    {
        using var bitmap = new SKBitmap(width, height);
        var random = new Random(7);
        for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
                bitmap.SetPixel(x, y, noisy ? new SKColor((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256)) : new SKColor(40, 90, 160));
        using var data = bitmap.Encode(format, 100);
        var path = Path.Combine(_root, name);
        File.WriteAllBytes(path, data.ToArray());
        return path;
    }

    [Fact]
    public void Imagem_pequena_segue_como_esta()
    {
        var path = Write("pequena.png", 320, 200, SKEncodedImageFormat.Png, noisy: false);
        Assert.Equal(path, ImagemParaEnvio.Prepare(path, Path.Combine(_root, "envio")));
    }

    [Fact]
    public void Imagem_grande_e_reduzida_para_um_jpeg_menor_e_o_original_fica_intacto()
    {
        var path = Write("grande.png", 3000, 2000, SKEncodedImageFormat.Png, noisy: true);
        var before = File.ReadAllBytes(path);
        Assert.True(before.Length > ImagemParaEnvio.MaxBytes);

        var prepared = ImagemParaEnvio.Prepare(path, Path.Combine(_root, "envio"));

        Assert.NotEqual(path, prepared);
        Assert.Equal(before, File.ReadAllBytes(path));
        Assert.True(new FileInfo(prepared).Length < before.Length);
        using var codec = SKCodec.Create(prepared);
        Assert.Equal(SKEncodedImageFormat.Jpeg, codec.EncodedFormat);
        Assert.True(Math.Max(codec.Info.Width, codec.Info.Height) <= ImagemParaEnvio.MaxSide);
        Assert.Equal(3.0 / 2.0, (double)codec.Info.Width / codec.Info.Height, 2); // mesma proporção
    }

    [Fact]
    public void Arquivo_inexistente_ou_ilegivel_volta_como_veio()
    {
        var missing = Path.Combine(_root, "nao-existe.png");
        Assert.Equal(missing, ImagemParaEnvio.Prepare(missing));
        var fake = Path.Combine(_root, "falsa.png");
        File.WriteAllBytes(fake, new byte[2_000_000]);
        Assert.Equal(fake, ImagemParaEnvio.Prepare(fake, Path.Combine(_root, "envio")));
    }
}
