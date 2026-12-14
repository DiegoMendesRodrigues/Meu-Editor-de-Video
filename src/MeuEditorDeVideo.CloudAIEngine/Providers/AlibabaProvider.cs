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
/// Adaptador do Alibaba Cloud Model Studio (DashScope): modelos Wan de vídeo, tarefa assíncrona com consulta. FONTES (documentação oficial,
/// consultada em 13/12/2026): https://www.alibabacloud.com/help/en/model-studio/wan3-video-generation-guide (Wan 3.0),
/// /text-to-video-api-reference (Wan 2.7 texto para vídeo), /legacy-wan-text-to-video-api-reference (Wan 2.1 a 2.6), /image-to-video-api-reference
/// (imagem para vídeo), /model-pricing (preços) e as páginas de regiões e Base URL do Model Studio.
/// Fatos usados: criar <c>POST /api/v1/services/aigc/video-generation/video-synthesis</c> com <c>X-DashScope-Async: enable</c> e
/// <c>Authorization: Bearer</c>; consultar <c>GET /api/v1/tasks/{task_id}</c> (PENDING, RUNNING, SUCCEEDED, FAILED, CANCELED, UNKNOWN; o
/// vídeo vem em <c>output.video_url</c> e vale 24 horas). O Alibaba separa os recursos por REGIÃO: modelo, endpoint e API Key precisam ser
/// da mesma região e o endereço é <c>https://{WorkspaceId}.{região}.maas.aliyuncs.com</c> (regiões ap-southeast-1, us-east-1, cn-beijing,
/// eu-central-1, ap-northeast-1 e cn-hongkong). A tabela de regiões é FIXA aqui: o usuário informa a região (de uma lista), o Workspace ID
/// (validado: letras, dígitos e hífen, porque vira um rótulo do nome do host) e a chave, e o destino nunca é um texto livre nem vem do catálogo.
/// Cada região tem a sua própria entrada no cofre. O id da tarefa guardado pelo aplicativo leva o código da região na frente
/// (<c>sg.{task_id}</c>), para a consulta e o download irem ao mesmo endereço do envio.
/// NÃO CONFIRMADO na documentação: endpoint de cancelamento (não há cancelamento: só o acompanhamento é interrompido), host das URLs de
/// resultado (aceitos só os subdomínios de aliyuncs.com, em HTTPS e sem a chave), upload de vídeo/áudio de referência (só imagens, em Base64) e
/// o comportamento exato da consulta de uma tarefa inexistente, usada para validar a chave sem custo (aceitos 200 com UNKNOWN ou 404).
/// </summary>
internal sealed partial class AlibabaProvider : CloudProviderBase, ICloudRegionalProvider, IDisposable
{
    public const string Id = "alibaba";
    public const string CreatePath = "/api/v1/services/aigc/video-generation/video-synthesis";
    public const string TaskPathPrefix = "/api/v1/tasks/";
    public const string HostSuffix = "maas.aliyuncs.com";

    /// <summary>Tabela FIXA de regiões (id curto do aplicativo → código do Model Studio).</summary>
    public static readonly IReadOnlyList<ProviderRegion> RegionTable =
    [
        new("sg", "Singapura", "ap-southeast-1", "Região internacional, a mais usada fora da China. Tem o maior número de modelos Wan e preços em dólar.", "{WorkspaceId}.ap-southeast-1.maas.aliyuncs.com"),
        new("us", "Virgínia (EUA)", "us-east-1", "Região dos Estados Unidos. Escolha-a se os dados precisam ficar nos EUA.", "{WorkspaceId}.us-east-1.maas.aliyuncs.com"),
        new("fra", "Frankfurt (Alemanha)", "eu-central-1", "Região da Europa. Escolha-a se os dados precisam ficar na Europa.", "{WorkspaceId}.eu-central-1.maas.aliyuncs.com"),
        new("tyo", "Tóquio (Japão)", "ap-northeast-1", "Região do Japão. Exige um Workspace criado nesta região.", "{WorkspaceId}.ap-northeast-1.maas.aliyuncs.com"),
        new("hk", "Hong Kong (China)", "cn-hongkong", "Região de Hong Kong. Exige um Workspace criado nesta região.", "{WorkspaceId}.cn-hongkong.maas.aliyuncs.com"),
        new("bj", "Pequim (China continental)", "cn-beijing", "Região da China continental. Conta, chave e Workspace são separados das regiões internacionais.", "{WorkspaceId}.cn-beijing.maas.aliyuncs.com"),
    ];

    /// <summary>Resultados ficam em armazenamento do próprio Alibaba (subdomínios de aliyuncs.com); o download vai sem a chave.</summary>
    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "*.aliyuncs.com" };

    private const long MaxImageBytes = 10L * 1024 * 1024;
    private const long MaxResultBytes = 1024L * 1024 * 1024;

    private readonly ISecretStore? _secrets;
    private readonly ICloudCatalogService? _catalog;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly Dictionary<string, CloudHttpClient> _clients = new(StringComparer.Ordinal);
    private readonly object _lock = new();

    public AlibabaProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
        CloudHttpOptions? options = null, ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _secrets = secrets;
        _catalog = catalog;
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(60), MaxResponseBytes = 8 * 1024 * 1024 };
    }

    public override string ProviderId => Id;

    /// <summary>Domínio comum a todas as regiões (o host completo depende da região e do Workspace: ver <see cref="HostFor"/>).</summary>
    public override string Host => HostSuffix;

    // ---- regiões ---------------------------------------------------------------------------------------------------------

    public IReadOnlyList<ProviderRegion> Regions => RegionTable;

    private static ProviderRegion? Find(string? regionId) => RegionTable.FirstOrDefault(r => r.Id == regionId);

    public bool IsValidWorkspaceId(string? workspaceId) => workspaceId is not null && WorkspacePattern().IsMatch(workspaceId);

    private static SecretKey KeyOf(string region) => new(Id, "region-" + region);

    private static SecretKey WorkspaceKeyOf(string region) => new(Id, "workspace-" + region);

    private string? ReadSecret(SecretKey key)
    {
        try { return _secrets is { IsAvailable: true } ? _secrets.Get(key) : null; }
        catch (InvalidOperationException) { return null; }
    }

    public IReadOnlyList<string> ConfiguredRegions() =>
        [.. RegionTable.Where(r => !string.IsNullOrWhiteSpace(ReadSecret(KeyOf(r.Id))) && !string.IsNullOrWhiteSpace(ReadSecret(WorkspaceKeyOf(r.Id)))).Select(r => r.Id)];

    public string? WorkspaceIdOf(string regionId) => Find(regionId) is null ? null : ReadSecret(WorkspaceKeyOf(regionId));

    public string HostFor(string regionId)
    {
        var region = Find(regionId) ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Região desconhecida.");
        var workspace = WorkspaceIdOf(regionId);
        return $"{(IsValidWorkspaceId(workspace) ? workspace : "{WorkspaceId}")}.{region.ProviderCode}.{HostSuffix}";
    }

    public RegionSaveOutcome SaveRegion(string regionId, string workspaceId, string apiKey)
    {
        if (Find(regionId) is null) return RegionSaveOutcome.UnknownRegion;
        if (_secrets is not { IsAvailable: true }) return RegionSaveOutcome.SecretStoreUnavailable;
        workspaceId = workspaceId?.Trim() ?? "";
        apiKey = apiKey?.Trim() ?? "";
        if (!IsValidWorkspaceId(workspaceId)) return RegionSaveOutcome.InvalidWorkspaceId;
        if (apiKey.Length == 0) return RegionSaveOutcome.EmptyKey;
        // As chaves de regiões diferentes são independentes: a mesma chave já guardada em outra região não vale nesta.
        foreach (var other in RegionTable.Where(r => r.Id != regionId))
            if (string.Equals(ReadSecret(KeyOf(other.Id)), apiKey, StringComparison.Ordinal)) return RegionSaveOutcome.KeyBelongsToAnotherRegion;
        _secrets.Save(KeyOf(regionId), apiKey);
        _secrets.Save(WorkspaceKeyOf(regionId), workspaceId);
        return RegionSaveOutcome.Saved;
    }

    public void RemoveRegion(string regionId)
    {
        if (Find(regionId) is null || _secrets is not { IsAvailable: true }) return;
        _secrets.Delete(KeyOf(regionId));
        _secrets.Delete(WorkspaceKeyOf(regionId));
        lock (_lock)
            foreach (var name in _clients.Keys.Where(k => k.StartsWith(regionId + "|", StringComparison.Ordinal)).ToList())
            {
                _clients[name].Dispose();
                _clients.Remove(name);
            }
    }

    /// <summary>Credenciais da região (Workspace e chave) e o cliente do host dela. Sem credencial completa nada é enviado.</summary>
    private (CloudHttpClient Client, string Key) Connect(string regionId)
    {
        var region = Find(regionId) ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Região desconhecida.");
        var key = ReadSecret(KeyOf(regionId));
        var workspace = ReadSecret(WorkspaceKeyOf(regionId));
        if (string.IsNullOrWhiteSpace(key) || !IsValidWorkspaceId(workspace))
            throw new CloudProviderException(CloudErrorCodes.NoCredential, $"Nenhuma chave e Workspace configurados para a região {region.Name}.");
        var host = $"{workspace}.{region.ProviderCode}.{HostSuffix}";
        lock (_lock)
        {
            var name = regionId + "|" + workspace;
            if (!_clients.TryGetValue(name, out var client))
                _clients[name] = client = new CloudHttpClient(host, _options, _handler is null ? null : new ProviderJson.SharedHandler(_handler), Logger);
            return (client, key.Trim());
        }
    }

    private static Dictionary<string, string> AuthHeaders(string key) => new() { ["Authorization"] = "Bearer " + key };

    // ---- conexão ---------------------------------------------------------------------------------------------------------

    /// <summary>Valida todas as regiões configuradas: conectado se ao menos uma região aceitou a chave.</summary>
    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        var configured = ConfiguredRegions();
        if (configured.Count == 0)
            return new ProviderConnection(Id, ProviderConnectionStatus.NotConfigured, Clock(), ErrorCode: CloudErrorCodes.NoCredential, SafeErrorMessage: SafeMessage(CloudErrorCodes.NoCredential));
        ProviderConnection? worst = null;
        foreach (var region in configured)
        {
            var result = await ValidateRegionAsync(region, cancellationToken).ConfigureAwait(false);
            if (result.Status == ProviderConnectionStatus.Connected) return result;
            worst ??= result;
        }
        return worst!;
    }

    /// <summary>
    /// Consulta uma tarefa que não existe (sem custo): chave aceita = resposta 200 (estado UNKNOWN), 404 ou 400 (o serviço autenticou e só
    /// recusou o id de teste; chave inválida ou de outra região é barrada antes, com 401); chave ou Workspace de outra região = 401/403.
    /// Só a chave desta região vai ao host desta região.
    /// </summary>
    public async Task<ProviderConnection> ValidateRegionAsync(string regionId, CancellationToken cancellationToken)
    {
        try
        {
            var (client, key) = Connect(regionId);
            var response = await client.SendAsync(HttpMethod.Get, TaskPathPrefix + "00000000-0000-0000-0000-000000000000", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            // 400 com "Workspace endpoint is invalid": o endereço montado com o Workspace ID não é um endpoint válido do workspace.
            if (response.Status == 400 && ProviderJson.BodyMessage(response.Body) is { } reason && reason.Contains("endpoint is invalid", StringComparison.OrdinalIgnoreCase))
                return new ProviderConnection(Id, ProviderConnectionStatus.InvalidCredential, Clock(), ErrorCode: "workspace-endpoint",
                    SafeErrorMessage: "O endereço do workspace foi recusado pelo provedor.");
            if (response.Status is 200 or 400 or 404) return new ProviderConnection(Id, ProviderConnectionStatus.Connected, Clock(), AccountLabel: Find(regionId)!.Name);
            throw ProviderJson.FromStatus(response.Status, response, key, false, ProviderJson.BodyMessage(response.Body));
        }
        catch (CloudProviderException ex)
        {
            return ToConnection(ex);
        }
    }

    // ---- envio -----------------------------------------------------------------------------------------------------------

    public override async Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.ProviderId != Id) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Pedido de outro provedor.");
            RequireProviderModelId(request.ProviderModelId);
            if (!ModelPattern().IsMatch(request.ProviderModelId))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de modelo fora do padrão do Alibaba.");
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            if (endpoint.Path != CreatePath || endpoint.HttpMethod != "POST")
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não corresponde ao serviço de vídeo do Alibaba.");

            // Região: a escolhida no formulário (ou a única configurada). Chave, Workspace e endereço saem SEMPRE da mesma região.
            request.Parameters.TryGetValue("region", out var regionId);
            if (string.IsNullOrWhiteSpace(regionId))
            {
                var only = ConfiguredRegions();
                if (only.Count != 1) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Escolha a região em que o modelo será executado.");
                regionId = only[0];
            }
            var access = _catalog!.Current.Accesses.FirstOrDefault(a => a.ProviderId == Id && a.EndpointIds.Contains(endpoint.Id) && a.ProviderModelId == request.ProviderModelId)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O modelo do pedido não corresponde ao endpoint do catálogo.");
            if (access.Regions.Count > 0 && !access.Regions.Contains(regionId, StringComparer.Ordinal))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Este modelo não está disponível na região escolhida.");
            var (client, key) = Connect(regionId);

            CheckInputs(endpoint, request.Inputs);
            var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
            foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
            if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

            var body = BuildBody(endpoint, request);
            using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
            var headers = AuthHeaders(key);
            headers["X-DashScope-Async"] = "enable";
            var response = await client.SendAsync(HttpMethod.Post, CreatePath, null, content, headers, key, cancellationToken).ConfigureAwait(false);
            using var doc = ParseBody(response, key, ambiguousOnFailure: true);
            if (!doc.RootElement.TryGetProperty("output", out var output) || output.ValueKind != JsonValueKind.Object
                || ProviderJson.Text(output, "task_id") is not { Length: > 0 } id || !TaskIdOk(id))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação não trouxe um id de tarefa utilizável.", ambiguous: true);
            return new ProviderSubmitResult(true, regionId + "." + id);
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    /// <summary>
    /// Corpo do pedido. Convenção dos nomes do catálogo (iguais aos da documentação): <c>prompt</c>, <c>negative_prompt</c>, <c>audio_url</c> e
    /// <c>img_url</c> vão em <c>input</c>; <c>first_frame</c>, <c>last_frame</c> e <c>reference_images</c> (Wan 3.0) viram itens de
    /// <c>input.media</c>; o resto vai em <c>parameters</c>. O campo <c>region</c> só escolhe o destino e não é enviado.
    /// </summary>
    private static JsonObject BuildBody(CloudEndpoint endpoint, AiJobRequest request)
    {
        var input = new JsonObject();
        var media = new JsonArray();
        var parameters = new JsonObject();
        foreach (var p in endpoint.Parameters)
        {
            if (p.Name == "region") continue;
            if (p.Type == CloudParameterType.Asset)
            {
                foreach (var asset in request.Inputs.Where(i => i.ParameterName == p.Name))
                {
                    var uri = DataUri(asset);
                    switch (p.Name)
                    {
                        case "img_url": input["img_url"] = uri; break;
                        case "first_frame": media.Add(new JsonObject { ["type"] = "first_frame", ["url"] = uri }); break;
                        case "last_frame": media.Add(new JsonObject { ["type"] = "last_frame", ["url"] = uri }); break;
                        case "reference_images": media.Add(new JsonObject { ["type"] = "reference_image", ["url"] = uri }); break;
                        default: throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Campo de arquivo não aceito.");
                    }
                }
                continue;
            }
            if (!request.Parameters.TryGetValue(p.Name, out var raw) || string.IsNullOrWhiteSpace(raw)) continue;
            if (p.Name == "size" && !SizePattern().IsMatch(raw))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O tamanho precisa ter o formato largura*altura.");
            if (p.Name is "prompt" or "negative_prompt" or "audio_url") input[p.Name] = raw;
            else parameters[p.Name] = ProviderJson.Typed(p, raw);
        }
        if (media.Count > 0) input["media"] = media;
        var body = new JsonObject { ["model"] = request.ProviderModelId, ["input"] = input };
        if (parameters.Count > 0) body["parameters"] = parameters;
        return body;
    }

    /// <summary>Imagem como Base64 (aceito pela documentação em <c>img_url</c>); sem upload para armazenamento do provedor.</summary>
    private static string DataUri(AiInputAsset asset)
    {
        if (asset.MediaType is not ("image/jpeg" or "image/png" or "image/webp" or "image/bmp"))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Só imagens JPEG, PNG, WEBP ou BMP podem ser enviadas ao Alibaba.");
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > MaxImageBytes)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem vazia ou maior que o limite de envio (10 MB).");
        using var stream = asset.OpenRead();
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        if (buffer.Length > MaxImageBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem maior que o limite de envio (10 MB).");
        return $"data:{asset.MediaType};base64,{Convert.ToBase64String(buffer.GetBuffer(), 0, (int)buffer.Length)}";
    }

    // ---- consulta --------------------------------------------------------------------------------------------------------

    /// <summary>Separa o código da região do id da tarefa ("sg.{id}"); id sem região conhecida é recusado.</summary>
    private static (string Region, string TaskId) Split(string providerTaskId)
    {
        RequireTaskId(providerTaskId);
        var dot = providerTaskId.IndexOf('.', StringComparison.Ordinal);
        if (dot <= 0 || Find(providerTaskId[..dot]) is null || !TaskIdOk(providerTaskId[(dot + 1)..]))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de tarefa inválido.");
        return (providerTaskId[..dot], providerTaskId[(dot + 1)..]);
    }

    private async Task<JsonDocument> FetchAsync(string providerTaskId, CancellationToken ct)
    {
        var (region, taskId) = Split(providerTaskId);
        var (client, key) = Connect(region);
        var response = await client.SendAsync(HttpMethod.Get, TaskPathPrefix + Uri.EscapeDataString(taskId), null, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
        var doc = ParseBody(response, key, false);
        try
        {
            if (!doc.RootElement.TryGetProperty("output", out var output) || output.ValueKind != JsonValueKind.Object
                || ProviderJson.Text(output, "task_status") is not { } status || !StatusPattern().IsMatch(status))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem um estado utilizável.");
            return doc;
        }
        catch
        {
            doc.Dispose();
            throw;
        }
    }

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        using var doc = await FetchAsync(providerTaskId, cancellationToken).ConfigureAwait(false);
        var output = doc.RootElement.GetProperty("output");
        switch (ProviderJson.Text(output, "task_status"))
        {
            case "PENDING": return new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null);
            case "SUCCEEDED": return new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null);
            case "CANCELED": return new ProviderJobSnapshot(AiJobStatus.Cancelled, null, null, null);
            case "UNKNOWN": return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, CloudErrorCodes.NotFound); // não existe ou passou de 24 horas
            case "FAILED":
                var code = ProviderJson.Text(output, "code");
                var safe = code is not null && FailCodePattern().IsMatch(code) ? $"{CloudErrorCodes.GenerationFailed}-{code}" : CloudErrorCodes.GenerationFailed;
                Logger?.LogInformation("Alibaba: tarefa falhou ({Code}).", safe);
                return new ProviderJobSnapshot(AiJobStatus.Failed, null, null, safe);
            default: return new ProviderJobSnapshot(AiJobStatus.Running, null, null, null);
        }
    }

    /// <summary>
    /// <c>POST /api/v1/tasks/{task_id}/cancel</c>: o provedor só cancela tarefa ainda na fila (PENDING). Em execução recusa (4xx)
    /// e o acompanhamento é só interrompido, sem confirmação.
    /// </summary>
    public override async Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var (region, taskId) = Split(providerTaskId);
        var (client, key) = Connect(region);
        var response = await client.SendAsync(HttpMethod.Post, TaskPathPrefix + Uri.EscapeDataString(taskId) + "/cancel", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
        if (response.Status == 200) return new ProviderCancelResult(true);
        if (response.Status is >= 400 and < 500 && response.Status is not (401 or 403 or 408 or 429)) return new ProviderCancelResult(false);
        using var doc = ParseBody(response, key, false);
        return new ProviderCancelResult(false);
    }

    // ---- download --------------------------------------------------------------------------------------------------------

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        Uri url;
        using (var doc = await FetchAsync(providerTaskId, cancellationToken).ConfigureAwait(false))
        {
            var output = doc.RootElement.GetProperty("output");
            if (ProviderJson.Text(output, "task_status") != "SUCCEEDED") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            if (ProviderJson.Text(output, "video_url") is not { } raw || !Uri.TryCreate(raw, UriKind.Absolute, out var parsed))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem video_url utilizável.");
            url = parsed;
        }
        return await ProviderJson.DownloadAsync(_handler, url, AllowedDownloadHosts, destinationDirectory, "alibaba", providerTaskId, _options, MaxResultBytes, cancellationToken).ConfigureAwait(false);
    }

    // ---- respostas -------------------------------------------------------------------------------------------------------

    private static JsonDocument ParseBody(CloudHttpResponse response, string key, bool ambiguousOnFailure) =>
        ProviderJson.Parse(response, key, ambiguousOnFailure);

    private static bool TaskIdOk(string id) => id.Length <= 100 && TaskIdRegex().IsMatch(id);

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9-]{0,99}$")]
    private static partial Regex TaskIdRegex();

    /// <summary>Workspace ID vira o primeiro rótulo do host: só letras, dígitos e hífen, sem ponto, até 63 caracteres.</summary>
    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9-]{0,62}$")]
    private static partial Regex WorkspacePattern();

    [GeneratedRegex(@"^[a-z0-9][a-z0-9.-]{0,63}$")]
    private static partial Regex ModelPattern();

    [GeneratedRegex(@"^\d{3,5}\*\d{3,5}$")]
    private static partial Regex SizePattern();

    [GeneratedRegex(@"^[A-Z_]{1,24}$")]
    private static partial Regex StatusPattern();

    [GeneratedRegex(@"^[A-Za-z0-9._-]{1,48}$")]
    private static partial Regex FailCodePattern();

    public void Dispose()
    {
        lock (_lock)
        {
            foreach (var c in _clients.Values) c.Dispose();
            _clients.Clear();
        }
    }
}
