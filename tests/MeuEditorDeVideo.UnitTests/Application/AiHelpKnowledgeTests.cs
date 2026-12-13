// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Application.Help;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.CloudAIEngine.Catalog;

namespace MeuEditorDeVideo.UnitTests.Application;

/// <summary>Conhecimento do assistente sobre as IAs: catálogo da Central de IA (o embutido, de verdade) e modelos locais.</summary>
public class AiHelpKnowledgeTests
{
    private static readonly CloudCatalog Catalog = CloudCatalogService.LoadEmbedded();

    private static ModelCatalogEntry Local(string id, string name, string purpose) => new()
    {
        Id = id, Name = name, Version = "1", Source = "Fonte", Capability = ModelCapability.SpeechEnhancement, Purpose = purpose,
        File = "m.onnx", License = "MIT", LicenseFile = "l.txt", MemoryMb = 300, Url = new Uri("https://huggingface.co/x/m.onnx"),
        Sha256 = new string('a', 64), SizeBytes = 5_000_000, Features = ["Reduzir ruído"],
    };

    private static ManualKnowledgeBase Base(string folder) =>
        new(folder, new AiHelpKnowledge(() => Catalog, () => [Local("gtcrn", "GTCRN", "Reduz o ruído da voz.")]));

    [Fact]
    public void Gera_secoes_de_provedores_modelos_tarefas_e_ias_locais_com_ids_negativos()
    {
        var sections = new AiHelpKnowledge(() => Catalog, () => [Local("gtcrn", "GTCRN", "Reduz o ruído da voz.")]).Sections("pt-BR");
        Assert.All(sections, s => Assert.True(s.Line < 0));
        Assert.Equal(sections.Count, sections.Select(s => s.Line).Distinct().Count());
        foreach (var provider in Catalog.Providers.Where(p => Catalog.Accesses.Any(a => a.ProviderId == p.Id && a.IsEnabled)))
            Assert.Contains(sections, s => s.Title == $"Provedor: {provider.Name}");
        Assert.Contains(sections, s => s.Title.StartsWith("Modelo: ") && s.Text.Contains("USD"));
        Assert.Contains(sections, s => s.Title.StartsWith("Comparação de modelos para: Texto para vídeo"));
        Assert.Contains(sections, s => s.Title == "IA local: GTCRN" && s.Text.Contains("Reduz o ruído"));
        Assert.All(sections, s => Assert.False(string.IsNullOrWhiteSpace(s.ManualTopic)));
    }

    [Theory]
    [InlineData("en", "Provider: ", "Model comparison for: Text to video")]
    [InlineData("es", "Proveedor: ", "Comparación de modelos para: Texto a vídeo")]
    [InlineData("fr", "Fournisseur : ", "Comparaison de modèles pour: Texte vers vidéo")]
    [InlineData("de", "Anbieter: ", "Modellvergleich für: Text zu Video")]
    public void Os_rotulos_seguem_o_idioma(string language, string providerPrefix, string compareTitle)
    {
        var sections = new AiHelpKnowledge(() => Catalog, () => []).Sections(language);
        Assert.Contains(sections, s => s.Title.StartsWith(providerPrefix.TrimEnd(' ', ':')));
        Assert.Contains(sections, s => s.Title.Replace(" :", ":").StartsWith(compareTitle.Replace(" :", ":")));
    }

    [Fact]
    public void A_busca_do_assistente_acha_precos_comparacoes_e_ias_locais()
    {
        var folder = Path.Combine(Path.GetTempPath(), "ajuda-ias " + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "MANUAL_DO_USUARIO.md"), "# Manual\n\n## Exportar\n\nExporte o vídeo.\n");
        try
        {
            var kb = Base(folder);
            var model = Catalog.Models.First(m => Catalog.Accesses.Any(a => a.ModelId == m.Id && a.IsEnabled));
            var hit = kb.Search($"quanto custa o modelo {model.Name}", "pt-BR").First();
            Assert.Contains(model.Name, hit.Section.Title + hit.Section.Text);
            var compare = kb.Search("comparar modelos de texto para vídeo preços", "pt-BR", 6);
            Assert.True(compare.Any(h => h.Section.Title.Contains("Texto para vídeo")), string.Join(" | ", compare.Select(h => h.Section.Title + " " + h.Score)));
            var localHit = kb.Search("qual IA local reduz ruído da voz", "pt-BR").First();
            Assert.Contains("GTCRN", localHit.Section.Title + localHit.Section.Text);
            var vs = kb.Search("IA local ou IA na nuvem qual escolher", "pt-BR").First();
            Assert.Contains("local", vs.Section.Text, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }
}
