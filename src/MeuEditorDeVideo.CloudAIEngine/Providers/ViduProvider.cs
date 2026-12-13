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
/// Adaptador da API oficial da Vidu (Shengshu): modelos Q3 de vídeo, tarefa assíncrona com consulta. FONTES (documentação oficial,
/// consultada em 13/12/2026): https://platform.vidu.com/docs/api-reference/video-models/vidu-q3/text-to-video, /image-to-video e
/// /start-end-to-video, /docs/api-reference/task-management/cancel-task e /account-balance, e https://platform.vidu.com/docs/overview/pricing.
/// Fatos usados: base <c>https://api.vidu.com/ent/v2</c> com <c>Authorization: Token {chave}</c>; criar em <c>/text2video</c>,
/// <c>/img2video</c> ou <c>/start-end2video</c> (modelos viduq3-pro, viduq3-turbo e, só nos de imagem, viduq3-pro-fast); consultar
/// <c>GET /tasks/{id}/creations</c> (created, queueing, processing, success, failed; <c>creations[].url</c> vale 24 horas); cancelar
/// <c>POST /tasks/{id}/cancel</c> com o id no corpo (resposta <c>{}</c>); saldo <c>GET /credits</c>.
/// NÃO CONFIRMADO: host das URLs de resultado (aceitos só subdomínios de vidu.com, em HTTPS e sem a chave); formato exato do saldo (a
/// documentação mostra <c>remaining_credits</c> e <c>remains</c>; a leitura é tolerante e, sem número reconhecível, o saldo fica desconhecido);
/// parâmetros completos de <c>start-end2video</c> (a página só mostra o caminho e os modelos; usamos os mesmos campos do <c>img2video</c> com
/// duas imagens) e o modo de referência (<c>reference2video</c>), que não foi implementado.
/// </summary>
internal sealed partial class ViduProvider : CloudProviderBase, ICloudBalanceProvider, IDisposable
{
    public const string Id = "vidu";
    public const string ApiHost = "api.vidu.com";
    public const string PathPrefix = "/ent/v2/";

    private static readonly HashSet<string> CreatePaths = ["text2video", "img2video", "start-end2video"];

    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "*.vidu.com" };

    private const long MaxImageBytes = 10L * 1024 * 1024; // a documentação limita o Base64 decodificado a 10 MB
    private const long MaxResultBytes = 2048L * 1024 * 1024;

    private readonly CloudHttpClient _api;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ICloudCatalogService? _catalog;

    public ViduProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
        CloudHttpOptions? options = null, ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _catalog = catalog;
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(90), MaxResponseBytes = 8 * 1024 * 1024 };
        _api = new CloudHttpClient(ApiHost, _options, handler is null ? null : new ProviderJson.SharedHandler(handler), logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    private static Dictionary<string, string> AuthHeaders(string key) => new() { ["Authorization"] = "Token " + key };

    // ---- conexão e saldo ------------------------------------------------------------------------------------------------

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, PathPrefix + "credits", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, false);
            return new ProviderConnection(Id, ProviderConnectionStatus.Connected, Clock());
        }
        catch (CloudProviderException ex)
        {
            return ToConnection(ex);
        }
    }

    /// <summary>Créditos que restam, somando <c>credit_remain</c> dos itens de <c>remaining_credits</c> ou <c>remains</c>; sem número reconhecível, <c>null</c>.</summary>
    public async Task<ProviderBalance?> GetBalanceAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, PathPrefix + "credits", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, false);
            foreach (var name in new[] { "remaining_credits", "remains" })
            {
                if (!doc.RootElement.TryGetProperty(name, out var list) || list.ValueKind != JsonValueKind.Array) continue;
                decimal total = 0;
                var found = false;
                foreach (var item in list.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.Object && item.TryGetProperty("credit_remain", out var n) && n.ValueKind == JsonValueKind.Number && n.TryGetDecimal(out var v) && v >= 0)
                    {
                        total += v;
                        found = true;
                    }
                if (found) return new ProviderBalance(total, ProviderBalance.Credits);
            }
            return null;
        }
        catch (CloudProviderException)
        {
            return null;
        }
    }

    // ---- envio -----------------------------------------------------------------------------------------------------------

    public override async Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            if (request.ProviderId != Id) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Pedido de outro provedor.");
            RequireProviderModelId(request.ProviderModelId);
            if (!ModelPattern().IsMatch(request.ProviderModelId))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de modelo fora do padrão da Vidu.");
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            if (endpoint.HttpMethod != "POST" || !endpoint.Path.StartsWith(PathPrefix, StringComparison.Ordinal) || !CreatePaths.Contains(endpoint.Path[PathPrefix.Length..]))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não corresponde a um serviço de vídeo da Vidu.");

            CheckInputs(endpoint, request.Inputs);
            var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
            foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
            if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");
            // Regra da documentação: o modo fora de pico não aceita áudio ligado.
            if (request.Parameters.GetValueOrDefault("off_peak") == "true" && request.Parameters.GetValueOrDefault("audio") != "false")
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O modo fora de pico exige o áudio desligado.");

            var body = new JsonObject { ["model"] = request.ProviderModelId };
            var images = new JsonArray();
            foreach (var p in endpoint.Parameters)
            {
                if (p.Type == CloudParameterType.Asset)
                {
                    // image (img2video), start_image e end_image (start-end2video) viram o array "images", na ordem do catálogo.
                    foreach (var asset in request.Inputs.Where(i => i.ParameterName == p.Name)) images.Add(DataUri(asset));
                }
                else if (request.Parameters.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw))
                    body[p.Name] = ProviderJson.Typed(p, raw);
            }
            if (images.Count > 0) body["images"] = images;

            using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
            var response = await _api.SendAsync(HttpMethod.Post, endpoint.Path, null, content, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, ambiguousOnFailure: true);
            // task_id vem como texto; se vier número, aceita também.
            string? id = null;
            if (doc.RootElement.TryGetProperty("task_id", out var t))
                id = t.ValueKind == JsonValueKind.String ? t.GetString() : t.ValueKind == JsonValueKind.Number ? t.GetRawText() : null;
            if (id is not { Length: > 0 } || !TaskIdOk(id))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação não trouxe um id de tarefa utilizável.", ambiguous: true);
            return new ProviderSubmitResult(true, id);
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    private static string DataUri(AiInputAsset asset)
    {
        if (asset.MediaType is not ("image/jpeg" or "image/png" or "image/webp"))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Só imagens JPEG, PNG ou WEBP podem ser enviadas à Vidu.");
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > MaxImageBytes)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem vazia ou maior que o limite de envio (10 MB).");
        using var stream = asset.OpenRead();
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        if (buffer.Length > MaxImageBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem maior que o limite de envio (10 MB).");
        return $"data:{asset.MediaType};base64,{Convert.ToBase64String(buffer.GetBuffer(), 0, (int)buffer.Length)}";
    }

    // ---- consulta, cancelamento e download -------------------------------------------------------------------------------

    private async Task<JsonDocument> FetchAsync(string taskId, string key, CancellationToken ct)
    {
        RequireTaskId(taskId);
        var response = await _api.SendAsync(HttpMethod.Get, PathPrefix + "tasks/" + Uri.EscapeDataString(taskId) + "/creations", null, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
        var doc = ProviderJson.Parse(response, key, false);
        if (ProviderJson.Text(doc.RootElement, "state") is not { } state || !StatePattern().IsMatch(state))
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem um estado utilizável.");
        }
        return doc;
    }

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        using var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false);
        switch (ProviderJson.Text(doc.RootElement, "state"))
        {
            case "created" or "queueing": return new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null);
            case "success":
                // credits: o custo real da tarefa em créditos; não é dinheiro, então não vira custo reportado.
                return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null);
            case "failed":
                var code = ProviderJson.Text(doc.RootElement, "err_code");
                var safe = code is not null && FailCodePattern().IsMatch(code) ? $"{CloudErrorCodes.GenerationFailed}-{code}" : CloudErrorCodes.GenerationFailed;
                Logger?.LogInformation("Vidu: tarefa falhou ({Code}).", safe);
                return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, safe);
            default: return new ProviderJobSnapshot(AiJobStatus.Running, null, null, null);
        }
    }

    /// <summary>Cancela pela rota da documentação; tarefa já agendada ou pronta é recusada (400) e o acompanhamento continua.</summary>
    public override async Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        RequireTaskId(providerTaskId);
        using var content = new StringContent(new JsonObject { ["id"] = providerTaskId }.ToJsonString(), Encoding.UTF8, "application/json");
        var response = await _api.SendAsync(HttpMethod.Post, PathPrefix + "tasks/" + Uri.EscapeDataString(providerTaskId) + "/cancel", null, content, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
        if (response.Status == 200) return new ProviderCancelResult(true);
        if (response.Status is >= 400 and < 500 && response.Status is not (408 or 429)) return new ProviderCancelResult(false);
        throw ProviderJson.FromStatus(response.Status, response, key, false, ProviderJson.BodyMessage(response.Body));
    }

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        Uri url;
        using (var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false))
        {
            if (ProviderJson.Text(doc.RootElement, "state") != "success") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            Uri? parsed = null;
            if (doc.RootElement.TryGetProperty("creations", out var list) && list.ValueKind == JsonValueKind.Array)
                foreach (var item in list.EnumerateArray())
                    if (ProviderJson.Text(item, "url") is { } raw && Uri.TryCreate(raw, UriKind.Absolute, out parsed)) break;
            url = parsed ?? throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem creations utilizáveis.");
        }
        return await ProviderJson.DownloadAsync(_handler, url, AllowedDownloadHosts, destinationDirectory, "vidu", providerTaskId, _options, MaxResultBytes, cancellationToken).ConfigureAwait(false);
    }

    private static bool TaskIdOk(string id) => id.Length <= 64 && TaskIdRegex().IsMatch(id);

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$")]
    private static partial Regex TaskIdRegex();

    [GeneratedRegex(@"^viduq[0-9][a-z0-9-]{0,40}$")]
    private static partial Regex ModelPattern();

    [GeneratedRegex(@"^[a-z]{1,24}$")]
    private static partial Regex StatePattern();

    [GeneratedRegex(@"^[A-Za-z0-9._-]{1,64}$")]
    private static partial Regex FailCodePattern();

    public void Dispose() => _api.Dispose();
}
