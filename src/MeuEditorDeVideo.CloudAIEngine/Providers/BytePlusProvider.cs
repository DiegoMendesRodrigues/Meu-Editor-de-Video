// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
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
/// Adaptador do BytePlus ModelArk (modelos Seedance de vídeo, tarefa assíncrona com consulta). FONTES (documentação oficial, consultada em
/// 13/12/2026): https://docs.byteplus.com/docs/en/modelark/create-video-generation-task-api.md, /get-video-generation-task-api.md,
/// /cancel-or-delete-video-generation-tasks-api.md, /base-url-and-authentication.md, /video-generation-tutorial.md, /seedance-2-5.md e
/// /model-pricing.md. Fatos usados: base <c>https://ark.ap-southeast.bytepluses.com/api/v3</c> com <c>Authorization: Bearer</c>; criar
/// <c>POST /contents/generations/tasks</c> com <c>model</c> e <c>content</c> (texto, <c>image_url</c> com papel <c>first_frame</c>,
/// <c>last_frame</c> ou <c>reference_image</c>) mais <c>resolution</c>, <c>ratio</c>, <c>duration</c>, <c>seed</c>, <c>watermark</c> e
/// <c>generate_audio</c>; consultar <c>GET /contents/generations/tasks/{id}</c> (queued, running, succeeded, failed, expired, cancelled; o vídeo
/// vem em <c>content.video_url</c> e vale 24 horas); <c>DELETE</c> no mesmo caminho cancela só tarefas na fila (em execução não é aceito).
/// IMAGEM (Seedream) e ÁUDIO (Seed-Audio 1.5), consultados em 15/12/2026 em ai.byteplus.com/ark/region:ap-southeast-1/docs
/// (image-generation-api.md e generate-audio-api.md): <c>POST /api/v3/images/generations</c> e <c>POST /api/v3/contents/generations</c>,
/// ambos SÍNCRONOS (a resposta já traz URLs de resultado, válidas por 24 horas); o resultado fica em memória e o download usa a mesma
/// proteção do vídeo (HTTPS, só subdomínios de bytepluses.com, sem a chave). Ver <c>BytePlusProvider.Image.cs</c> e <c>.Audio.cs</c>.
/// FICAM DE FORA: decomposição em camadas (<c>layer_decomposition</c>), geração em sequência, streaming e <c>safety_identifier</c> (imagem);
/// vídeo de referência e dublagem/tradução de vídeo (áudio: a API só aceita vídeo por URL pública HTTP(S) ou TOS e o aplicativo não envia
/// mídia local a URL pública).
/// NÃO CONFIRMADO: host das URLs de resultado além do observado em uso real (o vídeo vem de ark-content-generation-ap-southeast-1.tos-ap-southeast-1.volces.com; aceitos só subdomínios de bytepluses.com e volces.com, em HTTPS e sem a chave); a rota de listagem usada
/// para validar a chave (<c>GET /contents/generations/tasks?page_size=1</c>); vídeo e áudio de referência (só imagens, em Base64).
/// </summary>
internal sealed partial class BytePlusProvider : CloudProviderBase, IDisposable
{
    public const string Id = "byteplus";
    public const string ApiHost = "ark.ap-southeast.bytepluses.com";
    public const string TasksPath = "/api/v3/contents/generations/tasks";
    public const string ImagesPath = "/api/v3/images/generations";
    public const string AudioPath = "/api/v3/contents/generations";

    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "*.bytepluses.com", "*.volces.com" };

    private const long MaxImageBytes = 20L * 1024 * 1024;
    private const long MaxResultBytes = 2048L * 1024 * 1024;

    private readonly CloudHttpClient _api;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ICloudCatalogService? _catalog;

    public BytePlusProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
        CloudHttpOptions? options = null, ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _catalog = catalog;
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(300), MaxResponseBytes = 8 * 1024 * 1024 };
        _api = new CloudHttpClient(ApiHost, _options, handler is null ? null : new ProviderJson.SharedHandler(handler), logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    private static Dictionary<string, string> AuthHeaders(string key) => new() { ["Authorization"] = "Bearer " + key };

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, TasksPath, "page_size=1", null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, false);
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
            if (!ModelPattern().IsMatch(request.ProviderModelId))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de modelo fora do padrão do ModelArk.");
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            if (endpoint.HttpMethod != "POST")
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não corresponde a um serviço do ModelArk.");
            if (endpoint.Path == ImagesPath) return await SubmitImageAsync(request, endpoint, key, cancellationToken).ConfigureAwait(false);
            if (endpoint.Path == AudioPath) return await SubmitAudioAsync(request, endpoint, key, cancellationToken).ConfigureAwait(false);
            if (endpoint.Path != TasksPath)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não corresponde ao serviço de vídeo do ModelArk.");

            CheckInputs(endpoint, request.Inputs);
            var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
            foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
            if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

            var content = new JsonArray();
            var body = new JsonObject { ["model"] = request.ProviderModelId, ["content"] = content };
            foreach (var p in endpoint.Parameters)
            {
                if (p.Type == CloudParameterType.Asset)
                {
                    var role = p.Name switch { "first_frame" => "first_frame", "last_frame" => "last_frame", "reference_images" => "reference_image", _ => throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Campo de arquivo não aceito.") };
                    foreach (var asset in request.Inputs.Where(i => i.ParameterName == p.Name))
                        content.Add(new JsonObject { ["type"] = "image_url", ["image_url"] = new JsonObject { ["url"] = DataUri(asset) }, ["role"] = role });
                }
                else if (request.Parameters.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw))
                {
                    if (p.Name == "prompt") content.Insert(0, new JsonObject { ["type"] = "text", ["text"] = raw });
                    else body[p.Name] = ProviderJson.Typed(p, raw, numericChoice: false);
                }
            }

            using var json = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
            var response = await _api.SendAsync(HttpMethod.Post, TasksPath, null, json, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status is >= 400 and < 500 && response.Status != 408 && response.Status != 429) throw FromErrorBody(response, key);
            using var doc = ProviderJson.Parse(response, key, ambiguousOnFailure: true);
            if (ProviderJson.Text(doc.RootElement, "id") is not { Length: > 0 } id || !TaskIdOk(id))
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
        // A documentação pede o formato da imagem em minúsculas no prefixo (data:image/png;base64,...).
        var format = asset.MediaType switch { "image/jpeg" => "jpeg", "image/png" => "png", "image/webp" => "webp", "image/bmp" => "bmp", _ => null }
            ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Só imagens JPEG, PNG, WEBP ou BMP podem ser enviadas ao ModelArk.");
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > MaxImageBytes)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem vazia ou maior que o limite de envio (20 MB).");
        using var stream = asset.OpenRead();
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        if (buffer.Length > MaxImageBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem maior que o limite de envio (20 MB).");
        return $"data:image/{format};base64,{Convert.ToBase64String(buffer.GetBuffer(), 0, (int)buffer.Length)}";
    }

    private async Task<JsonDocument> FetchAsync(string taskId, string key, CancellationToken ct)
    {
        RequireTaskId(taskId);
        var response = await _api.SendAsync(HttpMethod.Get, TasksPath + "/" + Uri.EscapeDataString(taskId), null, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
        var doc = ProviderJson.Parse(response, key, false);
        if (ProviderJson.Text(doc.RootElement, "status") is not { } status || !StatusPattern().IsMatch(status))
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem um estado utilizável.");
        }
        return doc;
    }

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        if (IsSyncTask(providerTaskId)) return GetStoredJob(providerTaskId);
        var key = RequireKey();
        using var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false);
        switch (ProviderJson.Text(doc.RootElement, "status"))
        {
            case "queued": return new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null);
            case "succeeded": return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null);
            case "cancelled": return new ProviderJobSnapshot(AiJobStatus.Cancelled, null, null, null);
            case "expired": return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, CloudErrorCodes.Timeout);
            case "failed":
                var code = doc.RootElement.TryGetProperty("error", out var error) ? ProviderJson.Text(error, "code") : null;
                var safe = code is not null && FailCodePattern().IsMatch(code) ? $"{CloudErrorCodes.GenerationFailed}-{code}" : CloudErrorCodes.GenerationFailed;
                Logger?.LogInformation("BytePlus: tarefa falhou ({Code}).", safe);
                return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, safe);
            default: return new ProviderJobSnapshot(AiJobStatus.Running, null, null, null);
        }
    }

    /// <summary>DELETE cancela só tarefa na fila; em execução o provedor recusa e o acompanhamento continua.</summary>
    public override async Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        if (IsSyncTask(providerTaskId)) return new ProviderCancelResult(false); // requisição síncrona: sem cancelamento
        var key = RequireKey();
        RequireTaskId(providerTaskId);
        var response = await _api.SendAsync(HttpMethod.Delete, TasksPath + "/" + Uri.EscapeDataString(providerTaskId), null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
        if (response.Status == 200) return new ProviderCancelResult(true);
        if (response.Status is >= 400 and < 500 && response.Status is not (408 or 429)) return new ProviderCancelResult(false);
        throw ProviderJson.FromStatus(response.Status, response, key, false, ProviderJson.BodyMessage(response.Body));
    }

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        if (IsSyncTask(providerTaskId)) return await DownloadStoredAsync(providerTaskId, destinationDirectory, cancellationToken).ConfigureAwait(false);
        var key = RequireKey();
        Uri url;
        using (var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false))
        {
            if (ProviderJson.Text(doc.RootElement, "status") != "succeeded") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            if (!doc.RootElement.TryGetProperty("content", out var content) || ProviderJson.Text(content, "video_url") is not { } raw || !Uri.TryCreate(raw, UriKind.Absolute, out var parsed))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem video_url utilizável.");
            url = parsed;
        }
        return await ProviderJson.DownloadAsync(_handler, url, AllowedDownloadHosts, destinationDirectory, "byteplus", providerTaskId, _options, MaxResultBytes, cancellationToken).ConfigureAwait(false);
    }

    private static bool TaskIdOk(string id) => id.Length <= 128 && TaskIdRegex().IsMatch(id);

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9_-]{0,127}$")]
    private static partial Regex TaskIdRegex();

    [GeneratedRegex(@"^[a-z0-9][a-z0-9._-]{0,63}$")]
    private static partial Regex ModelPattern();

    [GeneratedRegex(@"^[a-z]{1,24}$")]
    private static partial Regex StatusPattern();

    [GeneratedRegex(@"^[A-Za-z0-9._-]{1,64}$")]
    private static partial Regex FailCodePattern();

    public void Dispose() => _api.Dispose();
}
