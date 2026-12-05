// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.CloudAIEngine;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.AI;

public class CloudCatalogTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 5, 12, 0, 0, TimeSpan.Zero);
    private static readonly Uri Doc = new("https://exemplo.test/docs");

    /// <summary>Catálogo de teste (dados fictícios): um modelo oferecido por dois provedores.</summary>
    private static CloudCatalog Valid() => new()
    {
        SchemaVersion = CloudCatalogValidator.SupportedSchemaVersion,
        Version = 1,
        UpdatedAt = Now,
        Manufacturers = [new CloudManufacturer { Id = "fab-a", Name = "Fabricante A" }],
        Providers =
        [
            new CloudProvider { Id = "prov-1", Name = "Provedor 1" },
            new CloudProvider { Id = "prov-2", Name = "Provedor 2" },
        ],
        Models = [new CloudModel { Id = "modelo-x", ManufacturerId = "fab-a", Name = "Modelo X", Version = "2.0" }],
        PricingProfiles =
        [
            new CloudPricingProfile
            {
                Id = "preco-1",
                Metrics = [new CloudPriceMetric { MetricId = "video-segundo", Unit = "segundo", UnitPrice = 0.08m, Currency = "USD", EffectiveAt = Now, SourceUrl = Doc, VerifiedAt = Now }],
            },
        ],
        Endpoints =
        [
            Endpoint("ep-1", "prov-1"),
            Endpoint("ep-2", "prov-2"),
        ],
        Accesses =
        [
            Access("ac-1", "prov-1", "ep-1"),
            Access("ac-2", "prov-2", "ep-2"),
        ],
    };

    private static CloudEndpoint Endpoint(string id, string provider) => new()
    {
        Id = id,
        ProviderId = provider,
        ModelId = "modelo-x",
        Operation = "text-to-video",
        Path = "/v1/tarefas",
        ValidatedAt = Now,
        Status = CloudAvailability.Available,
        Capabilities = [new CloudEndpointCapability { CapabilityId = CloudCapabilities.TextToVideo, Availability = CloudAvailability.Available }],
        Parameters =
        [
            new CloudEndpointParameter { Name = "prompt", Type = CloudParameterType.Text, Required = true, MaxLength = 100 },
            new CloudEndpointParameter { Name = "duracao", Type = CloudParameterType.Integer, Min = 1, Max = 10 },
            new CloudEndpointParameter { Name = "resolucao", Type = CloudParameterType.Choice, Choices = ["720p", "1080p"] },
            new CloudEndpointParameter { Name = "imagem", Type = CloudParameterType.Asset, AssetKinds = ["image"] },
            new CloudEndpointParameter { Name = "quadro-inicial", Type = CloudParameterType.Asset, AssetKinds = ["image"] },
        ],
        Constraints = [new CloudEndpointConstraint { Kind = CloudConstraintKind.MutuallyExclusive, Parameters = ["imagem", "quadro-inicial"] }],
    };

    private static CloudModelAccess Access(string id, string provider, string endpoint) => new()
    {
        Id = id,
        ModelId = "modelo-x",
        ProviderId = provider,
        ProviderModelId = "x-2",
        EndpointIds = [endpoint],
        PricingProfileId = "preco-1",
        Availability = CloudAvailability.Available,
    };

    [Fact]
    public void Catalogo_valido_nao_tem_problemas() => Assert.Empty(CloudCatalogValidator.Validate(Valid(), Now));

    [Fact]
    public void Modelo_com_varios_provedores_tem_um_unico_registro_e_dois_acessos()
    {
        var catalog = Valid();
        Assert.Single(catalog.Models);
        Assert.Equal(2, catalog.Accesses.Count(a => a.ModelId == "modelo-x"));
    }

    [Theory]
    [InlineData("https://outro-host.test/v1")]
    [InlineData("//outro-host.test/v1")]
    [InlineData("/v1/../admin")]
    [InlineData("v1/tarefas")]
    [InlineData("/v1\\tarefas")]
    [InlineData("/v1/tarefas?chave=1")]
    [InlineData("")]
    public void Caminho_de_endpoint_que_poderia_mudar_o_destino_e_recusado(string path)
    {
        var catalog = Valid() with { Endpoints = [Endpoint("ep-1", "prov-1") with { Path = path }, Endpoint("ep-2", "prov-2")] };
        Assert.Contains(CloudCatalogValidator.Validate(catalog, Now), e => e.Contains("caminho inválido"));
    }

    [Fact]
    public void Link_sem_https_e_recusado()
    {
        var catalog = Valid() with { Providers = [new CloudProvider { Id = "prov-1", Name = "P", DocumentationUrl = new Uri("http://exemplo.test") }, new CloudProvider { Id = "prov-2", Name = "P2" }] };
        Assert.Contains(CloudCatalogValidator.Validate(catalog, Now), e => e.Contains("HTTPS"));
    }

    [Fact]
    public void Capacidade_disponivel_sem_endpoint_validado_e_recusada()
    {
        var catalog = Valid() with { Endpoints = [Endpoint("ep-1", "prov-1") with { ValidatedAt = null }, Endpoint("ep-2", "prov-2")] };
        var errors = CloudCatalogValidator.Validate(catalog, Now);
        Assert.Contains(errors, e => e.Contains("sem estar validado"));
        Assert.Contains(errors, e => e.Contains("sem nenhum endpoint validado"));
    }

    [Fact]
    public void Referencias_inexistentes_e_ids_repetidos_ou_invalidos_sao_recusados()
    {
        var catalog = Valid() with
        {
            Models = [new CloudModel { Id = "modelo-x", ManufacturerId = "nao-existe", Name = "X" }, new CloudModel { Id = "modelo-x", ManufacturerId = "fab-a", Name = "Y" }],
            Providers = [new CloudProvider { Id = "Prov 1", Name = "P" }, new CloudProvider { Id = "prov-2", Name = "P2" }],
        };
        var errors = CloudCatalogValidator.Validate(catalog, Now);
        Assert.Contains(errors, e => e.Contains("fabricante inexistente"));
        Assert.Contains(errors, e => e.Contains("repetido"));
        Assert.Contains(errors, e => e.Contains("inválido"));
    }

    [Fact]
    public void Catalogo_vencido_ou_de_formato_desconhecido_e_recusado()
    {
        Assert.Contains(CloudCatalogValidator.Validate(Valid() with { ValidUntil = Now.AddDays(-1) }, Now), e => e.Contains("vencido"));
        Assert.Contains(CloudCatalogValidator.Validate(Valid() with { SchemaVersion = 99 }, Now), e => e.Contains("não é suportado"));
    }

    [Fact]
    public void Preco_com_moeda_ou_valor_invalido_e_recusado()
    {
        var bad = new CloudPricingProfile { Id = "preco-1", Metrics = [new CloudPriceMetric { MetricId = "m", Unit = "", UnitPrice = -1, Currency = "dolar", EffectiveAt = Now, SourceUrl = Doc, VerifiedAt = Now }] };
        var errors = CloudCatalogValidator.Validate(Valid() with { PricingProfiles = [bad] }, Now);
        Assert.Contains(errors, e => e.Contains("negativo"));
        Assert.Contains(errors, e => e.Contains("sem unidade"));
        Assert.Contains(errors, e => e.Contains("Moeda"));
    }

    [Fact]
    public void Formulario_valido_passa_e_valores_fora_do_endpoint_sao_recusados()
    {
        var ep = Endpoint("ep-1", "prov-1");
        Assert.Empty(CloudEndpointValidator.Validate(ep, new Dictionary<string, string> { ["prompt"] = "um gato", ["duracao"] = "5", ["resolucao"] = "1080p" }));

        var errors = CloudEndpointValidator.Validate(ep, new Dictionary<string, string>
        {
            ["duracao"] = "30", ["resolucao"] = "4k", ["inexistente"] = "1",
        });
        Assert.Contains(errors, e => e.Contains("'prompt' é obrigatório"));
        Assert.Contains(errors, e => e.Contains("maior que 10"));
        Assert.Contains(errors, e => e.Contains("não aceita o valor '4k'"));
        Assert.Contains(errors, e => e.Contains("'inexistente' não existe"));
    }

    [Fact]
    public void Restricoes_de_combinacao_sao_aplicadas()
    {
        var ep = Endpoint("ep-1", "prov-1");
        var errors = CloudEndpointValidator.Validate(ep, new Dictionary<string, string> { ["prompt"] = "x", ["imagem"] = "a1", ["quadro-inicial"] = "a2" });
        Assert.Single(errors);
    }

    [Fact]
    public void Numeros_usam_cultura_neutra()
    {
        var ep = Endpoint("ep-1", "prov-1") with { Parameters = [new CloudEndpointParameter { Name = "fps", Type = CloudParameterType.Number, Min = 1, Max = 60 }] };
        Assert.Empty(CloudEndpointValidator.Validate(ep, new Dictionary<string, string> { ["fps"] = "24.5" }));
        Assert.NotEmpty(CloudEndpointValidator.Validate(ep, new Dictionary<string, string> { ["fps"] = "24,5x" }));
    }

    [Theory]
    [InlineData("kie-ai", true)]
    [InlineData("gpt.image_2", true)]
    [InlineData("Kie", false)]
    [InlineData("-kie", false)]
    [InlineData("", false)]
    public void Regra_dos_identificadores(string id, bool valid) => Assert.Equal(valid, CloudIdRules.IsValid(id));

    [Fact]
    public void Registro_de_provedores_recusa_ids_repetidos_e_devolve_nulo_para_desconhecido()
    {
        var registry = new CloudProviderRegistry([new FakeProvider("prov-1")]);
        Assert.NotNull(registry.Find("prov-1"));
        Assert.Null(registry.Find("prov-9"));
        Assert.Throws<ArgumentException>(() => new CloudProviderRegistry([new FakeProvider("prov-1"), new FakeProvider("prov-1")]));
    }

    private sealed class FakeProvider(string id) : ICloudAiProvider
    {
        public string ProviderId => id;
        public string Host => "api.exemplo.test";
        public Task<ProviderConnection> ValidateConnectionAsync(CancellationToken ct) => throw new NotSupportedException();
        public Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken ct) => throw new NotSupportedException();
        public Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken ct) => throw new NotSupportedException();
        public Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken ct) => throw new NotSupportedException();
        public Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken ct) => throw new NotSupportedException();
    }
}
