// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.RegularExpressions;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

/// <summary>Base dos adaptadores: chave do cofre, mapeamento de falhas para os contratos do Core e validações comuns.</summary>
internal abstract partial class CloudProviderBase(ISecretStore? secrets, ILogger? logger, Func<DateTimeOffset>? clock) : ICloudAiProvider
{
    protected ILogger? Logger { get; } = logger;
    protected Func<DateTimeOffset> Clock { get; } = clock ?? (() => DateTimeOffset.UtcNow);

    public abstract string ProviderId { get; }
    public abstract string Host { get; }

    public abstract Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken);
    public abstract Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken);
    public abstract Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken);
    public abstract Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken);
    public abstract Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken);

    /// <summary>
    /// Confere os arquivos de entrada contra o endpoint: cada arquivo vai a um campo de arquivo declarado, nunca mais que
    /// <see cref="CloudEndpointParameter.MaxItems"/> por campo, e do tipo de mídia (imagem, vídeo, áudio) que o campo aceita.
    /// </summary>
    protected static void CheckInputs(CloudEndpoint endpoint, IReadOnlyList<AiInputAsset> inputs)
    {
        foreach (var group in inputs.GroupBy(i => i.ParameterName, StringComparer.Ordinal))
        {
            var parameter = endpoint.Parameters.FirstOrDefault(p => p.Type == CloudParameterType.Asset && p.Name == group.Key)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Arquivo de entrada não aceito por este endpoint.");
            if (group.Count() > Math.Max(1, parameter.MaxItems))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Há arquivos demais neste campo.");
            foreach (var input in group)
            {
                var kind = input.MediaType.StartsWith("image/", StringComparison.Ordinal) ? "image"
                    : input.MediaType.StartsWith("video/", StringComparison.Ordinal) ? "video"
                    : input.MediaType.StartsWith("audio/", StringComparison.Ordinal) ? "audio" : "";
                if (kind.Length == 0 || (parameter.AssetKinds.Count > 0 && !parameter.AssetKinds.Contains(kind)))
                    throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de arquivo não aceito por este campo.");
                if (parameter.MediaTypes.Count > 0 && !parameter.MediaTypes.Contains(input.MediaType, StringComparer.Ordinal))
                    throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de arquivo não aceito por este campo.");
            }
        }
    }

    /// <summary>A chave só existe aqui dentro, na memória, durante a chamada. Sem cofre ou sem chave: nada é enviado.</summary>
    protected string RequireKey()
    {
        string? key = null;
        try { key = secrets is { IsAvailable: true } ? secrets.Get(new SecretKey(ProviderId)) : null; }
        catch (InvalidOperationException) { /* cofre indisponível = sem credencial */ }
        if (string.IsNullOrWhiteSpace(key))
            throw new CloudProviderException(CloudErrorCodes.NoCredential, "Nenhuma chave de API configurada para este provedor.");
        return key.Trim();
    }

    /// <summary>
    /// Erro definitivo (4xx, exceto 408/409/429): o provedor rejeitou e nada foi criado, então vira "não aceito". Erros
    /// ambíguos ou que pedem espera (timeout, rede, 5xx, 429) sobem como exceção, com <c>Retry-After</c>, para o orquestrador consultar antes de reenviar.
    /// </summary>
    /// <summary>
    /// Etapa de upload de arquivo: não gera cobrança nem tarefa, então queda de rede ou prazo aqui é uma falha simples, nunca "tarefa
    /// incerta" (que bloquearia o reenvio sem necessidade).
    /// </summary>
    protected static async Task<T> UploadStepAsync<T>(Func<Task<T>> upload)
    {
        try
        {
            return await upload().ConfigureAwait(false);
        }
        catch (CloudProviderException ex) when (ex.Ambiguous)
        {
            throw new CloudProviderException(ex.Code, ex.Message, ambiguous: false, ex.RetryAfter, ex.HttpStatus, ex);
        }
    }

    protected ProviderSubmitResult RejectOrThrow(CloudProviderException ex)
    {
        if (ex.Ambiguous || ex.Retryable) throw ex;
        Logger?.LogInformation("{Provider}: envio rejeitado ({Code}).", ProviderId, ex.Code);
        // Recusa local (parâmetro inválido ou arquivo grande demais, antes de qualquer chamada): a mensagem é nossa, já segura, e explica o motivo ao usuário.
        var message = ex.ProviderMessage ?? (ex.HttpStatus is null && ex.Code is CloudErrorCodes.InvalidParameters or CloudErrorCodes.TooLarge ? ex.Message : null);
        return new ProviderSubmitResult(false, null, ex.Code, null, message);
    }

    protected ProviderConnection ToConnection(CloudProviderException ex)
    {
        var status = ex.Code switch
        {
            CloudErrorCodes.NoCredential => ProviderConnectionStatus.NotConfigured,
            CloudErrorCodes.Unauthorized => ProviderConnectionStatus.InvalidCredential,
            CloudErrorCodes.Forbidden or CloudErrorCodes.RateLimited or CloudErrorCodes.Billing => ProviderConnectionStatus.Limited,
            _ => ProviderConnectionStatus.Unavailable,
        };
        return new ProviderConnection(ProviderId, status, Clock(), ErrorCode: ex.Code, SafeErrorMessage: SafeMessage(ex.Code));
    }

    /// <summary>Mensagem fixa por código: nunca repassa texto do provedor à interface.</summary>
    protected static string SafeMessage(string code) => code switch
    {
        CloudErrorCodes.NoCredential => "Nenhuma chave configurada.",
        CloudErrorCodes.Unauthorized => "O provedor recusou a chave de API.",
        CloudErrorCodes.Billing => "A conta do provedor não tem saldo ou crédito suficiente.",
        CloudErrorCodes.Forbidden => "A chave não tem permissão para esta operação.",
        CloudErrorCodes.RateLimited => "Limite de uso do provedor atingido. Tente de novo mais tarde.",
        CloudErrorCodes.Maintenance or CloudErrorCodes.Overloaded or CloudErrorCodes.ServerError => "O provedor está indisponível no momento.",
        CloudErrorCodes.Timeout or CloudErrorCodes.Network => "Sem resposta do provedor. Verifique a conexão.",
        CloudErrorCodes.UnexpectedSchema => "O provedor respondeu num formato inesperado.",
        _ => "O provedor não conseguiu atender à operação.",
    };

    protected static void RequireTaskId(string id)
    {
        if (!TaskIdPattern().IsMatch(id)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de tarefa inválido.");
    }

    protected static void RequireProviderModelId(string id)
    {
        if (!ModelIdPattern().IsMatch(id)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de modelo inválido.");
    }

    protected static string SafeFileStem(string id) => Regex.Replace(id, "[^A-Za-z0-9._-]", "_");

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9._-]{0,127}$")]
    private static partial Regex TaskIdPattern();

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9._/-]{0,99}$")]
    private static partial Regex ModelIdPattern();
}
