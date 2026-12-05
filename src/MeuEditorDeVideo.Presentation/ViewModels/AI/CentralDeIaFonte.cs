// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>
/// De onde a Central de IA lê o catálogo e os adaptadores de provedor. Na fase 3 é a fonte de teste (dados fictícios,
/// provedor falso, nenhuma rede); a fase 4 troca por catálogo-base embutido + <c>CloudAIEngine</c>.
/// </summary>
public interface ICentralDeIaFonte
{
    CloudCatalog Catalog { get; }

    ICloudProviderRegistry Providers { get; }

    /// <summary>Verdadeiro quando os dados são de teste (a tela avisa que preços e modelos são fictícios).</summary>
    bool IsTestData { get; }
}

/// <summary>Fonte real: catálogo em uso (base embutido, cache ou atualização validada) e os adaptadores de provedor do CloudAIEngine.</summary>
public sealed class CentralDeIaFonteReal(CloudAIEngine.Catalog.ICloudCatalogService catalog, ICloudProviderRegistry providers) : ICentralDeIaFonte
{
    public CloudCatalog Catalog => catalog.Current;

    public ICloudProviderRegistry Providers => providers;

    public bool IsTestData => false;
}

/// <summary>Fonte de teste: catálogo fictício embutido e provedor falso em memória. Nunca abre conexão de rede.</summary>
public sealed class CentralDeIaFonteDeTeste : ICentralDeIaFonte
{
    public CentralDeIaFonteDeTeste()
    {
        Catalog = CatalogoDeTeste.Create();
        FakeProvider = new FakeCloudAiProvider("prov-alfa");
        Providers = new FakeProviderRegistry([FakeProvider, new FakeCloudAiProvider("prov-beta")]);
    }

    public CloudCatalog Catalog { get; }

    public ICloudProviderRegistry Providers { get; }

    public FakeCloudAiProvider FakeProvider { get; }

    public bool IsTestData => true;
}

/// <summary>Registro com os adaptadores falsos (o provedor <c>prov-gama</c> não tem adaptador: aparece "aguardando validação").</summary>
public sealed class FakeProviderRegistry(IEnumerable<ICloudAiProvider> providers) : ICloudProviderRegistry
{
    private readonly Dictionary<string, ICloudAiProvider> _providers = providers.ToDictionary(p => p.ProviderId, StringComparer.Ordinal);

    public IReadOnlyList<string> ProviderIds => [.. _providers.Keys];

    public ICloudAiProvider? Find(string providerId) => _providers.GetValueOrDefault(providerId);
}

/// <summary>
/// Provedor falso para desenvolver e testar sem pagar API: guarda as tarefas em memória e conclui na segunda consulta.
/// <see cref="Offline"/> simula a falta de internet.
/// </summary>
public sealed class FakeCloudAiProvider(string providerId) : ICloudAiProvider
{
    private readonly Dictionary<string, int> _polls = [];
    private int _counter;

    public string ProviderId { get; } = providerId;

    /// <summary>Host de destino mostrado no consentimento. <c>.invalid</c> nunca resolve: reforça que nada sai do computador.</summary>
    public string Host => $"{ProviderId}.exemplo.invalid";

    public bool Offline { get; set; }

    public int Submissions { get; private set; }

    /// <summary>Último pedido aceito: os testes conferem o que seria enviado (parâmetros e arquivos).</summary>
    public AiJobRequest? LastRequest { get; private set; }

    public Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Offline
            ? new ProviderConnection(ProviderId, ProviderConnectionStatus.Unavailable, ErrorCode: "offline", SafeErrorMessage: "Sem conexão com a internet.")
            : new ProviderConnection(ProviderId, ProviderConnectionStatus.Connected, DateTimeOffset.Now, "Conta de teste"));

    public Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken)
    {
        if (Offline) return Task.FromResult(new ProviderSubmitResult(false, null, "offline"));
        Submissions++;
        LastRequest = request;
        var id = $"fake-{ProviderId}-{++_counter}";
        _polls[id] = 0;
        return Task.FromResult(new ProviderSubmitResult(true, id));
    }

    public Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        if (Offline) return Task.FromResult(new ProviderJobSnapshot(AiJobStatus.Unknown, null, null, "offline"));
        var polls = _polls.GetValueOrDefault(providerTaskId) + 1;
        _polls[providerTaskId] = polls;
        return Task.FromResult(polls < 2
            ? new ProviderJobSnapshot(AiJobStatus.Running, 0.5, null, null)
            : new ProviderJobSnapshot(AiJobStatus.Completed, 1, 0.1m, null));
    }

    public Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    public Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken) =>
        throw new NotSupportedException("O provedor falso não gera arquivos.");
}

/// <summary>
/// Catálogo FICTÍCIO usado só para desenvolver a interface. Nomes, preços e capacidades são inventados e não representam
/// nenhum provedor real; o catálogo de produto é outro (fase 4).
/// </summary>
public static class CatalogoDeTeste
{
    private static readonly DateTimeOffset Date = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly Uri Docs = new("https://exemplo.invalid/docs");

    public static CloudCatalog Create() => new()
    {
        SchemaVersion = CloudCatalogValidator.SupportedSchemaVersion,
        Version = 1,
        UpdatedAt = Date,
        Manufacturers =
        [
            new CloudManufacturer { Id = "fab-exemplo", Name = "Fabricante Exemplo" },
            new CloudManufacturer { Id = "fab-teste", Name = "Estúdio de Teste" },
        ],
        Providers =
        [
            new CloudProvider { Id = "prov-alfa", Name = "Provedor Alfa (fictício)", PrivacyUrl = new Uri("https://exemplo.invalid/privacidade"), TermsUrl = new Uri("https://exemplo.invalid/termos") },
            new CloudProvider { Id = "prov-beta", Name = "Provedor Beta (fictício)", PrivacyUrl = new Uri("https://exemplo.invalid/privacidade") },
            new CloudProvider { Id = "prov-gama", Name = "Provedor Gama (fictício)" },
        ],
        Models =
        [
            new CloudModel { Id = "modelo-video", ManufacturerId = "fab-exemplo", Name = "Vídeo Exemplo 1", Categories = ["Vídeo"], Description = "Geração de vídeo curto a partir de texto ou imagem (fictício)." },
            new CloudModel { Id = "modelo-imagem", ManufacturerId = "fab-teste", Name = "Imagem Teste 2", Categories = ["Imagem"], Description = "Geração de imagens a partir de texto (fictício)." },
            new CloudModel { Id = "modelo-texto", ManufacturerId = "fab-exemplo", Name = "Texto Exemplo", Categories = ["Texto / Roteiro", "Análise"], Description = "Roteiros e análise de texto (fictício)." },
            new CloudModel { Id = "modelo-voz", ManufacturerId = "fab-teste", Name = "Voz Teste", Categories = ["Áudio / Voz"], Description = "Narração a partir de texto (fictício)." },
        ],
        Accesses =
        [
            Access("acc-video-alfa", "modelo-video", "prov-alfa", "video-1", "ep-video-alfa", "preco-video-alfa", CloudAvailability.Available),
            Access("acc-video-beta", "modelo-video", "prov-beta", "v1", "ep-video-beta", "preco-video-beta", CloudAvailability.Available),
            Access("acc-video-gama", "modelo-video", "prov-gama", "video", "ep-video-gama", "preco-video-gama", CloudAvailability.UnderEvaluation),
            Access("acc-imagem-alfa", "modelo-imagem", "prov-alfa", "img-2", "ep-imagem-alfa", "preco-imagem-alfa", CloudAvailability.Available),
            Access("acc-imagem-beta", "modelo-imagem", "prov-beta", "img2", "ep-imagem-beta", "preco-imagem-beta", CloudAvailability.Available),
            Access("acc-texto-beta", "modelo-texto", "prov-beta", "txt", "ep-texto-beta", "preco-texto-beta", CloudAvailability.Available),
            Access("acc-voz-alfa", "modelo-voz", "prov-alfa", "voz", "ep-voz-alfa", "preco-voz-alfa", CloudAvailability.Available),
        ],
        Endpoints =
        [
            Video("ep-video-alfa", "prov-alfa", 10),
            Video("ep-video-beta", "prov-beta", 8),
            new CloudEndpoint
            {
                Id = "ep-video-gama", ProviderId = "prov-gama", ModelId = "modelo-video", Operation = "gerar-video", Path = "/v1/video",
                Status = CloudAvailability.UnderEvaluation, BillingUnit = "job",
                Capabilities = [new CloudEndpointCapability { CapabilityId = CloudCapabilities.TextToVideo, Availability = CloudAvailability.UnderEvaluation }],
            },
            Image("ep-imagem-alfa", "prov-alfa"),
            Image("ep-imagem-beta", "prov-beta"),
            new CloudEndpoint
            {
                Id = "ep-texto-beta", ProviderId = "prov-beta", ModelId = "modelo-texto", Operation = "gerar-texto", Path = "/v1/texto",
                Execution = CloudExecutionPolicy.Synchronous, BillingUnit = "1k-tokens", ValidatedAt = Date, Status = CloudAvailability.Available, DocumentationUrl = Docs,
                Capabilities =
                [
                    new CloudEndpointCapability { CapabilityId = CloudCapabilities.TextGeneration, Availability = CloudAvailability.Available },
                    new CloudEndpointCapability { CapabilityId = CloudCapabilities.PromptGeneration, Availability = CloudAvailability.Available },
                ],
                Parameters =
                [
                    new CloudEndpointParameter { Name = "prompt", Type = CloudParameterType.Text, Required = true, MaxLength = 4000 },
                    new CloudEndpointParameter { Name = "tom", Type = CloudParameterType.Choice, Choices = ["neutro", "formal", "divertido"], Default = "neutro" },
                ],
            },
            new CloudEndpoint
            {
                Id = "ep-voz-alfa", ProviderId = "prov-alfa", ModelId = "modelo-voz", Operation = "gerar-voz", Path = "/v1/voz",
                BillingUnit = "1k-characters", ValidatedAt = Date, Status = CloudAvailability.Available, DocumentationUrl = Docs,
                Capabilities = [new CloudEndpointCapability { CapabilityId = CloudCapabilities.TextToSpeech, Availability = CloudAvailability.Available }],
                Parameters =
                [
                    new CloudEndpointParameter { Name = "texto", Type = CloudParameterType.Text, Required = true, MaxLength = 2000 },
                    new CloudEndpointParameter { Name = "velocidade", Type = CloudParameterType.Number, Min = 0.5m, Max = 2m, Default = "1" },
                ],
            },
        ],
        PricingProfiles =
        [
            Pricing("preco-video-alfa", "second", 0.08m),
            Pricing("preco-video-beta", "second", 0.065m),
            Pricing("preco-video-gama", "job", 0.5m),
            Pricing("preco-imagem-alfa", "image", 0.04m),
            Pricing("preco-imagem-beta", "image", 0.035m),
            Pricing("preco-texto-beta", "1k-tokens", 0.002m),
            Pricing("preco-voz-alfa", "1k-characters", 0.015m),
        ],
    };

    private static CloudModelAccess Access(string id, string model, string provider, string providerModel, string endpoint, string pricing, CloudAvailability availability) => new()
    {
        Id = id, ModelId = model, ProviderId = provider, ProviderModelId = providerModel, EndpointIds = [endpoint], PricingProfileId = pricing,
        Availability = availability, LastAvailabilityCheck = Date,
    };

    private static CloudEndpoint Video(string id, string provider, int maxSeconds) => new()
    {
        Id = id, ProviderId = provider, ModelId = "modelo-video", Operation = "gerar-video", Path = "/v1/video", SupportsCancel = provider == "prov-beta", SupportsTaskQuery = true,
        BillingUnit = "second", ValidatedAt = Date, Status = CloudAvailability.Available, DocumentationUrl = Docs,
        Capabilities =
        [
            new CloudEndpointCapability { CapabilityId = CloudCapabilities.TextToVideo, Availability = CloudAvailability.Available },
            new CloudEndpointCapability { CapabilityId = CloudCapabilities.ImageToVideo, Availability = CloudAvailability.Available },
        ],
        Parameters =
        [
            new CloudEndpointParameter { Name = "prompt", Type = CloudParameterType.Text, MaxLength = 2000 },
            new CloudEndpointParameter { Name = "imagem", Type = CloudParameterType.Asset, AssetKinds = ["image"] },
            new CloudEndpointParameter { Name = "duracao", Type = CloudParameterType.Integer, Required = true, Min = 2, Max = maxSeconds, Default = "5" },
            new CloudEndpointParameter { Name = "resolucao", Type = CloudParameterType.Choice, Choices = ["720p", "1080p"], Default = "720p" },
            new CloudEndpointParameter { Name = "audio", Type = CloudParameterType.Boolean, Default = "false" },
        ],
        Constraints = [new CloudEndpointConstraint { Kind = CloudConstraintKind.RequiresAny, Parameters = ["prompt", "imagem"], Message = "Informe um texto ou uma imagem." }],
    };

    private static CloudEndpoint Image(string id, string provider) => new()
    {
        Id = id, ProviderId = provider, ModelId = "modelo-imagem", Operation = "gerar-imagem", Path = "/v1/imagem", Execution = CloudExecutionPolicy.Synchronous,
        BillingUnit = "image", ValidatedAt = Date, Status = CloudAvailability.Available, DocumentationUrl = Docs,
        Capabilities = [new CloudEndpointCapability { CapabilityId = CloudCapabilities.TextToImage, Availability = CloudAvailability.Available }],
        Parameters =
        [
            new CloudEndpointParameter { Name = "prompt", Type = CloudParameterType.Text, Required = true, MaxLength = 1000 },
            new CloudEndpointParameter { Name = "quantidade", Type = CloudParameterType.Integer, Min = 1, Max = 4, Default = "1" },
        ],
    };

    private static CloudPricingProfile Pricing(string id, string unit, decimal price) => new()
    {
        Id = id,
        Metrics =
        [
            new CloudPriceMetric { MetricId = "base", Unit = unit, UnitPrice = price, Currency = "USD", EffectiveAt = Date, SourceUrl = Docs, VerifiedAt = Date },
        ],
    };
}
