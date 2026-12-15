// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Core.AI.Cloud;

// Contratos de segurança, consentimento, jobs e provedores da IA na nuvem. Sem HTTP: as implementações de rede ficam
// no assembly MeuEditorDeVideo.CloudAIEngine; o cofre fica na Infrastructure.

/// <summary>Ambiente de execução de uma operação de IA.</summary>
public enum AiExecutionEnvironment
{
    Local,
    Cloud,
}

/// <summary>Estado da conexão com um provedor.</summary>
public enum ProviderConnectionStatus
{
    NotConfigured,
    Validating,
    Connected,
    InvalidCredential,
    Limited,
    Unavailable,
    Disabled,
}

/// <summary>Resultado do teste de conexão: só status e mensagens sanitizadas, nunca a chave.</summary>
public sealed record ProviderConnection(
    string ProviderId, ProviderConnectionStatus Status, DateTimeOffset? LastValidatedAt = null,
    string? AccountLabel = null, string? ErrorCode = null, string? SafeErrorMessage = null);

/// <summary>Identifica uma credencial no cofre: um provedor e uma conta/perfil.</summary>
public readonly record struct SecretKey(string ProviderId, string Account = "default");

/// <summary>
/// Cofre de credenciais do sistema (Windows Credential Manager, Linux Secret Service). Sem cofre disponível, a nuvem fica
/// indisponível: nunca se grava a chave em texto puro. Views e ViewModels não recebem a chave.
/// </summary>
public interface ISecretStore
{
    /// <summary>O cofre do sistema está acessível agora?</summary>
    bool IsAvailable { get; }

    /// <summary>Grava ou substitui a chave. Lança <see cref="InvalidOperationException"/> se o cofre estiver indisponível.</summary>
    void Save(SecretKey key, string secret);

    /// <summary>Lê a chave, ou <c>null</c> se não existir. Só os adaptadores de provedor devem chamar.</summary>
    string? Get(SecretKey key);

    bool Exists(SecretKey key);
    void Delete(SecretKey key);
}

/// <summary>Um item enviado ao provedor, listado no consentimento.</summary>
public sealed record AiInputDisclosure(string Description, string MediaType, long SizeBytes);

/// <summary>O que será transmitido, para onde e por quê, mostrado antes de qualquer envio.</summary>
public sealed record AiDataDisclosure
{
    public required string ProviderId { get; init; }
    public required string ProviderName { get; init; }
    public required string ModelName { get; init; }

    /// <summary>Host de destino, lido do adaptador (nunca do catálogo).</summary>
    public required string DestinationHost { get; init; }

    public IReadOnlyList<AiInputDisclosure> Inputs { get; init; } = [];
    public bool SendsPrompt { get; init; }
    public required string Purpose { get; init; }

    /// <summary>Retenção/treinamento conforme o provedor; texto "desconhecido" quando não for possível saber.</summary>
    public string RetentionNotice { get; init; } = "";

    public string BillingNotice { get; init; } = "";
    public CloudCostEstimate? Estimate { get; init; }
    public Uri? PrivacyUrl { get; init; }
    public Uri? TermsUrl { get; init; }
}

/// <summary>Decisão do usuário sobre um envio. Vale só para aquele disclosure (arquivos, modelo e finalidade).</summary>
public sealed record ConsentDecision(bool Granted, DateTimeOffset DecidedAt, string DisclosureFingerprint);

/// <summary>Pede o consentimento do usuário. A implementação mostra o diálogo; ausência de resposta = negado.</summary>
public interface IAiConsentService
{
    Task<ConsentDecision> RequestAsync(AiDataDisclosure disclosure, CancellationToken cancellationToken = default);
}

/// <summary>Estimativa de custo. Valores nulos = desconhecido (e o orçamento pode bloquear por padrão).</summary>
public sealed record CloudCostEstimate(
    decimal? Minimum, decimal? Expected, decimal? Maximum, string Currency, bool IsApproximate,
    IReadOnlyList<string> Assumptions, DateTimeOffset CalculatedAt);

/// <summary>Estado de um job remoto.</summary>
public enum AiJobStatus
{
    Draft,
    AwaitingConsent,
    Queued,
    Submitted,
    Running,
    Downloading,
    Completed,
    Failed,

    /// <summary>Cancelamento pedido; só vira <see cref="Cancelled"/> quando o provedor confirmar.</summary>
    CancelRequested,
    Cancelled,

    /// <summary>Estado incerto (por exemplo, timeout após o envio): consultar antes de reenviar.</summary>
    Unknown,
}

/// <summary>Registro local de um job: sem chave de API e sem o conteúdo do prompt.</summary>
public sealed record AiJobRecord
{
    public required Guid Id { get; init; }
    public AiExecutionEnvironment Environment { get; init; } = AiExecutionEnvironment.Cloud;
    public string? ProviderId { get; init; }
    public string? EndpointId { get; init; }
    public required string ModelId { get; init; }
    public required string CapabilityId { get; init; }
    public AiJobStatus Status { get; init; } = AiJobStatus.Draft;
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset UpdatedAt { get; init; }
    public string? ProviderTaskId { get; init; }
    public decimal? EstimatedCost { get; init; }
    public decimal? ActualCost { get; init; }
    public string Currency { get; init; } = "USD";
    public string? ResultAssetId { get; init; }

    /// <summary>Nome do arquivo gerado (só o nome, sem pasta), gravado quando o resultado é baixado.</summary>
    public string? ResultFileName { get; init; }

    /// <summary>Tipo do arquivo gerado: Video, Audio, Image ou AnimatedGif (nome do <c>MediaKind</c>).</summary>
    public string? ResultMediaKind { get; init; }

    /// <summary>Nomes dos arquivos de resultado além do primeiro (ex.: as outras trilhas da separação de áudio).</summary>
    public IReadOnlyList<string> ExtraResultFiles { get; init; } = [];

    /// <summary>Ids das mídias já importadas a partir de <see cref="ExtraResultFiles"/>.</summary>
    public IReadOnlyList<string> ExtraResultAssetIds { get; init; } = [];
    public string? SafeErrorCode { get; init; }

    /// <summary>Motivo informado pelo provedor numa recusa (sem a chave, curto, texto simples); vazio quando ele não disse nada.</summary>
    public string? ProviderMessage { get; init; }

    /// <summary>
    /// Ids dos arquivos que este job deixou no armazenamento da conta do provedor (por exemplo vídeos e áudios de referência). Ficam
    /// gravados com a tarefa para que a limpeza aconteça mesmo depois de reiniciar o aplicativo; esvaziam quando são apagados.
    /// Nunca guardam caminho, nome de arquivo nem conteúdo local.
    /// </summary>
    public IReadOnlyList<string> RemoteFileIds { get; init; } = [];

    /// <summary>
    /// Para que a tarefa foi pedida no editor (por exemplo, animar uma imagem de um clipe), só com ids: serve para retomar o resultado
    /// depois de reiniciar o aplicativo. Nunca guarda caminho, prompt, chave nem URL do provedor.
    /// </summary>
    public AiJobEditContext? EditContext { get; init; }
}

/// <summary>
/// Contexto de edição de uma tarefa remota. <see cref="Action"/> identifica a ação do editor (<see cref="AiEditActions.AnimateImage"/>),
/// <see cref="AssetId"/> a mídia de origem e <see cref="ClipId"/> o clipe de origem; <see cref="Placement"/> diz o que fazer com o
/// resultado (<see cref="AiEditPlacements"/>).
/// </summary>
public sealed record AiJobEditContext(string Action, Guid? AssetId, Guid? ClipId, string Placement);

/// <summary>Ações do editor que criam tarefas remotas com contexto (valores gravados em <c>nuvem/jobs.json</c>: nunca renomear).</summary>
public static class AiEditActions
{
    public const string AnimateImage = "animate-image";
}

/// <summary>O que fazer com o resultado de uma tarefa (valores gravados em <c>nuvem/jobs.json</c>: nunca renomear).</summary>
public static class AiEditPlacements
{
    /// <summary>Só importar para a biblioteca do projeto.</summary>
    public const string LibraryOnly = "library";

    /// <summary>Importar e inserir na linha do tempo logo depois do clipe de origem.</summary>
    public const string AfterClip = "after-clip";
}

/// <summary>Arquivo que será enviado. O adaptador lê pelo <see cref="OpenRead"/>; não conhece caminhos do projeto.</summary>
public sealed record AiInputAsset(string ParameterName, string FileName, string MediaType, long SizeBytes, Func<Stream> OpenRead, string? Sha256 = null);

/// <summary>Pedido de um job a um provedor, já validado e consentido.</summary>
public sealed record AiJobRequest
{
    public required Guid JobId { get; init; }
    public required string ProviderId { get; init; }
    public required string EndpointId { get; init; }
    public required string ProviderModelId { get; init; }
    public required string CapabilityId { get; init; }
    public required IReadOnlyDictionary<string, string> Parameters { get; init; }
    public IReadOnlyList<AiInputAsset> Inputs { get; init; } = [];
}

/// <summary>Resposta ao envio. Sucesso HTTP na criação da tarefa NÃO significa geração concluída.</summary>
public sealed record ProviderSubmitResult(bool Accepted, string? ProviderTaskId, string? SafeErrorCode = null, IReadOnlyList<string>? RemoteFileIds = null, string? ProviderMessage = null);

/// <summary>Estado de uma tarefa consultada no provedor.</summary>
public sealed record ProviderJobSnapshot(AiJobStatus Status, double? Progress, decimal? ReportedCost, string? SafeErrorCode);

/// <summary>Resultado do cancelamento. <see cref="Confirmed"/> falso = só o acompanhamento foi interrompido.</summary>
public sealed record ProviderCancelResult(bool Confirmed);

/// <summary>Arquivo baixado do provedor, para validação e importação (conteúdo não confiável).</summary>
public sealed record ProviderResult(string LocalPath, string? DeclaredMediaType, long SizeBytes, IReadOnlyList<ProviderResult>? Extras = null);

/// <summary>
/// Adaptador de um provedor. Cada operação é separada para que o adaptador só implemente o que o endpoint suporta;
/// operações ausentes devem lançar <see cref="NotSupportedException"/>.
/// </summary>
public interface ICloudAiProvider
{
    string ProviderId { get; }

    /// <summary>Host de destino fixo (permitido no código); o catálogo nunca o define.</summary>
    string Host { get; }

    Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken);
    Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken);
    Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken);
    Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken);
    Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken);
}

/// <summary>
/// Opcional: adaptadores que enviam arquivos ao armazenamento da conta do provedor (e não só os anexam ao pedido) implementam isto
/// para apagá-los quando a tarefa termina. A limpeza é uma tentativa: o adaptador não deve lançar por falha de um arquivo; só
/// quando não foi possível tentar (sem chave, sem conexão) ele lança, e o chamador guarda os ids para tentar de novo.
/// </summary>
public interface ICloudRemoteFileCleanup
{
    Task DeleteRemoteFilesAsync(IReadOnlyList<string> remoteFileIds, CancellationToken cancellationToken);
}

/// <summary>
/// Saldo que a conta do provedor ainda tem. <paramref name="Unit"/> é um código de moeda ("USD") ou <see cref="Credits"/>
/// quando o provedor informa o saldo em créditos (sem conversão para dinheiro).
/// </summary>
public sealed record ProviderBalance(decimal Amount, string Unit)
{
    public const string Credits = "credits";
}

/// <summary>
/// Opcional: adaptadores de provedores que informam o saldo da conta. A consulta é só de leitura, vai ao host fixo do adaptador e
/// devolve <c>null</c> quando o provedor não responde com um saldo utilizável (chave sem permissão, formato novo, sem conexão).
/// </summary>
public interface ICloudBalanceProvider
{
    Task<ProviderBalance?> GetBalanceAsync(CancellationToken cancellationToken);
}

/// <summary>Opção que o provedor oferece para um campo (por exemplo, uma voz da conta): o valor enviado, o texto mostrado e se pertence à conta do usuário.</summary>
public sealed record ProviderFieldOption(string Value, string Label, bool IsOwn);

/// <summary>
/// Opcional: adaptadores de provedores cujo valor de um campo vem de uma lista da conta (como o <c>voice_id</c> da HeyGen). A consulta é só de
/// leitura, vai ao host fixo do adaptador, não envia nada do projeto e só acontece quando o usuário pede (nunca ao abrir a tela).
/// Falhas chegam como <see cref="CloudCallFailedException"/>.
/// </summary>
public interface ICloudFieldOptionsProvider
{
    /// <summary>Se este adaptador sabe listar as opções do campo.</summary>
    bool HasOptions(string parameterName);

    Task<IReadOnlyList<ProviderFieldOption>> GetOptionsAsync(string parameterName, CancellationToken cancellationToken);
}

/// <summary>Localiza o adaptador de um provedor.</summary>
public interface ICloudProviderRegistry
{
    IReadOnlyList<string> ProviderIds { get; }

    /// <summary>Adaptador do provedor, ou <c>null</c> se não houver adaptador implementado (o item aparece como "aguardando validação").</summary>
    ICloudAiProvider? Find(string providerId);
}
