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
/// Adaptador da Runware (agregador de modelos de imagem e vídeo; API baseada em array de tarefas). FONTES (documentação
/// oficial, consultada em 05/12/2026): https://runware.ai/docs/models-api/introduction.md,
/// https://runware.ai/docs/models-api/authentication.md, https://runware.ai/docs/models-api/task-polling.md,
/// https://runware.ai/docs/models-api/task-details.md, https://runware.ai/docs/models-api/errors.md,
/// https://runware.ai/docs/models-api/rate-limits.md, https://runware.ai/docs/models-api/pricing.md,
/// https://runware.ai/docs/models-api/model-schemas.md, https://runware.ai/docs/models/bfl-flux-1-schnell.md e
/// https://runware.ai/docs/models/alibaba-wan3-0.md. Fatos usados: API HTTP em <c>POST https://api.runware.ai/v1</c> com
/// <c>Authorization: Bearer</c> e corpo = ARRAY de tarefas (<c>taskType</c>, <c>taskUUID</c> v4 gerado pelo cliente, <c>model</c> no
/// formato AIR <c>criador:familia@versao</c>); resposta <c>{data:[...], errors:[...]}</c> (erros também com HTTP 200 e códigos
/// textuais como <c>invalidApiKey</c>); <c>deliveryMethod: "async"</c> + <c>getResponse</c> (status processing/success/error);
/// <c>includeCost</c> devolve o custo em USD; URLs de saída duram 7 dias e não precisam de chave; falhas não são cobradas.
/// IDEMPOTÊNCIA: o <c>taskUUID</c> é o <see cref="AiJobRequest.JobId"/>; reenviar o mesmo <c>taskUUID</c> é recusado com
/// <c>conflictTaskUUID</c> e a tarefa original continua, então esse código é tratado como "aceito" (nunca cobra duas vezes).
/// LIMITAÇÃO: a Runware recomenda WebSocket, mas o assembly de produto só usa HTTP; este adaptador usa só a API HTTP documentada.
/// Imagens de entrada vão embutidas como Data URI (a API aceita UUID, URL, Data URI ou Base64), sem passo de upload. Não há
/// cancelamento documentado (devolve "não confirmado"). Não há consulta de saldo documentada: o teste de conexão envia um
/// <c>getTaskDetails</c> de um UUID aleatório (sem custo; espera-se <c>taskNotFound</c> com chave válida). Detalhes e lacunas em
/// documentation/NUVEM_ADAPTADORES.md.
/// MODELOS DA VERSÃO 15 DO CATÁLOGO (FLUX 3.1, Nano Banana 3, HappyWan, LTX, Ideogram 4.6, Topaz Starlight 2.7, P-Video Lipsync): nomes de arquivo
/// <c>inputs.*</c> vão em <c>inputs.&lt;nome&gt;</c>; a operação <c>upscale</c> (vídeo) usa o mesmo formato de tarefa dos demais e devolve <c>videoURL</c>.
/// NÃO CONFIRMADO na documentação oficial lida: se a tarefa <c>upscale</c> aceita <c>deliveryMethod</c>/<c>outputType</c>/<c>includeCost</c> como as demais (assumido, a validar com uma conta real).
/// </summary>
internal sealed partial class RunwareProvider : CloudProviderBase, ICloudRemoteFileCleanup, ICloudBalanceProvider, IDisposable
{
    public const string Id = "runware";
    public const string ApiHost = "api.runware.ai";

    /// <summary>Caminho fixo da API; o caminho do catálogo é ignorado.</summary>
    private const string ApiPath = "/v1";

    /// <summary>Hosts de saída vistos na documentação oficial (imagem e vídeo); qualquer outro destino de download é recusado.</summary>
    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "im.runware.ai", "vm.runware.ai",
    };

    private const long MaxUploadBytes = 20L * 1024 * 1024;
    private const long MaxResultBytes = 1024L * 1024 * 1024;

    /// <summary>
    /// Parâmetros que o catálogo pode declarar, por operação. O catálogo é dado, não código: nomes fora desta lista (por exemplo
    /// <c>webhookURL</c> ou <c>uploadEndpoint</c>, que enviariam o resultado a outro host) são recusados.
    /// </summary>
    private static readonly Dictionary<string, HashSet<string>> AllowedParameters = new(StringComparer.Ordinal)
    {
        ["imageInference"] = new(StringComparer.Ordinal)
        {
            "positivePrompt", "negativePrompt", "width", "height", "steps", "CFGScale", "seed", "strength", "outputFormat", "seedImage",
            "resolution", "referenceImages", "inputs.maskImage",
            "settings.mode", "settings.grounding", "settings.task", "settings.background", "settings.thinkingLevel", "settings.systemPrompt",
            "settings.webSearch", "settings.imageSearch", "settings.quality", "settings.magicPrompt", "settings.editRegion",
        },
        ["videoInference"] = new(StringComparer.Ordinal)
        {
            "positivePrompt", "width", "height", "resolution", "duration", "seed", "strength", "outputFormat", "settings.audio", "frameImages",
            "referenceImages", "referenceVideos", "referenceAudios", "inputs.video", "inputs.audio",
            "settings.mode", "settings.operation", "settings.safetyFilter",
        },
        // Aumento de resolução de vídeo (Topaz Starlight): a resposta traz <c>videoURL</c>, já lida por FetchStateAsync.
        ["upscale"] = new(StringComparer.Ordinal)
        {
            "inputs.video", "width", "height", "fps", "outputFormat", "settings.sharpness",
        },
    };

    /// <summary>Parâmetros de arquivo: o valor vai em <c>inputs.&lt;nome&gt;</c> (sem o prefixo <c>inputs.</c> repetido); <c>true</c> = lista.</summary>
    private static readonly Dictionary<string, bool> AssetParameters = new(StringComparer.Ordinal)
    {
        ["seedImage"] = false,
        ["frameImages"] = true,
        ["referenceImages"] = true,
        ["referenceVideos"] = true,
        ["referenceAudios"] = true,
        ["inputs.maskImage"] = false,
        ["inputs.video"] = false,
        ["inputs.audio"] = false,
    };

    /// <summary>Limites dos arquivos de vídeo e áudio enviados ao armazenamento da Runware (do schema dos modelos Seedance; o armazenamento não declara limite).</summary>
    private const long MaxVideoUploadBytes = 50L * 1024 * 1024;
    private const long MaxAudioUploadBytes = 15L * 1024 * 1024;

    private readonly CloudHttpClient _api;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ICloudCatalogService? _catalog;

    public RunwareProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
        CloudHttpOptions? options = null, ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _catalog = catalog;
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromMinutes(2) };
        _api = new CloudHttpClient(ApiHost, _options, handler is null ? null : new NonDisposingHandler(handler), logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    private static Dictionary<string, string> AuthHeaders(string key) => new() { ["Authorization"] = "Bearer " + key };

    private Task<CloudHttpResponse> PostAsync(JsonObject task, string key, CancellationToken ct)
    {
        var content = new StringContent(new JsonArray(task).ToJsonString(), System.Text.Encoding.UTF8, "application/json");
        return SendDisposingAsync(content, key, ct);
    }

    private async Task<CloudHttpResponse> SendDisposingAsync(HttpContent content, string key, CancellationToken ct)
    {
        using (content) return await _api.SendAsync(HttpMethod.Post, ApiPath, null, content, AuthHeaders(key), key, ct).ConfigureAwait(false);
    }

    // ---- conexão -------------------------------------------------------------------------------------------------------

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var uuid = Guid.NewGuid().ToString("D");
            var response = await PostAsync(new JsonObject { ["taskType"] = "getTaskDetails", ["taskUUID"] = uuid }, key, cancellationToken).ConfigureAwait(false);
            using var env = Envelope.Parse(response, ambiguousOnFailure: false);
            // Chave válida: a tarefa aleatória não existe (taskNotFound) ou a resposta vem sem erros.
            var blocking = env.Errors.FirstOrDefault(e => e.Code != "taskNotFound");
            if (response.Status != 200 || blocking is not null) env.Throw(key, ambiguousOnFailure: false);
            return new ProviderConnection(Id, ProviderConnectionStatus.Connected, Clock());
        }
        catch (CloudProviderException ex)
        {
            return ToConnection(ex);
        }
    }

    /// <summary>
    /// Saldo da conta (<c>accountManagement</c> / <c>getDetails</c>, campo <c>balance</c>). A documentação não diz a unidade; os créditos
    /// da Runware são comprados em dólares, então o valor é tratado como US$. Só o saldo é lido: a resposta também traz equipe e chaves
    /// mascaradas, que são descartadas.
    /// </summary>
    public async Task<ProviderBalance?> GetBalanceAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await PostAsync(new JsonObject { ["taskType"] = "accountManagement", ["taskUUID"] = Guid.NewGuid().ToString("D"), ["operation"] = "getDetails" }, key, cancellationToken).ConfigureAwait(false);
            using var env = Envelope.Parse(response, ambiguousOnFailure: false);
            if (response.Status != 200 || env.Errors.Count > 0) return null;
            if (env.Root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
                foreach (var item in data.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.Object && item.TryGetProperty("balance", out var b) && b.ValueKind == JsonValueKind.Number && b.TryGetDecimal(out var amount) && amount >= 0)
                        return new ProviderBalance(amount, "USD");
            return null;
        }
        catch (CloudProviderException)
        {
            return null;
        }
    }

    // ---- envio ---------------------------------------------------------------------------------------------------------

    public override async Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken)
    {
        // Vídeos e áudios enviados ao armazenamento da conta nesta chamada: apagados quando a geração termina ou se o pedido for recusado.
        var uploadedMedia = new List<string>();
        string? apiKey = null;
        var posted = false;
        try
        {
            var key = apiKey = RequireKey();
            if (request.ProviderId != Id) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Pedido de outro provedor.");
            if (!AirIdPattern().IsMatch(request.ProviderModelId)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de modelo inválido.");
            if (request.JobId == Guid.Empty) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador do job inválido.");
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            if (!AllowedParameters.TryGetValue(endpoint.Operation, out var allowed))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Operação não suportada pelo adaptador.");
            if (endpoint.Parameters.Any(p => !allowed.Contains(p.Name)))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint declara parâmetros que o adaptador não aceita.");

            CheckInputs(endpoint, request.Inputs);
            var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
            foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
            if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

            // taskUUID = JobId: chave de idempotência (reenvio com o mesmo UUID é recusado pelo provedor, sem nova cobrança).
            var taskUuid = request.JobId.ToString("D");
            var task = new JsonObject
            {
                ["taskType"] = endpoint.Operation,
                ["taskUUID"] = taskUuid,
                ["model"] = request.ProviderModelId,
                ["deliveryMethod"] = "async",
                ["outputType"] = "URL",
                ["includeCost"] = true,
            };
            var inputsObject = new JsonObject();
            foreach (var p in endpoint.Parameters)
            {
                if (p.Type == CloudParameterType.Asset)
                {
                    var assets = request.Inputs.Where(i => i.ParameterName == p.Name).ToList();
                    if (assets.Count == 0) continue;
                    // Imagem vai embutida (Data URI). Vídeo e áudio não: sobem antes ao armazenamento da Runware e a tarefa recebe o mediaUUID.
                    var uris = new List<string>();
                    foreach (var asset in assets)
                    {
                        if (asset.MediaType.StartsWith("image/", StringComparison.Ordinal)) { uris.Add(ToDataUri(asset)); continue; }
                        var mediaUuid = await UploadStepAsync(() => UploadMediaAsync(asset, key, cancellationToken)).ConfigureAwait(false);
                        uploadedMedia.Add(mediaUuid);
                        uris.Add(mediaUuid);
                    }
                    var inputKey = p.Name.StartsWith("inputs.", StringComparison.Ordinal) ? p.Name["inputs.".Length..] : p.Name;
                    if (AssetParameters[p.Name]) inputsObject[inputKey] = new JsonArray(uris.Select(u => (JsonNode)JsonValue.Create(u)!).ToArray());
                    else inputsObject[inputKey] = uris[0];
                }
                else if (request.Parameters.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw))
                {
                    SetPath(task, p.Name, p.Type switch
                    {
                        CloudParameterType.Integer => JsonValue.Create(long.Parse(raw, CultureInfo.InvariantCulture)),
                        CloudParameterType.Number => JsonValue.Create(decimal.Parse(raw, NumberStyles.Number, CultureInfo.InvariantCulture)),
                        CloudParameterType.Boolean => JsonValue.Create(raw == "true"),
                        _ => JsonValue.Create(raw),
                    });
                }
            }
            if (inputsObject.Count > 0) task["inputs"] = inputsObject;

            posted = true;
            var response = await PostAsync(task, key, cancellationToken).ConfigureAwait(false);
            using var env = Envelope.Parse(response, ambiguousOnFailure: true);
            // Reenvio do mesmo taskUUID: a tarefa original existe e continua; é só acompanhar.
            if (env.Errors.Any(e => e.Code == "conflictTaskUUID")) return new ProviderSubmitResult(true, taskUuid, null, uploadedMedia);
            env.Throw(key, ambiguousOnFailure: true);
            // Criar a tarefa NÃO significa geração concluída: só devolvemos o id para consulta.
            if (!env.Root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação não trouxe o array data.", ambiguous: true);
            foreach (var row in data.EnumerateArray())
                if (Text(row, "taskUUID") is { } echoed && !string.Equals(echoed, taskUuid, StringComparison.OrdinalIgnoreCase))
                    throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação trouxe outro taskUUID.", ambiguous: true);
            // Os ids dos arquivos seguem com a tarefa (gravados no histórico) para serem apagados quando ela terminar, mesmo depois de reiniciar.
            return new ProviderSubmitResult(true, taskUuid, null, uploadedMedia);
        }
        catch (CloudProviderException ex)
        {
            // Recusa definitiva: a tarefa não foi criada e nada mais usa os arquivos enviados. Resposta ambígua: a tarefa pode existir, os arquivos ficam.
            if (!ex.Ambiguous && uploadedMedia.Count > 0 && apiKey is not null) await DeleteMediaAsync(uploadedMedia, apiKey, CancellationToken.None).ConfigureAwait(false);
            else if (ex.Ambiguous) ex.RemoteFileIds = uploadedMedia; // o gerenciador grava os ids na tarefa para apagar depois
            return RejectOrThrow(ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException && uploadedMedia.Count > 0 && apiKey is not null)
        {
            await DeleteMediaAsync(uploadedMedia, apiKey, CancellationToken.None).ConfigureAwait(false);
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Não foi possível ler um dos arquivos de entrada.", inner: ex);
        }
        catch (OperationCanceledException) when (uploadedMedia.Count > 0 && apiKey is not null)
        {
            if (!posted)
            {
                await DeleteMediaAsync(uploadedMedia, apiKey, CancellationToken.None).ConfigureAwait(false);
                throw;
            }
            throw new CloudProviderException(CloudErrorCodes.Timeout, "Envio cancelado durante o pedido.", ambiguous: true) { RemoteFileIds = uploadedMedia };
        }
    }

    /// <summary>
    /// Apaga do armazenamento da conta (<c>mediaStorage</c>, operação <c>delete</c>, o <c>mediaUUID</c> vai em <c>media</c>) os vídeos e
    /// áudios enviados para uma geração. É uma limpeza: a falha de um arquivo é só registrada. Os ids vêm do histórico de tarefas e
    /// são conferidos (precisam ser UUID) antes de irem ao provedor.
    /// </summary>
    public async Task DeleteRemoteFilesAsync(IReadOnlyList<string> remoteFileIds, CancellationToken cancellationToken) =>
        await DeleteMediaAsync(remoteFileIds, RequireKey(), cancellationToken, rethrowTransient: true).ConfigureAwait(false);

    /// <param name="rethrowTransient">Falha de conexão ou de prazo: quem chama guarda os ids para tentar de novo (na limpeza logo após uma recusa não há o que guardar).</param>
    private async Task DeleteMediaAsync(IEnumerable<string> mediaUuids, string key, CancellationToken ct, bool rethrowTransient = false)
    {
        foreach (var uuid in mediaUuids)
        {
            if (!Guid.TryParse(uuid, out _)) continue;
            try
            {
                var task = new JsonObject
                {
                    ["taskType"] = "mediaStorage", ["taskUUID"] = Guid.NewGuid().ToString("D"), ["operation"] = "delete", ["media"] = uuid,
                };
                var response = await PostAsync(task, key, ct).ConfigureAwait(false);
                if (response.Status != 200)
                {
                    Logger?.LogInformation("Runware: não foi possível apagar um arquivo enviado (HTTP {Status}).", response.Status);
                    if (rethrowTransient && response.Status is 401 or 403 or 408 or 429 or >= 500) throw new CloudProviderException(CloudErrorCodes.Network, "O provedor não apagou o arquivo.", httpStatus: response.Status);
                    continue;
                }
                // A Runware devolve erros no corpo com HTTP 200: sem confirmar, os ids ficam para uma nova tentativa (arquivo já inexistente conta como apagado).
                using var env = Envelope.Parse(response, ambiguousOnFailure: false);
                if (env.Errors.Count > 0 && !env.Errors.Any(e => (e.Code ?? "").Contains("notFound", StringComparison.OrdinalIgnoreCase) || (e.Code ?? "").Contains("invalidMedia", StringComparison.OrdinalIgnoreCase)))
                {
                    Logger?.LogInformation("Runware: o provedor recusou apagar um arquivo enviado ({Code}).", env.Errors[0].Code);
                    if (rethrowTransient) throw new CloudProviderException(CloudErrorCodes.Network, "O provedor não confirmou a exclusão do arquivo.");
                }
            }
            catch (CloudProviderException ex) when (!rethrowTransient || ex.Code is not (CloudErrorCodes.Network or CloudErrorCodes.Timeout))
            {
                Logger?.LogInformation("Runware: não foi possível apagar um arquivo enviado ({Code}).", ex.Code);
            }
        }
    }

    /// <summary>
    /// Envia um vídeo (mp4, mov) ou áudio (mp3, wav) ao armazenamento da Runware (<c>mediaStorage</c>, operação <c>upload</c>,
    /// https://runware.ai/docs/models-api/media-storage.md) e devolve o <c>mediaUUID</c>. O envio não é cobrado: uma falha aqui é uma
    /// recusa simples, não um envio ambíguo. A URL devolvida (<c>mediaURL</c>) nunca é seguida; o arquivo permanece no armazenamento
    /// da conta até ser apagado (a documentação lida não diz por quanto tempo).
    /// </summary>
    private async Task<string> UploadMediaAsync(AiInputAsset asset, string key, CancellationToken ct)
    {
        var limit = asset.MediaType switch
        {
            "video/mp4" or "video/quicktime" => MaxVideoUploadBytes,
            "audio/mpeg" or "audio/wav" => MaxAudioUploadBytes,
            _ => throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de arquivo não aceito para envio."),
        };
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > limit)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que o limite de envio.");
        // O corpo (JSON com o arquivo em base64) é escrito em pedaços direto do arquivo: não há cópia do arquivo nem do texto base64 na memória.
        var response = await SendDisposingAsync(new MediaUploadContent(asset, Guid.NewGuid().ToString("D")), key, ct).ConfigureAwait(false);
        using var env = Envelope.Parse(response, ambiguousOnFailure: false);
        env.Throw(key, ambiguousOnFailure: false);
        if (!env.Root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array || data.GetArrayLength() == 0
            || Text(data[0], "mediaUUID") is not { } uuid || !Guid.TryParse(uuid, out _))
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta do envio não trouxe um mediaUUID.");
        return uuid;
    }

    /// <summary>
    /// Corpo do upload do <c>mediaStorage</c>: <c>[{"taskType":"mediaStorage",...,"media":"data:tipo;base64,...."}]</c> com o base64 gerado
    /// em blocos de 48 KB lidos do arquivo. O tamanho exato é conhecido (base64 = 4 por 3 bytes), e se o arquivo não tiver o tamanho
    /// anunciado a escrita falha em vez de enviar um corpo truncado.
    /// </summary>
    private sealed class MediaUploadContent : HttpContent
    {
        private const int Chunk = 48 * 1024; // múltiplo de 3: os blocos de base64 se concatenam sem preenchimento no meio
        private readonly AiInputAsset _asset;
        private readonly byte[] _prefix;
        private readonly byte[] _suffix;

        public MediaUploadContent(AiInputAsset asset, string taskUuid)
        {
            _asset = asset;
            const string marker = "@@B64@@";
            var json = new JsonArray(new JsonObject
            {
                ["taskType"] = "mediaStorage", ["taskUUID"] = taskUuid, ["operation"] = "upload", ["media"] = $"data:{asset.MediaType};base64,{marker}",
            }).ToJsonString();
            var at = json.IndexOf(marker, StringComparison.Ordinal);
            _prefix = System.Text.Encoding.UTF8.GetBytes(json[..at]);
            _suffix = System.Text.Encoding.UTF8.GetBytes(json[(at + marker.Length)..]);
            Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
        }

        protected override bool TryComputeLength(out long length)
        {
            length = _prefix.Length + (_asset.SizeBytes + 2) / 3 * 4 + _suffix.Length;
            return true;
        }

        protected override async Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context) => await WriteAsync(stream, default).ConfigureAwait(false);

        protected override async Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context, CancellationToken cancellationToken) =>
            await WriteAsync(stream, cancellationToken).ConfigureAwait(false);

        private async Task WriteAsync(Stream output, CancellationToken ct)
        {
            await output.WriteAsync(_prefix, ct).ConfigureAwait(false);
            await using var input = _asset.OpenRead();
            var read = new byte[Chunk];
            var text = new byte[Chunk / 3 * 4];
            long total = 0;
            while (true)
            {
                var filled = 0;
                while (filled < Chunk) // blocos cheios (múltiplos de 3), exceto o último
                {
                    var n = await input.ReadAsync(read.AsMemory(filled, Chunk - filled), ct).ConfigureAwait(false);
                    if (n == 0) break;
                    filled += n;
                }
                if (filled == 0) break;
                total += filled;
                if (total > _asset.SizeBytes) throw new IOException("O arquivo é maior do que o tamanho anunciado.");
                System.Buffers.Text.Base64.EncodeToUtf8(read.AsSpan(0, filled), text, out _, out var written);
                await output.WriteAsync(text.AsMemory(0, written), ct).ConfigureAwait(false);
                if (filled < Chunk) break;
            }
            if (total != _asset.SizeBytes) throw new IOException("O tamanho do arquivo não confere.");
            await output.WriteAsync(_suffix, ct).ConfigureAwait(false);
        }
    }

    /// <summary>Imagem de entrada embutida como Data URI (a API aceita Data URI). Só imagens, até 20 MB (limite do modelo).</summary>
    private static string ToDataUri(AiInputAsset asset)
    {
        if (asset.MediaType is not ("image/jpeg" or "image/png" or "image/webp"))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de arquivo não aceito para envio.");
        if (asset.SizeBytes is <= 0 or > MaxUploadBytes)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que o limite de envio.");
        using var stream = asset.OpenRead();
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = stream.Read(chunk, 0, chunk.Length)) > 0)
        {
            buffer.Write(chunk, 0, read);
            if (buffer.Length > MaxUploadBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo maior que o limite de envio.");
        }
        if (buffer.Length == 0) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que o limite de envio.");
        return $"data:{asset.MediaType};base64,{Convert.ToBase64String(buffer.GetBuffer(), 0, (int)buffer.Length)}";
    }

    /// <summary>Nomes com ponto (<c>settings.audio</c>) viram objetos aninhados.</summary>
    private static void SetPath(JsonObject root, string path, JsonNode? value)
    {
        var parts = path.Split('.');
        var node = root;
        for (var i = 0; i < parts.Length - 1; i++)
        {
            if (node[parts[i]] is not JsonObject next) node[parts[i]] = next = new JsonObject();
            node = next;
        }
        node[parts[^1]] = value;
    }

    // ---- consulta ------------------------------------------------------------------------------------------------------

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        var state = await FetchStateAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false);
        return new ProviderJobSnapshot(state.Status, state.Progress, state.Cost, state.SafeErrorCode);
    }

    private sealed record TaskState(AiJobStatus Status, double? Progress, decimal? Cost, string? SafeErrorCode, string? Url);

    /// <summary>Consulta <c>getResponse</c> e traduz: success (com URL), processing ou erro da tarefa.</summary>
    private async Task<TaskState> FetchStateAsync(string taskId, string key, CancellationToken ct)
    {
        RequireTaskId(taskId);
        var response = await PostAsync(new JsonObject { ["taskType"] = "getResponse", ["taskUUID"] = taskId }, key, ct).ConfigureAwait(false);
        using var env = Envelope.Parse(response, ambiguousOnFailure: false);
        if (response.Status != 200) env.Throw(key, ambiguousOnFailure: false);
        // Erros que não são da tarefa (chave, limite, fila cheia, tarefa inexistente) sobem como exceção.
        if (env.Errors.FirstOrDefault(e => e.Code is "invalidApiKey" or "inferenceRateLimitExceeded" or "inferenceRateLimitRequestTooLarge"
                or "serviceOverloaded" or "taskNotFound") is not null)
            env.Throw(key, ambiguousOnFailure: false);

        var rows = new List<JsonElement>();
        if (env.Root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
            foreach (var row in data.EnumerateArray())
                if (row.ValueKind == JsonValueKind.Object && (Text(row, "taskUUID") is not { } id || string.Equals(id, taskId, StringComparison.OrdinalIgnoreCase)))
                    rows.Add(row);

        foreach (var row in rows)
        {
            var url = Text(row, "imageURL") ?? Text(row, "videoURL");
            var status = Text(row, "status") ?? (url is not null ? "success" : null);
            if (status == "success")
            {
                if (url is null) throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem URL de resultado.");
                return new TaskState(AiJobStatus.Completed, 1.0, Cost(row), null, url);
            }
        }
        var failure = env.Errors.FirstOrDefault(e => e.TaskUuid is null || string.Equals(e.TaskUuid, taskId, StringComparison.OrdinalIgnoreCase))
            ?? (rows.Any(r => Text(r, "status") == "error") ? new ApiError("error", null, null, null) : null);
        if (failure is not null)
        {
            var safe = failure.Code is { Length: > 0 and <= 40 } c && c.All(char.IsAsciiLetterOrDigit) ? $"{CloudErrorCodes.GenerationFailed}-{c}" : CloudErrorCodes.GenerationFailed;
            Logger?.LogInformation("Runware: tarefa falhou ({Code}).", safe);
            return new TaskState(AiJobStatus.Failed, null, 0m, safe, null); // falhas não são cobradas (docs de preços)
        }
        foreach (var row in rows)
        {
            if (Text(row, "status") == "processing")
            {
                double? progress = row.TryGetProperty("progress", out var p) && p.ValueKind == JsonValueKind.Number && p.TryGetDouble(out var pct) && pct is >= 0 and <= 100
                    ? pct / 100.0 : null;
                return new TaskState(AiJobStatus.Running, progress, null, null, null);
            }
        }
        throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem estado reconhecível.");
    }

    private static decimal? Cost(JsonElement row) =>
        row.TryGetProperty("cost", out var c) && c.ValueKind == JsonValueKind.Number && c.TryGetDecimal(out var cost) && cost >= 0 ? cost : null;

    // ---- cancelamento --------------------------------------------------------------------------------------------------

    /// <summary>Sem endpoint de cancelamento na documentação: só o acompanhamento é interrompido (<c>Confirmed = false</c>).</summary>
    public override Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    // ---- download ------------------------------------------------------------------------------------------------------

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        var state = await FetchStateAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false);
        if (state.Status == AiJobStatus.Failed) throw new CloudProviderException(state.SafeErrorCode ?? CloudErrorCodes.GenerationFailed, "A geração falhou no provedor.");
        if (state.Status != AiJobStatus.Completed || state.Url is null) throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
        if (!Uri.TryCreate(state.Url, UriKind.Absolute, out var url))
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A URL do resultado é inválida.");
        var extension = Path.GetExtension(url.AbsolutePath).ToLowerInvariant();
        if (!MediaTypes.TryGetValue(extension, out var mediaType)) (extension, mediaType) = (".bin", null);
        Directory.CreateDirectory(destinationDirectory);
        var destination = Path.Combine(destinationDirectory, "runware-" + SafeFileStem(providerTaskId) + extension);
        // Sem credencial: a URL de saída não precisa de chave e a chave só vai ao host fixo da API.
        var size = await CloudHttpClient.DownloadAsync(_handler is null ? null : new NonDisposingHandler(_handler), url, AllowedDownloadHosts, destination, MaxResultBytes, _options, cancellationToken).ConfigureAwait(false);
        return new ProviderResult(destination, mediaType, size);
    }

    private static readonly Dictionary<string, string> MediaTypes = new(StringComparer.Ordinal)
    {
        [".png"] = "image/png", [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".webp"] = "image/webp",
        [".mp4"] = "video/mp4", [".mov"] = "video/quicktime", [".webm"] = "video/webm",
    };

    // ---- respostas -----------------------------------------------------------------------------------------------------

    private sealed record ApiError(string? Code, string? Message, string? TaskUuid, double? RetryAfterSeconds);

    /// <summary>
    /// Envelope da Runware: <c>{data:[...], errors:[...]}</c>. Falhas vêm em <c>errors</c> (com HTTP 200 ou 4xx/5xx), cada uma com
    /// <c>code</c> textual; o código do corpo tem prioridade sobre o status HTTP quando é conhecido.
    /// </summary>
    private sealed class Envelope : IDisposable
    {
        private readonly JsonDocument? _doc;
        private readonly CloudHttpResponse _response;

        private Envelope(JsonDocument? doc, CloudHttpResponse response, List<ApiError> errors)
        {
            _doc = doc;
            _response = response;
            Errors = errors;
        }

        public List<ApiError> Errors { get; }

        public JsonElement Root => _doc?.RootElement ?? default;

        public static Envelope Parse(CloudHttpResponse response, bool ambiguousOnFailure)
        {
            JsonDocument? doc = null;
            try { doc = response.Body.Length > 0 ? JsonDocument.Parse(response.Body) : null; }
            catch (JsonException) { /* tratado abaixo */ }
            if (doc is null || doc.RootElement.ValueKind != JsonValueKind.Object)
            {
                doc?.Dispose();
                // Corpo ilegível com status de erro ainda é um erro por status (Throw); com 200, o esquema é inesperado.
                if (response.Status == 200)
                    throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é um objeto JSON.", ambiguous: ambiguousOnFailure);
                return new Envelope(null, response, []);
            }
            var errors = new List<ApiError>();
            if (doc.RootElement.TryGetProperty("errors", out var array) && array.ValueKind == JsonValueKind.Array)
                foreach (var e in array.EnumerateArray())
                {
                    if (e.ValueKind != JsonValueKind.Object) continue;
                    double? retry = e.TryGetProperty("retryAfter", out var r) && r.ValueKind == JsonValueKind.Number && r.TryGetDouble(out var s) && s >= 0 ? s : null;
                    errors.Add(new ApiError(Text(e, "code"), Text(e, "message"), Text(e, "taskUUID"), retry));
                }
            return new Envelope(doc, response, errors);
        }

        /// <summary>Lança se o status HTTP não é 200 ou há erros; não faz nada quando tudo está bem.</summary>
        public void Throw(string key, bool ambiguousOnFailure)
        {
            var error = Errors.FirstOrDefault();
            if (_response.Status == 200 && error is null) return;
            var effective = StatusForCode(error?.Code) ?? (_response.Status != 200 ? _response.Status : 400);
            var code = CloudErrorCodes.FromStatus(effective);
            var text = $"O provedor respondeu {effective}" + (error?.Message is null ? "." : ": " + CloudRedaction.Snippet(error.Message, 160, key));
            // 5xx/408/timeout do provedor: a tarefa pode ter sido criada. 4xx e 429: definitivamente não processada.
            var ambiguous = ambiguousOnFailure && (effective >= 500 || effective == 408);
            var retryAfter = _response.RetryAfter ?? (error?.RetryAfterSeconds is { } s ? TimeSpan.FromSeconds(Math.Min(s, TimeSpan.FromHours(1).TotalSeconds)) : null);
            throw new CloudProviderException(code, text, ambiguous, retryAfter, effective);
        }

        public void Dispose() => _doc?.Dispose();

        /// <summary>Códigos de erro do corpo documentados e o status equivalente; desconhecidos usam o status HTTP.</summary>
        private static int? StatusForCode(string? code) => code switch
        {
            "invalidApiKey" => 401,
            "inferenceRateLimitExceeded" or "serviceOverloaded" or "providerRateLimitExceeded" => 429,
            "inferenceRateLimitRequestTooLarge" => 413,
            "timeoutProvider" => 504,
            "taskNotFound" => 404,
            _ => null,
        };
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    /// <summary>AIR do modelo: <c>criador:familia@versao</c> (ex.: <c>runware:100@1</c>, <c>alibaba:wan@3.0</c>).</summary>
    [GeneratedRegex(@"^[a-z0-9][a-z0-9._-]{0,39}:[A-Za-z0-9][A-Za-z0-9._-]{0,59}@[A-Za-z0-9][A-Za-z0-9._-]{0,39}$")]
    private static partial Regex AirIdPattern();

    public void Dispose() => _api.Dispose();

    /// <summary>Permite compartilhar um mesmo handler (testes) entre clientes sem que o primeiro Dispose o feche.</summary>
    private sealed class NonDisposingHandler(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        protected override void Dispose(bool disposing) => base.Dispose(false);
    }
}
