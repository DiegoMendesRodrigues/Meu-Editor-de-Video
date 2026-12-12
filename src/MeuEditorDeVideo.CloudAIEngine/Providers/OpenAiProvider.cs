// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

/// <summary>
/// Adaptador da API da OpenAI: geração de texto (<c>POST /v1/responses</c>), de imagem (<c>POST /v1/images/generations</c>) e
/// transcrição de áudio (<c>POST /v1/audio/transcriptions</c>, multipart, até 25 MB; guia speech-to-text e referência da API,
/// consultados em 12/12/2026), todas operações SÍNCRONAS. Só o modelo <c>gpt-transcribe</c> é aceito.
/// A transcrição sempre pede <c>json</c> e entrega TEXTO (.txt); <c>srt</c>/<c>vtt</c>/<c>verbose_json</c> não são pedidos. FONTES (documentação oficial, consultada em 05/12/2026):
/// https://developers.openai.com/api/reference/overview (Bearer, <c>x-request-id</c>, <c>X-Client-Request-Id</c>, base v1),
/// https://developers.openai.com/api/docs/guides/error-codes (401, 403, 429 com variantes de crédito/limite de gasto, 500, 503),
/// https://developers.openai.com/api/reference/resources/responses/methods/create (corpo, <c>store</c> padrão true, saída
/// <c>output[]</c> com <c>output_text</c>/<c>refusal</c>, <c>error</c>, <c>incomplete_details</c>),
/// https://developers.openai.com/api/reference/resources/images/methods/generate (modelos GPT image devolvem SEMPRE base64 em
/// <c>data[].b64_json</c>; não há URL de download), https://developers.openai.com/api/reference/resources/models/methods/list,
/// https://developers.openai.com/api/docs/guides/your-data (dados da API não treinam modelos por padrão; logs de abuso por até
/// 30 dias; respostas armazenadas por pelo menos 30 dias quando <c>store</c> é true) e
/// https://developers.openai.com/api/docs/pricing (preços por 1M de tokens).
/// Decisões: o texto vai com <c>store=false</c> (não pede retenção de estado); o host é fixo; como imagens vêm em base64, o
/// adaptador NUNCA baixa URL alguma (uma resposta só com <c>url</c> é recusada); sem chave de idempotência nem cancelamento de
/// requisição síncrona na documentação lida (o <c>X-Client-Request-Id</c> serve só para suporte rastrear um timeout), então o
/// cancelamento devolve "não confirmado" e um timeout após o envio é ambíguo. Lacunas: o campo <c>status</c> e o bloco
/// <c>usage</c> do objeto de resposta não puderam ser lidos por inteiro na página (que é muito grande), e a página de preços
/// não traz preço por imagem. NÃO foi validado com chave real nesta fase.
/// </summary>
internal sealed partial class OpenAiProvider : CloudProviderBase, IDisposable
{
    public const string Id = "openai";
    public const string ApiHost = "api.openai.com";

    private const int MaxStoredResults = 16;
    private const int MaxImagePromptChars = 32_000;
    private const int MaxTextPromptChars = 200_000;
    private const int MaxSystemChars = 20_000;
    private const int MinOutputTokens = 16;
    private const int MaxOutputTokens = 32_768;
    private const int DefaultOutputTokens = 4096;

    private static readonly string[] ImageSizes = ["auto", "1024x1024", "1536x1024", "1024x1536"];
    private static readonly string[] ImageQualities = ["auto", "low", "medium", "high"];
    private static readonly string[] ImageFormats = ["png", "jpeg", "webp"];

    /// <summary>Códigos de erro 429 que são crédito/limite de gasto (esperar não resolve) e não limite de ritmo.</summary>
    private static readonly HashSet<string> BillingCodes = new(StringComparer.Ordinal)
    {
        "insufficient_quota", "credit_balance_exhausted", "organization_spend_limit_exceeded", "project_spend_limit_exceeded",
        "api_key_spend_limit_exceeded", "organization_usage_limit_exceeded",
    };

    /// <summary>Limite do arquivo enviado à transcrição (guia speech-to-text: "Files can be up to 25 MB").</summary>
    public const long MaxTranscriptionBytes = 25L * 1024 * 1024;
    private const int MaxTranscriptionPromptChars = 500;
    private const int MaxSegments = 20_000;

    /// <summary>Tipo de mídia aceito para envio e a extensão que a API reconhece (flac, mp3, mp4, m4a, ogg, wav, webm).</summary>
    private static readonly Dictionary<string, string> TranscriptionMediaTypes = new(StringComparer.Ordinal)
    {
        ["audio/mpeg"] = ".mp3", ["audio/wav"] = ".wav", ["audio/x-wav"] = ".wav", ["audio/mp4"] = ".m4a", ["audio/x-m4a"] = ".m4a",
        ["audio/flac"] = ".flac", ["audio/ogg"] = ".ogg", ["audio/webm"] = ".webm", ["video/mp4"] = ".mp4", ["video/webm"] = ".webm",
    };

    private const string ModelTranscribe = "gpt-transcribe";
    [GeneratedRegex("^[A-Za-z]{2,3}(-[A-Za-z]{2})?$")]
    private static partial Regex LanguagePattern();

    private sealed record StoredResult(byte[] Bytes, string MediaType, string Extension, string? ErrorCode);

    private readonly CloudHttpClient _api;
    private readonly ConcurrentDictionary<string, StoredResult> _results = new(StringComparer.Ordinal);

    public OpenAiProvider(ISecretStore? secrets, HttpMessageHandler? handler = null, CloudHttpOptions? options = null,
        ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _api = new CloudHttpClient(ApiHost, options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(300), MaxResponseBytes = 64L * 1024 * 1024 }, handler, logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    private static Dictionary<string, string> Headers(string key, Guid? clientRequestId = null)
    {
        var headers = new Dictionary<string, string> { ["Authorization"] = "Bearer " + key };
        if (clientRequestId is { } id) headers["X-Client-Request-Id"] = id.ToString("N");
        return headers;
    }

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, "/v1/models", null, null, Headers(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status != 200) throw FromResponse(response, key, ambiguousOnFailure: false);
            using var doc = ParseJson(response, ambiguous: false);
            if (Str(doc.RootElement, "object") != "list" || !doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A lista de modelos veio em formato inesperado.");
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
            return request.CapabilityId switch
            {
                CloudCapabilities.TextGeneration or CloudCapabilities.PromptGeneration => await SubmitTextAsync(request, key, cancellationToken).ConfigureAwait(false),
                CloudCapabilities.TextToImage => await SubmitImageAsync(request, key, cancellationToken).ConfigureAwait(false),
                CloudCapabilities.SpeechToText => await SubmitTranscriptionAsync(request, key, cancellationToken).ConfigureAwait(false),
                _ => throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Capacidade não suportada por este adaptador."),
            };
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    // ---- texto (Responses API) ------------------------------------------------------------------------------------------

    private async Task<ProviderSubmitResult> SubmitTextAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var prompt = RequiredText(request, "prompt", MaxTextPromptChars);
        var maxTokens = DefaultOutputTokens;
        if (request.Parameters.TryGetValue("max_output_tokens", out var raw) && !string.IsNullOrWhiteSpace(raw)
            && (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out maxTokens) || maxTokens is < MinOutputTokens or > MaxOutputTokens))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "max_output_tokens fora do intervalo permitido.");

        var body = new JsonObject
        {
            ["model"] = request.ProviderModelId,
            ["input"] = prompt,
            ["max_output_tokens"] = maxTokens,
            ["store"] = false, // sem retenção de estado de aplicação pedida pelo aplicativo
        };
        if (request.Parameters.TryGetValue("system", out var system) && !string.IsNullOrWhiteSpace(system))
        {
            if (system.Length > MaxSystemChars) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "A instrução de sistema é longa demais.");
            body["instructions"] = system;
        }

        using var response = await PostAsync("/v1/responses", body, request.JobId, key, ct).ConfigureAwait(false);
        var root = response.RootElement;
        if (root.ValueKind != JsonValueKind.Object || Str(root, "object") != "response" || !root.TryGetProperty("output", out var output) || output.ValueKind != JsonValueKind.Array)
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não é um objeto de resposta da OpenAI.", ambiguous: true);

        var status = Str(root, "status");
        if (status is not (null or "completed" or "incomplete" or "failed"))
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta veio em um estado não esperado para operação síncrona.", ambiguous: true);

        var text = new StringBuilder();
        var refused = false;
        foreach (var item in output.EnumerateArray())
        {
            if (Str(item, "type") != "message" || !item.TryGetProperty("content", out var parts) || parts.ValueKind != JsonValueKind.Array) continue;
            foreach (var part in parts.EnumerateArray())
            {
                switch (Str(part, "type"))
                {
                    case "output_text" when Str(part, "text") is { } t: text.Append(t); break;
                    case "refusal": refused = true; break;
                }
            }
        }
        var taskId = TaskIdFrom(Str(root, "id"), "resp_");
        if (refused && text.Length == 0) return Store(taskId, new StoredResult([], "text/plain", ".txt", CloudErrorCodes.Refused));
        if (status == "failed" || root.TryGetProperty("error", out var err) && err.ValueKind == JsonValueKind.Object)
            return Store(taskId, new StoredResult([], "text/plain", ".txt", CloudErrorCodes.GenerationFailed));
        if (text.Length == 0)
        {
            var reason = root.TryGetProperty("incomplete_details", out var inc) ? Str(inc, "reason") : null;
            return Store(taskId, new StoredResult([], "text/plain", ".txt", reason == "content_filter" ? CloudErrorCodes.Refused : CloudErrorCodes.UnexpectedSchema));
        }
        return Store(taskId, new StoredResult(new UTF8Encoding(false).GetBytes(text.ToString()), "text/plain; charset=utf-8", ".txt", null));
    }

    // ---- imagem (Images API) --------------------------------------------------------------------------------------------

    private async Task<ProviderSubmitResult> SubmitImageAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var prompt = RequiredText(request, "prompt", MaxImagePromptChars);
        var size = Choice(request, "size", ImageSizes);
        var quality = Choice(request, "quality", ImageQualities);
        var format = Choice(request, "output_format", ImageFormats) ?? "png";

        var body = new JsonObject { ["model"] = request.ProviderModelId, ["prompt"] = prompt, ["n"] = 1, ["output_format"] = format };
        if (size is not null) body["size"] = size;
        if (quality is not null) body["quality"] = quality;

        using var response = await PostAsync("/v1/images/generations", body, request.JobId, key, ct).ConfigureAwait(false);
        var root = response.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array || data.GetArrayLength() == 0)
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não trouxe imagens.", ambiguous: true);

        // Os modelos GPT image só devolvem base64. Uma URL na resposta NUNCA é baixada: o destino não é de confiança.
        var b64 = Str(data[0], "b64_json");
        if (string.IsNullOrEmpty(b64))
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não trouxe a imagem em base64 (URLs de resultado são recusadas).", ambiguous: true);
        byte[] bytes;
        try { bytes = Convert.FromBase64String(b64); }
        catch (FormatException) { throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A imagem veio em base64 inválido.", ambiguous: true); }
        var effective = Str(root, "output_format") is { } declared && ImageFormats.Contains(declared) ? declared : format;
        if (!MatchesFormat(bytes, effective))
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "O conteúdo recebido não é uma imagem do formato declarado.", ambiguous: true);

        var (mediaType, extension) = effective switch { "jpeg" => ("image/jpeg", ".jpg"), "webp" => ("image/webp", ".webp"), _ => ("image/png", ".png") };
        return Store("img_" + Guid.NewGuid().ToString("N"), new StoredResult(bytes, mediaType, extension, null));
    }

    private static bool MatchesFormat(byte[] b, string format) => format switch
    {
        "png" => b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47,
        "jpeg" => b.Length > 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF,
        "webp" => b.Length > 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F' && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P',
        _ => false,
    };

    // ---- transcrição (Audio API, multipart) -----------------------------------------------------------------------------

    private async Task<ProviderSubmitResult> SubmitTranscriptionAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var model = request.ProviderModelId;
        if (model != ModelTranscribe) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Modelo de transcrição não aceito.");
        var p = request.Parameters;
        foreach (var name in p.Keys)
            if (name is not ("language" or "prompt"))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetro não aceito por este modelo.");

        if (request.Inputs.Count != 1 || request.Inputs[0].ParameterName != "file")
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Informe exatamente um arquivo de áudio ou vídeo.");
        var asset = request.Inputs[0];
        if (!TranscriptionMediaTypes.TryGetValue(asset.MediaType, out var extension))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Formato de arquivo não aceito (use flac, mp3, mp4, m4a, ogg, wav ou webm).");
        if (asset.SizeBytes is <= 0 or > MaxTranscriptionBytes)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que 25 MB, o limite da transcrição.");

        var fields = new List<(string Name, string Value)> { ("model", model), ("response_format", "json") };
        if (Text(p, "language") is { } lang)
        {
            if (!LanguagePattern().IsMatch(lang)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Código de idioma inválido.");
            // gpt-transcribe usa a lista "languages[]" (e "language" nunca vai junto).
            fields.Add(("languages[]", lang.ToLowerInvariant()));
        }
        if (Text(p, "prompt") is { } prompt)
        {
            if (prompt.Length > MaxTranscriptionPromptChars) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O texto de apoio é maior que o limite.");
            fields.Add(("prompt", prompt));
        }
        await using var stream = asset.OpenRead();
        using var form = new MultipartFormDataContent();
        foreach (var (name, value) in fields) form.Add(new StringContent(value), name);
        var file = new StreamContent(stream);
        file.Headers.ContentType = new MediaTypeHeaderValue(asset.MediaType);
        var stem = SafeFileStem(Path.GetFileNameWithoutExtension(asset.FileName));
        form.Add(file, "file", (stem.Length == 0 ? "audio" : stem) + extension);

        // Só o arquivo escolhido e estes campos fixos saem do computador; sem "stream".
        var response = await PostFormAsync("/v1/audio/transcriptions", form, request.JobId, key, ct).ConfigureAwait(false);
        using var doc = response;
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || Str(root, "text") is not { } text)
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não é uma transcrição.", ambiguous: true);

        var result = text;
        var taskId = "stt_" + Guid.NewGuid().ToString("N");
        if (string.IsNullOrWhiteSpace(result)) return Store(taskId, new StoredResult([], "text/plain", ".txt", CloudErrorCodes.GenerationFailed));
        return Store(taskId, new StoredResult(new UTF8Encoding(false).GetBytes(result.Trim()), "text/plain; charset=utf-8", ".txt", null));
    }

    private static string? Text(IReadOnlyDictionary<string, string> p, string name) =>
        p.TryGetValue(name, out var v) && !string.IsNullOrWhiteSpace(v) ? v.Trim() : null;

    private async Task<JsonDocument> PostFormAsync(string path, HttpContent content, Guid jobId, string key, CancellationToken ct)
    {
        var response = await _api.SendAsync(HttpMethod.Post, path, null, content, Headers(key, jobId), key, ct).ConfigureAwait(false);
        if (response.Status != 200) throw FromResponse(response, key, ambiguousOnFailure: true);
        return ParseJson(response, ambiguous: true);
    }

    // ---- consulta, cancelamento, download -------------------------------------------------------------------------------

    public override Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        RequireTaskId(providerTaskId);
        if (!_results.TryGetValue(providerTaskId, out var stored))
            throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado (envio síncrono não sobrevive a reinício).");
        return Task.FromResult(stored.ErrorCode is { } code
            ? new ProviderJobSnapshot(AiJobStatus.Failed, null, null, code)
            : new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));
    }

    /// <summary>Requisição síncrona não tem cancelamento na documentação: nada a confirmar.</summary>
    public override Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        RequireTaskId(providerTaskId);
        if (!_results.TryGetValue(providerTaskId, out var stored))
            throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado.");
        if (stored.ErrorCode is { } code) throw new CloudProviderException(code, "A operação não gerou resultado utilizável.");
        Directory.CreateDirectory(destinationDirectory);
        var path = Path.Combine(destinationDirectory, "openai-" + SafeFileStem(providerTaskId) + stored.Extension);
        await File.WriteAllBytesAsync(path, stored.Bytes, cancellationToken).ConfigureAwait(false);
        _results.TryRemove(providerTaskId, out _);
        return new ProviderResult(path, stored.MediaType, stored.Bytes.Length);
    }

    // ---- infraestrutura -------------------------------------------------------------------------------------------------

    private async Task<JsonDocument> PostAsync(string path, JsonObject body, Guid jobId, string key, CancellationToken ct)
    {
        using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        var response = await _api.SendAsync(HttpMethod.Post, path, null, content, Headers(key, jobId), key, ct).ConfigureAwait(false);
        // Criar com sucesso HTTP já é a resposta final (síncrono); qualquer outro status é falha, ambígua se 5xx/408.
        if (response.Status != 200) throw FromResponse(response, key, ambiguousOnFailure: true);
        return ParseJson(response, ambiguous: true);
    }

    private ProviderSubmitResult Store(string taskId, StoredResult result)
    {
        if (_results.Count >= MaxStoredResults) _results.Clear();
        _results[taskId] = result;
        return new ProviderSubmitResult(true, taskId);
    }

    private static string TaskIdFrom(string? id, string prefix) =>
        id is { Length: > 0 and <= 128 } && char.IsAsciiLetterOrDigit(id[0]) && id.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.')
            ? id : prefix + Guid.NewGuid().ToString("N");

    private static string RequiredText(AiJobRequest request, string name, int maxLength)
    {
        if (!request.Parameters.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O prompt é obrigatório.");
        if (value.Length > maxLength) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O prompt é maior que o limite do modelo.");
        return value;
    }

    private static string? Choice(AiJobRequest request, string name, string[] allowed)
    {
        if (!request.Parameters.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value)) return null;
        if (!allowed.Contains(value, StringComparer.Ordinal)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"Valor inválido para {name}.");
        return value;
    }

    private static JsonDocument ParseJson(CloudHttpResponse response, bool ambiguous)
    {
        try { return JsonDocument.Parse(response.Body); }
        catch (JsonException) { throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é JSON.", ambiguous); }
    }

    /// <summary>
    /// Erro da API: <c>{"error":{"message","type","code","param"}}</c>. 429 de crédito/limite de gasto é cobrança (definitivo;
    /// esperar não resolve) e não limite de ritmo. O texto do provedor só entra, redigido, na mensagem para log.
    /// </summary>
    private static CloudProviderException FromResponse(CloudHttpResponse response, string key, bool ambiguousOnFailure)
    {
        string? type = null, code = null, message = null;
        try
        {
            using var doc = JsonDocument.Parse(response.Body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
                (type, code, message) = (Str(error, "type"), Str(error, "code"), Str(error, "message"));
        }
        catch (JsonException)
        {
            // corpo sem o formato de erro: só o status vale
        }
        var label = code ?? type;
        var text = $"A API respondeu {response.Status}" + (label is null ? "" : $" ({CloudRedaction.Snippet(label, 40, key)})")
            + (message is null ? "." : ": " + CloudRedaction.Snippet(message, 160, key));
        if (response.Status == 429 && (code is not null && BillingCodes.Contains(code) || type == "insufficient_quota"))
            return new CloudProviderException(CloudErrorCodes.Billing, text, ambiguous: false, retryAfter: null, httpStatus: null).WithProviderMessage(message, key);
        var ambiguous = ambiguousOnFailure && (response.Status >= 500 || response.Status == 408);
        return new CloudProviderException(CloudErrorCodes.FromStatus(response.Status), text, ambiguous, response.RetryAfter, response.Status).WithProviderMessage(message, key);
    }

    private static string? Str(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    public void Dispose() => _api.Dispose();
}
