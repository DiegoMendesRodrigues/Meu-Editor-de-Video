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
/// NÃO USADOS: <c>callback_url</c> (webhook), foto como avatar, <c>audio_url</c>, <c>output_upload</c>, tradução de vídeo, TTS e
/// as listagens de avatares e vozes (o usuário informa o <c>avatar_id</c> e o <c>voice_id</c> copiados da conta). INCERTO: preço por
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

    public bool HasOptions(string parameterName) => string.Equals(parameterName, "voice_id", StringComparison.Ordinal);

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

    public override async Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            if (request.ProviderId != Id) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Pedido de outro provedor.");
            RequireProviderModelId(request.ProviderModelId);
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            if (endpoint.Path != VideosPath || endpoint.HttpMethod != "POST")
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não é uma operação conhecida da HeyGen.");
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

    /// <summary>Documentação: 402 = créditos ou limite de uso esgotados (sem código no mapa geral, que já o trata como cobrança).</summary>
    private static string? ErrorCode(int status) => status == 410 ? CloudErrorCodes.NotFound : null;

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        using var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false);
        var record = Record(doc.RootElement);
        switch (ProviderJson.Text(record, "status"))
        {
            case "pending" or "waiting": return new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null);
            case "completed": return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null);
            case "failed":
                // O motivo do provedor (failure_message) não sobe à interface; só o código fixo.
                var rejected = ProviderJson.Text(record, "failure_code") is "moderation_rejected" or "content_policy_violation";
                Logger?.LogInformation("HeyGen: vídeo falhou ({Rejected}).", rejected ? "recusado pela moderação" : "falha de geração");
                return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, rejected ? CloudErrorCodes.Refused : CloudErrorCodes.GenerationFailed);
            default: return new ProviderJobSnapshot(AiJobStatus.Running, null, null, null); // processing e qualquer outro: continuar consultando
        }
    }

    private async Task<JsonDocument> FetchAsync(string videoId, string key, CancellationToken ct)
    {
        if (!IdPattern().IsMatch(videoId)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de tarefa inválido.");
        var response = await _api.SendAsync(HttpMethod.Get, VideosPath + "/" + Uri.EscapeDataString(videoId), null, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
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
        Uri url;
        using (var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false))
        {
            var record = Record(doc.RootElement);
            if (ProviderJson.Text(record, "status") != "completed") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            url = ProviderJson.Text(record, "video_url") is { } raw && Uri.TryCreate(raw, UriKind.Absolute, out var parsed)
                ? parsed : throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem video_url utilizável.");
        }
        // O vídeo vem de uma URL assinada, sem credencial (a chave só vai ao host fixo da API).
        return await ProviderJson.DownloadAsync(_handler, url, AllowedDownloadHosts, destinationDirectory, "heygen", providerTaskId, _options, MaxResultBytes, cancellationToken).ConfigureAwait(false);
    }

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9_-]{0,127}$")]
    private static partial Regex IdPattern();

    [GeneratedRegex(@"^[a-z_]{1,32}$")]
    private static partial Regex StatusPattern();

    public void Dispose() => _api.Dispose();
}
