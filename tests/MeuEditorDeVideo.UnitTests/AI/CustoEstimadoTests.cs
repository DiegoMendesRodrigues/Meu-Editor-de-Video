// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.UnitTests.AI;

/// <summary>
/// A estimativa decide os limites do orçamento. Aqui ela é conferida contra o catálogo-base REAL (unidades "segundo de vídeo",
/// "imagem", "token"; campos "duration", "num_images", "max_tokens"; várias métricas por resolução), não só contra o catálogo de teste.
/// </summary>
public class CustoEstimadoTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 5, 12, 0, 0, TimeSpan.Zero);
    private static readonly CloudCatalog Catalog = CloudCatalogService.LoadEmbedded();

    private static CloudCostEstimate Estimate(string accessId, Dictionary<string, string> values)
    {
        var access = Catalog.Accesses.Single(a => a.Id == accessId);
        var endpoint = Catalog.Endpoints.Single(e => e.Id == access.EndpointIds[0]);
        var metrics = Catalog.PricingProfiles.SingleOrDefault(p => p.Id == access.PricingProfileId)?.Metrics ?? [];
        return CloudCostCalculator.EstimateFor(endpoint, metrics, values, Now);
    }

    private static Dictionary<string, string> Values(params (string Key, string Value)[] items) => items.ToDictionary(i => i.Key, i => i.Value);

    [Theory]
    [InlineData("480p", 0.48)]
    [InlineData("720p", 0.96)]
    [InlineData("1080p", 2.4)]
    public void Video_por_segundo_usa_a_duracao_e_o_preco_da_resolucao_pedida(string resolution, double expected)
    {
        var e = Estimate("wavespeed-seedance-2-0-mini-t2v", Values(("prompt", "ondas"), ("duration", "10"), ("resolution", resolution)));
        Assert.Equal((decimal)expected, e.Expected);
    }

    [Fact]
    public void Duracao_automatica_usa_o_maior_valor_aceito_para_nao_subestimar()
    {
        var e = Estimate("fal-ai-seedance-2-0-mini", Values(("prompt", "x"), ("duration", "auto"), ("resolution", "720p")));
        Assert.Equal(15 * 0.1547m, e.Expected); // fal: duração "auto" ou 4 a 15 s
    }

    [Fact]
    public void Duracao_menos_um_o_modelo_escolhe_usa_o_maior_valor_aceito()
    {
        var automatic = Estimate("kie-ai-seedance-2-0-mini", Values(("prompt", "x"), ("duration", "-1"), ("resolution", "720p")));
        var fifteen = Estimate("kie-ai-seedance-2-0-mini", Values(("prompt", "x"), ("duration", "15"), ("resolution", "720p")));
        Assert.Equal(fifteen.Expected, automatic.Expected);
    }

    [Fact]
    public void Runware_e_Kie_usam_os_proprios_campos_e_precos()
    {
        Assert.Equal(8 * 0.0817m, Estimate("runware-seedance-2-0-mini", Values(("positivePrompt", "x"), ("duration", "8"), ("resolution", "720p"))).Expected);
        Assert.Equal(5 * 0.019m, Estimate("kie-ai-seedance-2-0-mini", Values(("prompt", "x"), ("duration", "5"), ("resolution", "480p"))).Expected);
    }

    [Fact]
    public void Preco_por_bloco_de_5_segundos_divide_a_duracao_por_5()
    {
        var e = Estimate("wavespeed-wan-2-2-t2v-720p", Values(("prompt", "x"), ("duration", "8")));
        Assert.Equal(0.48m, e.Expected); // 8 s = US$ 0,48 na página do modelo
    }

    [Fact]
    public void Imagens_multiplicam_pelo_numero_pedido()
    {
        Assert.Equal(3 * 0.012m, Estimate("wavespeed-flux-dev", Values(("prompt", "x"), ("num_images", "3"))).Expected);
    }

    [Fact]
    public void Texto_usa_entrada_pelo_tamanho_do_pedido_e_saida_pelo_limite_de_tokens()
    {
        var e = Estimate("anthropic-claude-opus-5-5", Values(("prompt", new string('a', 4000)), ("max_tokens", "2000")));
        Assert.Equal((1000m * 4m + 2000m * 20m) / 1_000_000m, e.Expected); // 1.000 tokens de entrada a US$ 4/M, 2.000 de saída a US$ 20/M
        Assert.Equal(Math.Round(e.Expected!.Value * 1.2m, 4), e.Maximum);
    }

    [Theory]
    [InlineData("kie-ai-flux-2-pro")]       // créditos do agregador: a quantidade depende do modelo e da resolução
    [InlineData("openai-gpt-image-2")]      // imagem cobrada por token de saída: não dá para saber antes
    public void Sem_base_para_estimar_o_resultado_e_desconhecido_e_nao_um_numero_inventado(string accessId)
    {
        var e = Estimate(accessId, Values(("prompt", "x")));
        Assert.Null(e.Expected);
        Assert.Null(e.Maximum);
    }

    [Fact]
    public void Acesso_sem_precos_e_desconhecido()
    {
        var e = Estimate("elevenlabs-seedance-2-0-mini", Values(("prompt", "x"), ("duration_secs", "5")));
        Assert.Null(e.Expected);
    }

    private static CloudPriceMetric Metric(string id, string unit, decimal price) => new()
    {
        MetricId = id, Unit = unit, UnitPrice = price, Currency = "USD", EffectiveAt = Now, SourceUrl = new Uri("https://exemplo.invalid/"), VerifiedAt = Now,
    };

    private static readonly CloudEndpoint SecondsEndpoint = new() { Id = "e", ProviderId = "p", ModelId = "m", Operation = "o", Path = "/x", BillingUnit = "segundo de vídeo" };

    [Fact]
    public void Com_e_sem_audio_e_resolucao_desconhecida_escolhe_pelo_pedido_e_na_duvida_a_mais_cara()
    {
        CloudPriceMetric[] metrics =
        [
            Metric("second-720p-audio-on", "segundo de vídeo 720p (com áudio)", 0.10m), Metric("second-720p-audio-off", "segundo de vídeo 720p (sem áudio)", 0.05m),
            Metric("second-1080p-audio-on", "segundo de vídeo 1080p (com áudio)", 0.20m), Metric("second-1080p-audio-off", "segundo de vídeo 1080p (sem áudio)", 0.10m),
        ];
        decimal? Expected(params (string, string)[] v) => CloudCostCalculator.EstimateFor(SecondsEndpoint, metrics, Values(v), Now).Expected;

        Assert.Equal(1.0m, Expected([("duration", "10"), ("resolution", "720p")]));                               // padrão: com áudio
        Assert.Equal(0.5m, Expected([("duration", "10"), ("resolution", "720p"), ("generate_audio", "false")]));
        Assert.Equal(2.0m, Expected([("duration", "10"), ("resolution", "1080p")]));
        Assert.Equal(2.0m, Expected([("duration", "10")]));                                                        // sem resolução: a mais cara
    }

    [Fact]
    public void Adicionais_como_HDR_e_entrada_em_cache_nao_viram_o_preco_base_nem_o_a_partir_de()
    {
        CloudPriceMetric[] metrics =
        [
            Metric("second-hdr-4k", "adicional por segundo com HDR (4K)", 0.078m), Metric("text-cached-input-mtok", "milhão de tokens de texto (entrada em cache)", 0.1m),
            Metric("second-720p", "segundo de vídeo 720p", 0.157m), Metric("second-1080p", "segundo de vídeo 1080p", 0.235m),
        ];
        Assert.Equal("second-720p", CloudCostCalculator.DisplayMetric(metrics)!.MetricId);
        Assert.Equal(0.235m * 4, CloudCostCalculator.EstimateFor(SecondsEndpoint, metrics, Values(("duration", "4"), ("resolution", "1080p")), Now).Expected);
    }

    [Fact]
    public void Catalogo_de_teste_continua_estimando_como_antes()
    {
        var access = new CentralDeIaFonteDeTeste();
        var video = access.Catalog.Endpoints.First(e => e.Id == "ep-video-alfa");
        var metrics = access.Catalog.PricingProfiles.Single(p => p.Id == "preco-video-alfa").Metrics;
        var e = CloudCostCalculator.EstimateFor(video, metrics, Values(("duracao", "10")), Now);
        Assert.Equal(0.8m, e.Expected); // 10 s × US$ 0,08
    }

    [Theory]
    [InlineData("video", "image-to-video,text-to-video", "image/png", "image-to-video")]
    [InlineData("none", "image-to-video,text-to-video", "", "text-to-video")]
    [InlineData("video", "text-to-video", "image/png", "text-to-video")]        // referência numa endpoint só de texto
    [InlineData("clip", "video-to-video,image-to-video,text-to-video", "video/mp4", "video-to-video")]
    public void Capacidade_registrada_depende_dos_arquivos_anexados(string _, string capabilities, string mime, string expected)
    {
        var files = mime.Length == 0 ? [] : new[] { new AiInputAsset("p", "a", mime, 1, () => new MemoryStream()) };
        Assert.Equal(expected, CentralDeIaServico.ChooseCapability(capabilities.Split(','), files));
        Assert.Equal(CloudCapabilities.TextGeneration, CentralDeIaServico.ChooseCapability([], []));
    }

    [Fact]
    public void Unidades_do_catalogo_nao_repetem_o_por()
    {
        // As telas escrevem "Por {unidade}" e "{preço} por {unidade}": uma unidade "por segundo" sairia "Por por segundo".
        Assert.DoesNotContain(Catalog.PricingProfiles.SelectMany(p => p.Metrics), m => m.Unit.StartsWith("por ", StringComparison.OrdinalIgnoreCase));
    }
}
