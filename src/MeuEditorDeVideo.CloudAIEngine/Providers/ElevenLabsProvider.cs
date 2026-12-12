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
/// Adaptador da ElevenLabs (API própria): texto para voz e voz para texto, ambos síncronos, e vídeo (assíncrono: POST
/// /v1/flows/video, GET /v1/flows/video/{id}, https://elevenlabs.io/docs/api-reference/flows/video/create; ver <see cref="SubmitVideoAsync"/>). FONTES (documentação oficial,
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
internal sealed partial class ElevenLabsProvider : CloudProviderBase, ICloudRemoteFileCleanup, ICloudBalanceProvider, ICloudFieldOptionsProvider, IDisposable
{
    public const string Id = "elevenlabs";
    public const string ApiHost = "api.elevenlabs.io";
    public const string TextToSpeechEndpointId = "elevenlabs-text-to-speech";
    public const string SpeechToTextEndpointId = "elevenlabs-speech-to-text";
    public const string VideoEndpointId = "elevenlabs-video-flows";
    public const string SoundEffectsEndpointId = "elevenlabs-sound-effects";
    public const string MusicEndpointId = "elevenlabs-music";
    public const string VoiceChangerEndpointId = "elevenlabs-voice-changer";
    public const string AudioIsolationEndpointId = "elevenlabs-audio-isolation";

    /// <summary>Prefixo do id de tarefa de vídeo: distingue a tarefa assíncrona (consultada no provedor) dos resultados síncronos em memória.</summary>
    private const string VideoTaskPrefix = "video-";

    /// <summary>
    /// Hosts de onde o vídeo pronto pode ser baixado. A documentação lida (05/12/2026) só diz que <c>content_url</c> é uma URL
    /// assinada que expira em cerca de 1 h; o host NÃO está documentado. Até a validação com uma conta real, só o host da API é
    /// aceito: qualquer outro destino é recusado (acrescentar aqui o host visto na validação).
    /// </summary>
    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ApiHost };

    public const long MaxAudioResultBytes = 64L * 1024 * 1024;
    public const long MaxVideoResultBytes = 1024L * 1024 * 1024;
    /// <summary>A documentação diz "até 25 MB" para mídia embutida (base64); o arquivo original fica abaixo disso para o texto caber.</summary>
    public const long MaxInlineImageBytes = 18L * 1024 * 1024;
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
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ConcurrentDictionary<string, StoredResult> _results = new(StringComparer.Ordinal);


    public ElevenLabsProvider(ISecretStore? secrets, HttpMessageHandler? handler = null, CloudHttpOptions? options = null,
        ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromMinutes(5), MaxResponseBytes = MaxAudioResultBytes };
        _api = new CloudHttpClient(ApiHost, _options, handler is null ? null : new NonDisposingHandler(handler), logger);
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

    /// <summary>Créditos que ainda restam no período (<c>character_limit</c> − <c>character_count</c> de <c>/v1/user/subscription</c>; a ElevenLabs chama esse limite de créditos).</summary>
    public async Task<ProviderBalance?> GetBalanceAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, "/v1/user/subscription", null, null, Headers(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status != 200) return null;
            using var doc = ParseJson(response, ambiguous: false);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("character_limit", out var limit) || !root.TryGetProperty("character_count", out var used)
                || limit.ValueKind != JsonValueKind.Number || used.ValueKind != JsonValueKind.Number || !limit.TryGetInt64(out var max) || !used.TryGetInt64(out var spent))
                return null;
            return new ProviderBalance(Math.Max(0, max - spent), ProviderBalance.Credits);
        }
        catch (CloudProviderException)
        {
            return null;
        }
    }

    // ---- vozes da conta (GET /v2/voices) -------------------------------------------------------------------------------------

    private const int VoicePageSize = 100, VoiceMaxPages = 5;

    public bool HasOptions(string parameterName) => string.Equals(parameterName, "voice_id", StringComparison.Ordinal);

    /// <summary>
    /// Vozes que podem ir em <c>voice_id</c>: as da conta (clonadas, geradas e profissionais) e as da biblioteca padrão, em até
    /// <see cref="VoiceMaxPages"/> páginas de <see cref="VoicePageSize"/> (cursor <c>next_page_token</c>). Só leitura; o campo continua
    /// aceitando qualquer id digitado.
    /// </summary>
    public async Task<IReadOnlyList<ProviderFieldOption>> GetOptionsAsync(string parameterName, CancellationToken cancellationToken)
    {
        if (!HasOptions(parameterName)) return [];
        var key = RequireKey();
        var own = new List<ProviderFieldOption>();
        var library = new List<ProviderFieldOption>();
        string? token = null;
        for (var page = 0; page < VoiceMaxPages; page++)
        {
            var query = $"page_size={VoicePageSize}&include_total_count=false" + (token is null ? "" : "&next_page_token=" + Uri.EscapeDataString(token));
            var response = await _api.SendAsync(HttpMethod.Get, "/v2/voices", query, null, Headers(key), key, cancellationToken).ConfigureAwait(false);
            // Uma recusa 400 costuma ser um parâmetro opcional que a conta ou a versão da API não aceita: repete só com o tamanho da página e,
            // se ainda assim recusar, sem nenhum parâmetro (a lista vem na ordem padrão da API).
            if (response.Status == 400 && token is null)
            {
                response = await _api.SendAsync(HttpMethod.Get, "/v2/voices", $"page_size={VoicePageSize}", null, Headers(key), key, cancellationToken).ConfigureAwait(false);
                if (response.Status == 400)
                    response = await _api.SendAsync(HttpMethod.Get, "/v2/voices", null, null, Headers(key), key, cancellationToken).ConfigureAwait(false);
            }
            if (response.Status != 200) throw FromResponse(response, key, ambiguousOnFailure: false);
            using var doc = ParseJson(response, ambiguous: false);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("voices", out var voices) || voices.ValueKind != JsonValueKind.Array)
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A lista de vozes veio em formato inesperado.");
            foreach (var voice in voices.EnumerateArray())
            {
                if (Str(voice, "voice_id") is not { } id || !VoiceIdPattern().IsMatch(id) || own.Concat(library).Any(o => o.Value == id)) continue;
                var name = Str(voice, "name") is { Length: > 0 } n ? n.Trim() : id;
                if (name.Length > 80) name = name[..80];
                var details = new List<string>();
                if (voice.TryGetProperty("labels", out var labels) && labels.ValueKind == JsonValueKind.Object)
                    foreach (var label in new[] { "gender", "accent", "age", "use_case" })
                        if (Str(labels, label) is { Length: > 0 and <= 40 } value) details.Add(value);
                var isPremade = Str(voice, "category") is "premade";
                var option = new ProviderFieldOption(id, details.Count > 0 ? $"{name} ({string.Join(", ", details)})" : name, !isPremade);
                (isPremade ? library : own).Add(option);
            }
            var more = root.TryGetProperty("has_more", out var hm) && hm.ValueKind == JsonValueKind.True;
            token = Str(root, "next_page_token");
            if (!more || string.IsNullOrEmpty(token)) break;
        }
        return [.. own, .. library];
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
                VideoEndpointId => await SubmitVideoAsync(request, key, cancellationToken).ConfigureAwait(false),
                SoundEffectsEndpointId => await SubmitSoundEffectsAsync(request, key, cancellationToken).ConfigureAwait(false),
                MusicEndpointId => await SubmitMusicAsync(request, key, cancellationToken).ConfigureAwait(false),
                VoiceChangerEndpointId => await SubmitVoiceChangerAsync(request, key, cancellationToken).ConfigureAwait(false),
                AudioIsolationEndpointId => await SubmitAudioIsolationAsync(request, key, cancellationToken).ConfigureAwait(false),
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

    // ---- efeitos sonoros, música, troca de voz e isolamento (síncronos, resposta binária de áudio) ---------------------------

    private static readonly HashSet<string> SoundEffectModels = new(StringComparer.Ordinal) { "eleven_text_to_sound_v2" };
    private static readonly HashSet<string> MusicModels = new(StringComparer.Ordinal) { "music_v2", "music_v2_5" };
    private static readonly HashSet<string> VoiceChangerModels = new(StringComparer.Ordinal) { "eleven_multilingual_sts_v2", "eleven_english_sts_v2" };

    /// <summary>Formatos de saída de áudio com contêiner reconhecível (MP3 e WAV); opus e PCM bruto ficam de fora.</summary>
    private static readonly HashSet<string> ConvertibleFormats = new(StringComparer.Ordinal)
    {
        "mp3_22050_32", "mp3_24000_48", "mp3_44100_32", "mp3_44100_64", "mp3_44100_96", "mp3_44100_128", "mp3_44100_192",
        "mp3_48000_128", "mp3_48000_192", "mp3_48000_240", "mp3_48000_320", "wav_24000", "wav_48000",
    };

    private string PickFormat(IReadOnlyDictionary<string, string> p, string fallback, bool allowAuto, bool allowWav = true)
    {
        var format = Optional(p, "output_format") ?? fallback;
        if (allowAuto && format == "auto") return format;
        if (!ConvertibleFormats.Contains(format) || (!allowWav && format.StartsWith("wav_", StringComparison.Ordinal))) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Formato de saída não aceito.");
        return format;
    }

    private static decimal Number(IReadOnlyDictionary<string, string> p, string name, decimal min, decimal max)
    {
        var raw = p[name];
        if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var n) || n < min || n > max)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"{name} fora do intervalo.");
        return n;
    }

    private static bool Flag(IReadOnlyDictionary<string, string> p, string name)
    {
        var raw = p[name];
        return raw is "true" or "false" ? raw == "true" : throw new CloudProviderException(CloudErrorCodes.InvalidParameters, name + " precisa ser true ou false.");
    }

    /// <summary>Envia um corpo (JSON ou multipart), confere o áudio devolvido pelos bytes e o guarda para o download.</summary>
    private async Task<ProviderSubmitResult> SendAudioAsync(string path, string format, HttpContent content, string key, string prefix, CancellationToken ct)
    {
        var headers = Headers(key);
        headers["Accept"] = "*/*";
        var query = format == "auto" ? null : "output_format=" + Uri.EscapeDataString(format);
        var response = await SendBilledAsync(HttpMethod.Post, path, query, content, headers, key, ct).ConfigureAwait(false);
        EnsureOk(response, key);
        var (extension, mediaType) = SniffAudio(response.Body)
            ?? throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não é um arquivo de áudio reconhecido.", ambiguous: true);
        if (format.StartsWith("wav_", StringComparison.Ordinal) && extension != ".wav" || format.StartsWith("mp3_", StringComparison.Ordinal) && extension != ".mp3")
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "O áudio recebido não corresponde ao formato pedido.", ambiguous: true);
        return new ProviderSubmitResult(true, Store(prefix, response.Body, extension, mediaType));
    }

    private async Task<ProviderSubmitResult> SubmitSoundEffectsAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var p = request.Parameters;
        Allow(p, "text", "duration_seconds", "prompt_influence", "loop", "output_format");
        if (!SoundEffectModels.Contains(request.ProviderModelId)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Modelo de efeitos sonoros não aceito.");
        var text = Required(p, "text");
        if (text.Length > 5_000) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O texto passa do limite.");
        var format = PickFormat(p, "mp3_44100_128", allowAuto: false);
        var body = new JsonObject { ["text"] = text, ["model_id"] = request.ProviderModelId };
        if (Optional(p, "duration_seconds") is not null) body["duration_seconds"] = Number(p, "duration_seconds", 0.5m, 30m);
        if (Optional(p, "prompt_influence") is not null) body["prompt_influence"] = Number(p, "prompt_influence", 0m, 1m);
        if (Optional(p, "loop") is not null) body["loop"] = Flag(p, "loop");
        using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        return await SendAudioAsync("/v1/sound-generation", format, content, key, "sfx-", ct).ConfigureAwait(false);
    }

    private async Task<ProviderSubmitResult> SubmitMusicAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var p = request.Parameters;
        Allow(p, "prompt", "music_length_ms", "force_instrumental", "output_format");
        if (!MusicModels.Contains(request.ProviderModelId)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Modelo de música não aceito.");
        var prompt = Required(p, "prompt");
        if (prompt.Length > 4_100) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O texto passa do limite.");
        var format = PickFormat(p, "auto", allowAuto: true, allowWav: false); // a rota de música não tem WAV
        // Só "prompt": sem composition_plan nem finetune_id, que levariam letras e ajustes que o formulário não oferece.
        var body = new JsonObject { ["prompt"] = prompt, ["model_id"] = request.ProviderModelId };
        if (Optional(p, "music_length_ms") is not null) body["music_length_ms"] = (long)Number(p, "music_length_ms", 3_000m, 600_000m);
        if (Optional(p, "force_instrumental") is not null) body["force_instrumental"] = Flag(p, "force_instrumental");
        using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        return await SendAudioAsync("/v1/music", format, content, key, "music-", ct).ConfigureAwait(false);
    }

    private static AiInputAsset SingleAudio(AiJobRequest request)
    {
        var assets = request.Inputs.Where(i => i.ParameterName == "audio").ToList();
        if (assets.Count != 1 || request.Inputs.Count != 1) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Informe exatamente um arquivo de áudio.");
        var asset = assets[0];
        if (!InputMediaTypes.Contains(asset.MediaType) || !asset.MediaType.StartsWith("audio/", StringComparison.Ordinal))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de arquivo não aceito para envio.");
        if (asset.SizeBytes is <= 0 or > MaxUploadBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que o limite de envio.");
        return asset;
    }

    private async Task<ProviderSubmitResult> SubmitVoiceChangerAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var p = request.Parameters;
        Allow(p, "voice_id", "remove_background_noise", "seed", "output_format");
        if (!VoiceChangerModels.Contains(request.ProviderModelId)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Modelo de troca de voz não aceito.");
        var voiceId = Required(p, "voice_id");
        if (!VoiceIdPattern().IsMatch(voiceId)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de voz inválido.");
        var asset = SingleAudio(request);
        var format = PickFormat(p, "mp3_44100_128", allowAuto: false);

        await using var stream = asset.OpenRead();
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(request.ProviderModelId), "model_id");
        if (Optional(p, "remove_background_noise") is not null) form.Add(new StringContent(Flag(p, "remove_background_noise") ? "true" : "false"), "remove_background_noise");
        if (Optional(p, "seed") is not null) form.Add(new StringContent(((long)Number(p, "seed", 0m, 4294967295m)).ToString(CultureInfo.InvariantCulture)), "seed");
        var file = new StreamContent(stream);
        file.Headers.ContentType = new MediaTypeHeaderValue(asset.MediaType);
        form.Add(file, "audio", SafeFileStem(Path.GetFileName(asset.FileName)));
        return await SendAudioAsync("/v1/voice-changer/" + voiceId, format, form, key, "sts-", ct).ConfigureAwait(false);
    }

    private async Task<ProviderSubmitResult> SubmitAudioIsolationAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var p = request.Parameters;
        Allow(p, "file_format");
        var asset = SingleAudio(request);
        var fileFormat = Optional(p, "file_format") ?? "other";
        if (fileFormat is not ("other" or "pcm_s16le_16")) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "file_format inválido.");

        await using var stream = asset.OpenRead();
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(fileFormat), "file_format");
        var file = new StreamContent(stream);
        file.Headers.ContentType = new MediaTypeHeaderValue(asset.MediaType);
        form.Add(file, "audio", SafeFileStem(Path.GetFileName(asset.FileName)));
        // A API de isolamento não tem output_format: o formato do áudio vem do provedor e é conferido pelos bytes.
        return await SendAudioAsync("/v1/audio-isolation", "auto", form, key, "iso-", ct).ConfigureAwait(false);
    }

    // ---- vídeo (assíncrono) ----------------------------------------------------------------------------------------------

    private static readonly HashSet<string> VideoAspectRatios = new(StringComparer.Ordinal) { "auto", "21:9", "16:9", "4:3", "1:1", "3:4", "9:16" };

    private static readonly Dictionary<string, string> InlineImageTypes = new(StringComparer.Ordinal)
    {
        ["image/jpeg"] = "image/jpeg", ["image/png"] = "image/png", ["image/webp"] = "image/webp", ["image/heic"] = "image/heic", ["image/heif"] = "image/heif",
    };

    /// <summary>Motivos de falha documentados; só estes entram no código de erro (o texto do provedor nunca vai à interface).</summary>
    private static readonly HashSet<string> FailureReasons = new(StringComparer.Ordinal)
    {
        "timeout", "model_error", "moderated", "invalid_parameters", "dependency_failed", "charging_failed", "internal_error",
    };

    /// <summary>
    /// POST /v1/flows/video (https://elevenlabs.io/docs/api-reference/flows/video/create): 200 devolve <c>{id, status:"pending"}</c>.
    /// Só texto, quadro inicial e final (imagem embutida em base64, até 25 MB): <c>images</c>/<c>videos</c>/<c>audios</c>, <c>webhook</c>
    /// e mídia por URL nunca são enviados. Modelos ByteDance exigem plano Pro ou superior e aprovação na conta.
    /// </summary>
    private async Task<ProviderSubmitResult> SubmitVideoAsync(AiJobRequest request, string key, CancellationToken ct)
    {
        var p = request.Parameters;
        Allow(p, "prompt", "aspect_ratio", "duration_secs", "resolution", "generate_audio", "seed");
        var prompt = Required(p, "prompt");
        var body = new JsonObject { ["model_id"] = request.ProviderModelId, ["prompt"] = prompt };
        if (Optional(p, "aspect_ratio") is { } ratio)
        {
            if (!VideoAspectRatios.Contains(ratio)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Proporção de vídeo não aceita.");
            body["aspect_ratio"] = ratio;
        }
        if (Optional(p, "resolution") is { } resolution)
        {
            if (resolution is not ("480p" or "720p")) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Resolução não aceita.");
            body["resolution"] = resolution;
        }
        if (Optional(p, "duration_secs") is { } secs)
        {
            if (!int.TryParse(secs, NumberStyles.None, CultureInfo.InvariantCulture, out var n) || n is < 1 or > 30)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Duração fora do intervalo.");
            body["duration_secs"] = n;
        }
        if (Optional(p, "generate_audio") is { } audio)
        {
            if (audio is not ("true" or "false")) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "generate_audio precisa ser true ou false.");
            body["generate_audio"] = audio == "true";
        }
        if (Optional(p, "seed") is { } seed)
        {
            if (!long.TryParse(seed, NumberStyles.None, CultureInfo.InvariantCulture, out var n) || n > 4294967295) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "seed fora do intervalo.");
            body["seed"] = n;
        }

        // Regras da API: quadro inicial/final (embutidos) não combinam com imagens/vídeos/áudios de referência (enviados como assets);
        // áudio de referência exige ao menos uma imagem ou um vídeo; no máximo 9 imagens, 3 vídeos, 3 áudios e 12 arquivos de referência.
        var frames = request.Inputs.Where(i => i.ParameterName is "start_frame" or "end_frame").ToList();
        var references = request.Inputs.Where(i => i.ParameterName is "images" or "videos" or "audios").ToList();
        if (frames.Count + references.Count != request.Inputs.Count || frames.GroupBy(f => f.ParameterName).Any(g => g.Count() > 1))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Arquivo de entrada não aceito por este endpoint.");
        if (frames.Count > 0 && references.Count > 0)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Quadro inicial ou final não combina com arquivos de referência.");
        int Count(string name) => references.Count(r => r.ParameterName == name);
        if (Count("images") > 9 || Count("videos") > 3 || Count("audios") > 3 || references.Count > 12)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Há arquivos de referência demais.");
        if (Count("audios") > 0 && Count("images") + Count("videos") == 0)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O áudio de referência exige ao menos uma imagem ou um vídeo.");

        foreach (var input in frames)
        {
            if (!InlineImageTypes.TryGetValue(input.MediaType, out var mime))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de imagem não aceito para envio.");
            if (input.SizeBytes is <= 0 or > MaxInlineImageBytes)
                throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem vazia ou maior que o limite de envio.");
            await using var stream = input.OpenRead();
            using var buffer = new MemoryStream();
            await stream.CopyToAsync(buffer, ct).ConfigureAwait(false);
            if (buffer.Length != input.SizeBytes) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O tamanho da imagem não confere.");
            body[input.ParameterName] = new JsonObject { ["type"] = "inline_base64", ["content_base64"] = Convert.ToBase64String(buffer.GetBuffer(), 0, (int)buffer.Length), ["mime_type"] = mime };
        }
        // Os assets enviados ficam na biblioteca da conta (cota por plano): ficam anotados para serem apagados quando a geração terminar.
        var uploaded = new List<string>();
        var posted = false;
        try
        {
            foreach (var group in references.GroupBy(r => r.ParameterName))
            {
                var list = new JsonArray();
                foreach (var input in group)
                {
                    var assetId = await UploadStepAsync(() => UploadAssetAsync(input, key, ct)).ConfigureAwait(false);
                    uploaded.Add(assetId);
                    list.Add(new JsonObject { ["type"] = "asset", ["asset_id"] = assetId });
                }
                body[group.Key] = list;
            }

            using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
            posted = true;
            var response = await SendBilledAsync(HttpMethod.Post, "/v1/flows/video", null, content, Headers(key), key, ct).ConfigureAwait(false);
            EnsureOk(response, key);
            using var doc = ParseJson(response, ambiguous: true);
            if (Str(doc.RootElement, "id") is not { } id || !RemoteVideoIdPattern().IsMatch(id))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação não trouxe um id de geração utilizável.", ambiguous: true);
            // Os ids dos assets seguem com a tarefa (gravados no histórico) para serem apagados quando ela terminar, mesmo depois de reiniciar.
            return new ProviderSubmitResult(true, VideoTaskPrefix + id, null, uploaded);
        }
        catch (CloudProviderException ex) when (!ex.Ambiguous && uploaded.Count > 0)
        {
            // Recusa definitiva (a geração não foi criada): nada mais usa os assets enviados.
            await DeleteAssetsAsync(uploaded, key, CancellationToken.None).ConfigureAwait(false);
            throw;
        }
        catch (CloudProviderException ex) when (ex.Ambiguous && uploaded.Count > 0)
        {
            // A geração pode existir e usar os assets: eles seguem na exceção e o gerenciador os grava na tarefa para apagar depois.
            ex.RemoteFileIds = uploaded;
            throw;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException && uploaded.Count > 0)
        {
            await DeleteAssetsAsync(uploaded, key, CancellationToken.None).ConfigureAwait(false);
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Não foi possível ler um dos arquivos de entrada.", inner: ex);
        }
        catch (OperationCanceledException) when (uploaded.Count > 0)
        {
            if (!posted)
            {
                await DeleteAssetsAsync(uploaded, key, CancellationToken.None).ConfigureAwait(false);
                throw;
            }
            // Cancelado com o pedido em andamento: pode ter chegado ao provedor.
            throw new CloudProviderException(CloudErrorCodes.Timeout, "Envio cancelado durante o pedido.", ambiguous: true) { RemoteFileIds = uploaded };
        }
    }

    /// <summary>
    /// <c>DELETE /v1/assets/{asset_id}</c> (204 sem corpo) para os assets de referência já usados. É uma limpeza: a falha de um asset é
    /// só registrada. Os ids vêm do histórico de tarefas e são conferidos antes de virarem parte do caminho.
    /// </summary>
    public async Task DeleteRemoteFilesAsync(IReadOnlyList<string> remoteFileIds, CancellationToken cancellationToken) =>
        await DeleteAssetsAsync(remoteFileIds, RequireKey(), cancellationToken, rethrowTransient: true).ConfigureAwait(false);

    /// <param name="rethrowTransient">Falha de conexão ou de prazo: quem chama guarda os ids para tentar de novo (na limpeza logo após uma recusa não há o que guardar).</param>
    private async Task DeleteAssetsAsync(IEnumerable<string> assetIds, string key, CancellationToken ct, bool rethrowTransient = false)
    {
        foreach (var assetId in assetIds)
        {
            if (!RemoteVideoIdPattern().IsMatch(assetId)) continue;
            CloudProviderException? refused = null;
            try
            {
                var response = await _api.SendAsync(HttpMethod.Delete, "/v1/assets/" + assetId, null, null, Headers(key), key, ct).ConfigureAwait(false);
                if (response.Status is 200 or 204 or 404) continue; // 404: já não existe
                Logger?.LogInformation("ElevenLabs: não foi possível apagar um asset de referência (HTTP {Status}).", response.Status);
                // Chave recusada, limite de uso ou erro do servidor: quem chama guarda os ids e tenta de novo (outros 4xx não mudam com o tempo).
                if (rethrowTransient && response.Status is 401 or 403 or 408 or 429 or >= 500) refused = FromResponse(response, key, ambiguousOnFailure: false);
            }
            catch (CloudProviderException ex) when (!rethrowTransient || ex.Code is not (CloudErrorCodes.Network or CloudErrorCodes.Timeout))
            {
                Logger?.LogInformation("ElevenLabs: não foi possível apagar um asset de referência ({Code}).", ex.Code);
            }
            if (refused is not null) throw refused;
        }
    }

    /// <summary>
    /// <c>POST /v1/assets</c> (multipart <c>asset</c> + <c>name</c>, https://elevenlabs.io/docs/api-reference/assets/create.md) para imagens,
    /// vídeos e áudios de referência; devolve o <c>asset_id</c> que o corpo do vídeo cita como <c>{type:"asset", asset_id}</c>.
    /// O envio não é cobrado, mas o asset FICA na biblioteca da conta (cota por plano) até ser apagado; a API de assets exige plano Pro
    /// ou superior. A documentação não lista tipos nem tamanho máximo do upload: os limites aqui são os dos campos do modelo.
    /// </summary>
    private async Task<string> UploadAssetAsync(AiInputAsset asset, string key, CancellationToken ct)
    {
        var limit = asset.MediaType switch
        {
            "image/jpeg" or "image/png" or "image/webp" or "image/heic" or "image/heif" => 25L * 1024 * 1024,
            "video/mp4" or "video/quicktime" or "video/webm" => 50L * 1024 * 1024,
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
        form.Add(file, "asset", name);
        form.Add(new StringContent(name), "name");
        var response = await _api.SendAsync(HttpMethod.Post, "/v1/assets", null, form, Headers(key), key, ct).ConfigureAwait(false);
        if (response.Status != 200) throw FromResponse(response, key, ambiguousOnFailure: false);
        using var doc = ParseJson(response, ambiguous: false);
        if (Str(doc.RootElement, "asset_id") is not { } id || !RemoteVideoIdPattern().IsMatch(id))
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta do upload não trouxe um asset_id utilizável.");
        return id;
    }

    private static bool IsVideoTask(string providerTaskId, out string remoteId)
    {
        remoteId = providerTaskId.StartsWith(VideoTaskPrefix, StringComparison.Ordinal) ? providerTaskId[VideoTaskPrefix.Length..] : "";
        return remoteId.Length > 0 && RemoteVideoIdPattern().IsMatch(remoteId);
    }

    /// <summary>GET /v1/flows/video/{id}: status pending|generating|completed|failed (completed traz <c>content_url</c> assinada, válida por ~1 h).</summary>
    private async Task<JsonDocument> FetchVideoAsync(string remoteId, string key, CancellationToken ct)
    {
        var response = await _api.SendAsync(HttpMethod.Get, "/v1/flows/video/" + remoteId, null, null, Headers(key), key, ct).ConfigureAwait(false);
        if (response.Status != 200) throw FromResponse(response, key, ambiguousOnFailure: false);
        var doc = ParseJson(response, ambiguous: false);
        if (doc.RootElement.ValueKind != JsonValueKind.Object || Str(doc.RootElement, "status") is null)
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da geração veio sem estado.");
        }
        return doc;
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

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        RequireTaskId(providerTaskId);
        if (IsVideoTask(providerTaskId, out var remoteId))
        {
            using var doc = await FetchVideoAsync(remoteId, RequireKey(), cancellationToken).ConfigureAwait(false);
            switch (Str(doc.RootElement, "status"))
            {
                case "pending": return new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null);
                case "generating": return new ProviderJobSnapshot(AiJobStatus.Running, null, null, null);
                case "completed": return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null);
                case "failed":
                    var reason = Str(doc.RootElement, "failure_reason");
                    var safe = reason is not null && FailureReasons.Contains(reason) ? $"{CloudErrorCodes.GenerationFailed}-{reason}" : CloudErrorCodes.GenerationFailed;
                    Logger?.LogInformation("ElevenLabs: geração de vídeo falhou ({Code}).", safe);
                    // A documentação diz que falha não é cobrada.
                    return new ProviderJobSnapshot(AiJobStatus.Failed, null, 0m, safe);
                default:
                    throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Estado de geração desconhecido na resposta.");
            }
        }
        if (!_results.ContainsKey(providerTaskId))
            throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado (envio síncrono não sobrevive a reinício).");
        return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null);
    }

    /// <summary>Sem endpoint de cancelamento na documentação lida (só criar, consultar e listar): nada a confirmar.</summary>
    public override Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    private static readonly Dictionary<string, (string Extension, string MediaType)> VideoTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["video/mp4"] = (".mp4", "video/mp4"), ["video/quicktime"] = (".mov", "video/quicktime"), ["video/webm"] = (".webm", "video/webm"),
    };

    private async Task<ProviderResult> DownloadVideoAsync(string providerTaskId, string remoteId, string destinationDirectory, CancellationToken ct)
    {
        Uri url;
        string extension, mediaType;
        using (var doc = await FetchVideoAsync(remoteId, RequireKey(), ct).ConfigureAwait(false))
        {
            if (Str(doc.RootElement, "status") != "completed") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            if (Str(doc.RootElement, "content_url") is not { } raw || !Uri.TryCreate(raw, UriKind.Absolute, out var parsed))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Geração concluída sem content_url utilizável.");
            url = parsed;
            // O tipo vem do campo documentado e é conferido de novo pelo validador de mídia gerada (bytes), nunca só por ele.
            if (Str(doc.RootElement, "content_mime_type") is not { } mime || !VideoTypes.TryGetValue(mime, out var known))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tipo de vídeo não reconhecido na resposta.");
            (extension, mediaType) = known;
        }
        Directory.CreateDirectory(destinationDirectory);
        var destination = Path.Combine(destinationDirectory, "elevenlabs-" + SafeFileStem(providerTaskId) + extension);
        // Sem credencial: a URL é assinada e a chave só vai ao host fixo da API.
        var size = await CloudHttpClient.DownloadAsync(_handler is null ? null : new NonDisposingHandler(_handler), url, AllowedDownloadHosts, destination, MaxVideoResultBytes, _options, ct).ConfigureAwait(false);
        return new ProviderResult(destination, mediaType, size);
    }

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        RequireTaskId(providerTaskId);
        if (IsVideoTask(providerTaskId, out var remoteId))
            return await DownloadVideoAsync(providerTaskId, remoteId, destinationDirectory, cancellationToken).ConfigureAwait(false);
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
        return new CloudProviderException(CloudErrorCodes.FromStatus(response.Status), text, ambiguous, response.RetryAfter, response.Status).WithProviderMessage(message, key);
    }

    private static string? Str(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    [GeneratedRegex(@"^[A-Za-z0-9_-]{1,64}$")]
    private static partial Regex VoiceIdPattern();

    [GeneratedRegex(@"^[A-Za-z]{2,3}(-[A-Za-z0-9]{2,8})?$")]
    private static partial Regex LanguagePattern();

    [GeneratedRegex(@"^[a-z_]{1,48}$")]
    private static partial Regex SafeCodePattern();

    [GeneratedRegex(@"^[A-Za-z0-9_-]{1,100}$")]
    private static partial Regex RemoteVideoIdPattern();

    public void Dispose() => _api.Dispose();

    /// <summary>Permite compartilhar um mesmo handler (testes) entre clientes sem que o primeiro Dispose o feche.</summary>
    private sealed class NonDisposingHandler(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        protected override void Dispose(bool disposing) => base.Dispose(false);
    }
}
