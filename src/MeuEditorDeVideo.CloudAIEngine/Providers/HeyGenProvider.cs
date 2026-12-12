// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

/// <summary>
/// Adaptador da HeyGen (vídeo com avatar falante, tarefa assíncrona). FONTES (documentação oficial, consultada em 07/12/2026), em
/// https://developers.heygen.com/docs/: quick-start, reference/create-video, reference/get-video, generate-avatar-video, user-profile,
/// error-codes, usage-limits e compliance. A documentação antiga (docs.heygen.com) redireciona para lá, e os endpoints v1/v2
/// (<c>/v2/video/generate</c>, <c>/v1/video_status.get</c>, <c>/v2/user/remaining_quota</c>) foram desligados em 31/10/2026 (410): só a v3.
/// Fatos usados: API em <c>api.heygen.com</c> com o cabeçalho <c>X-Api-Key</c>; criar <c>POST /v3/videos</c> com
/// <c>{type:"avatar", avatar_id, script, voice_id, resolution, aspect_ratio}</c> → <c>{data:{video_id, status}}</c> (corpo sem campos
/// extras: a API recusa com 400); consultar <c>GET /v3/videos/{video_id}</c> (pending, processing, completed, failed; <c>video_url</c>
/// assinada e de validade limitada; <c>failure_code</c>); teste de chave e saldo <c>GET /v3/users/me</c> (carteira em USD ou
/// créditos, ou créditos da assinatura); <c>Idempotency-Key</c> (o id do job; repetição em 24 h devolve o mesmo vídeo); erros
/// <c>{error:{code,message}}</c>; 429 com <c>Retry-After</c>; texto até 5.000 caracteres.
/// Em 12/12/2026 entraram, com corpo e consulta conferidos na documentação (https://developers.heygen.com/docs/reference/...): TTS
/// síncrono (<c>POST /v3/models/audio/tts</c> → <c>data.audio_url</c>), sincronização labial (<c>POST /v3/lipsyncs</c>, consulta
/// <c>GET /v3/lipsyncs/{id}</c>), tradução de vídeo (<c>POST /v3/video-translations</c>, <c>GET /v3/video-translations/{id}</c>; um
/// idioma por tarefa) e vídeo por texto, imagem ou referências (<c>POST /v3/models/videos</c>, HTTP 202, <c>GET /v3/models/videos/{id}</c>),
/// com os arquivos do usuário enviados por <c>POST /v3/assets</c> (multipart, campo <c>file</c>) ou, no vídeo por modelo, em base64.
/// Os ids de tarefa dessas operações levam um prefixo (<c>ls~</c>, <c>vt~</c>, <c>mv~</c>, <c>tts~</c>); o do vídeo de avatar não tem.
/// NÃO USADOS: <c>callback_url</c> (webhook), foto como avatar, <c>audio_url</c>, <c>output_upload</c>, <c>output_uploads</c>, dicionário de
/// pronúncia, upload direto de arquivos grandes, exclusão dos assets enviados (não há rota confirmada) e
/// as listagens de avatares (o usuário informa o <c>avatar_id</c> copiado da conta; as vozes têm listagem própria). INCERTO: preço por
/// operação (a página de preços é renderizada por JavaScript e não foi lida; há <c>POST /v3/pricing/estimate</c>, schema não lido);
/// não há cancelamento documentado; os hosts de resultado vêm só dos exemplos da documentação (<c>resource2.heygen.ai</c> e
/// <c>files.heygen.ai</c>); retenção e uso dos dados para treino em contas não Enterprise não são informados nas páginas da API
/// (a documentação diz que dados Enterprise ficam fora do treinamento por padrão).
/// </summary>
internal sealed partial class HeyGenProvider : CloudProviderBase, ICloudBalanceProvider, ICloudFieldOptionsProvider, IDisposable
{
    public const string Id = "heygen";
    public const string ApiHost = "api.heygen.com";
    public const string VideosPath = "/v3/videos";

    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "*.heygen.ai", // o domínio inteiro (a documentação cita resource2.heygen.ai e files.heygen.ai)
    };

    private static readonly HashSet<string> AllowedFields = new(StringComparer.Ordinal)
    {
        "avatar_id", "script", "voice_id", "resolution", "aspect_ratio",
    };

    private const long MaxResultBytes = 2048L * 1024 * 1024;

    private readonly CloudHttpClient _api;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ICloudCatalogService? _catalog;

    public HeyGenProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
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

    private static Dictionary<string, string> AuthHeaders(string key, Guid? idempotency = null)
    {
        var headers = new Dictionary<string, string> { ["X-Api-Key"] = key };
        if (idempotency is { } id) headers["Idempotency-Key"] = id.ToString("N");
        return headers;
    }

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, "/v3/users/me", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, false);
            return new ProviderConnection(Id, ProviderConnectionStatus.Connected, Clock());
        }
        catch (CloudProviderException ex)
        {
            return ToConnection(ex);
        }
    }

    /// <summary>Saldo da carteira (USD ou créditos) ou os créditos premium da assinatura; contas por uso (<c>usage_based</c>) não têm saldo.</summary>
    public async Task<ProviderBalance?> GetBalanceAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, "/v3/users/me", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, false);
            var data = Record(doc.RootElement);
            if (data.TryGetProperty("wallet", out var wallet) && wallet.ValueKind == JsonValueKind.Object
                && wallet.TryGetProperty("remaining_balance", out var amount) && amount.ValueKind == JsonValueKind.Number && amount.TryGetDecimal(out var value) && value >= 0)
            {
                return ProviderJson.Text(wallet, "currency")?.ToLowerInvariant() switch
                {
                    "usd" => new ProviderBalance(value, "USD"),
                    "credits" => new ProviderBalance(value, ProviderBalance.Credits),
                    _ => null,
                };
            }
            if (data.TryGetProperty("subscription", out var sub) && sub.ValueKind == JsonValueKind.Object
                && sub.TryGetProperty("credits", out var credits) && credits.ValueKind == JsonValueKind.Object
                && credits.TryGetProperty("premium_credits", out var premium) && premium.ValueKind == JsonValueKind.Object
                && premium.TryGetProperty("remaining", out var remaining) && remaining.ValueKind == JsonValueKind.Number && remaining.TryGetDecimal(out var left) && left >= 0)
                return new ProviderBalance(left, ProviderBalance.Credits);
            return null;
        }
        catch (CloudProviderException)
        {
            return null;
        }
    }

    // ---- Vozes da conta (GET /v3/models/audio/voices) ----------------------------------------------------------------------

    private const int PrivateVoicePageSize = 100, PrivateVoicePages = 3, PublicVoicePageSize = 50, PublicVoicePages = 4;

    public bool HasOptions(string parameterName) => parameterName is "voice_id" or "avatar_id";

    /// <summary>
    /// Vozes que podem ir em <c>voice_id</c>: primeiro as da conta (<c>type=private</c>), depois as públicas da HeyGen (<c>type=public</c>), só as
    /// ativas. A paginação segue o cursor <c>next_token</c> e para nos limites acima (a lista pública tem milhares de vozes); o usuário ainda pode
    /// colar qualquer outro id no campo.
    /// </summary>
    public async Task<IReadOnlyList<ProviderFieldOption>> GetOptionsAsync(string parameterName, CancellationToken cancellationToken)
    {
        if (!HasOptions(parameterName)) return [];
        var key = RequireKey();
        var options = new List<ProviderFieldOption>();
        if (parameterName == "avatar_id")
        {
            await ReadLooksAsync("private", true, key, options, cancellationToken).ConfigureAwait(false);
            await ReadLooksAsync("public", false, key, options, cancellationToken).ConfigureAwait(false);
            return options;
        }
        await ReadVoicesAsync("private", PrivateVoicePageSize, PrivateVoicePages, true, key, options, cancellationToken).ConfigureAwait(false);
        await ReadVoicesAsync("public", PublicVoicePageSize, PublicVoicePages, false, key, options, cancellationToken).ConfigureAwait(false);
        return options;
    }

    private async Task ReadVoicesAsync(string type, int pageSize, int maxPages, bool own, string key, List<ProviderFieldOption> options, CancellationToken ct)
    {
        string? token = null;
        for (var page = 0; page < maxPages; page++)
        {
            var query = $"type={type}&limit={pageSize}" + (token is null ? "" : "&token=" + Uri.EscapeDataString(token));
            var response = await _api.SendAsync(HttpMethod.Get, "/v3/models/audio/voices", query, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, false);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var list) && list.ValueKind == JsonValueKind.Array)
            {
                foreach (var voice in list.EnumerateArray())
                {
                    if (voice.ValueKind != JsonValueKind.Object || ProviderJson.Text(voice, "voice_id") is not { } id || !IdPattern().IsMatch(id)) continue;
                    if (ProviderJson.Text(voice, "status") is { } status && !string.Equals(status, "ACTIVE", StringComparison.OrdinalIgnoreCase)) continue;
                    if (options.Any(o => o.Value == id)) continue;
                    var name = ProviderJson.Text(voice, "name") is { Length: > 0 } n ? n.Trim() : id;
                    if (name.Length > 80) name = name[..80];
                    var details = new[] { ProviderJson.Text(voice, "locale") ?? ProviderJson.Text(voice, "language"), ProviderJson.Text(voice, "gender") }
                        .Where(d => !string.IsNullOrWhiteSpace(d)).ToList();
                    options.Add(new ProviderFieldOption(id, details.Count > 0 ? $"{name} ({string.Join(", ", details)})" : name, own));
                }
            }
            var more = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("has_more", out var hm) && hm.ValueKind == JsonValueKind.True;
            token = root.ValueKind == JsonValueKind.Object ? ProviderJson.Text(root, "next_token") : null;
            if (!more || string.IsNullOrEmpty(token)) return;
        }
    }

    private const int LookPageSize = 50, PrivateLookPages = 4, PublicLookPages = 4;

    /// <summary>
    /// Looks de avatar (<c>GET /v3/avatars/looks</c>): o <c>id</c> de cada look é o <c>avatar_id</c> do vídeo de avatar. Primeiro os da conta
    /// (<c>ownership=private</c>, só os concluídos), depois os públicos, paginados pelo cursor <c>next_token</c>.
    /// </summary>
    private async Task ReadLooksAsync(string ownership, bool own, string key, List<ProviderFieldOption> options, CancellationToken ct)
    {
        string? token = null;
        for (var page = 0; page < (own ? PrivateLookPages : PublicLookPages); page++)
        {
            var query = $"ownership={ownership}&limit={LookPageSize}" + (token is null ? "" : "&token=" + Uri.EscapeDataString(token));
            var response = await _api.SendAsync(HttpMethod.Get, "/v3/avatars/looks", query, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, false);
            var root = doc.RootElement;
            if (root.TryGetProperty("data", out var list) && list.ValueKind == JsonValueKind.Array)
            {
                foreach (var look in list.EnumerateArray())
                {
                    if (look.ValueKind != JsonValueKind.Object || ProviderJson.Text(look, "id") is not { } id || !IdPattern().IsMatch(id)) continue;
                    if (ProviderJson.Text(look, "status") is { } status && !string.Equals(status, "completed", StringComparison.OrdinalIgnoreCase)) continue;
                    if (options.Any(o => o.Value == id)) continue;
                    var name = ProviderJson.Text(look, "name") is { Length: > 0 } n ? n.Trim() : id;
                    if (name.Length > 80) name = name[..80];
                    var details = new[] { ProviderJson.Text(look, "avatar_type")?.Replace('_', ' '), ProviderJson.Text(look, "gender") }.Where(d => !string.IsNullOrWhiteSpace(d)).ToList();
                    options.Add(new ProviderFieldOption(id, details.Count > 0 ? $"{name} ({string.Join(", ", details)})" : name, own));
                }
            }
            var more = root.TryGetProperty("has_more", out var hm) && hm.ValueKind == JsonValueKind.True;
            token = ProviderJson.Text(root, "next_token");
            if (!more || string.IsNullOrEmpty(token)) return;
        }
    }

    public override async Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            if (request.ProviderId != Id) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Pedido de outro provedor.");
            RequireProviderModelId(request.ProviderModelId);
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            if (endpoint.HttpMethod != "POST" || (endpoint.Path != VideosPath && !Operations.ContainsKey(endpoint.Path)))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não é uma operação conhecida da HeyGen.");
            if (endpoint.Path != VideosPath) return await SubmitOperationAsync(request, endpoint, key, cancellationToken).ConfigureAwait(false);
            if (endpoint.Parameters.Any(p => !AllowedFields.Contains(p.Name)))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint declara um campo que o adaptador não envia.");
            if (request.Inputs.Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "A HeyGen não recebe arquivos de entrada por este adaptador.");
            if (CloudEndpointValidator.Validate(endpoint, request.Parameters).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");
            if (!request.Parameters.TryGetValue("avatar_id", out var avatar) || !IdPattern().IsMatch(avatar)
                || (request.Parameters.TryGetValue("voice_id", out var voice) && !string.IsNullOrWhiteSpace(voice) && !IdPattern().IsMatch(voice)))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de avatar ou de voz inválido.");

            var body = new JsonObject { ["type"] = "avatar" };
            foreach (var p in endpoint.Parameters)
                if (request.Parameters.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw))
                    body[p.Name] = ProviderJson.Typed(p, raw);

            using var content = new StringContent(body.ToJsonString(), System.Text.Encoding.UTF8, "application/json");
            var response = await _api.SendAsync(HttpMethod.Post, VideosPath, null, content, AuthHeaders(key, request.JobId), key, cancellationToken).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, ambiguousOnFailure: true, ErrorCode);
            if (ProviderJson.Text(Record(doc.RootElement), "video_id") is not { Length: > 0 } id || !IdPattern().IsMatch(id))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação não trouxe um video_id utilizável.", ambiguous: true);
            return new ProviderSubmitResult(true, id);
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    // ---- operações da v3 além do vídeo de avatar ---------------------------------------------------------------------------

    private enum Op { Tts, Lipsync, Translation, ModelVideo }

    private sealed record OpInfo(Op Kind, string Prefix, string StatusPath, string[] Fields);

    private static readonly Dictionary<string, OpInfo> Operations = new(StringComparer.Ordinal)
    {
        ["/v3/models/audio/tts"] = new(Op.Tts, "tts~", "", ["voice_id", "text", "model", "language", "apply_text_normalization", "speed", "seed"]),
        ["/v3/lipsyncs"] = new(Op.Lipsync, "ls~", "/v3/lipsyncs", ["video", "audio", "mode", "enable_speech_enhancement", "disable_music_track"]),
        ["/v3/video-translations"] = new(Op.Translation, "vt~", "/v3/video-translations",
            ["video", "output_language", "input_language", "mode", "translate_audio_only", "enable_speech_enhancement", "disable_music_track"]),
        ["/v3/models/videos"] = new(Op.ModelVideo, "mv~", "/v3/models/videos",
            ["mode", "prompt", "resolution", "duration", "aspect_ratio", "prompt_enhancement", "seed", "image", "end_image", "reference_images", "reference_videos", "reference_audio"]),
    };

    private const long MaxAssetBytes = 50L * 1024 * 1024, MaxAssetImageBytes = 32L * 1024 * 1024;
    private const long MaxInlineImageBytes = 5L * 1024 * 1024, MaxInlineMediaBytes = 16L * 1024 * 1024;

    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, Uri> _speech = new(StringComparer.Ordinal);

    private async Task<ProviderSubmitResult> SubmitOperationAsync(AiJobRequest request, CloudEndpoint endpoint, string key, CancellationToken ct)
    {
        var info = Operations[endpoint.Path];
        if (endpoint.Parameters.Any(p => !info.Fields.Contains(p.Name)))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint declara um campo que o adaptador não envia.");
        var assetNames = endpoint.Parameters.Where(p => p.Type == CloudParameterType.Asset).Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        if (request.Inputs.Any(i => !assetNames.Contains(i.ParameterName)))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Arquivo de entrada não aceito por este endpoint.");
        var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
        foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
        if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

        var body = new JsonObject();
        foreach (var p in endpoint.Parameters.Where(p => p.Type != CloudParameterType.Asset))
            if (request.Parameters.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw))
            {
                if ((p.Name is "voice_id") && !IdPattern().IsMatch(raw)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de voz inválido.");
                // duration do vídeo por modelo: inteiro de 5 a 30, ou o texto "auto".
                body[p.Name] = p.Name == "duration" && int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds) ? JsonValue.Create(seconds) : ProviderJson.Typed(p, raw);
            }

        switch (info.Kind)
        {
            case Op.Tts:
            {
                if (!body.ContainsKey("voice_id") || !body.ContainsKey("text")) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Informe a voz e o texto.");
                var data = await PostAsync("/v3/models/audio/tts", body, request, key, ct).ConfigureAwait(false);
                if (ProviderJson.Text(data, "audio_url") is not { } raw || !Uri.TryCreate(raw, UriKind.Absolute, out var url))
                    throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não trouxe audio_url utilizável.", ambiguous: true);
                while (_speech.Count >= 16) _speech.TryRemove(_speech.Keys.First(), out _);
                var id = info.Prefix + Guid.NewGuid().ToString("N");
                _speech[id] = url;
                return new ProviderSubmitResult(true, id);
            }
            case Op.Lipsync:
            {
                body["video"] = await AssetRefAsync(request, "video", key, ct, required: true).ConfigureAwait(false);
                body["audio"] = await AssetRefAsync(request, "audio", key, ct, required: true).ConfigureAwait(false);
                var data = await PostAsync("/v3/lipsyncs", body, request, key, ct).ConfigureAwait(false);
                return new ProviderSubmitResult(true, info.Prefix + RequireId(data, "lipsync_id"));
            }
            case Op.Translation:
            {
                body["video"] = await AssetRefAsync(request, "video", key, ct, required: true).ConfigureAwait(false);
                if (body["output_language"] is not { } language || string.IsNullOrWhiteSpace(language.ToString())) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Informe o idioma de saída.");
                body.Remove("output_language");
                body["output_languages"] = new JsonArray(JsonValue.Create(language.ToString()));
                var data = await PostAsync("/v3/video-translations", body, request, key, ct).ConfigureAwait(false);
                if (!data.TryGetProperty("video_translation_ids", out var ids) || ids.ValueKind != JsonValueKind.Array || ids.GetArrayLength() == 0
                    || ids[0].ValueKind != JsonValueKind.String || ids[0].GetString() is not { } first || !IdPattern().IsMatch(first))
                    throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não trouxe um id de tradução utilizável.", ambiguous: true);
                return new ProviderSubmitResult(true, info.Prefix + first);
            }
            default:
            {
                var mode = body["mode"]?.ToString();
                if (mode is not ("text_to_video" or "image_to_video" or "reference_to_video")) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Modo de geração inválido.");
                body["model"] = "heygen-video-1";
                if (mode == "image_to_video")
                {
                    body["image"] = await InlineAssetAsync(request, "image", required: true, ct).ConfigureAwait(false);
                    if (await InlineAssetAsync(request, "end_image", required: false, ct).ConfigureAwait(false) is { } end) body["end_image"] = end;
                }
                else if (mode == "reference_to_video")
                {
                    foreach (var (name, field) in new[] { ("reference_images", "reference_images"), ("reference_videos", "reference_videos"), ("reference_audio", "reference_audio") })
                    {
                        var list = new JsonArray();
                        foreach (var asset in request.Inputs.Where(i => i.ParameterName == name)) list.Add(await EncodeInlineAsync(asset, ct).ConfigureAwait(false));
                        if (list.Count > 0) body[field] = list;
                    }
                    if (!body.ContainsKey("reference_images") && !body.ContainsKey("reference_videos"))
                        throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Envie ao menos uma imagem ou um vídeo de referência.");
                }
                var data = await PostAsync("/v3/models/videos", body, request, key, ct).ConfigureAwait(false);
                return new ProviderSubmitResult(true, info.Prefix + RequireId(data, "video_id"));
            }
        }
    }

    private static string RequireId(JsonElement data, string field) =>
        ProviderJson.Text(data, field) is { Length: > 0 } id && IdPattern().IsMatch(id)
            ? id : throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, $"A resposta de criação não trouxe {field} utilizável.", ambiguous: true);

    private async Task<JsonElement> PostAsync(string path, JsonObject body, AiJobRequest request, string key, CancellationToken ct)
    {
        using var content = new StringContent(body.ToJsonString(), System.Text.Encoding.UTF8, "application/json");
        var response = await _api.SendAsync(HttpMethod.Post, path, null, content, AuthHeaders(key, request.JobId), key, ct).ConfigureAwait(false);
        using var doc = ProviderJson.Parse(response, key, ambiguousOnFailure: true, ErrorCode);
        return Record(doc.RootElement).Clone();
    }

    /// <summary>Envia o arquivo à conta (<c>POST /v3/assets</c>) e devolve <c>{type:"asset_id", asset_id}</c> para o corpo da operação.</summary>
    private async Task<JsonNode> AssetRefAsync(AiJobRequest request, string name, string key, CancellationToken ct, bool required)
    {
        var asset = request.Inputs.FirstOrDefault(i => i.ParameterName == name);
        if (asset is null) return required ? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"Envie o arquivo de '{name}'.") : null!;
        var limit = asset.MediaType.StartsWith("image/", StringComparison.Ordinal) ? MaxAssetImageBytes : MaxAssetBytes;
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > limit) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que o limite de envio.");
        await using var stream = asset.OpenRead();
        using var form = new MultipartFormDataContent();
        var file = new StreamContent(stream);
        file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(asset.MediaType);
        form.Add(file, "file", string.Concat(Path.GetFileName(asset.FileName).Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' ? c : '_')));
        var response = await _api.SendAsync(HttpMethod.Post, "/v3/assets", null, form, AuthHeaders(key), key, ct).ConfigureAwait(false);
        using var doc = ProviderJson.Parse(response, key, ambiguousOnFailure: false, ErrorCode);
        var id = RequireId(Record(doc.RootElement), "asset_id");
        return new JsonObject { ["type"] = "asset_id", ["asset_id"] = id };
    }

    private async Task<JsonNode?> InlineAssetAsync(AiJobRequest request, string name, bool required, CancellationToken ct)
    {
        var asset = request.Inputs.FirstOrDefault(i => i.ParameterName == name);
        if (asset is null) return required ? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"Envie o arquivo de '{name}'.") : null;
        return await EncodeInlineAsync(asset, ct).ConfigureAwait(false);
    }

    /// <summary>Arquivo em base64 no corpo (<c>{type:"base64", media_type, data}</c>): 5 MB para imagem e 16 MB para vídeo e áudio, como na documentação.</summary>
    private static async Task<JsonNode> EncodeInlineAsync(AiInputAsset asset, CancellationToken ct)
    {
        var isImage = asset.MediaType.StartsWith("image/", StringComparison.Ordinal);
        if (asset.MediaType is not ("image/png" or "image/jpeg" or "video/mp4" or "video/webm" or "audio/mpeg" or "audio/wav"))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de arquivo não aceito para envio.");
        var limit = isImage ? MaxInlineImageBytes : MaxInlineMediaBytes;
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > limit) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que o limite de envio.");
        await using var stream = asset.OpenRead();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory, ct).ConfigureAwait(false);
        if (memory.Length > limit) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo maior que o limite de envio.");
        return new JsonObject { ["type"] = "base64", ["media_type"] = asset.MediaType, ["data"] = Convert.ToBase64String(memory.GetBuffer(), 0, (int)memory.Length) };
    }

    /// <summary>Separa o prefixo do tipo de tarefa e devolve a operação (<c>null</c> = vídeo de avatar, sem prefixo).</summary>
    private static (OpInfo? Info, string Id) SplitTask(string providerTaskId)
    {
        foreach (var info in Operations.Values)
            if (providerTaskId.StartsWith(info.Prefix, StringComparison.Ordinal)) return (info, providerTaskId[info.Prefix.Length..]);
        return (null, providerTaskId);
    }

    /// <summary>Documentação: 402 = créditos ou limite de uso esgotados (sem código no mapa geral, que já o trata como cobrança).</summary>
    private static string? ErrorCode(int status) => status == 410 ? CloudErrorCodes.NotFound : null;

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        var (info, id) = SplitTask(providerTaskId);
        if (info?.Kind == Op.Tts)
            return _speech.ContainsKey(providerTaskId) ? new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null)
                : throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado (envio síncrono não sobrevive a reinício).");
        using var doc = await FetchAsync(info, id, key, cancellationToken).ConfigureAwait(false);
        var record = Record(doc.RootElement);
        switch (ProviderJson.Text(record, "status"))
        {
            case "pending" or "waiting": return new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null);
            case "completed": return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null);
            case "cancelled": return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, CloudErrorCodes.GenerationFailed);
            case "failed":
                // O motivo do provedor (failure_message) não sobe à interface; só o código fixo.
                var rejected = ProviderJson.Text(record, "failure_code") is "moderation_rejected" or "content_policy_violation";
                Logger?.LogInformation("HeyGen: vídeo falhou ({Rejected}).", rejected ? "recusado pela moderação" : "falha de geração");
                return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, rejected ? CloudErrorCodes.Refused : CloudErrorCodes.GenerationFailed);
            default: return new ProviderJobSnapshot(AiJobStatus.Running, null, null, null); // processing, running e qualquer outro: continuar consultando
        }
    }

    private async Task<JsonDocument> FetchAsync(OpInfo? info, string id, string key, CancellationToken ct)
    {
        if (!IdPattern().IsMatch(id)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de tarefa inválido.");
        var basePath = info is null ? VideosPath : info.StatusPath;
        var response = await _api.SendAsync(HttpMethod.Get, basePath + "/" + Uri.EscapeDataString(id), null, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
        var doc = ProviderJson.Parse(response, key, false, ErrorCode);
        if (ProviderJson.Text(Record(doc.RootElement), "status") is not { } status || !StatusPattern().IsMatch(status))
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem um status utilizável.");
        }
        return doc;
    }

    private static JsonElement Record(JsonElement root) =>
        root.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object ? d : root;

    /// <summary>Sem endpoint de cancelamento de vídeo de avatar na documentação: só o acompanhamento é interrompido.</summary>
    public override Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        var (info, id) = SplitTask(providerTaskId);
        Uri url;
        if (info?.Kind == Op.Tts)
        {
            url = _speech.TryGetValue(providerTaskId, out var stored) ? stored : throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado.");
        }
        else
        {
            using var doc = await FetchAsync(info, id, key, cancellationToken).ConfigureAwait(false);
            var record = Record(doc.RootElement);
            if (ProviderJson.Text(record, "status") != "completed") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            // A tradução só de áudio (translate_audio_only) não traz vídeo: usa o audio_url.
            var raw = ProviderJson.Text(record, "video_url") ?? (info?.Kind == Op.Translation ? ProviderJson.Text(record, "audio_url") : null);
            url = raw is not null && Uri.TryCreate(raw, UriKind.Absolute, out var parsed)
                ? parsed : throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem url de resultado utilizável.");
        }
        // O arquivo vem de uma URL assinada, sem credencial (a chave só vai ao host fixo da API).
        var result = await ProviderJson.DownloadAsync(_handler, url, AllowedDownloadHosts, destinationDirectory, "heygen", providerTaskId, _options, MaxResultBytes, cancellationToken).ConfigureAwait(false);
        if (info?.Kind == Op.Tts) _speech.TryRemove(providerTaskId, out _);
        return result;
    }

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9_-]{0,127}$")]
    private static partial Regex IdPattern();

    [GeneratedRegex(@"^[a-z_]{1,32}$")]
    private static partial Regex StatusPattern();

    public void Dispose() => _api.Dispose();
}
