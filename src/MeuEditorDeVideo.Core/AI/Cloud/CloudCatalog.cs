// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Core.AI.Cloud;

// Catálogo da IA na nuvem: dados declarativos (nunca código) sobre fabricantes, modelos, provedores de acesso e endpoints.
// É separado de resources/ai-models/modelos.json, que descreve só os modelos LOCAIS instaláveis.
// Ids são texto (ver CloudIdRules): acrescentar fabricante, modelo, provedor ou endpoint não muda o núcleo.

/// <summary>Regras dos identificadores do catálogo (provedor, fabricante, modelo, endpoint, capacidade...).</summary>
public static class CloudIdRules
{
    /// <summary>Minúsculas, dígitos, ponto, hífen e sublinhado; começa por letra ou dígito; até 64 caracteres.</summary>
    public static bool IsValid(string? id)
    {
        if (string.IsNullOrEmpty(id) || id.Length > 64) return false;
        if (!char.IsAsciiLetterLower(id[0]) && !char.IsAsciiDigit(id[0])) return false;
        foreach (var c in id)
            if (!char.IsAsciiLetterLower(c) && !char.IsAsciiDigit(c) && c is not ('.' or '-' or '_')) return false;
        return true;
    }
}

/// <summary>Disponibilidade de um modelo, acesso ou capacidade (avaliada por provedor, modelo, endpoint e configuração).</summary>
public enum CloudAvailability
{
    Available,
    Unavailable,
    UnderEvaluation,
    Discontinued,
    TemporarilyUnavailable,
    NotSupported,
}

/// <summary>Como o endpoint se autentica. O segredo vem do cofre do sistema, nunca do catálogo.</summary>
public enum CloudAuthType
{
    BearerToken,
    ApiKeyHeader,
    QueryApiKey,
}

/// <summary>Como a operação é executada no provedor.</summary>
public enum CloudExecutionPolicy
{
    /// <summary>A resposta já traz o resultado.</summary>
    Synchronous,

    /// <summary>Cria uma tarefa e consulta (polling) até concluir.</summary>
    AsyncPolling,

    /// <summary>Cria uma tarefa e o provedor avisa por callback (o aplicativo também consulta quando possível).</summary>
    AsyncCallback,
}

/// <summary>Tipo de acesso ao modelo.</summary>
public enum CloudAccessType
{
    /// <summary>API do próprio fabricante.</summary>
    OfficialApi,

    /// <summary>Plataforma que distribui modelos de vários fabricantes (ex.: agregadores).</summary>
    Aggregator,
}

/// <summary>Empresa que desenvolveu o modelo (ex.: OpenAI, Anthropic, Kling, ByteDance, ElevenLabs).</summary>
public sealed record CloudManufacturer
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public Uri? Website { get; init; }
}

/// <summary>Plataforma usada para acessar e executar modelos. O endereço de rede NÃO vem do catálogo (fica no adaptador).</summary>
public sealed record CloudProvider
{
    public required string Id { get; init; }
    public required string Name { get; init; }

    /// <summary>O provedor cobra por API própria, separada de assinaturas de produtos de consumo.</summary>
    public bool RequiresApiBilling { get; init; } = true;

    public Uri? DocumentationUrl { get; init; }
    public Uri? PrivacyUrl { get; init; }
    public Uri? TermsUrl { get; init; }
}

/// <summary>Produto de IA de um fabricante. Aparece uma única vez no catálogo, mesmo com vários provedores de acesso.</summary>
public sealed record CloudModel
{
    public required string Id { get; init; }
    public required string ManufacturerId { get; init; }
    public required string Name { get; init; }
    public string? Version { get; init; }
    public IReadOnlyList<string> Categories { get; init; } = [];
    public string? Description { get; init; }
}

/// <summary>Associação de um modelo a um provedor de acesso: cada uma tem preço, parâmetros e limites próprios.</summary>
public sealed record CloudModelAccess
{
    public required string Id { get; init; }
    public required string ModelId { get; init; }
    public required string ProviderId { get; init; }

    /// <summary>Identificador técnico do modelo no provedor.</summary>
    public required string ProviderModelId { get; init; }

    public string? ProviderVersion { get; init; }
    public CloudAccessType AccessType { get; init; } = CloudAccessType.Aggregator;
    public string? Region { get; init; }

    /// <summary>
    /// Regiões do provedor em que este acesso existe (ids de <see cref="ProviderRegion"/>, como <c>sg</c> ou <c>bj</c>). Vazio = o provedor não
    /// separa recursos por região. Em provedores regionais (como o Alibaba Model Studio) o modelo só pode ser usado com a chave, o
    /// Workspace e o endereço da MESMA região.
    /// </summary>
    public IReadOnlyList<string> Regions { get; init; } = [];

    /// <summary>Endpoints (ids) pelos quais o modelo é usado neste acesso.</summary>
    public IReadOnlyList<string> EndpointIds { get; init; } = [];

    public string? PricingProfileId { get; init; }
    public CloudAvailability Availability { get; init; } = CloudAvailability.UnderEvaluation;
    public DateTimeOffset? LastAvailabilityCheck { get; init; }
    public Uri? DocumentationUrl { get; init; }
    public bool IsEnabled { get; init; } = true;
}

/// <summary>Capacidade de um endpoint. Só pode estar <see cref="CloudAvailability.Available"/> com endpoint validado.</summary>
public sealed record CloudEndpointCapability
{
    /// <summary>Código da capacidade (ver <see cref="CloudCapabilities"/>).</summary>
    public required string CapabilityId { get; init; }

    public CloudAvailability Availability { get; init; } = CloudAvailability.UnderEvaluation;
}

/// <summary>Operação de um provedor para um modelo. O caminho é RELATIVO: o host é fixo no adaptador.</summary>
public sealed record CloudEndpoint
{
    public required string Id { get; init; }
    public required string ProviderId { get; init; }
    public string? ModelId { get; init; }
    public string? ApiVersion { get; init; }
    public required string Operation { get; init; }
    public string HttpMethod { get; init; } = "POST";

    /// <summary>Caminho relativo ao host do adaptador (começa por <c>/</c>; sem esquema, host nem <c>..</c>).</summary>
    public required string Path { get; init; }

    public CloudAuthType Auth { get; init; } = CloudAuthType.BearerToken;
    public string InputFormat { get; init; } = "application/json";
    public string OutputFormat { get; init; } = "application/json";
    public CloudExecutionPolicy Execution { get; init; } = CloudExecutionPolicy.AsyncPolling;
    public bool SupportsCancel { get; init; }
    public bool SupportsCallbacks { get; init; }
    public bool SupportsTaskQuery { get; init; }

    /// <summary>Unidade de cobrança real do endpoint (segundo, imagem, token, caractere, crédito, job...).</summary>
    public string? BillingUnit { get; init; }

    public IReadOnlyList<CloudEndpointCapability> Capabilities { get; init; } = [];
    public IReadOnlyList<CloudEndpointParameter> Parameters { get; init; } = [];
    public IReadOnlyList<CloudEndpointConstraint> Constraints { get; init; } = [];

    /// <summary>Quando o endpoint foi validado contra a documentação oficial e a conta/API. Sem isso, nada é habilitado.</summary>
    public DateTimeOffset? ValidatedAt { get; init; }

    public CloudAvailability Status { get; init; } = CloudAvailability.UnderEvaluation;
    public Uri? DocumentationUrl { get; init; }
}

/// <summary>Tipo de valor de um parâmetro de endpoint.</summary>
public enum CloudParameterType
{
    Text,
    Integer,
    Number,
    Boolean,
    Choice,

    /// <summary>Referência a um arquivo/trecho do projeto (imagem, vídeo, áudio) enviado ao provedor após consentimento.</summary>
    Asset,
}

/// <summary>Parâmetro tipado de um endpoint. A interface monta o formulário a partir destes descritores.</summary>
public sealed record CloudEndpointParameter
{
    public required string Name { get; init; }
    public required CloudParameterType Type { get; init; }
    public bool Required { get; init; }
    public decimal? Min { get; init; }
    public decimal? Max { get; init; }

    /// <summary>Texto: tamanho máximo.</summary>
    public int? MaxLength { get; init; }

    /// <summary>Valores aceitos de um parâmetro <see cref="CloudParameterType.Choice"/>.</summary>
    public IReadOnlyList<string> Choices { get; init; } = [];

    /// <summary>Tipos de mídia aceitos de um <see cref="CloudParameterType.Asset"/> (<c>image</c>, <c>video</c>, <c>audio</c>).</summary>
    public IReadOnlyList<string> AssetKinds { get; init; } = [];

    /// <summary>
    /// Asset: tipos de arquivo (MIME, como <c>image/png</c>) que o adaptador do provedor realmente envia neste campo. Vazio = qualquer
    /// tipo de <see cref="AssetKinds"/>. O seletor e a conferência do aplicativo usam esta lista, para o usuário não escolher (nem
    /// consentir com) um arquivo que o provedor recusaria depois.
    /// </summary>
    public IReadOnlyList<string> MediaTypes { get; init; } = [];

    /// <summary>
    /// Asset: quantos arquivos o campo aceita (1 = um só; listas como imagens de referência têm um número maior). O valor de um
    /// campo de arquivo no formulário guarda um caminho por linha.
    /// </summary>
    public int MaxItems { get; init; } = 1;

    public string? Default { get; init; }

    /// <summary>Ajuda em linguagem comum: o que o campo significa e que valores fazem sentido. Aparece ao lado do campo, no botão "?".</summary>
    public string? Help { get; init; }
}

/// <summary>Tipo de restrição entre parâmetros.</summary>
public enum CloudConstraintKind
{
    /// <summary>No máximo um dos parâmetros pode ser informado.</summary>
    MutuallyExclusive,

    /// <summary>Se um for informado, todos precisam ser.</summary>
    RequiresTogether,

    /// <summary>Pelo menos um dos parâmetros precisa ser informado.</summary>
    RequiresAny,
}

/// <summary>Restrição de combinação entre parâmetros de um endpoint.</summary>
public sealed record CloudEndpointConstraint
{
    public required CloudConstraintKind Kind { get; init; }
    public required IReadOnlyList<string> Parameters { get; init; }
    public string? Message { get; init; }
}

/// <summary>Métrica de preço com unidade real, fonte e data. Nunca se comparam métricas de unidades diferentes.</summary>
public sealed record CloudPriceMetric
{
    public required string MetricId { get; init; }
    public required string Unit { get; init; }
    public required decimal UnitPrice { get; init; }
    public required string Currency { get; init; }
    public string? Conditions { get; init; }
    public required DateTimeOffset EffectiveAt { get; init; }
    public required Uri SourceUrl { get; init; }
    public required DateTimeOffset VerifiedAt { get; init; }
}

/// <summary>Conjunto de métricas de preço de um acesso.</summary>
public sealed record CloudPricingProfile
{
    public required string Id { get; init; }
    public IReadOnlyList<CloudPriceMetric> Metrics { get; init; } = [];
}

/// <summary>Raiz do catálogo remoto (arquivo JSON versionado, validado por <see cref="CloudCatalogValidator"/>).</summary>
public sealed record CloudCatalog
{
    /// <summary>Versão do formato do arquivo (não do conteúdo).</summary>
    public required int SchemaVersion { get; init; }

    /// <summary>Versão do conteúdo; cresce a cada publicação (o aplicativo recusa versão anterior à que já tem).</summary>
    public required long Version { get; init; }

    public required DateTimeOffset UpdatedAt { get; init; }
    public DateTimeOffset? ValidUntil { get; init; }

    /// <summary>Reservado para assinatura digital (não usado na primeira versão do catálogo).</summary>
    public string? Assinatura { get; init; }

    public IReadOnlyList<CloudManufacturer> Manufacturers { get; init; } = [];
    public IReadOnlyList<CloudProvider> Providers { get; init; } = [];
    public IReadOnlyList<CloudModel> Models { get; init; } = [];
    public IReadOnlyList<CloudModelAccess> Accesses { get; init; } = [];
    public IReadOnlyList<CloudEndpoint> Endpoints { get; init; } = [];
    public IReadOnlyList<CloudPricingProfile> PricingProfiles { get; init; } = [];
}

/// <summary>Códigos conhecidos de capacidade. O conjunto é aberto: o catálogo pode trazer outros códigos válidos.</summary>
public static class CloudCapabilities
{
    public const string TextGeneration = "text-generation";
    public const string ImageAnalysis = "image-analysis";
    public const string VideoAnalysis = "video-analysis";
    public const string TextToImage = "text-to-image";
    public const string ImageToImage = "image-to-image";
    public const string Inpainting = "inpainting";
    public const string Outpainting = "outpainting";
    public const string BackgroundRemoval = "background-removal";
    public const string TextToVideo = "text-to-video";
    public const string ImageToVideo = "image-to-video";
    public const string VideoToVideo = "video-to-video";
    public const string VideoEditing = "video-editing";
    public const string OmniReference = "omni-reference";
    public const string Keyframes = "keyframes";
    public const string MotionControl = "motion-control";
    public const string AvatarGeneration = "avatar-generation";
    public const string LipSync = "lip-sync";
    public const string SpeechToText = "speech-to-text";
    public const string TextToSpeech = "text-to-speech";
    public const string MusicGeneration = "music-generation";
    public const string SoundEffects = "sound-effects";
    public const string Upscale = "upscale";
    public const string VoiceConversion = "voice-conversion";
    public const string AudioIsolation = "audio-isolation";
    public const string VideoTranslation = "video-translation";
    public const string Storyboard = "storyboard";
    public const string PromptGeneration = "prompt-generation";
}
