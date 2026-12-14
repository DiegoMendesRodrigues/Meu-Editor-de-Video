// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.IO;
using System.Text.Json;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Infrastructure.Paths;
using MeuEditorDeVideo.MediaEngine;
using MeuEditorDeVideo.Presentation.Media;

namespace MeuEditorDeVideo.UnitTests.Visual;

/// <summary>Stickers 2D próprios (aba Elementos › Stickers): catálogo estável, SVG embutido, índice, créditos e desenho.</summary>
public sealed class StickerTests
{
    private static string Repo
    {
        get
        {
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) return dir.FullName;
            throw new InvalidOperationException("Raiz do repositório não encontrada.");
        }
    }

    [Fact]
    public void Catalogo_tem_ao_menos_14_stickers_com_ids_unicos_e_travados()
    {
        Assert.True(StickerCatalog.All.Count >= 14);
        Assert.Equal(StickerCatalog.All.Count, StickerCatalog.All.Select(s => s.Id).Distinct().Count());
        var travados = File.ReadAllLines(Path.Combine(Repo, "tests", "MeuEditorDeVideo.UnitTests", "Domain", "stickers-persistidos.txt"))
            .Where(l => l.Length > 0).ToList();
        // Só se acrescenta ao final: a lista travada é prefixo da atual.
        Assert.Equal(travados, StickerCatalog.All.Take(travados.Count).Select(s => s.Id).ToList());
        foreach (var nome in new[] { "estrela", "coracao", "chama", "raio", "coroa-pequena", "oculos-de-coracao", "labios", "balao-de-fala",
                     "balao-de-pensamento", "seta", "exclamacao", "brilho", "nuvem", "lagrima" })
            Assert.NotNull(StickerCatalog.Find(nome));
    }

    [Fact]
    public void Cada_sticker_tem_svg_embutido_indice_credito_e_desenha_pixels()
    {
        var indice = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repo, "resources", "stickers-svg", "indice.json"))).RootElement;
        var doIndice = indice.GetProperty("stickers").EnumerateArray().ToList();
        Assert.Equal(StickerCatalog.All.Select(s => s.Id), doIndice.Select(s => s.GetProperty("id").GetString()));
        var creditos = File.ReadAllText(Path.Combine(Repo, "resources", "stickers-svg", "CREDITOS_STICKERS.md"));
        Assert.DoesNotContain("openclipart", creditos, StringComparison.OrdinalIgnoreCase);
        var temp = Path.Combine(Path.GetTempPath(), "med-stickers-" + Guid.NewGuid().ToString("N"));
        try
        {
            var paths = new AppPaths(Path.Combine(temp, "r"), Path.Combine(temp, "l"));
            for (var i = 0; i < StickerCatalog.All.Count; i++)
            {
                var def = StickerCatalog.All[i];
                Assert.Equal(def.Name, doIndice[i].GetProperty("nome").GetString());
                Assert.Equal(def.Anchor.ToString(), doIndice[i].GetProperty("ancora").GetString());
                Assert.Contains($"| {def.Id} | Meu Editor de Vídeo | GPL-3.0-or-later | própria |", creditos);
                var svg = StickerSvgs.Source(def.Id);
                Assert.NotNull(svg);
                Assert.Contains(StickerCatalog.Credit, svg);
                Assert.Equal(svg, File.ReadAllText(Path.Combine(Repo, "resources", "stickers-svg", def.Id + ".svg")));

                var path = StickerSvgs.Extract(paths, def.Id)!;
                Assert.Equal(svg, File.ReadAllText(path));
                var image = SvgRenderer.Render(path, 128, 128);
                Assert.NotNull(image);
                var visible = 0;
                for (var p = 3; p < image!.Pixels.Length; p += 4) if (image.Pixels[p] > 32) visible++;
                Assert.True(visible > 300, $"{def.Id} quase não desenha pixels ({visible})");
            }
        }
        finally
        {
            if (Directory.Exists(temp)) Directory.Delete(temp, true);
        }
    }

    [Fact]
    public void Sticker_inexistente_nao_e_extraido()
    {
        Assert.Null(StickerSvgs.Source("nao-existe"));
        Assert.Null(StickerCatalog.Find("nao-existe"));
    }

    [Fact]
    public void Creditos_dos_stickers_entram_no_arquivo_de_avisos_de_terceiros()
    {
        var avisos = File.ReadAllText(Path.Combine(Repo, "THIRD-PARTY-NOTICES.txt"));
        foreach (var s in StickerCatalog.All) Assert.Contains($"Sticker {s.Id}\n", avisos.Replace("\r\n", "\n"));
        Assert.Contains("generate-notices", File.ReadAllText(Path.Combine(Repo, "resources", "stickers-svg", "CREDITOS_STICKERS.md")));
    }

    [Fact]
    public void Pontos_de_ancora_sugeridos_existem_no_enum_persistido()
    {
        foreach (var s in StickerCatalog.All) Assert.True(Enum.IsDefined(s.Anchor));
        Assert.Equal(["EyesCenter", "LeftEye", "RightEye", "Nose", "Mouth", "Forehead", "Chin", "LeftCheek", "RightCheek"], Enum.GetNames<FaceAnchorPoint>());
    }
}
