// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

/// <summary>
/// Adaptador do fal.ai (plataforma de inferência, API de FILA), genérico pelo id do endpoint do modelo (ex.:
/// <c>fal-ai/flux/schnell</c>). FONTES (documentação oficial, consultadas em 05/12/2026):
/// https://fal.ai/docs/model-apis/model-endpoints/queue (submit, status, result, cancel, cabeçalhos),
/// https://fal.ai/docs/api-reference/inference-api (hosts queue.fal.run e fal.run, permissões da chave, escopo das URLs,
/// retenção), https://fal.ai/docs/model-apis/authentication (<c>Authorization: Key</c>),
/// https://fal.ai/docs/documentation/model-apis/request-errors (formatos de erro e <c>error_type</c>),
/// https://fal.ai/docs/documentation/model-apis/pricing e https://fal.ai/docs/platform-apis/v1/models/pricing (unidades de
/// cobrança e API de preços em api.fal.ai), https://fal.ai/docs/documentation/model-apis/media-expiration e
/// https://fal.ai/docs/documentation/model-apis/faq (CDN, expiração, arquivos públicos), e as páginas dos modelos
/// https://fal.ai/models/fal-ai/flux/schnell/api e https://fal.ai/models/fal-ai/kling-video/v2.6/pro/text-to-video/api.
/// Fatos usados: submit <c>POST https://queue.fal.run/{owner}/{app}[/caminho]</c> → {request_id, response_url, status_url,
/// cancel_url, queue_position}; status <c>GET .../{owner}/{app}/requests/{id}/status</c> (IN_QUEUE, IN_PROGRESS, COMPLETED;
/// falha = COMPLETED com <c>error</c>/<c>error_type</c>); resultado <c>GET .../requests/{id}</c>; cancelamento
/// <c>PUT .../requests/{id}/cancel</c> (200 removida da fila, 202 pedido enviado e ainda pode concluir, 400 já concluída, 404
/// inexistente). Status, resultado e cancelamento usam SÓ owner e app (o caminho completo dá 405). Só se cobra saída bem
/// sucedida; erros 5xx e a espera na fila não são cobrados. Arquivos gerados ficam num CDN com URL pública (v3.fal.media,
/// v3b.fal.media nos exemplos oficiais); sem idempotência de envio na documentação lida. Webhooks (<c>fal_webhook</c>) NÃO
/// são usados: o aplicativo só consulta. NÃO foi validado com chave real. Detalhes e lacunas em documentation/NUVEM_ADAPTADORES.md.
/// Privacidade: os hosts são fixos aqui; as URLs devolvidas pela API (status_url, response_url, cancel_url, arquivos) nunca são
/// seguidas — as URLs da fila são montadas por este adaptador e o download só aceita os hosts do CDN listados.
/// </summary>
internal sealed partial class FalAiProvider : CloudProviderBase, ICloudBalanceProvider, IDisposable
{
    public const string Id = "fal-ai";
    public const string QueueHost = "queue.fal.run";

    /// <summary>Host da API de plataforma (preços): usado só para testar a chave, sem custo.</summary>
    public const string PlatformHost = "api.fal.ai";

    /// <summary>Hosts do CDN vistos na documentação oficial; qualquer outro destino de download é recusado.</summary>
    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "v3.fal.media", "v3b.fal.media",
    };

    /// <summary>Endpoint público usado só como parâmetro da consulta de preços que valida a chave.</summary>
    private const string ProbeEndpointId = "fal-ai/flux/schnell";

    /// <summary>Os arquivos gerados são públicos por padrão; pedimos expiração em 24 h (cabeçalho documentado em media-expiration).</summary>
    private const string LifecycleHeaderValue = "{\"expiration_duration_seconds\": 86400}";

    private const long MaxResultBytes = 1024L * 1024 * 1024;

    /// <summary>Limite da imagem de entrada embutida em base64 (o corpo cresce cerca de um terço); sem limite documentado pela fal.</summary>
    public const long MaxInlineImageBytes = 6L * 1024 * 1024;

    /// <summary>Soma das imagens embutidas em um mesmo pedido (listas de referência); sem limite de corpo documentado pela fal.</summary>
    public const long MaxInlineTotalBytes = 18L * 1024 * 1024;

    private readonly CloudHttpClient _queue;
    private readonly CloudHttpClient _platform;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ICloudCatalogService? _catalog;

    public FalAiProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
        CloudHttpOptions? options = null, ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _catalog = catalog;
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(60) };
        _queue = new CloudHttpClient(QueueHost, _options, handler is null ? null : new NonDisposingHandler(handler), logger);
        _platform = new CloudHttpClient(PlatformHost, _options, handler is null ? null : new NonDisposingHandler(handler), logger);
    }

    public override string ProviderId => Id;
    public override string Host => QueueHost;

    /// <summary>O fal.ai usa o esquema <c>Key</c>, não <c>Bearer</c>.</summary>
    private static Dictionary<string, string> AuthHeaders(string key) => new() { ["Authorization"] = "Key " + key };

    // ---- conexão -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Consulta de preços (<c>GET api.fal.ai/v1/models/pricing</c>): a documentação diz que qualquer chave autenticada pode
    /// usá-la, sem permissão especial e sem custo. Não revela conta nem saldo.
    /// </summary>
    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _platform.SendAsync(HttpMethod.Get, "/v1/models/pricing", "endpoint_id=" + Uri.EscapeDataString(ProbeEndpointId), null,
                AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status != 200) throw FromStatus(response.Status, response, false);
            using var doc = ParseJson(response, false);
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("prices", out var prices) || prices.ValueKind != JsonValueKind.Array)
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta de preços veio sem a lista prices.");
            return new ProviderConnection(Id, ProviderConnectionStatus.Connected, Clock());
        }
        catch (CloudProviderException ex)
        {
            return ToConnection(ex);
        }
    }

    /// <summary>Saldo de créditos da conta (<c>credits.current_balance</c>); a chave precisa da permissão de leitura de cobrança, senão fica sem saldo.</summary>
    public async Task<ProviderBalance?> GetBalanceAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _platform.SendAsync(HttpMethod.Get, "/v1/account/billing", "expand=credits", null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status != 200) return null;
            using var doc = ParseJson(response, false);
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("credits", out var credits) || credits.ValueKind != JsonValueKind.Object
                || !credits.TryGetProperty("current_balance", out var balance) || balance.ValueKind != JsonValueKind.Number || !balance.TryGetDecimal(out var amount) || amount < 0)
                return null;
            var currency = credits.TryGetProperty("currency", out var c) && c.ValueKind == JsonValueKind.String ? c.GetString() : null;
            return new ProviderBalance(amount, currency is { Length: 3 } && currency.All(char.IsAsciiLetter) ? currency.ToUpperInvariant() : "USD");
        }
        catch (CloudProviderException)
        {
            return null;
        }
    }

    // ---- envio ---------------------------------------------------------------------------------------------------------

    public override async Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            if (request.ProviderId != Id) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Pedido de outro provedor.");
            RequireProviderModelId(request.ProviderModelId);
            var model = ParseModelId(request.ProviderModelId);
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            // O destino vem do id do modelo (conferido) e nunca de uma URL: o caminho do catálogo precisa coincidir com ele.
            if (!string.Equals(endpoint.Path, "/" + request.ProviderModelId, StringComparison.Ordinal))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O caminho do endpoint não corresponde ao modelo.");
            // Só os campos de arquivo declarados no endpoint recebem imagem, até o limite de itens de cada campo.
            CheckInputs(endpoint, request.Inputs);
            if (request.Inputs.Sum(i => i.SizeBytes) > MaxInlineTotalBytes)
                throw new CloudProviderException(CloudErrorCodes.TooLarge, "As imagens juntas passam do limite de envio.");
            var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
            foreach (var asset in request.Inputs) values.TryAdd(asset.ParameterName, asset.FileName);
            if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

            var input = new JsonObject();
            foreach (var p in endpoint.Parameters)
            {
                if (p.Type == CloudParameterType.Asset)
                {
                    var files = request.Inputs.Where(i => i.ParameterName == p.Name).ToList();
                    if (files.Count == 0) continue;
                    var uris = new List<string>();
                    foreach (var file in files) uris.Add(await ToDataUriAsync(file, cancellationToken).ConfigureAwait(false));
                    // Campos de lista (por exemplo middle_image_urls) levam um array; os demais, uma só URL.
                    if (p.MaxItems > 1) input[p.Name] = new JsonArray(uris.Select(u => (JsonNode)JsonValue.Create(u)!).ToArray());
                    else input[p.Name] = uris[0];
                    continue;
                }
                if (!request.Parameters.TryGetValue(p.Name, out var raw) || string.IsNullOrWhiteSpace(raw)) continue;
                input[p.Name] = p.Type switch
                {
                    CloudParameterType.Integer => JsonValue.Create(long.Parse(raw, CultureInfo.InvariantCulture)),
                    CloudParameterType.Number => JsonValue.Create(decimal.Parse(raw, NumberStyles.Number, CultureInfo.InvariantCulture)),
                    CloudParameterType.Boolean => JsonValue.Create(raw == "true"),
                    _ => JsonValue.Create(raw),
                };
            }

            using var content = new StringContent(input.ToJsonString(), Encoding.UTF8, "application/json");
            var headers = AuthHeaders(key);
            headers["X-Fal-Object-Lifecycle-Preference"] = LifecycleHeaderValue;
            var response = await _queue.SendAsync(HttpMethod.Post, "/" + model.FullId, null, content, headers, key, cancellationToken).ConfigureAwait(false);
            // Qualquer 2xx pode ter criado a tarefa; só um 2xx bem formado entrega o id.
            if (response.Status is < 200 or >= 300) throw FromStatus(response.Status, response, ambiguousOnFailure: true);
            using var doc = ParseJson(response, ambiguous: true);
            var requestId = Text(doc.RootElement, "request_id");
            // Criar a tarefa NÃO significa geração concluída. status_url/response_url/cancel_url da resposta são ignoradas de propósito.
            if (requestId is null || !RequestIdPattern().IsMatch(requestId))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de envio não trouxe um request_id válido.", ambiguous: true);
            return new ProviderSubmitResult(true, TaskId.Format(model.Owner, model.App, requestId));
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    /// <summary>
    /// Imagem de entrada como data URI (<c>data:image/png;base64,...</c>), valor aceito nos campos de URL dos modelos
    /// (https://fal.ai/docs/documentation/model-apis/fal-cdn.md). Mantém o adaptador falando só com o host da fila: o fluxo de upload
    /// ao armazenamento da fal (rest.fal.ai e o host da URL pré-assinada, não documentado) exigiria destinos novos. A documentação não dá
    /// limite de corpo e desencoraja arquivos grandes em base64, por isso o limite aqui é conservador (<see cref="MaxInlineImageBytes"/>).
    /// </summary>
    private static async Task<string> ToDataUriAsync(AiInputAsset asset, CancellationToken ct)
    {
        if (asset.MediaType is not ("image/jpeg" or "image/png" or "image/webp"))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de imagem não aceito para envio.");
        if (asset.SizeBytes is <= 0 or > MaxInlineImageBytes)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem vazia ou maior que o limite de envio.");
        await using var stream = asset.OpenRead();
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer, ct).ConfigureAwait(false);
        if (buffer.Length != asset.SizeBytes) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O tamanho da imagem não confere.");
        return $"data:{asset.MediaType};base64,{Convert.ToBase64String(buffer.GetBuffer(), 0, (int)buffer.Length)}";
    }

    // ---- consulta ------------------------------------------------------------------------------------------------------

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        var task = TaskId.Parse(providerTaskId);
        using var doc = await FetchStatusAsync(task, key, cancellationToken).ConfigureAwait(false);
        var root = doc.RootElement;
        switch (Text(root, "status"))
        {
            case "IN_QUEUE": return new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null);
            case "IN_PROGRESS": return new ProviderJobSnapshot(AiJobStatus.Running, null, null, null);
            case "COMPLETED":
                var errorType = Text(root, "error_type");
                if (root.TryGetProperty("error", out var error) && error.ValueKind != JsonValueKind.Null || errorType is not null)
                {
                    var safe = errorType is not null && KnownErrorTypes.Contains(errorType) ? $"{CloudErrorCodes.GenerationFailed}-{errorType}" : CloudErrorCodes.GenerationFailed;
                    Logger?.LogInformation("fal.ai: tarefa falhou ({Code}).", safe);
                    // Erros de infraestrutura (5xx) não são cobrados; os demais podem ser, então o custo fica desconhecido.
                    return new ProviderJobSnapshot(AiJobStatus.Failed, null, errorType is not null && InfrastructureErrorTypes.Contains(errorType) ? 0m : null, safe);
                }
                // O custo real não vem na consulta (só o cabeçalho X-Fal-Billable-Units, de unidade variável): fica para a estimativa.
                return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null);
            default:
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Estado de tarefa desconhecido na resposta.");
        }
    }

    private async Task<JsonDocument> FetchStatusAsync(TaskId task, string key, CancellationToken ct)
    {
        var response = await _queue.SendAsync(HttpMethod.Get, $"/{task.Owner}/{task.App}/requests/{task.RequestId}/status", null, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
        // 200 = concluída, 202 = na fila ou em andamento (inference-api); o corpo traz o estado.
        if (response.Status is not (200 or 202)) throw FromStatus(response.Status, response, false);
        var doc = ParseJson(response, false);
        if (Text(doc.RootElement, "status") is null)
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem status.");
        }
        return doc;
    }

    // ---- cancelamento --------------------------------------------------------------------------------------------------

    /// <summary>
    /// <c>PUT .../cancel</c> (a chave precisa da permissão models:requests:cancel). Só 200 ("OK", removida da fila) confirma;
    /// 202 (sinal enviado, ainda pode concluir e cobrar), 400 (já concluída) e 404 não confirmam.
    /// </summary>
    public override async Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        var task = TaskId.Parse(providerTaskId);
        var response = await _queue.SendAsync(HttpMethod.Put, $"/{task.Owner}/{task.App}/requests/{task.RequestId}/cancel", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
        if (response.Status == 200)
        {
            try
            {
                using var doc = JsonDocument.Parse(response.Body);
                return new ProviderCancelResult(Text(doc.RootElement, "status") == "OK");
            }
            catch (JsonException)
            {
                return new ProviderCancelResult(false);
            }
        }
        if (response.Status is 202 or 400 or 404) return new ProviderCancelResult(false);
        throw FromStatus(response.Status, response, false);
    }

    // ---- download ------------------------------------------------------------------------------------------------------

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        var task = TaskId.Parse(providerTaskId);
        using (var status = await FetchStatusAsync(task, key, cancellationToken).ConfigureAwait(false))
        {
            if (Text(status.RootElement, "status") != "COMPLETED" || status.RootElement.TryGetProperty("error_type", out _)
                || status.RootElement.TryGetProperty("error", out var e) && e.ValueKind != JsonValueKind.Null)
                throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração não está concluída com sucesso no provedor.");
        }

        var response = await _queue.SendAsync(HttpMethod.Get, $"/{task.Owner}/{task.App}/requests/{task.RequestId}", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
        if (response.Status is < 200 or >= 300) throw FromStatus(response.Status, response, false);
        Uri url;
        string? declared;
        using (var doc = ParseJson(response, false))
            (url, declared) = FindFile(doc.RootElement);

        var extension = Path.GetExtension(url.AbsolutePath).ToLowerInvariant();
        MediaTypes.TryGetValue(extension, out var byExtension);
        var mediaType = declared ?? byExtension;
        if (byExtension is null) extension = mediaType is null ? ".bin" : ExtensionOf(mediaType);
        Directory.CreateDirectory(destinationDirectory);
        var destination = Path.Combine(destinationDirectory, "fal-" + SafeFileStem(task.RequestId) + extension);
        // Sem credencial: a chave só vai ao host fixo da fila; o CDN é público e a URL só é aceita se o host estiver na lista.
        var size = await CloudHttpClient.DownloadAsync(_handler is null ? null : new NonDisposingHandler(_handler), url, AllowedDownloadHosts, destination, MaxResultBytes, _options, cancellationToken).ConfigureAwait(false);
        return new ProviderResult(destination, mediaType, size);
    }

    private static readonly Dictionary<string, string> MediaTypes = new(StringComparer.Ordinal)
    {
        [".png"] = "image/png", [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".webp"] = "image/webp", [".gif"] = "image/gif",
        [".mp4"] = "video/mp4", [".mov"] = "video/quicktime", [".webm"] = "video/webm", [".mp3"] = "audio/mpeg", [".wav"] = "audio/wav",
    };

    private static string ExtensionOf(string mediaType) => MediaTypes.FirstOrDefault(kv => kv.Value == mediaType && kv.Key != ".jpeg").Key ?? ".bin";

    /// <summary>
    /// A resposta é específica do modelo; os modelos de imagem e vídeo documentados trazem <c>images[]</c>, <c>image</c> ou
    /// <c>video</c> com <c>url</c> e <c>content_type</c>. Qualquer outra forma é esquema inesperado.
    /// </summary>
    private static (Uri Url, string? ContentType) FindFile(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Object)
            foreach (var name in new[] { "video", "videos", "images", "image", "audio" })
            {
                if (!root.TryGetProperty(name, out var value)) continue;
                if (value.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in value.EnumerateArray())
                        if (TryFile(item, out var found)) return found;
                }
                else if (TryFile(value, out var single)) return single;
            }
        throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "O resultado não trouxe um arquivo com url utilizável.");
    }

    private static bool TryFile(JsonElement element, out (Uri Url, string? ContentType) file)
    {
        file = default;
        var url = Text(element, "url");
        if (url is null || !Uri.TryCreate(url, UriKind.Absolute, out var uri)) return false;
        var type = Text(element, "content_type");
        file = (uri, type is not null && MediaTypes.ContainsValue(type) ? type : null);
        return true;
    }

    // ---- ids e respostas -----------------------------------------------------------------------------------------------

    private sealed record ModelId(string Owner, string App, string FullId);

    /// <summary><c>owner/app[/caminho]</c>: cada segmento é simples (sem <c>..</c>), pois vira parte da URL da fila.</summary>
    private static ModelId ParseModelId(string id)
    {
        var parts = id.Split('/');
        if (parts.Length is < 2 or > 6 || parts.Any(p => !SegmentPattern().IsMatch(p) || p.Contains("..", StringComparison.Ordinal)))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de modelo inválido para o fal.ai.");
        return new ModelId(parts[0], parts[1], id);
    }

    /// <summary>
    /// A consulta precisa de owner e app (o caminho completo dá 405), mas o contrato guarda um único texto: o id da tarefa é
    /// <c>owner~app~request_id</c> (o "~" não existe em nomes de owner/app).
    /// </summary>
    private readonly record struct TaskId(string Owner, string App, string RequestId)
    {
        public static string Format(string owner, string app, string requestId) => $"{owner}~{app}~{requestId}";

        public static TaskId Parse(string id)
        {
            var parts = id.Split('~');
            if (parts.Length != 3 || !SegmentPattern().IsMatch(parts[0]) || !SegmentPattern().IsMatch(parts[1])
                || parts[0].Contains("..", StringComparison.Ordinal) || parts[1].Contains("..", StringComparison.Ordinal) || !RequestIdPattern().IsMatch(parts[2]))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de tarefa inválido.");
            return new TaskId(parts[0], parts[1], parts[2]);
        }
    }

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9._-]{0,63}$")]
    private static partial Regex SegmentPattern();

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9-]{7,63}$")]
    private static partial Regex RequestIdPattern();

    /// <summary>Valores de <c>error_type</c> da página request-errors (05/12/2026); outros valores viram só "generation-failed".</summary>
    private static readonly HashSet<string> KnownErrorTypes = new(StringComparer.Ordinal)
    {
        "request_timeout", "startup_timeout", "runner_scheduling_failure", "runner_connection_timeout", "runner_disconnected",
        "runner_connection_refused", "runner_connection_error", "runner_incomplete_response", "runner_server_error",
        "client_disconnected", "client_cancelled", "bad_request", "internal_error",
    };

    /// <summary>Os de status 5xx (não cobrados segundo a página de preços).</summary>
    private static readonly HashSet<string> InfrastructureErrorTypes = new(StringComparer.Ordinal)
    {
        "request_timeout", "startup_timeout", "runner_scheduling_failure", "runner_connection_timeout", "runner_disconnected",
        "runner_connection_refused", "runner_connection_error", "runner_incomplete_response", "runner_server_error", "internal_error",
    };

    private static JsonDocument ParseJson(CloudHttpResponse response, bool ambiguous)
    {
        try { return JsonDocument.Parse(response.Body); }
        catch (JsonException) { throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é JSON.", ambiguous); }
    }

    /// <summary>
    /// Erro por status HTTP. O texto do provedor (<c>detail</c>) nunca entra na mensagem: só o status e o código seguro.
    /// 5xx/408 no envio são ambíguos (a tarefa pode ter sido criada); 4xx são definitivos, exceto 409/429.
    /// </summary>
    private static CloudProviderException FromStatus(int status, CloudHttpResponse response, bool ambiguousOnFailure)
    {
        var code = CloudErrorCodes.FromStatus(status);
        var ambiguous = ambiguousOnFailure && (status >= 500 || status == 408);
        return new CloudProviderException(code, $"O provedor respondeu {status}.", ambiguous, response.RetryAfter, status);
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    public void Dispose()
    {
        _queue.Dispose();
        _platform.Dispose();
    }

    /// <summary>Permite compartilhar um mesmo handler (testes) entre clientes sem que o primeiro Dispose o feche.</summary>
    private sealed class NonDisposingHandler(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        protected override void Dispose(bool disposing) => base.Dispose(false);
    }
}
