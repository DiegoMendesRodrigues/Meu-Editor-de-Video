// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Core.AI.Cloud;

/// <summary>
/// Falha de uma chamada a um provedor, já com código e mensagem sem segredos. <see cref="Ambiguous"/> = a requisição pode ter
/// chegado ao provedor (timeout, queda de conexão): quem chamou deve CONSULTAR antes de reenviar, para não duplicar cobrança.
/// </summary>
public class CloudCallFailedException(string code, string message, bool ambiguous, TimeSpan? retryAfter, bool retryable, Exception? inner = null)
    : Exception(message, inner)
{
    public string Code { get; } = code;
    public bool Ambiguous { get; } = ambiguous;
    public TimeSpan? RetryAfter { get; } = retryAfter;

    /// <summary>Vale tentar de novo mais tarde (operações de leitura; um envio cobrado nunca é repetido sozinho).</summary>
    public bool Retryable { get; } = retryable;

    /// <summary>
    /// Arquivos que o envio já tinha deixado no armazenamento do provedor quando falhou de forma ambígua. O gerenciador os grava na
    /// tarefa para a limpeza posterior (a tarefa pode existir e usá-los, então não se apaga na hora).
    /// </summary>
    public IReadOnlyList<string> RemoteFileIds { get; set; } = [];

    /// <summary>
    /// Motivo que o provedor informou, já sem a chave de API e curto (até ~160 caracteres). É texto de terceiros: a interface o mostra
    /// como texto simples, nunca como marcação, e o usa só para o usuário entender a recusa (plano, créditos, parâmetro inválido).
    /// </summary>
    public string? ProviderMessage { get; set; }
}

/// <summary>Uma linha do histórico de consumo: estimativa gravada ao enviar e custo reportado pelo provedor ao concluir.</summary>
public sealed record CloudUsageEntry(
    Guid JobId, DateTimeOffset At, string ProviderId, string ModelId, decimal? Estimated, decimal? Reported, string Currency)
{
    /// <summary>Valor que conta no orçamento: o reportado, quando houver; senão o estimado.</summary>
    public decimal? Amount => Reported ?? Estimated;
}

/// <summary>Funde as linhas de uma mesma tarefa: estimativa da primeira, custo reportado da última que o trouxer.</summary>
public static class CloudUsageMerge
{
    public static IReadOnlyList<CloudUsageEntry> Merge(IEnumerable<CloudUsageEntry> entries) =>
    [
        .. entries.GroupBy(e => e.JobId).Select(g =>
        {
            var first = g.OrderBy(e => e.At).First();
            return first with { Estimated = g.Select(e => e.Estimated).FirstOrDefault(v => v is not null), Reported = g.Select(e => e.Reported).LastOrDefault(v => v is not null) };
        }).OrderByDescending(e => e.At),
    ];
}

/// <summary>Histórico local de consumo (só anexos). Não guarda chave, prompt nem conteúdo de mídia.</summary>
public interface ICloudUsageStore
{
    /// <summary>Anexa uma linha. Várias linhas do mesmo <see cref="CloudUsageEntry.JobId"/> se fundem na leitura.</summary>
    void Append(CloudUsageEntry entry);

    /// <summary>Consumo por tarefa no intervalo [<paramref name="from"/>, <paramref name="to"/>), já fundido, do mais novo ao mais antigo.</summary>
    IReadOnlyList<CloudUsageEntry> Read(DateTimeOffset from, DateTimeOffset to);
}

/// <summary>Tarefas remotas persistidas, para retomar o acompanhamento depois de reiniciar o aplicativo.</summary>
public interface ICloudJobStore
{
    IReadOnlyList<AiJobRecord> Load();
    void Save(IReadOnlyList<AiJobRecord> jobs);
}

/// <summary>Pedido de uma operação de IA, antes de decidir onde executar (local ou nuvem).</summary>
public sealed record AiOperationRequest(string CapabilityId, bool UserWantsCloud = false);

/// <summary>Onde a operação pode rodar, segundo a política local-first. Nunca há fallback automático para a nuvem.</summary>
public enum AiExecutionRoute
{
    /// <summary>Há recurso local instalado: roda neste computador, sem custo e sem envio.</summary>
    Local,

    /// <summary>Há recurso local, mas o modelo não está instalado: instalar o modelo ou escolher a nuvem (com consentimento).</summary>
    LocalModelMissing,

    /// <summary>Não existe equivalente local: só a nuvem atende, se estiver ligada e autorizada.</summary>
    CloudOnly,
}

/// <summary>Resultado do planejamento. <see cref="CloudOffered"/> só indica que a nuvem pode ser oferecida; o envio exige consentimento.</summary>
public sealed record AiExecutionPlan(
    string CapabilityId, AiExecutionRoute Route, string? LocalCapability, bool CloudOffered, IReadOnlyList<string> Notes)
{
    /// <summary>Sempre falso: nenhuma operação vai para a nuvem sem ação e consentimento do usuário.</summary>
    public bool AutomaticCloudFallback => false;
}

/// <summary>Política local-first: avalia os recursos locais antes de oferecer uma chamada remota.</summary>
public interface IAiExecutionPlanner
{
    AiExecutionPlan Plan(AiOperationRequest request);
}
