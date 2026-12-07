// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

/// <summary>
/// Adaptador da Higgsfield (imagem generativa, tarefa assíncrona). FONTES (documentação oficial, consultada em 07/12/2026), todas em
/// https://docs.higgsfield.ai/docs/: authentication, concepts/requests, concepts/errors, concepts/rate-limits, concepts/polling,
/// concepts/idempotency, concepts/billing-and-retention, enterprise/data-retention, enterprise/model-training, api-reference/requests/
/// get-request-status e models/soul-2/generate. Fatos usados: API em <c>api.higgsfield.ai</c>; autenticação
/// <c>Authorization: Key KEY_ID:KEY_SECRET</c> (o cofre guarda o par inteiro, <c>id:segredo</c>, como uma única chave); criar com
/// <c>POST /{id-do-modelo}</c> (ex.: <c>/higgsfield-ai/soul/v2/standard</c>) e JSON → <c>{status:"queued", request_id, status_url}</c>;
/// consultar <c>GET /requests/{id}/status</c> (queued, in_progress, completed, failed, nsfw, canceled; imagens em <c>images[].url</c>);
/// cancelar <c>POST /requests/{id}/cancel</c> (202; só vale na fila, senão 400); <c>Idempotency-Key</c> (o reenvio devolve o mesmo
/// request_id sem cobrar; aqui vai o id do job). failed, nsfw e cancelado na fila são reembolsados. O teste de conexão usa uma
/// leitura documentada e autenticada (<c>GET /v1/text2image/soul-styles/v2</c>), porque não há endpoint de saldo.
/// NÃO USADOS: <c>hf_webhook</c>, <c>style_id</c>, Soul ID (<c>custom_reference_id</c>), imagens de entrada (exigiriam
/// <c>/files/generate-upload-url</c> e um PUT num host de armazenamento que a documentação não informa), vídeo e demais modelos (schemas
/// não lidos). INCERTO: a documentação NÃO informa o host das URLs de resultado (só <c>cdn.example.com</c>), então a lista de hosts
/// permitidos começa vazia e o download é recusado, com o nome do host na mensagem, até que uma conta real mostre o host (acrescentar a
/// <see cref="AllowedDownloadHosts"/>); não há saldo na API; preços só pela estimativa <c>POST /estimate/{modelo}</c> (não usada).
/// O opt-out de treinamento (Console → Settings → "Exclude data from training") vem DESLIGADO por padrão: ligar antes de usar a chave.
/// </summary>
internal sealed partial class HiggsfieldProvider : CloudProviderBase, IDisposable
{
    public const string Id = "higgsfield";
    public const string ApiHost = "api.higgsfield.ai";

    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    private static readonly HashSet<string> AllowedFields = new(StringComparer.Ordinal)
    {
        "prompt", "aspect_ratio", "resolution", "enhance_prompt", "batch_size", "seed",
    };

    private const long MaxResultBytes = 1024L * 1024 * 1024;

    private readonly CloudHttpClient _api;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ICloudCatalogService? _catalog;

    public HiggsfieldProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
        CloudHttpOptions? options = null, ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _catalog = catalog;
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(60) };
        _api = new CloudHttpClient(ApiHost, _options, handler is null ? null : new ProviderJson.SharedHandler(handler), logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    /// <summary>A chave guardada é <c>KEY_ID:KEY_SECRET</c>; qualquer outra forma é recusada antes de sair do aplicativo.</summary>
    private Dictionary<string, string> AuthHeaders(string key, Guid? idempotency = null)
    {
        if (!KeyPair().IsMatch(key)) throw new CloudProviderException(CloudErrorCodes.Unauthorized, "A chave da Higgsfield precisa ter o formato ID:SEGREDO.");
        var headers = new Dictionary<string, string> { ["Authorization"] = "Key " + key };
        if (idempotency is { } id) headers["Idempotency-Key"] = id.ToString("N");
        return headers;
    }

    private static string? CodeOverride(int status) => status switch
    {
        403 => CloudErrorCodes.Billing, // documentação: 403 = saldo insuficiente
        423 => CloudErrorCodes.Maintenance,
        _ => null,
    };

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, "/v1/text2image/soul-styles/v2", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status is < 200 or >= 300) throw ProviderJson.FromStatus(response.Status, response, key, false, ProviderJson.BodyMessage(response.Body), CodeOverride);
            return new ProviderConnection(Id, ProviderConnectionStatus.Connected, Clock());
        }
        catch (CloudProviderException ex)
        {
            return ToConnection(ex);
        }
    }

    public override async Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            if (request.ProviderId != Id) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Pedido de outro provedor.");
            RequireProviderModelId(request.ProviderModelId);
            if (!HiggsfieldModelId().IsMatch(request.ProviderModelId))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de modelo fora do padrão da Higgsfield.");
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            // O host é fixo; o catálogo só escolhe o modelo. O caminho precisa ser exatamente /{modelo do pedido}.
            if (endpoint.Path != "/" + request.ProviderModelId || endpoint.HttpMethod != "POST")
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não corresponde ao modelo do pedido.");
            if (endpoint.Parameters.Any(p => !AllowedFields.Contains(p.Name)))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint declara um campo que o adaptador não envia.");
            if (request.Inputs.Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "A Higgsfield ainda não recebe arquivos de entrada por este adaptador.");
            if (CloudEndpointValidator.Validate(endpoint, request.Parameters).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

            var body = new JsonObject();
            foreach (var p in endpoint.Parameters)
                if (request.Parameters.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw))
                    body[p.Name] = ProviderJson.Typed(p, raw, numericChoice: p.Name == "batch_size");

            using var content = new StringContent(body.ToJsonString(), System.Text.Encoding.UTF8, "application/json");
            var response = await _api.SendAsync(HttpMethod.Post, endpoint.Path, null, content, AuthHeaders(key, request.JobId), key, cancellationToken).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, ambiguousOnFailure: true, CodeOverride);
            if (ProviderJson.Text(doc.RootElement, "request_id") is not { Length: > 0 } id || !RequestId().IsMatch(id))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação não trouxe um request_id utilizável.", ambiguous: true);
            return new ProviderSubmitResult(true, id);
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        using var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false);
        return ProviderJson.Text(doc.RootElement, "status") switch
        {
            "queued" => new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null),
            "completed" => new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null),
            "canceled" => new ProviderJobSnapshot(AiJobStatus.Cancelled, null, null, null),
            "nsfw" => new ProviderJobSnapshot(AiJobStatus.Failed, null, null, CloudErrorCodes.Refused), // filtro de conteúdo; não é cobrado
            "failed" => new ProviderJobSnapshot(AiJobStatus.Failed, null, null, CloudErrorCodes.GenerationFailed),
            _ => new ProviderJobSnapshot(AiJobStatus.Running, null, null, null), // in_progress e qualquer outro: continuar consultando
        };
    }

    private async Task<JsonDocument> FetchAsync(string requestId, string key, CancellationToken ct)
    {
        RequireTaskId(requestId);
        var response = await _api.SendAsync(HttpMethod.Get, "/requests/" + Uri.EscapeDataString(requestId) + "/status", null, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
        var doc = ProviderJson.Parse(response, key, false, CodeOverride);
        if (ProviderJson.Text(doc.RootElement, "status") is not { } status || !StatusPattern().IsMatch(status))
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem um status utilizável.");
        }
        return doc;
    }

    /// <summary>Só vale enquanto a tarefa está na fila (202); depois de iniciada a API responde 400 e a geração segue (e é cobrada).</summary>
    public override async Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        RequireTaskId(providerTaskId);
        var response = await _api.SendAsync(HttpMethod.Post, "/requests/" + Uri.EscapeDataString(providerTaskId) + "/cancel", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
        return new ProviderCancelResult(response.Status == 202);
    }

    /// <summary>Baixa só a primeira saída: <c>images[0].url</c> (ou <c>video.url</c>).</summary>
    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        Uri url;
        using (var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false))
        {
            var root = doc.RootElement;
            if (ProviderJson.Text(root, "status") != "completed") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            string? raw = null;
            if (root.TryGetProperty("images", out var images) && images.ValueKind == JsonValueKind.Array)
                raw = images.EnumerateArray().Select(i => ProviderJson.Text(i, "url")).FirstOrDefault(u => u is not null);
            if (raw is null && root.TryGetProperty("video", out var video)) raw = ProviderJson.Text(video, "url");
            url = raw is not null && Uri.TryCreate(raw, UriKind.Absolute, out var parsed)
                ? parsed : throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem resultado utilizável.");
        }
        return await ProviderJson.DownloadAsync(_handler, url, AllowedDownloadHosts, destinationDirectory, "higgsfield", providerTaskId, _options, MaxResultBytes, cancellationToken).ConfigureAwait(false);
    }

    [GeneratedRegex(@"^[A-Za-z0-9._~-]{4,128}:[A-Za-z0-9._~+/=-]{4,256}$")]
    private static partial Regex KeyPair();

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9-]{7,63}$")]
    private static partial Regex RequestId();

    [GeneratedRegex(@"^[a-z_]{1,32}$")]
    private static partial Regex StatusPattern();

    /// <summary>Ids de modelo da Higgsfield: segmentos separados por "/" (ex.: higgsfield-ai/soul/v2/standard), sem "..".</summary>
    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9_-]*(\.[A-Za-z0-9_-]+)*(/[A-Za-z0-9][A-Za-z0-9_-]*(\.[A-Za-z0-9_-]+)*){1,5}$")]
    private static partial Regex HiggsfieldModelId();

    public void Dispose() => _api.Dispose();
}
