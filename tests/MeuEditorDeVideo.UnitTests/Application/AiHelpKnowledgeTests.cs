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

    [Fact]
    public void Todo_modelo_com_acesso_habilitado_tem_secao_e_lista_todos_os_provedores_que_o_oferecem()
    {
        var sections = new AiHelpKnowledge(() => Catalog, () => []).Sections("pt-BR");
        var providers = Catalog.Providers.ToDictionary(p => p.Id);
        foreach (var group in Catalog.Accesses.Where(a => a.IsEnabled).GroupBy(a => a.ModelId))
        {
            var model = Catalog.Models.Single(m => m.Id == group.Key);
            var text = string.Join("\n", sections.Where(s => s.Title == $"Modelo: {model.Name}").Select(s => s.Text));
            Assert.NotEmpty(text);
            foreach (var access in group)
                Assert.Contains(providers[access.ProviderId].Name, text);
        }
        var all = string.Join("\n", sections.Select(s => s.Title + "\n" + s.Text));
        foreach (var nome in new[] { "Seedream", "Seed Audio 1.5", "Vidu Q3", "BytePlus", "Vidu", "Alibaba" })
            Assert.Contains(nome, all);
        if (Environment.GetEnvironmentVariable("MED_DUMP_AJUDA_IA") is { Length: > 0 } dump) File.WriteAllText(dump, all);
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

    private static string DocumentationFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) dir = dir.Parent;
        return Path.Combine(dir!.FullName, "documentation");
    }

    [Theory]
    [InlineData("qual modelo gera vídeo a partir de texto e quanto custa em cada provedor?", "Texto para vídeo")]
    [InlineData("compare os modelos de imagem para imagem e os preços", "Imagem para imagem")]
    [InlineData("qual IA local reduz o ruído da voz?", "GTCRN")]
    [InlineData("IA local ou IA na nuvem, qual escolher?", "IA local")]
    public void Com_o_manual_de_verdade_as_perguntas_sobre_IAs_trazem_a_secao_do_catalogo_entre_as_primeiras(string question, string expected)
    {
        var kb = new ManualKnowledgeBase(DocumentationFolder(), new AiHelpKnowledge(() => Catalog, () => [Local("gtcrn", "GTCRN", "Reduz o ruído da voz.")]));
        var hits = kb.Search(question, "pt-BR", HelpAssistantService.ContextSections);
        var extra = hits.Where(h => h.Section.Line < 0).ToList();
        Assert.True(extra.Count > 0, "nenhuma seção do catálogo entre as primeiras: " + string.Join(" | ", hits.Select(h => h.Section.Title)));
        Assert.Contains(extra, h => (h.Section.Title + h.Section.Text).Contains(expected, StringComparison.OrdinalIgnoreCase));
        // Pergunta sobre "qual modelo faz X": a comparação da tarefa vem à frente das seções de cada modelo.
        if (question.StartsWith("qual modelo gera vídeo")) Assert.True(hits[0].Section.Title.StartsWith("Comparação de modelos para: Texto para vídeo"), string.Join(" | ", hits.Select(h => h.Section.Title + " " + Math.Round(h.Score, 1))) + "\nTXT0: " + hits[0].Section.Text[..Math.Min(700, hits[0].Section.Text.Length)]);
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

    [Theory]
    [InlineData("Como importo um vídeo?", "pt-BR")]
    [InlineData("Como importar um vídeo?", "pt-BR")]
    [InlineData("How do I import a video?", "en")]
    [InlineData("¿Cómo importo un vídeo?", "es")]
    [InlineData("Wie importiere ich ein Video?", "de")]
    public void Perguntas_gerais_do_editor_trazem_o_manual_na_frente_do_catalogo_de_IAs(string question, string language)
    {
        var kb = new ManualKnowledgeBase(DocumentationFolder(), new AiHelpKnowledge(() => Catalog, () => [Local("gtcrn", "GTCRN", "Reduz o ruído da voz.")]));
        var hits = kb.Search(question, language, HelpAssistantService.ContextSections);
        Assert.True(hits[0].Section.Line >= 0, "a primeira seção é do catálogo de IAs: " + string.Join(" | ", hits.Select(h => h.Section.Title)));
    }
}
