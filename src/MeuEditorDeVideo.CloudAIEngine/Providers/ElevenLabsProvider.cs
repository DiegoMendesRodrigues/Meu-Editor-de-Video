// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

/// <summary>
/// Adaptador da ElevenLabs (API própria): texto para voz e voz para texto, ambos síncronos. FONTES (documentação oficial,
/// consultada em 05/12/2026): https://elevenlabs.io/docs/api-reference/text-to-speech/convert (POST /v1/text-to-speech/{voice_id},
/// corpo JSON, resposta = arquivo de áudio, <c>output_format</c> na query, 400/404/422),
/// https://elevenlabs.io/docs/api-reference/speech-to-text/convert (POST /v1/speech-to-text, multipart, <c>model_id</c>
/// obrigatório, 200 síncrono ou 202 com webhook), https://elevenlabs.io/docs/api-reference/authentication (cabeçalho
/// <c>xi-api-key</c>; Bearer não é documentado), https://elevenlabs.io/docs/api-reference/voices/search (GET /v2/voices),
/// https://elevenlabs.io/docs/api-reference/models/list, https://elevenlabs.io/docs/overview/models (ids e limites de caracteres),
/// https://elevenlabs.io/docs/developers/resources/errors (corpo <c>{"detail":{type,code,message,request_id}}</c>; 429 sem
/// <c>Retry-After</c> documentado), https://elevenlabs.io/docs/developers/resources/zero-retention-mode (o histórico é gravado por
/// padrão; <c>enable_logging=false</c> só para Enterprise, por isso nunca é enviado) e https://elevenlabs.io/pricing/api (preços).
/// Fatos usados: host api.elevenlabs.io (hosts regionais existem, mas NÃO são usados: o host é fixo), chave só no cabeçalho
/// <c>xi-api-key</c>. Sem idempotência, sem cancelamento e sem consulta de tarefa na documentação lida: um timeout ou 5xx após o
/// envio é ambíguo e o cancelamento devolve "não confirmado". O Content-Type do áudio de resposta NÃO é documentado: o tipo real
/// é decidido pelos bytes (assinatura), nunca pelo cabeçalho. Como o contrato do Core é de jobs, o resultado do envio síncrono
/// fica em memória (limitado) até o <see cref="DownloadResultAsync"/> gravá-lo. Nenhuma URL vem do usuário nem do catálogo:
/// <c>source_url</c>/<c>cloud_storage_url</c> e <c>webhook</c> nunca são enviados. NÃO foi validado com chave real nesta fase.
/// </summary>
internal sealed partial class ElevenLabsProvider : CloudProviderBase, IDisposable
{
    public const string Id = "elevenlabs";
    public const string ApiHost = "api.elevenlabs.io";
    public const string TextToSpeechEndpointId = "elevenlabs-text-to-speech";
    public const string SpeechToTextEndpointId = "elevenlabs-speech-to-text";

    public const long MaxAudioResultBytes = 64L * 1024 * 1024;
    public const long MaxUploadBytes = 512L * 1024 * 1024;
    private const int MaxStoredResults = 16;
    private const int MaxWords = 200_000;

    /// <summary>Limites de caracteres por requisição, de https://elevenlabs.io/docs/overview/models (05/12/2026). Modelo fora da lista: 5.000.</summary>
    private static readonly Dictionary<string, int> TextLimits = new(StringComparer.Ordinal)
    {
        ["eleven_v4"] = 100_000, ["eleven_v3"] = 5_000, ["eleven_multilingual_v2"] = 10_000, ["eleven_flash_v2_5"] = 40_000, ["eleven_flash_v2"] = 30_000,
    };

    private static readonly HashSet<string> SpeechModels = new(StringComparer.Ordinal) { "scribe_v2", "scribe_v3" };

    /// <summary>Formatos de <c>output_format</c> aceitos (subconjunto documentado com contêiner reconhecível pelos bytes).</summary>
    private static readonly HashSet<string> OutputFormats = new(StringComparer.Ordinal)
    {
        "mp3_22050_32", "mp3_24000_48", "mp3_44100_32", "mp3_44100_64", "mp3_44100_96", "mp3_44100_128", "mp3_44100_192",
        "wav_8000", "wav_16000", "wav_22050", "wav_24000", "wav_32000", "wav_44100", "wav_48000",
    };

    private static readonly HashSet<string> InputMediaTypes = new(StringComparer.Ordinal)
    {
        "audio/mpeg", "audio/wav", "audio/x-wav", "audio/mp4", "audio/x-m4a", "audio/flac", "audio/ogg", "audio/webm", "video/mp4", "video/webm", "video/quicktime",
    };

    private sealed record StoredResult(byte[] Data, string Extension, string MediaType, DateTimeOffset At);

    private readonly CloudHttpClient _api;
    private readonly ConcurrentDictionary<string, StoredResult> _results = new(StringComparer.Ordinal);

    public ElevenLabsProvider(ISecretStore? secrets, HttpMessageHandler? handler = null, CloudHttpOptions? options = null,
        ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _api = new CloudHttpClient(ApiHost, options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromMinutes(5), MaxResponseBytes = MaxAudioResultBytes }, handler, logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    private static Dictionary<string, string> Headers(string key) => new() { ["xi-api-key"] = key };

    // ---- conexão -------------------------------------------------------------------------------------------------------

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            // Lista de vozes: documentada, autenticada e sem custo. Um corpo de uma página basta.
            var response = await _api.SendAsync(HttpMethod.Get, "/v2/voices", "page_size=1&include_total_count=false", null, Headers(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status != 200) throw FromResponse(response, key, ambiguousOnFailure: false);
            using var doc = ParseJson(response, ambiguous: false);
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("voices", out var voices) || voices.ValueKind != JsonValueKind.Array)
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A lista de vozes veio em formato inesperado.");
            return new ProviderConnection(Id, ProviderConnectionStatus.Connected, Clock());
        }
        catch (CloudProviderException ex)
        {
            return ToConnection(ex);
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
            return request.EndpointId switch
            {
                TextToSpeechEndpointId => await SubmitSpeechAsync(request, key, cancellationToken).ConfigureAwait(false),
                SpeechToTextEndpointId => await SubmitTranscriptionAsync(request, key, cancellationToken).ConfigureAwait(false),
                _ => throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido para este provedor."),
            };
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    private async Task<ProviderSubmitResult> SubmitSpeechAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var p = request.Parameters;
        Allow(p, "text", "voice_id", "output_format", "language_code", "seed", "apply_text_normalization");
        var text = Required(p, "text");
        var voiceId = Required(p, "voice_id");
        if (!VoiceIdPattern().IsMatch(voiceId)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de voz inválido.");
        var limit = TextLimits.GetValueOrDefault(request.ProviderModelId, 5_000);
        if (text.Length > limit) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O texto passa do limite do modelo.");
        var format = p.GetValueOrDefault("output_format") is { Length: > 0 } f ? f : "mp3_44100_128";
        if (!OutputFormats.Contains(format)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Formato de saída não aceito.");

        var body = new JsonObject { ["text"] = text, ["model_id"] = request.ProviderModelId };
        if (Optional(p, "language_code") is { } lang)
        {
            if (!LanguagePattern().IsMatch(lang)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Código de idioma inválido.");
            body["language_code"] = lang;
        }
        if (Optional(p, "seed") is { } seed)
        {
            if (!long.TryParse(seed, NumberStyles.None, CultureInfo.InvariantCulture, out var n) || n > 4294967295) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "seed fora do intervalo.");
            body["seed"] = n;
        }
        if (Optional(p, "apply_text_normalization") is { } norm)
        {
            if (norm is not ("auto" or "on" or "off")) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "apply_text_normalization inválido.");
            body["apply_text_normalization"] = norm;
        }

        // enable_logging nunca é enviado: só vale para Enterprise e o padrão da conta é o que o usuário contratou.
        var query = "output_format=" + Uri.EscapeDataString(format);
        using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        var headers = Headers(key);
        headers["Accept"] = "*/*";
        var response = await SendBilledAsync(HttpMethod.Post, "/v1/text-to-speech/" + voiceId, query, content, headers, key, ct).ConfigureAwait(false);
        EnsureOk(response, key);

        var (extension, mediaType) = SniffAudio(response.Body)
            ?? throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não é um arquivo de áudio reconhecido.", ambiguous: true);
        var wanted = format.StartsWith("wav_", StringComparison.Ordinal) ? ".wav" : ".mp3";
        if (extension != wanted)
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "O áudio recebido não corresponde ao formato pedido.", ambiguous: true);
        return new ProviderSubmitResult(true, Store("tts-", response.Body, extension, mediaType));
    }

    private async Task<ProviderSubmitResult> SubmitTranscriptionAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var p = request.Parameters;
        Allow(p, "language_code", "diarize", "tag_audio_events", "timestamps_granularity", "num_speakers");
        if (!SpeechModels.Contains(request.ProviderModelId)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Modelo de transcrição não aceito.");
        var assets = request.Inputs.Where(i => i.ParameterName == "audio").ToList();
        if (assets.Count != 1 || request.Inputs.Count != 1) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Informe exatamente um arquivo de áudio ou vídeo.");
        var asset = assets[0];
        if (!InputMediaTypes.Contains(asset.MediaType)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de arquivo não aceito para envio.");
        if (asset.SizeBytes is <= 0 or > MaxUploadBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que o limite de envio.");

        var fields = new List<(string Name, string Value)> { ("model_id", request.ProviderModelId) };
        if (Optional(p, "language_code") is { } lang)
        {
            if (!LanguagePattern().IsMatch(lang)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Código de idioma inválido.");
            fields.Add(("language_code", lang));
        }
        foreach (var flag in new[] { "diarize", "tag_audio_events" })
            if (Optional(p, flag) is { } v)
            {
                if (v is not ("true" or "false")) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, flag + " precisa ser true ou false.");
                fields.Add((flag, v));
            }
        if (Optional(p, "timestamps_granularity") is { } g)
        {
            if (g is not ("none" or "word" or "character")) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "timestamps_granularity inválido.");
            fields.Add(("timestamps_granularity", g));
        }
        if (Optional(p, "num_speakers") is { } ns)
        {
            if (!int.TryParse(ns, NumberStyles.None, CultureInfo.InvariantCulture, out var n) || n is < 1 or > 32) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "num_speakers fora do intervalo.");
            fields.Add(("num_speakers", ns));
        }

        await using var stream = asset.OpenRead();
        using var form = new MultipartFormDataContent();
        foreach (var (name, value) in fields) form.Add(new StringContent(value), name);
        var file = new StreamContent(stream);
        file.Headers.ContentType = new MediaTypeHeaderValue(asset.MediaType);
        form.Add(file, "file", SafeFileStem(Path.GetFileName(asset.FileName)));

        // Sem "webhook", "source_url" nem "cloud_storage_url": a resposta é síncrona e o único destino é o host fixo.
        var response = await SendBilledAsync(HttpMethod.Post, "/v1/speech-to-text", null, form, Headers(key), key, ct).ConfigureAwait(false);
        EnsureOk(response, key);

        using var doc = ParseJson(response, ambiguous: true);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || Str(root, "text") is not { } text || root.TryGetProperty("transcripts", out _))
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não é uma transcrição de um só canal.", ambiguous: true);

        var output = new JsonObject { ["text"] = text };
        if (Str(root, "language_code") is { Length: <= 16 } code && LanguagePattern().IsMatch(code)) output["language_code"] = code;
        var words = new JsonArray();
        if (root.TryGetProperty("words", out var list) && list.ValueKind == JsonValueKind.Array)
            foreach (var w in list.EnumerateArray())
            {
                if (words.Count >= MaxWords) break;
                if (w.ValueKind != JsonValueKind.Object || Str(w, "text") is not { } wt) continue;
                var item = new JsonObject { ["text"] = wt };
                if (Str(w, "type") is "word" or "spacing" or "audio_event") item["type"] = Str(w, "type");
                foreach (var t in new[] { "start", "end" })
                    if (w.TryGetProperty(t, out var tv) && tv.ValueKind == JsonValueKind.Number && tv.TryGetDouble(out var d) && double.IsFinite(d) && d >= 0) item[t] = d;
                if (Str(w, "speaker_id") is { Length: > 0 and <= 64 } sp) item["speaker_id"] = sp;
                words.Add(item);
            }
        output["words"] = words;
        var data = new UTF8Encoding(false).GetBytes(output.ToJsonString());
        var providerId = Str(root, "transcription_id");
        return new ProviderSubmitResult(true, Store("stt-", data, ".json", "application/json", providerId));
    }

    /// <summary>
    /// Envio cobrado: excesso de tamanho na resposta ou corpo ilegível significam que o provedor já processou, então o erro é
    /// sempre ambíguo (nunca "não aceito"), para não haver reenvio automático.
    /// </summary>
    private async Task<CloudHttpResponse> SendBilledAsync(HttpMethod method, string path, string? query, HttpContent content,
        IReadOnlyDictionary<string, string> headers, string key, CancellationToken ct)
    {
        try
        {
            return await _api.SendAsync(method, path, query, content, headers, key, ct).ConfigureAwait(false);
        }
        catch (CloudProviderException ex) when (ex.Code == CloudErrorCodes.ResponseTooLarge)
        {
            throw new CloudProviderException(ex.Code, ex.Message, ambiguous: true);
        }
    }

    private string Store(string prefix, byte[] data, string extension, string mediaType, string? preferredId = null)
    {
        var id = preferredId is { Length: > 0 and <= 100 } && preferredId.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-') ? prefix + preferredId : prefix + Guid.NewGuid().ToString("N");
        while (_results.Count >= MaxStoredResults)
        {
            var oldest = _results.MinBy(r => r.Value.At).Key;
            _results.TryRemove(oldest, out _);
        }
        _results[id] = new StoredResult(data, extension, mediaType, Clock());
        return id;
    }

    // ---- consulta, cancelamento, download -------------------------------------------------------------------------------

    public override Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        RequireTaskId(providerTaskId);
        if (!_results.ContainsKey(providerTaskId))
            throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado (envio síncrono não sobrevive a reinício).");
        return Task.FromResult(new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));
    }

    /// <summary>Sem cancelamento na documentação lida (a resposta já foi entregue): nada a confirmar.</summary>
    public override Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        RequireTaskId(providerTaskId);
        if (!_results.TryGetValue(providerTaskId, out var stored))
            throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado.");
        if (stored.Data.Length == 0 || stored.Data.Length > MaxAudioResultBytes)
            throw new CloudProviderException(CloudErrorCodes.ResponseTooLarge, "O resultado está fora do limite de tamanho.");
        Directory.CreateDirectory(destinationDirectory);
        var path = Path.Combine(destinationDirectory, "elevenlabs-" + SafeFileStem(providerTaskId) + stored.Extension);
        var partial = path + ".parcial";
        try
        {
            await File.WriteAllBytesAsync(partial, stored.Data, cancellationToken).ConfigureAwait(false);
            File.Move(partial, path, overwrite: true);
        }
        finally
        {
            try { File.Delete(partial); } catch (IOException) { /* sobra inofensiva */ }
        }
        _results.TryRemove(providerTaskId, out _);
        return new ProviderResult(path, stored.MediaType, stored.Data.Length);
    }

    // ---- validação e respostas -----------------------------------------------------------------------------------------

    /// <summary>Tipo real do áudio pelos primeiros bytes: MP3 (ID3 ou quadro MPEG) ou WAV (RIFF/WAVE). O Content-Type é ignorado.</summary>
    internal static (string Extension, string MediaType)? SniffAudio(ReadOnlySpan<byte> b)
    {
        if (b.Length < 12) return null;
        if (b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F' && b[8] == 'W' && b[9] == 'A' && b[10] == 'V' && b[11] == 'E') return (".wav", "audio/wav");
        if (b[0] == 'I' && b[1] == 'D' && b[2] == '3') return (".mp3", "audio/mpeg");
        if (b[0] == 0xFF && (b[1] & 0xE0) == 0xE0 && (b[1] & 0x06) != 0) return (".mp3", "audio/mpeg");
        return null;
    }

    private static void Allow(IReadOnlyDictionary<string, string> parameters, params string[] allowed)
    {
        foreach (var name in parameters.Keys)
            if (Array.IndexOf(allowed, name) < 0) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetro não aceito por este endpoint.");
    }

    private static string Required(IReadOnlyDictionary<string, string> p, string name) =>
        p.TryGetValue(name, out var v) && !string.IsNullOrWhiteSpace(v) ? v : throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"O parâmetro '{name}' é obrigatório.");

    private static string? Optional(IReadOnlyDictionary<string, string> p, string name) =>
        p.TryGetValue(name, out var v) && !string.IsNullOrWhiteSpace(v) ? v : null;

    /// <summary>Envio cobrado: só 200 vale. Outro 2xx (ex.: 202 de webhook, que nunca é pedido) é ambíguo; erros seguem o mapeamento da API.</summary>
    private static void EnsureOk(CloudHttpResponse response, string key)
    {
        if (response.Status == 200) return;
        if (response.Status is > 200 and < 300)
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, $"A API respondeu {response.Status}, resposta não prevista.", ambiguous: true);
        throw FromResponse(response, key, ambiguousOnFailure: true);
    }

    private static JsonDocument ParseJson(CloudHttpResponse response, bool ambiguous)
    {
        try { return JsonDocument.Parse(response.Body); }
        catch (JsonException) { throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é JSON.", ambiguous); }
    }

    /// <summary>
    /// Erro da API: <c>{"detail":{type,code,message,request_id}}</c> (400/401/402/403/404/409/429/5xx) ou <c>{"detail":[{loc,msg,type}]}</c> (422).
    /// Só o código seguro entra na mensagem; o texto do provedor entra redigido e curto (só para log, nunca para a interface).
    /// </summary>
    private static CloudProviderException FromResponse(CloudHttpResponse response, string key, bool ambiguousOnFailure)
    {
        string? code = null, message = null;
        try
        {
            using var doc = JsonDocument.Parse(response.Body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("detail", out var detail))
            {
                if (detail.ValueKind == JsonValueKind.Object) (code, message) = (Str(detail, "code"), Str(detail, "message"));
                else if (detail.ValueKind == JsonValueKind.String) message = detail.GetString();
                else if (detail.ValueKind == JsonValueKind.Array && detail.GetArrayLength() > 0) message = Str(detail[0], "msg");
            }
        }
        catch (JsonException)
        {
            // corpo sem o formato de erro: só o status vale
        }
        if (code is not null && !SafeCodePattern().IsMatch(code)) code = null;
        var text = $"A API respondeu {response.Status}" + (code is null ? "" : $" ({code})")
            + (message is null ? "." : ": " + CloudRedaction.Snippet(message, 160, key));
        var ambiguous = ambiguousOnFailure && (response.Status >= 500 || response.Status == 408);
        return new CloudProviderException(CloudErrorCodes.FromStatus(response.Status), text, ambiguous, response.RetryAfter, response.Status);
    }

    private static string? Str(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    [GeneratedRegex(@"^[A-Za-z0-9_-]{1,64}$")]
    private static partial Regex VoiceIdPattern();

    [GeneratedRegex(@"^[A-Za-z]{2,3}(-[A-Za-z0-9]{2,8})?$")]
    private static partial Regex LanguagePattern();

    [GeneratedRegex(@"^[a-z_]{1,48}$")]
    private static partial Regex SafeCodePattern();

    public void Dispose() => _api.Dispose();
}
