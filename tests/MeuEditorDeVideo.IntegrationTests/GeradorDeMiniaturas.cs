// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Diagnostics;
using System.IO;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.ImageEngine.Effects;
using MeuEditorDeVideo.Presentation.Media;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;
using SkiaSharp;

namespace MeuEditorDeVideo.IntegrationTests;

/// <summary>
/// Gera as miniaturas reais das galerias Filtros, Efeitos e Cor (<c>resources/previews/*.jpg</c>): extrai um quadro de um
/// vídeo de demonstração com o ffmpeg de <c>deps\</c> e o passa pelo pipeline do app (<see cref="EffectPreviews.Render"/>,
/// o mesmo <c>EffectProcessor</c> e os mesmos parâmetros de demonstração das miniaturas sintéticas). Não roda sozinho:
/// <c>MED_GERAR_MINIATURAS=1</c> e <c>MED_VIDEOS_DEMO=&lt;pasta com Praia.mp4, Leitura.mp4, Casa.mp4, Floresta Amazônica.mp4&gt;</c>.
/// Os arquivos gerados são embutidos no app (ver <c>MeuEditorDeVideo.Presentation.csproj</c>); sem eles vale a miniatura sintética.
/// </summary>
public sealed class GeradorDeMiniaturas
{
    private sealed record Quadro(string Video, double Segundos);

    // Quadros-base escolhidos a dedo: cor viva e boa luz (Praia) para filtros e cor; rosto e estantes (Leitura) para os efeitos.
    private static readonly Quadro Cor = new("Praia.mp4", 40);
    private static readonly Quadro Rosto = new("Leitura.mp4", 3);
    private static readonly Quadro Casa = new("Casa.mp4", 4);
    private static readonly Quadro Mata = new("Floresta Amazônica.mp4", 5);

    [Fact]
    public void Gera_as_miniaturas_das_galerias()
    {
        if (Environment.GetEnvironmentVariable("MED_GERAR_MINIATURAS") is not ("1" or "true")) return;
        var ffmpeg = FFmpegLocator.Find() ?? throw new InvalidOperationException(FFmpegLocator.Message);
        var videos = Environment.GetEnvironmentVariable("MED_VIDEOS_DEMO") ?? throw new InvalidOperationException("Defina MED_VIDEOS_DEMO.");
        var saida = Path.Combine(RaizDoRepositorio(), "resources", "previews");
        Directory.CreateDirectory(saida);

        var bases = new Dictionary<Quadro, BgraImage>();
        BgraImage Base(Quadro q) => bases.TryGetValue(q, out var b) ? b : bases[q] = Extrair(ffmpeg, Path.Combine(videos, q.Video), q.Segundos);

        var chaves = new List<(string Key, Quadro Quadro)>();
        foreach (var d in EffectCatalog.All.Where(d => d.Category != EffectCategory.Audio))
        {
            var quadro = d.Type switch
            {
                EffectCatalog.ChromaKey or EffectCatalog.EdgeRefine => Mata,
                EffectCatalog.Lens => Casa,
                _ => d.Category == EffectCategory.Color ? Cor : Rosto,
            };
            chaves.Add((d.Type, quadro));
        }
        chaves.AddRange(ColorPresets.All.Select(p => (p.PreviewKey, Cor)));
        chaves.AddRange(FilterPresets.All.Select(p => (p.Key, Cor)));
        chaves.AddRange(VideoEffectPresets.All.Select(p => (p.Key, p.Category == EffectFamilies.ColorImage && p.Id != "cor.isolar.vermelho" ? Cor : Rosto)));

        // MED_MINIATURAS_CHAVES="chave1,chave2": gera só essas (não mexe nas demais nem em sem-miniatura.txt).
        var so = Environment.GetEnvironmentVariable("MED_MINIATURAS_CHAVES")?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (so is { Length: > 0 }) chaves = chaves.Where(c => so.Contains(c.Key)).ToList();

        var geradas = 0;
        var semEfeito = new List<string>();
        foreach (var (key, quadro) in chaves)
        {
            var arquivo = Path.Combine(saida, Path.GetFileName(EffectPreviews.ResourceName(key)));
            var baseImg = Base(quadro);
            var img = Especial(key, baseImg, Base(Rosto)) ?? EffectPreviews.Render(key, baseImg, baseImg, DemoSobreVideo(key, baseImg));
            // Sem diferença do quadro-base (ex.: efeito que depende de modelo de IA ou de análise): mantém o fallback sintético.
            if (img is null || img.Pixels.AsSpan().SequenceEqual(baseImg.Pixels))
            {
                semEfeito.Add(key);
                if (File.Exists(arquivo)) File.Delete(arquivo);
                continue;
            }
            Salvar(img, arquivo);
            geradas++;
        }
        if (so is not { Length: > 0 }) File.WriteAllLines(Path.Combine(saida, "sem-miniatura.txt"), semEfeito);
        Assert.True(geradas > 0);
    }

    /// <summary>
    /// Miniatura do botão "Remover fundo com IA" da aba IA (<c>ia.remover-fundo.jpg</c>): o modelo de segmentação do app (MODNet)
    /// recorta a pessoa do quadro da Leitura e o fundo transparente aparece sobre um xadrez. Roda sobre um quadro maior
    /// (a máscara de um quadro de 160×100 sairia grosseira) e é reduzida ao final.
    /// </summary>
    [Fact]
    public void Gera_a_miniatura_do_remover_fundo_com_ia()
    {
        if (Environment.GetEnvironmentVariable("MED_GERAR_MINIATURAS") is not ("1" or "true")) return;
        var ffmpeg = FFmpegLocator.Find() ?? throw new InvalidOperationException(FFmpegLocator.Message);
        var videos = Environment.GetEnvironmentVariable("MED_VIDEOS_DEMO") ?? throw new InvalidOperationException("Defina MED_VIDEOS_DEMO.");
        using var app = new Support.AppContainer(Support.TempFiles.NewRoot("miniatura-ia"));
        var segmentacao = app.Get<MeuEditorDeVideo.Core.AI.ISegmentationService>();
        if (!segmentacao.IsAvailable) throw new InvalidOperationException("Modelo de segmentação indisponível (deps\ai-models ou ai-models do app).");

        const int W = 640, H = 400;
        var quadro = Extrair(ffmpeg, Path.Combine(videos, Rosto.Video), Rosto.Segundos, W, H);
        var asset = new MediaAsset { Id = Guid.NewGuid(), Kind = MediaKind.Image, Name = "quadro", OriginalPath = "", Width = W, Height = H };
        var efeito = EffectCatalog.Create(EffectCatalog.AiBackground);
        var (recortado, _) = app.Get<MeuEditorDeVideo.Core.AI.IAiFrameProcessor>().Apply(efeito, quadro, asset, null, MeuEditorDeVideo.Domain.Time.MediaTime.Zero, (_, _) => null, 1);
        Assert.False(recortado.Pixels.AsSpan().SequenceEqual(quadro.Pixels), "O modelo não alterou o quadro.");

        // Xadrez sob a transparência, e redução com filtro de qualidade.
        var px = (byte[])recortado.Pixels.Clone();
        for (var y = 0; y < H; y++)
            for (var x = 0; x < W; x++)
            {
                var i = (y * W + x) * 4;
                double a = px[i + 3] / 255.0, bg = ((x / 20) + (y / 20)) % 2 == 0 ? 205 : 150;
                for (var c = 0; c < 3; c++) px[i + c] = (byte)Math.Clamp(Math.Round(px[i + c] * a + bg * (1 - a)), 0, 255);
                px[i + 3] = 255;
            }
        using var grande = new SKBitmap(new SKImageInfo(W, H, SKColorType.Bgra8888, SKAlphaType.Opaque));
        System.Runtime.InteropServices.Marshal.Copy(px, 0, grande.GetPixels(), px.Length);
        using var pequeno = grande.Resize(new SKImageInfo(EffectPreviews.Width, EffectPreviews.Height, SKColorType.Bgra8888, SKAlphaType.Opaque), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
        var saida = Path.Combine(RaizDoRepositorio(), "resources", "previews", "ia.remover-fundo.jpg");
        using var dados = SKImage.FromBitmap(pequeno).Encode(SKEncodedImageFormat.Jpeg, 88);
        using var fs = File.Create(saida);
        dados.SaveTo(fs);
    }

    /// <summary>
    /// Num quadro real não há fundo verde puro: o chroma key remove o verde da própria mata (cor média, com tolerância), e o
    /// refinar bordas age sobre essa transparência. Demais chaves usam a demonstração padrão do app.
    /// </summary>
    private static IReadOnlyList<EffectInstance>? DemoSobreVideo(string key, BgraImage quadro)
    {
        if (key is not (EffectCatalog.ChromaKey or EffectCatalog.EdgeRefine)) return null;
        // Cor média dos pixels em que o verde predomina, realçada (a média de uma mata escura quase não tem croma).
        double b = 0, g = 0, r = 0, count = 0;
        for (var i = 0; i < quadro.Pixels.Length; i += 4)
        {
            if (quadro.Pixels[i + 1] <= quadro.Pixels[i + 2] || quadro.Pixels[i + 1] <= quadro.Pixels[i]) continue;
            b += quadro.Pixels[i]; g += quadro.Pixels[i + 1]; r += quadro.Pixels[i + 2]; count++;
        }
        var n = Math.Max(1, count) * 255.0;
        (r, g, b) = (Math.Min(1, r / n * 0.8), Math.Min(1, g / n * 1.6), Math.Min(1, b / n * 0.8));
        var chroma = EffectCatalog.Create(EffectCatalog.ChromaKey);
        chroma = EffectCatalog.WithValue(chroma, "preset", 2);
        chroma = EffectCatalog.WithColor(chroma, "keyColor", r, g, b);
        chroma = EffectCatalog.WithValue(chroma, "tolerance", 82);
        return key == EffectCatalog.ChromaKey
            ? [chroma]
            : [chroma, EffectCatalog.WithValue(EffectCatalog.WithValue(EffectCatalog.Create(EffectCatalog.EdgeRefine), "choke", 2), "feather", 4)];
    }

    /// <summary>
    /// Itens que o pipeline não desenha sozinho num quadro parado: o visualizador de áudio (as barras vêm de níveis do som),
    /// o "Combinar cor" (precisa de um clipe de referência) e a cintilação em preto e branco (depende do instante).
    /// </summary>
    private static BgraImage? Especial(string key, BgraImage quadro, BgraImage referencia)
    {
        switch (key)
        {
            case EffectCatalog.AudioVisualizer:
            {
                var barras = 48;
                var niveis = Enumerable.Range(0, barras).Select(i => (float)Math.Clamp(0.55 + 0.3 * Math.Sin(i * 0.45) + 0.2 * Math.Sin(i * 1.7 + 1) - Math.Abs(i - barras / 2.0) / barras * 0.5, 0.08, 1)).ToArray();
                return EffectProcessor.DrawVisualizer(quadro, niveis, EffectCatalog.Create(EffectCatalog.AudioVisualizer));
            }
            case EffectCatalog.ColorMatch:
            {
                var gm = EffectProcessor.MatchColor(EffectProcessor.ColorStats(quadro), EffectProcessor.ColorStats(referencia));
                var e = EffectCatalog.Create(EffectCatalog.ColorMatch);
                string[] canais = ["r", "g", "b"];
                for (var i = 0; i < 3; i++) e = EffectCatalog.WithValue(EffectCatalog.WithValue(e, canais[i] + ".gain", gm[i].Gain), canais[i] + ".offset", gm[i].Offset);
                return EffectPreviews.Render(key, quadro, quadro, [e]);
            }
            case EffectCatalog.NightView:
            {
                // Cena noturna simulada (o quadro-base escurecido, com um pouco de ruído) para o efeito mostrar o antes e o depois.
                var noite = (byte[])quadro.Pixels.Clone();
                var rnd = new Random(7);
                for (var i = 0; i < noite.Length; i += 4)
                    for (var c = 0; c < 3; c++)
                        noite[i + c] = (byte)Math.Clamp(Math.Pow(noite[i + c] / 255.0, 2.4) * 140 + rnd.Next(-5, 6), 0, 255);
                return EffectPreviews.Render(key, new BgraImage(quadro.Width, quadro.Height, noite), new BgraImage(quadro.Width, quadro.Height, noite), null);
            }
            case "vfx:cintilacao.3":
                // O instante padrão cai num trecho sem alteração: procura o primeiro em que o efeito aparece.
                for (var t = 0.1; t < 3; t += 0.1)
                    if (EffectPreviews.Render(key, quadro, quadro, null, t) is { } img && !img.Pixels.AsSpan().SequenceEqual(quadro.Pixels)) return img;
                return null;
            default:
                return null;
        }
    }

    private static BgraImage Extrair(string ffmpeg, string video, double segundos, int largura = EffectPreviews.Width, int altura = EffectPreviews.Height)
    {
        var png = Path.Combine(Path.GetTempPath(), "med-miniatura-" + Guid.NewGuid().ToString("N") + ".png");
        try
        {
            var info = new ProcessStartInfo(ffmpeg) { RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
            foreach (var a in new[]
            {
                "-v", "error", "-y", "-ss", segundos.ToString(System.Globalization.CultureInfo.InvariantCulture), "-i", video, "-frames:v", "1",
                "-vf", $"scale={largura}:{altura}:force_original_aspect_ratio=increase:flags=lanczos,crop={largura}:{altura}", png,
            }) info.ArgumentList.Add(a);
            using var p = Process.Start(info)!;
            var erro = p.StandardError.ReadToEnd();
            p.WaitForExit();
            Assert.True(p.ExitCode == 0 && File.Exists(png), erro);
            using var bitmap = SKBitmap.Decode(png);
            using var bgra = bitmap.Copy(SKColorType.Bgra8888);
            return new BgraImage(bgra.Width, bgra.Height, bgra.Bytes);
        }
        finally
        {
            if (File.Exists(png)) File.Delete(png);
        }
    }

    private static void Salvar(BgraImage img, string arquivo)
    {
        var info = new SKImageInfo(img.Width, img.Height, SKColorType.Bgra8888, SKAlphaType.Opaque);
        using var bitmap = new SKBitmap(info);
        System.Runtime.InteropServices.Marshal.Copy(img.Pixels, 0, bitmap.GetPixels(), img.Pixels.Length);
        using var data = SKImage.FromBitmap(bitmap).Encode(SKEncodedImageFormat.Jpeg, 88);
        using var fs = File.Create(arquivo);
        data.SaveTo(fs);
    }

    private static string RaizDoRepositorio()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) return dir.FullName;
        throw new DirectoryNotFoundException("Raiz do repositório não encontrada.");
    }
}
