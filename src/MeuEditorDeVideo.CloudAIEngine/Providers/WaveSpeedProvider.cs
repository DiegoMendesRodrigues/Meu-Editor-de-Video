// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Net.Http.Headers;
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
/// Adaptador da WaveSpeedAI (agregador multimodal, imagem e vídeo, tarefa assíncrona). FONTES (documentação oficial,
/// consultada em 05/12/2026): https://wavespeed.ai/docs/rest-api (base e autenticação), /docs/submit-task, /docs/get-result,
/// /docs/errors-retries-timeouts, /docs/error-codes, /docs/upload-files-api, /docs/check-balance, /docs/delete-task,
/// /docs/how-to-use-webhooks, /docs/sync-mode, /docs/pricing-api, /docs/refund-policy, /docs/data-retention-policy e as páginas
/// de modelo https://wavespeed.ai/docs/docs-api/flux-dev, https://wavespeed.ai/models/wavespeed-ai/wan-2.2/t2v-720p/llms.txt e
/// https://wavespeed.ai/models/wavespeed-ai/wan-2.2/i2v-720p/llms.txt. Detalhes e lacunas: fragmento de catálogo entregue com o adaptador.
/// Fatos usados: API em api.wavespeed.ai com <c>Authorization: Bearer</c>; criar tarefa <c>POST /api/v3/{model_id}</c> com os
/// parâmetros no corpo JSON (sem envelope "input") → {code, message, data:{id, status:"created", urls:{get}}}; consultar
/// <c>GET /api/v3/predictions/{id}/result</c> (status created/processing/completed/failed/cancelled/timeout/deleted; outputs
/// com as URLs; error e code em falha); saldo <c>GET /api/v3/balance</c>; upload legado <c>POST /api/v3/media/upload/binary</c>
/// (multipart "file", até 100 MB, arquivos mantidos 7 dias); resultados ficam 7 dias. A documentação manda NÃO reenviar o POST
/// de criação sozinho (a tarefa pode ter sido criada e cobrada) e consultar o histórico antes; aqui o erro ambíguo sobe como
/// exceção ambígua e o orquestrador decide. NÃO há cancelamento (o endpoint de exclusão só apaga tarefas já terminadas). Não
/// usamos <c>enable_sync_mode</c>, webhooks (<c>standard_webhook</c>) nem base64: só criação e consulta. O upload "direto"
/// (/media/uploads) grava num host de armazenamento de terceiros devolvido na resposta, por isso não é usado: só o upload legado,
/// que fica no host fixo da API.
/// INCERTO: a documentação não informa o host das URLs de saída (<c>outputs</c>); <c>cdn.wavespeed.ai</c> foi visto só em
/// resumo de busca e precisa ser confirmado com uma chamada real. Se for outro, o download é recusado (falha segura).
/// </summary>
internal sealed partial class WaveSpeedProvider : CloudProviderBase, ICloudBalanceProvider, IDisposable
{
    public const string Id = "wavespeed";
    public const string ApiHost = "api.wavespeed.ai";
    public const string PathPrefix = "/api/v3/";

    /// <summary>Hosts de resultado permitidos (ver INCERTO acima); qualquer outro destino de download é recusado.</summary>
    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "cdn.wavespeed.ai",
    };

    /// <summary>
    /// A WaveSpeedAI entrega os arquivos por distribuições CloudFront cujo nome muda (decisão do usuário: liberar o domínio
    /// <c>cloudfront.net</c> inteiro, só HTTPS na porta padrão, sem a chave de API). Qualquer conta da Amazon cria um endereço desses.
    /// </summary>
    private const string ResultCdnSuffix = ".cloudfront.net";

    private const long MaxUploadBytes = 30L * 1024 * 1024;

    /// <summary>Teto do upload legado para vídeo e áudio (documentação: 100 MB).</summary>
    private const long MaxMediaUploadBytes = 100L * 1024 * 1024;
    private const long MaxResultBytes = 1024L * 1024 * 1024;

    private readonly CloudHttpClient _api;
    private readonly CloudHttpClient _upload;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ICloudCatalogService? _catalog;

    public WaveSpeedProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
        CloudHttpOptions? options = null, ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _catalog = catalog;
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(60) };
        _api = new CloudHttpClient(ApiHost, _options, handler is null ? null : new NonDisposingHandler(handler), logger);
        _upload = new CloudHttpClient(ApiHost, _options with { RequestTimeout = TimeSpan.FromMinutes(5) }, handler is null ? null : new NonDisposingHandler(handler), logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    private static Dictionary<string, string> AuthHeaders(string key) => new() { ["Authorization"] = "Bearer " + key };

    // ---- conexão -------------------------------------------------------------------------------------------------------

    /// <summary>Consulta o saldo (a documentação restringe o endpoint a chaves de certos papéis; 403 aparece como "limitada").</summary>
    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, PathPrefix + "balance", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ParseBody(response, key, false);
            CheckCode(doc.RootElement, key, required: true, ambiguousOnFailure: false);
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object
                || !data.TryGetProperty("balance", out var balance) || balance.ValueKind != JsonValueKind.Number)
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta de saldo veio sem balance.");
            return new ProviderConnection(Id, ProviderConnectionStatus.Connected, Clock());
        }
        catch (CloudProviderException ex)
        {
            return ToConnection(ex);
        }
    }

    /// <summary>Saldo em dólares (<c>data.balance</c>, "Account balance in USD").</summary>
    public async Task<ProviderBalance?> GetBalanceAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, PathPrefix + "balance", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ParseBody(response, key, false);
            CheckCode(doc.RootElement, key, required: true, ambiguousOnFailure: false);
            return doc.RootElement.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object
                && data.TryGetProperty("balance", out var balance) && balance.ValueKind == JsonValueKind.Number && balance.TryGetDecimal(out var amount) && amount >= 0
                ? new ProviderBalance(amount, "USD") : null;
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
            if (!WaveSpeedModelId().IsMatch(request.ProviderModelId))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de modelo fora do padrão da WaveSpeedAI.");
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            // O host é fixo; o catálogo só escolhe o modelo. O caminho precisa ser exatamente /api/v3/{modelo do pedido}.
            if (endpoint.Path != PathPrefix + request.ProviderModelId || endpoint.HttpMethod != "POST")
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não corresponde ao modelo do pedido.");

            CheckInputs(endpoint, request.Inputs);
            var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
            foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
            if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

            var body = new JsonObject();
            foreach (var p in endpoint.Parameters)
            {
                if (p.Type == CloudParameterType.Asset)
                {
                    var assets = request.Inputs.Where(i => i.ParameterName == p.Name).ToList();
                    if (assets.Count == 0) continue;
                    var urls = new List<string>();
                    foreach (var asset in assets) urls.Add(await UploadAsync(asset, key, cancellationToken).ConfigureAwait(false));
                    // Campos de lista (reference_images, reference_videos, reference_audios) levam um array de URLs; os demais, uma URL.
                    if (p.MaxItems > 1) body[p.Name] = new JsonArray(urls.Select(u => (JsonNode)JsonValue.Create(u)!).ToArray());
                    else body[p.Name] = urls[0];
                }
                else if (request.Parameters.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw))
                {
                    if (p.Name == "size" && !SizePattern().IsMatch(raw))
                        throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O tamanho precisa ter o formato largura*altura.");
                    body[p.Name] = p.Type switch
                    {
                        CloudParameterType.Integer => JsonValue.Create(long.Parse(raw, CultureInfo.InvariantCulture)),
                        CloudParameterType.Number => JsonValue.Create(decimal.Parse(raw, NumberStyles.Number, CultureInfo.InvariantCulture)),
                        CloudParameterType.Boolean => JsonValue.Create(raw == "true"),
                        _ => JsonValue.Create(raw),
                    };
                }
            }

            using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
            // Sem query: nada de enable_sync_mode, enable_base64_output nem standard_webhook.
            var response = await _api.SendAsync(HttpMethod.Post, endpoint.Path, null, content, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ParseBody(response, key, ambiguousOnFailure: true);
            CheckCode(doc.RootElement, key, required: true, ambiguousOnFailure: true);
            // Criar a tarefa NÃO significa geração concluída: só devolvemos o id para consulta.
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object
                || Text(data, "id") is not { Length: > 0 } id || !TaskIdOk(id))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação não trouxe um id de tarefa utilizável.", ambiguous: true);
            return new ProviderSubmitResult(true, id);
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    /// <summary>Upload legado ao host fixo da API (multipart "file"; arquivo mantido 7 dias) e devolve a URL a usar na tarefa.</summary>
    private async Task<string> UploadAsync(AiInputAsset asset, string key, CancellationToken ct)
    {
        // Tipos do upload legado (https://wavespeed.ai/docs/upload-files-api): imagem, vídeo e áudio; até 100 MB. O limite de 30 MB
        // continua valendo para imagem; vídeo e áudio têm o teto do upload.
        var limit = asset.MediaType switch
        {
            "image/jpeg" or "image/png" or "image/webp" or "image/gif" => MaxUploadBytes,
            "video/mp4" or "video/quicktime" or "video/webm" or "audio/mpeg" or "audio/wav" => MaxMediaUploadBytes,
            _ => throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de arquivo não aceito para envio."),
        };
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > limit)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que o limite de envio.");
        var name = SafeFileStem(Path.GetFileName(asset.FileName));
        await using var stream = asset.OpenRead();
        using var form = new MultipartFormDataContent();
        var file = new StreamContent(stream);
        file.Headers.ContentType = new MediaTypeHeaderValue(asset.MediaType);
        form.Add(file, "file", name);
        var response = await _upload.SendAsync(HttpMethod.Post, PathPrefix + "media/upload/binary", null, form, AuthHeaders(key), key, ct).ConfigureAwait(false);
        using var doc = ParseBody(response, key, false);
        CheckCode(doc.RootElement, key, required: false, ambiguousOnFailure: false);
        // A documentação diz que os metadados vêm direto; aceitamos também dentro de "data".
        var meta = doc.RootElement.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object ? d : doc.RootElement;
        if (Text(meta, "download_url") is not { } url || !Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta do upload não trouxe uma URL HTTPS.");
        return uri.AbsoluteUri;
    }

    // ---- consulta ------------------------------------------------------------------------------------------------------

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        using var doc = await FetchRecordAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false);
        var record = Record(doc.RootElement);
        var status = Text(record, "status")!;
        switch (status)
        {
            case "created": return new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null);
            case "completed": return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null);
            case "cancelled": return new ProviderJobSnapshot(AiJobStatus.Cancelled, null, null, null);
            case "timeout": return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, CloudErrorCodes.Timeout);
            case "deleted": return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, CloudErrorCodes.NotFound);
            case "failed":
                var failCode = record.TryGetProperty("code", out var c) && c.ValueKind == JsonValueKind.Number && c.TryGetInt32(out var n) && n is > 0 and <= 9999
                    ? n.ToString(CultureInfo.InvariantCulture) : null;
                var safe = failCode is null ? CloudErrorCodes.GenerationFailed : $"{CloudErrorCodes.GenerationFailed}-{failCode}";
                Logger?.LogInformation("WaveSpeedAI: tarefa falhou ({Code}).", safe);
                return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, safe);
            default:
                // A documentação manda continuar consultando em qualquer outro estado (ex.: processing).
                return new ProviderJobSnapshot(AiJobStatus.Running, null, null, null);
        }
    }

    private async Task<JsonDocument> FetchRecordAsync(string taskId, string key, CancellationToken ct)
    {
        RequireTaskId(taskId);
        var response = await _api.SendAsync(HttpMethod.Get, PathPrefix + "predictions/" + Uri.EscapeDataString(taskId) + "/result", null, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
        var doc = ParseBody(response, key, false);
        try
        {
            // Resposta normal: {code, message, data:{...}}. Falha de tarefa pode vir sem envelope (code = código da tarefa).
            if (doc.RootElement.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object)
                CheckCode(doc.RootElement, key, required: true, ambiguousOnFailure: false);
            var status = Text(Record(doc.RootElement), "status");
            if (status is null || !StatusPattern().IsMatch(status))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem um status utilizável.");
            return doc;
        }
        catch
        {
            doc.Dispose();
            throw;
        }
    }

    private static JsonElement Record(JsonElement root) =>
        root.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object ? d : root;

    // ---- cancelamento --------------------------------------------------------------------------------------------------

    /// <summary>Sem endpoint de cancelamento (o de exclusão só apaga tarefas terminadas e não reembolsa): só o acompanhamento é interrompido.</summary>
    public override Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    // ---- download ------------------------------------------------------------------------------------------------------

    /// <summary>Baixa só a primeira saída (todas são cobradas: <c>num_images</c> &gt; 1 exige tratamento futuro no orquestrador).</summary>
    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        Uri url;
        using (var doc = await FetchRecordAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false))
        {
            var record = Record(doc.RootElement);
            if (Text(record, "status") != "completed") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            url = ResultUrl(record);
        }
        var extension = Path.GetExtension(url.AbsolutePath).ToLowerInvariant();
        if (!MediaTypes.TryGetValue(extension, out var mediaType)) (extension, mediaType) = (".bin", null);
        Directory.CreateDirectory(destinationDirectory);
        var destination = Path.Combine(destinationDirectory, "wavespeed-" + SafeFileStem(providerTaskId) + extension);
        // Sem credencial: a chave só vai ao host fixo da API.
        var hosts = url.Host.EndsWith(ResultCdnSuffix, StringComparison.OrdinalIgnoreCase) && url.Host.Length > ResultCdnSuffix.Length
            ? new HashSet<string>(AllowedDownloadHosts, StringComparer.OrdinalIgnoreCase) { url.Host }
            : AllowedDownloadHosts;
        try
        {
            var size = await CloudHttpClient.DownloadAsync(_handler is null ? null : new NonDisposingHandler(_handler), url, hosts, destination, MaxResultBytes, _options, cancellationToken).ConfigureAwait(false);
            return new ProviderResult(destination, mediaType, size);
        }
        catch (CloudProviderException ex) when (ex.Code == CloudErrorCodes.HostNotAllowed)
        {
            ex.WithProviderMessage(url.Host); // só o nome do host (não é segredo): permite ao usuário e à equipe ver qual foi recusado
            throw;
        }
    }

    private static readonly Dictionary<string, string> MediaTypes = new(StringComparer.Ordinal)
    {
        [".png"] = "image/png", [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".webp"] = "image/webp", [".gif"] = "image/gif",
        [".mp4"] = "video/mp4", [".mov"] = "video/quicktime", [".webm"] = "video/webm", [".mp3"] = "audio/mpeg", [".wav"] = "audio/wav",
    };

    /// <summary><c>outputs</c> é um array de strings (URLs, para os modelos de imagem e vídeo); só a primeira URL absoluta é usada.</summary>
    private static Uri ResultUrl(JsonElement record)
    {
        if (record.TryGetProperty("outputs", out var outputs) && outputs.ValueKind == JsonValueKind.Array)
            foreach (var o in outputs.EnumerateArray())
                if (o.ValueKind == JsonValueKind.String && Uri.TryCreate(o.GetString(), UriKind.Absolute, out var uri)) return uri;
        throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem outputs utilizáveis.");
    }

    // ---- respostas -----------------------------------------------------------------------------------------------------

    /// <summary>HTTP ≠ 200 vira erro (com o texto do provedor só redigido e curto); corpo precisa ser um objeto JSON.</summary>
    private static JsonDocument ParseBody(CloudHttpResponse response, string key, bool ambiguousOnFailure)
    {
        if (response.Status != 200) throw FromStatus(response.Status, response, key, ambiguousOnFailure, BodyMessage(response.Body));
        JsonDocument doc;
        try { doc = JsonDocument.Parse(response.Body); }
        catch (JsonException) { throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é JSON.", ambiguous: ambiguousOnFailure); }
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é um objeto JSON.", ambiguous: ambiguousOnFailure);
        }
        return doc;
    }

    /// <summary>Envelope {code, message, data}: <c>code</c> 200 = sucesso; falhas vêm em HTTP ≠ 200 e podem repetir o código no corpo.</summary>
    private static void CheckCode(JsonElement root, string key, bool required, bool ambiguousOnFailure)
    {
        if (!root.TryGetProperty("code", out var code) || code.ValueKind != JsonValueKind.Number || !code.TryGetInt32(out var number))
        {
            if (required) throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor sem o campo code.", ambiguous: ambiguousOnFailure);
            return;
        }
        if (number == 200) return;
        var message = Text(root, "message");
        if (number == 1407) throw new CloudProviderException(CloudErrorCodes.Billing, "O provedor informou créditos insuficientes: " + CloudRedaction.Snippet(message, 160, key));
        if (number is >= 400 and < 600)
            throw new CloudProviderException(CloudErrorCodes.FromStatus(number), $"O provedor respondeu {number}: " + CloudRedaction.Snippet(message, 160, key),
                ambiguousOnFailure && (number >= 500 || number == 408), null, number);
        throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Código inesperado no corpo da resposta.", ambiguous: ambiguousOnFailure);
    }

    private static string? BodyMessage(byte[] body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.ValueKind == JsonValueKind.Object ? Text(doc.RootElement, "message") ?? Text(doc.RootElement, "error") : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static CloudProviderException FromStatus(int status, CloudHttpResponse response, string key, bool ambiguousOnFailure, string? message)
    {
        var code = CloudErrorCodes.FromStatus(status);
        var text = $"O provedor respondeu {status}" + (message is null ? "." : ": " + CloudRedaction.Snippet(message, 160, key));
        // 5xx/408: a tarefa pode ter sido criada e cobrada. 4xx (e 429): rejeitada antes de criar.
        var ambiguous = ambiguousOnFailure && (status >= 500 || status == 408);
        return new CloudProviderException(code, text, ambiguous, response.RetryAfter, status).WithProviderMessage(message, key);
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static bool TaskIdOk(string id) => id.Length <= 128 && TaskIdRegex().IsMatch(id);

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9._-]{0,127}$")]
    private static partial Regex TaskIdRegex();

    /// <summary>Ids de modelo da WaveSpeedAI: 2 a 4 segmentos separados por "/" (ex.: wavespeed-ai/wan-2.2/t2v-720p), sem "..".</summary>
    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9_-]*(\.[A-Za-z0-9_-]+)*(/[A-Za-z0-9][A-Za-z0-9_-]*(\.[A-Za-z0-9_-]+)*){1,3}$")]
    private static partial Regex WaveSpeedModelId();

    [GeneratedRegex(@"^\d{2,5}\*\d{2,5}$")]
    private static partial Regex SizePattern();

    [GeneratedRegex(@"^[a-z_]{1,32}$")]
    private static partial Regex StatusPattern();

    public void Dispose()
    {
        _api.Dispose();
        _upload.Dispose();
    }

    /// <summary>Permite compartilhar um mesmo handler (testes) entre clientes sem que o primeiro Dispose o feche.</summary>
    private sealed class NonDisposingHandler(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        protected override void Dispose(bool disposing) => base.Dispose(false);
    }
}
