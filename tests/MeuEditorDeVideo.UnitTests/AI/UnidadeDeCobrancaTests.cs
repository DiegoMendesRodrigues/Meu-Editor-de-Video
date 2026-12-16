// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.UnitTests.AI;

public class UnidadeDeCobrancaTests
{
    [Theory]
    [InlineData(10, "segundo de vídeo 480p", "10 segundos de vídeo 480p")]
    [InlineData(1, "segundo de vídeo 480p", "1 segundo de vídeo 480p")]
    [InlineData(2, "imagem ampliada (2K/4K/8K)", "2 imagens ampliadas (2K/4K/8K)")]
    [InlineData(3, "imagem (1k, sem imagem de entrada)", "3 imagens (1k, sem imagem de entrada)")]
    [InlineData(2, "milhão de tokens de texto (entrada)", "2 milhões de tokens de texto (entrada)")]
    [InlineData(2, "minuto iniciado de música", "2 minutos iniciados de música")]
    [InlineData(2, "megapixel (arredondado para cima)", "2 megapixels (arredondados para cima)")]
    [InlineData(10, "5 segundos de vídeo", "10 × 5 segundos de vídeo")]
    [InlineData(10, "1k-tokens", "10 mil tokens")]
    [InlineData(10, "second", "10 segundos")]
    public void Unidade_concorda_com_a_quantidade(int quantity, string unit, string expected) =>
        Assert.Equal(expected, UnidadeDeCobranca.WithQuantity(quantity, unit));

    [Theory]
    [InlineData(1.5, "pt-BR", true)]
    [InlineData(0, "fr", true)]
    [InlineData(2, "pt-PT", false)]
    [InlineData(1.5, "en", false)]
    [InlineData(0, "de", false)]
    [InlineData(1, "es", true)]
    public void Singular_segue_a_regra_do_idioma(double quantity, string language, bool singular) =>
        Assert.Equal(singular, UnidadeDeCobranca.IsSingular((decimal)quantity, language));

    [Fact]
    public void Todo_plural_do_catalogo_esta_nos_textos_a_traduzir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) dir = dir.Parent;
        var sources = JsonSerializer.Deserialize<HashSet<string>>(File.ReadAllText(Path.Combine(dir!.FullName, "resources", "i18n", "origem.json")))!;
        var missing = CloudCatalogService.LoadEmbedded().PricingProfiles.SelectMany(p => p.Metrics).Select(m => UnidadeDeCobranca.Plural(m.Unit)).Distinct().Where(u => !sources.Contains(u));
        Assert.Empty(missing);
    }
}
