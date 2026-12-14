// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SkiaSharp;

namespace MeuEditorDeVideo.Presentation.Media;

/// <summary>
/// Cópia enxuta de uma imagem para enviar a um provedor de nuvem. Imagens em Base64 viajam dentro do corpo do pedido, e alguns serviços
/// derrubam a conexão quando o corpo passa de poucos megabytes (visto no Alibaba com 2,8 MB): imagens grandes são reduzidas
/// (lado maior até <see cref="MaxSide"/> px) e gravadas em JPEG, na qualidade mais alta que cabe em <see cref="MaxBytes"/>. O original
/// nunca é alterado; sem necessidade, ou em qualquer falha, devolve o próprio arquivo.
/// </summary>
public static class ImagemParaEnvio
{
    public const long MaxBytes = 900_000;
    public const int MaxSide = 1920;

    /// <summary>Caminho a enviar: o original (se já é pequeno) ou uma cópia reduzida na pasta temporária do aplicativo.</summary>
    public static string Prepare(string path, string? folder = null)
    {
        try
        {
            var info = new FileInfo(path);
            if (!info.Exists) return path;
            using var codec = SKCodec.Create(path);
            if (codec is null) return path;
            var largest = Math.Max(codec.Info.Width, codec.Info.Height);
            if (info.Length <= MaxBytes && largest <= MaxSide) return path;

            using var source = SKBitmap.Decode(path);
            if (source is null) return path;
            var scale = largest > MaxSide ? (double)MaxSide / largest : 1;
            var width = Math.Max(1, (int)Math.Round(source.Width * scale));
            var height = Math.Max(1, (int)Math.Round(source.Height * scale));
            using var flat = new SKBitmap(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Opaque));
            using (var canvas = new SKCanvas(flat))
            {
                canvas.Clear(SKColors.White); // transparência vira fundo branco (o JPEG não tem alfa)
                using var image = SKImage.FromBitmap(source);
                canvas.DrawImage(image, new SKRect(0, 0, width, height), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
            }

            byte[]? best = null;
            foreach (var quality in new[] { 90, 82, 74, 66, 58, 50, 40 })
            {
                using var data = flat.Encode(SKEncodedImageFormat.Jpeg, quality);
                if (data is null) continue;
                best = data.ToArray();
                if (best.Length <= MaxBytes) break;
            }
            if (best is null || best.Length >= info.Length && largest <= MaxSide) return path;

            folder ??= Path.Combine(Path.GetTempPath(), "MeuEditorDeVideo", "envio");
            Directory.CreateDirectory(folder);
            var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{path}|{info.Length}|{info.LastWriteTimeUtc.Ticks}")))[..12];
            var target = Path.Combine(folder, $"{Path.GetFileNameWithoutExtension(path)}-envio-{key}.jpg");
            File.WriteAllBytes(target, best);
            return target;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
        {
            return path;
        }
    }
}
