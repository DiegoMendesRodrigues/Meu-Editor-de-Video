// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

/// <summary>
/// Adaptador da Kie.ai (agregador, job assíncrono do Market). FONTES (documentação oficial, consultada em 05/12/2026):
/// https://docs.kie.ai (visão geral, limites, retenção), https://docs.kie.ai/market/quickstart,
/// https://docs.kie.ai/market/common/get-task-detail, https://docs.kie.ai/common-api/get-account-credits,
/// https://docs.kie.ai/file-upload-api/quickstart, https://docs.kie.ai/market/flux2/pro-text-to-image e
/// https://docs.kie.ai/market/google/nano-banana-2-lite, preços em https://kie.ai/pricing. Detalhes e lacunas em
/// documentation/NUVEM_ADAPTADORES.md. Fatos usados: API em api.kie.ai com <c>Authorization: Bearer</c>; criar tarefa
/// <c>POST /api/v1/jobs/createTask</c> ({model, input{...}}) → {code, msg, data:{taskId}}; consultar
/// <c>GET /api/v1/jobs/recordInfo?taskId=</c> (state waiting/queuing/generating/success/fail, resultJson com resultUrls);
/// saldo <c>GET /api/v1/chat/credit</c>; upload em kieai.redpandaai.co (arquivos apagados em 24 h); erros chegam com HTTP 200
/// e o código dentro do corpo; resultados ficam 14 dias; 20 pedidos de geração a cada 10 s por conta.
/// NÃO há cancelamento nem chave de idempotência na documentação lida: o cancelamento devolve "não confirmado" e um envio
/// com resposta ambígua exige consulta antes de reenviar.
/// </summary>
internal sealed class KieAiProvider : CloudProviderBase, ICloudBalanceProvider, IDisposable
{
    public const string Id = "kie-ai";
    public const string ApiHost = "api.kie.ai";
    public const string UploadHost = "kieai.redpandaai.co";

    /// <summary>Hosts de resultado vistos nas respostas oficiais; qualquer outro destino de download é recusado.</summary>
    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "tempfile.aiquickdraw.com", "tempfile.redpandaai.co",
    };

    /// <summary>1 crédito ≈ US$ 0,005 (https://kie.ai/pricing, 05/12/2026): custo reportado é aproximado.</summary>
    public const decimal UsdPerCredit = 0.005m;

    private const long MaxUploadBytes = 30L * 1024 * 1024;
    private const long MaxResultBytes = 1024L * 1024 * 1024;

    private readonly CloudHttpClient _api;
    private readonly CloudHttpClient _upload;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ICloudCatalogService? _catalog;

    public KieAiProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
        CloudHttpOptions? options = null, ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _catalog = catalog;
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(60) };
        _api = new CloudHttpClient(ApiHost, _options, handler is null ? null : new NonDisposingHandler(handler), logger);
        _upload = new CloudHttpClient(UploadHost, _options with { RequestTimeout = TimeSpan.FromMinutes(5) }, handler is null ? null : new NonDisposingHandler(handler), logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    private Dictionary<string, string> AuthHeaders(string key) => new() { ["Authorization"] = "Bearer " + key };

    // ---- conexão -------------------------------------------------------------------------------------------------------

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        string? key = null;
        try
        {
            key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, "/api/v1/chat/credit", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ParseEnvelope(response, key, out _);
            return new ProviderConnection(Id, ProviderConnectionStatus.Connected, Clock());
        }
        catch (CloudProviderException ex)
        {
            return ToConnection(ex);
        }
    }

    /// <summary>Créditos restantes (<c>data</c> é um número solto; a Kie.ai não informa o valor em dinheiro).</summary>
    public async Task<ProviderBalance?> GetBalanceAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, "/api/v1/chat/credit", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ParseEnvelope(response, key, out var data);
            return data.ValueKind == JsonValueKind.Number && data.TryGetDecimal(out var amount) && amount >= 0
                ? new ProviderBalance(amount, ProviderBalance.Credits) : null;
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
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");

            CheckInputs(endpoint, request.Inputs);
            var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
            foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
            if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

            var inputObject = new JsonObject();
            foreach (var p in endpoint.Parameters)
            {
                if (p.Type == CloudParameterType.Asset)
                {
                    var assets = request.Inputs.Where(i => i.ParameterName == p.Name).ToList();
                    if (assets.Count == 0) continue;
                    var urls = new List<string>();
                    foreach (var asset in assets) urls.Add(await UploadAsync(asset, key, cancellationToken).ConfigureAwait(false));
                    // Convenção da Kie: parâmetros terminados em "_urls" são listas; os demais recebem uma URL. Um campo que o catálogo declara com
                    // vários arquivos (maxItems > 1), como o image_input do Nano Banana, também é lista.
                    if (p.Name.EndsWith("_urls", StringComparison.Ordinal) || p.MaxItems > 1) inputObject[p.Name] = new JsonArray(urls.Select(u => (JsonNode)JsonValue.Create(u)!).ToArray());
                    else inputObject[p.Name] = urls[0];
                }
                else if (request.Parameters.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw))
                {
                    inputObject[p.Name] = p.Type switch
                    {
                        CloudParameterType.Integer => JsonValue.Create(long.Parse(raw, CultureInfo.InvariantCulture)),
                        CloudParameterType.Number => JsonValue.Create(decimal.Parse(raw, NumberStyles.Number, CultureInfo.InvariantCulture)),
                        CloudParameterType.Boolean => JsonValue.Create(raw == "true"),
                        _ => JsonValue.Create(raw),
                    };
                }
            }

            var body = new JsonObject { ["model"] = request.ProviderModelId, ["input"] = inputObject };
            using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
            var response = await _api.SendAsync(HttpMethod.Post, "/api/v1/jobs/createTask", null, content, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ParseEnvelope(response, key, out var data, ambiguousOnFailure: true);
            // Criar a tarefa NÃO significa geração concluída: só devolvemos o id para consulta.
            if (data.ValueKind != JsonValueKind.Object || !data.TryGetProperty("taskId", out var id) || id.ValueKind != JsonValueKind.String
                || string.IsNullOrWhiteSpace(id.GetString()))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação não trouxe taskId.", ambiguous: true);
            return new ProviderSubmitResult(true, id.GetString());
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    /// <summary>Envia o arquivo ao host de upload da Kie (gratuito; apagado em 24 h) e devolve a URL a usar na tarefa.</summary>
    private async Task<string> UploadAsync(AiInputAsset asset, string key, CancellationToken ct)
    {
        // Limites dos campos de referência do Seedance 2 Mini (https://docs.kie.ai/market/bytedance/seedance-2-mini): imagem jpeg, png, webp
        // ou gif até 30 MB; vídeo mp4 ou mov até 50 MB; áudio wav ou mp3 até 15 MB. O upload (stream) diz aceitar "imagens, vídeos...";
        // áudio não está citado: se o provedor recusar, o envio falha sem custo.
        var limit = asset.MediaType switch
        {
            "image/jpeg" or "image/png" or "image/webp" or "image/gif" => MaxUploadBytes,
            "video/mp4" or "video/quicktime" => 50L * 1024 * 1024,
            "audio/mpeg" or "audio/wav" => 15L * 1024 * 1024,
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
        form.Add(new StringContent("meu-editor-de-video"), "uploadPath");
        form.Add(new StringContent(name), "fileName");
        var response = await _upload.SendAsync(HttpMethod.Post, "/api/file-stream-upload", null, form, AuthHeaders(key), key, ct).ConfigureAwait(false);
        using var doc = ParseUploadEnvelope(response, key);
        if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object
            || !data.TryGetProperty("downloadUrl", out var url) || url.ValueKind != JsonValueKind.String
            || !Uri.TryCreate(url.GetString(), UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta do upload não trouxe uma URL HTTPS.");
        return uri.AbsoluteUri;
    }

    // ---- consulta ------------------------------------------------------------------------------------------------------

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        using var doc = await FetchRecordAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false);
        var data = doc.RootElement.GetProperty("data");
        var state = Text(data, "state");
        decimal? cost = data.TryGetProperty("creditsConsumed", out var c) && c.ValueKind == JsonValueKind.Number && c.TryGetDecimal(out var credits) && credits >= 0
            ? credits * UsdPerCredit : null;
        switch (state)
        {
            case "waiting" or "queuing": return new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null);
            case "generating": return new ProviderJobSnapshot(AiJobStatus.Running, null, null, null);
            case "success": return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, cost, null);
            case "fail":
                var failCode = Text(data, "failCode");
                var safe = failCode is { Length: > 0 and <= 4 } && failCode.All(char.IsAsciiDigit) ? $"{CloudErrorCodes.GenerationFailed}-{failCode}" : CloudErrorCodes.GenerationFailed;
                Logger?.LogInformation("Kie.ai: tarefa falhou ({Code}).", safe);
                return new ProviderJobSnapshot(AiJobStatus.Failed, null, cost ?? 0m, safe);
            default:
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Estado de tarefa desconhecido na resposta.");
        }
    }

    private async Task<JsonDocument> FetchRecordAsync(string taskId, string key, CancellationToken ct)
    {
        RequireTaskId(taskId);
        var response = await _api.SendAsync(HttpMethod.Get, "/api/v1/jobs/recordInfo", "taskId=" + Uri.EscapeDataString(taskId), null, AuthHeaders(key), key, ct).ConfigureAwait(false);
        var doc = ParseEnvelope(response, key, out var data);
        if (data.ValueKind != JsonValueKind.Object || Text(data, "state") is null)
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem estado.");
        }
        return doc;
    }

    // ---- cancelamento --------------------------------------------------------------------------------------------------

    /// <summary>Sem endpoint de cancelamento na documentação: só o acompanhamento é interrompido (<c>Confirmed = false</c>).</summary>
    public override Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    // ---- download ------------------------------------------------------------------------------------------------------

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        Uri url;
        using (var doc = await FetchRecordAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false))
        {
            var data = doc.RootElement.GetProperty("data");
            if (Text(data, "state") != "success") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            url = ResultUrl(data);
        }
        var extension = Path.GetExtension(url.AbsolutePath).ToLowerInvariant();
        if (!MediaTypes.TryGetValue(extension, out var mediaType)) (extension, mediaType) = (".bin", null);
        Directory.CreateDirectory(destinationDirectory);
        var destination = Path.Combine(destinationDirectory, "kie-" + SafeFileStem(providerTaskId) + extension);
        // Sem credencial: a chave só vai ao host fixo da API.
        var size = await CloudHttpClient.DownloadAsync(_handler is null ? null : new NonDisposingHandler(_handler), url, AllowedDownloadHosts, destination, MaxResultBytes, _options, cancellationToken).ConfigureAwait(false);
        return new ProviderResult(destination, mediaType, size);
    }

    private static readonly Dictionary<string, string> MediaTypes = new(StringComparer.Ordinal)
    {
        [".png"] = "image/png", [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".webp"] = "image/webp", [".gif"] = "image/gif",
        [".mp4"] = "video/mp4", [".mov"] = "video/quicktime", [".webm"] = "video/webm", [".mp3"] = "audio/mpeg", [".wav"] = "audio/wav",
    };

    /// <summary><c>resultJson</c> é uma STRING com JSON ({"resultUrls":[...]}); parse em duas etapas.</summary>
    private static Uri ResultUrl(JsonElement data)
    {
        var resultJson = Text(data, "resultJson");
        if (string.IsNullOrWhiteSpace(resultJson)) throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem resultJson.");
        try
        {
            using var result = JsonDocument.Parse(resultJson);
            if (result.RootElement.ValueKind == JsonValueKind.Object && result.RootElement.TryGetProperty("resultUrls", out var urls) && urls.ValueKind == JsonValueKind.Array)
                foreach (var u in urls.EnumerateArray())
                    if (u.ValueKind == JsonValueKind.String && Uri.TryCreate(u.GetString(), UriKind.Absolute, out var uri)) return uri;
        }
        catch (JsonException)
        {
            // cai no erro de esquema abaixo
        }
        throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "resultJson sem resultUrls utilizáveis.");
    }

    // ---- respostas -----------------------------------------------------------------------------------------------------

    /// <summary>
    /// Envelope da Kie: HTTP 200 com <c>{code, msg, data}</c>; falhas vêm no <c>code</c> (e também em status HTTP ≠ 200).
    /// </summary>
    private static JsonDocument ParseEnvelope(CloudHttpResponse response, string key, out JsonElement data, bool ambiguousOnFailure = false)
    {
        if (response.Status != 200) throw FromStatus(response.Status, response, key, ambiguousOnFailure);
        JsonDocument doc;
        try { doc = JsonDocument.Parse(response.Body); }
        catch (JsonException) { throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é JSON.", ambiguous: ambiguousOnFailure); }
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("code", out var code) || code.ValueKind != JsonValueKind.Number || !code.TryGetInt32(out var number))
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor sem o campo code.", ambiguous: ambiguousOnFailure);
        }
        if (number != 200)
        {
            var ex = FromStatus(number, response, key, ambiguousOnFailure, Text(root, "msg"));
            doc.Dispose();
            throw ex;
        }
        data = root.TryGetProperty("data", out var d) ? d : default;
        return doc;
    }

    private static JsonDocument ParseUploadEnvelope(CloudHttpResponse response, string key)
    {
        var doc = ParseEnvelope(response, key, out _);
        if (doc.RootElement.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.False)
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.BadRequest, "O upload foi recusado pelo provedor.");
        }
        return doc;
    }

    private static CloudProviderException FromStatus(int status, CloudHttpResponse response, string key, bool ambiguousOnFailure, string? message = null)
    {
        var code = CloudErrorCodes.FromStatus(status);
        var text = $"O provedor respondeu {status}" + (message is null ? "." : ": " + CloudRedaction.Snippet(message, 160, key));
        // 5xx/408: a tarefa pode ter sido criada. 4xx: definitivamente rejeitada.
        var ambiguous = ambiguousOnFailure && (status >= 500 || status == 408);
        return new CloudProviderException(code, text, ambiguous, response.RetryAfter, status).WithProviderMessage(message, key);
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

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
