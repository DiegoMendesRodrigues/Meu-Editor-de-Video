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
/// Adaptador do Magnific (antes Freepik API; imagem, tarefa assíncrona). FONTES (documentação oficial, consultada em 07/12/2026):
/// https://docs.magnific.com/authentication, /ratelimits, /webhooks, /pricing, /llms.txt (índice) e as páginas
/// /api-reference/image-upscaler-creative/{post-image-upscaler,get-image-upscaler} e /api-reference/mystic/{post-mystic,get-mystic-task}
/// (as páginas de erros citadas antes não constam do índice). Fatos usados: API v1 em <c>api.magnific.com</c> com o
/// cabeçalho <c>x-magnific-api-key</c>; criar <c>POST /v1/ai/image-upscaler</c> (Upscaler Criativo) ou <c>POST /v1/ai/mystic</c> com
/// JSON → <c>{data:{task_id, status, generated:[]}}</c>; consultar <c>GET {caminho}/{task_id}</c> (status CREATED, IN_PROGRESS,
/// COMPLETED, FAILED; URLs em <c>data.generated[]</c>). A imagem do upscaler vai em base64 no campo <c>image</c>.
/// Em 12/12/2026 entraram, com corpo e consulta conferidos na documentação, efeitos sonoros (<c>/v1/ai/sound-effects</c>), música
/// (<c>/v1/ai/music-generation/lyria-3</c>), isolamento de áudio (<c>/v1/ai/audio-isolation</c>, áudio em base64) e Kling 2.6 Pro
/// (<c>/v1/ai/image-to-video/kling-v2-6-pro</c>, consulta em <c>.../kling-v2-6/{task_id}</c>, sem o "-pro"). A documentação descreve a saída
/// de todas como "imagem" (texto copiado) e não nomeia o host dos arquivos: o tipo vem da extensão da URL e o host continua restrito.
/// NÃO USADOS: <c>webhook_url</c> (enviaria dados a outro destino), referências de estrutura e estilo do Mystic, <c>styling</c>, remoção
/// de fundo (URL pública, resposta síncrona), Relight, Style Transfer, Precision, Expand, vídeo e demais modelos de imagem (corpos ou
/// caminhos de consulta não confirmados na leitura). INCERTO, a confirmar com uma conta real: não há cancelamento nem endpoint de saldo
/// na v1; o teste de conexão usa a listagem de tarefas do Upscaler (<c>GET /v1/ai/image-upscaler</c>, documentada; qualquer 2xx
/// vale, sem ler o corpo); o único host de resultado visto nos exemplos é <c>ai-statics.freepik.com</c> (a documentação diz que é só um
/// valor de exemplo e não informa host fixo nem validade das URLs: o download é imediato); o limite de 10 MB da imagem de entrada é do
/// adaptador, e o limite documentado de 25,3 milhões de pixels no resultado é conferido antes do envio (PNG e JPEG); a documentação não informa retenção nem uso dos dados
/// para treino. O Mystic com o modelo <c>fluid</c> só aceita cinco proporções (<see cref="FluidAspectRatios"/>).
/// </summary>
internal sealed partial class MagnificProvider : CloudProviderBase, IDisposable
{
    public const string Id = "magnific";
    public const string ApiHost = "api.magnific.com";

    /// <summary>Caminho de criação → tipo de tarefa (o caminho de consulta é o mesmo, mais <c>/{task_id}</c>).</summary>
    private static readonly Dictionary<string, string> Kinds = new(StringComparer.Ordinal)
    {
        ["/v1/ai/image-upscaler"] = "upscaler",
        ["/v1/ai/mystic"] = "mystic",
        ["/v1/ai/sound-effects"] = "sfx",
        ["/v1/ai/music-generation/lyria-3"] = "lyria",
        ["/v1/ai/audio-isolation"] = "isolation",
        ["/v1/ai/image-to-video/kling-v2-6-pro"] = "kling",
    };

    /// <summary>Tipos cujo caminho de consulta não é o de criação: o Kling 2.6 Pro cria em <c>kling-v2-6-pro</c> e consulta em <c>kling-v2-6</c>.</summary>
    private static readonly Dictionary<string, string> StatusPaths = new(StringComparer.Ordinal)
    {
        ["kling"] = "/v1/ai/image-to-video/kling-v2-6",
    };

    /// <summary>Tipos de áudio aceitos no isolamento (base64 no JSON); o limite de tamanho é o do adaptador.</summary>
    private static readonly HashSet<string> AudioTypes = new(StringComparer.Ordinal) { "audio/mpeg", "audio/wav", "audio/flac", "audio/ogg", "audio/mp4" };

    /// <summary>Únicos campos de corpo que o adaptador envia (nada de webhook, referências nem estilos).</summary>
    private static readonly HashSet<string> AllowedFields = new(StringComparer.Ordinal)
    {
        "image", "scale_factor", "optimized_for", "prompt", "creativity", "hdr", "resemblance", "fractality", "engine",
        "resolution", "aspect_ratio", "model", "creative_detailing",
        "text", "duration_seconds", "loop", "prompt_influence",
        "description", "audio", "reranking_candidates", "predict_spans",
        "duration", "negative_prompt", "cfg_scale", "generate_audio",
    };

    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "ai-statics.freepik.com",
        // A documentação não nomeia o host dos arquivos de áudio e vídeo (só o de exemplo das imagens): os domínios da própria Magnific
        // e da Freepik valem até um teste com chave real mostrar o host exato.
        "*.magnific.com",
        "*.freepik.com",
    };

    /// <summary>Proporções que o modelo <c>fluid</c> do Mystic aceita (documentação do POST /v1/ai/mystic).</summary>
    private static readonly HashSet<string> FluidAspectRatios = new(StringComparer.Ordinal)
    {
        "square_1_1", "social_story_9_16", "widescreen_16_9", "traditional_3_4", "classic_4_3",
    };

    /// <summary>Limite documentado do Upscaler Criativo: 25,3 milhões de pixels no resultado.</summary>
    private const long MaxOutputPixels = 25_300_000;

    private const long MaxUploadBytes = 10L * 1024 * 1024;
    private const long MaxResultBytes = 512L * 1024 * 1024;

    private readonly CloudHttpClient _api;
    private readonly HttpMessageHandler? _handler;
    private readonly CloudHttpOptions _options;
    private readonly ICloudCatalogService? _catalog;

    public MagnificProvider(ISecretStore? secrets, ICloudCatalogService? catalog, HttpMessageHandler? handler = null,
        CloudHttpOptions? options = null, ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _catalog = catalog;
        _handler = handler;
        _options = options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(120) };
        _api = new CloudHttpClient(ApiHost, _options, handler is null ? null : new ProviderJson.SharedHandler(handler), logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    private static Dictionary<string, string> AuthHeaders(string key) => new() { ["x-magnific-api-key"] = key };

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, "/v1/ai/image-upscaler", null, null, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status is < 200 or >= 300) throw ProviderJson.FromStatus(response.Status, response, key, false, ProviderJson.BodyMessage(response.Body));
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
            var endpoint = _catalog?.Current.Endpoints.FirstOrDefault(e => e.Id == request.EndpointId && e.ProviderId == Id)
                ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint desconhecido no catálogo.");
            if (endpoint.HttpMethod != "POST" || !Kinds.TryGetValue(endpoint.Path, out var kind))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não é uma operação conhecida do Magnific.");
            if (endpoint.Parameters.Any(p => !AllowedFields.Contains(p.Name)))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint declara um campo que o adaptador não envia.");

            CheckInputs(endpoint, request.Inputs);
            var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
            foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
            if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

            if (kind == "mystic" && request.Parameters.GetValueOrDefault("model") == "fluid"
                && request.Parameters.GetValueOrDefault("aspect_ratio") is { Length: > 0 } ratio && !FluidAspectRatios.Contains(ratio))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O modelo fluid só aceita as proporções 1:1, 9:16, 16:9, 3:4 e 4:3.");

            var body = new JsonObject();
            foreach (var p in endpoint.Parameters)
            {
                if (p.Type == CloudParameterType.Asset)
                {
                    var asset = request.Inputs.FirstOrDefault(i => i.ParameterName == p.Name);
                    if (asset is not null) body[p.Name] = await EncodeAsync(asset, kind, kind == "upscaler" ? ScaleOf(request.Parameters) : 1, cancellationToken).ConfigureAwait(false);
                }
                else if (request.Parameters.TryGetValue(p.Name, out var raw) && !string.IsNullOrWhiteSpace(raw))
                    body[p.Name] = ProviderJson.Typed(p, raw);
            }

            using var content = new StringContent(body.ToJsonString(), System.Text.Encoding.UTF8, "application/json");
            var response = await _api.SendAsync(HttpMethod.Post, endpoint.Path, null, content, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            using var doc = ProviderJson.Parse(response, key, ambiguousOnFailure: true);
            var data = Record(doc.RootElement);
            if (ProviderJson.Text(data, "task_id") is not { Length: > 0 } id || !UuidLike().IsMatch(id))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta de criação não trouxe um task_id utilizável.", ambiguous: true);
            return new ProviderSubmitResult(true, kind + "~" + id);
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    /// <summary>Fator de ampliação do pedido (<c>2x</c>, <c>4x</c>, <c>8x</c> ou <c>16x</c>; padrão 2x da documentação).</summary>
    private static int ScaleOf(IReadOnlyDictionary<string, string> parameters) =>
        parameters.TryGetValue("scale_factor", out var s) && s.EndsWith('x') && int.TryParse(s.AsSpan(0, s.Length - 1), out var n) && n is > 0 and <= 16 ? n : 2;

    /// <summary>
    /// Lê a largura e a altura do cabeçalho de um PNG ou JPEG (sem decodificar a imagem). Devolve falso quando o formato não é reconhecido:
    /// nesse caso o limite de pixels não é conferido aqui e fica por conta do provedor.
    /// </summary>
    internal static bool TryReadSize(ReadOnlySpan<byte> data, out int width, out int height)
    {
        width = height = 0;
        if (data.Length >= 24 && data[0] == 0x89 && data[1] == 'P' && data[2] == 'N' && data[3] == 'G' && data[12] == 'I' && data[13] == 'H' && data[14] == 'D' && data[15] == 'R')
        {
            width = (data[16] << 24) | (data[17] << 16) | (data[18] << 8) | data[19];
            height = (data[20] << 24) | (data[21] << 16) | (data[22] << 8) | data[23];
            return width > 0 && height > 0;
        }
        if (data.Length < 4 || data[0] != 0xFF || data[1] != 0xD8) return false;
        for (var i = 2; i + 9 < data.Length;)
        {
            if (data[i] != 0xFF) { i++; continue; }
            var marker = data[i + 1];
            if (marker == 0xFF) { i++; continue; }
            if (marker is 0xD8 or 0x01 or (>= 0xD0 and <= 0xD7)) { i += 2; continue; }
            var length = (data[i + 2] << 8) | data[i + 3];
            if (marker is >= 0xC0 and <= 0xCF and not (0xC4 or 0xC8 or 0xCC))
            {
                height = (data[i + 5] << 8) | data[i + 6];
                width = (data[i + 7] << 8) | data[i + 8];
                return width > 0 && height > 0;
            }
            if (length < 2) return false;
            i += 2 + length;
        }
        return false;
    }

    private static async Task<JsonNode> EncodeAsync(AiInputAsset asset, string kind, int scale, CancellationToken ct)
    {
        var accepted = kind == "isolation" ? AudioTypes.Contains(asset.MediaType) : asset.MediaType is "image/jpeg" or "image/png";
        if (!accepted)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tipo de arquivo não aceito para envio.");
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > MaxUploadBytes)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo vazio ou maior que o limite de envio.");
        await using var stream = asset.OpenRead();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory, ct).ConfigureAwait(false);
        if (memory.Length > MaxUploadBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Arquivo maior que o limite de envio.");
        // limite documentado: o resultado não pode passar de 25,3 milhões de pixels (recusar antes evita pagar por uma tarefa que falha)
        if (scale > 1 && TryReadSize(memory.GetBuffer().AsSpan(0, (int)memory.Length), out var w, out var h) && (long)w * h * scale * scale > MaxOutputPixels)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"A imagem ampliada {scale}x teria {(long)w * h * scale * scale / 1_000_000.0:0.#} milhões de pixels; o limite do Magnific é 25,3 milhões. Use uma imagem menor ou um fator menor.");
        return Convert.ToBase64String(memory.GetBuffer(), 0, (int)memory.Length);
    }

    public override async Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        using var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false);
        var status = ProviderJson.Text(Record(doc.RootElement), "status")!;
        return status switch
        {
            "CREATED" => new ProviderJobSnapshot(AiJobStatus.Queued, null, null, null),
            "COMPLETED" => new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null),
            "FAILED" => new ProviderJobSnapshot(AiJobStatus.Failed, null, null, CloudErrorCodes.GenerationFailed),
            _ => new ProviderJobSnapshot(AiJobStatus.Running, null, null, null), // IN_PROGRESS e qualquer outro: continuar consultando
        };
    }

    private async Task<JsonDocument> FetchAsync(string taskId, string key, CancellationToken ct)
    {
        var (path, id) = Split(taskId);
        var response = await _api.SendAsync(HttpMethod.Get, path + "/" + Uri.EscapeDataString(id), null, null, AuthHeaders(key), key, ct).ConfigureAwait(false);
        var doc = ProviderJson.Parse(response, key, false);
        var status = ProviderJson.Text(Record(doc.RootElement), "status");
        if (status is null || !StatusPattern().IsMatch(status))
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A consulta da tarefa veio sem um status utilizável.");
        }
        return doc;
    }

    /// <summary>O id da tarefa guarda o tipo e o <c>task_id</c> do provedor (<c>upscaler~uuid</c>), porque o caminho de consulta depende do tipo.</summary>
    private static (string Path, string Id) Split(string providerTaskId)
    {
        var parts = providerTaskId.Split('~');
        if (parts.Length != 2 || !UuidLike().IsMatch(parts[1]) || Kinds.FirstOrDefault(k => k.Value == parts[0]).Key is not { } path)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Identificador de tarefa inválido.");
        return (StatusPaths.GetValueOrDefault(parts[0], path), parts[1]);
    }

    private static JsonElement Record(JsonElement root) =>
        root.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Object ? d : root;

    /// <summary>A API v1 não documenta cancelamento: só o acompanhamento é interrompido.</summary>
    public override Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        var key = RequireKey();
        Uri url;
        using (var doc = await FetchAsync(providerTaskId, key, cancellationToken).ConfigureAwait(false))
        {
            var record = Record(doc.RootElement);
            if (ProviderJson.Text(record, "status") != "COMPLETED") throw new CloudProviderException(CloudErrorCodes.NotReady, "A geração ainda não foi concluída no provedor.");
            url = record.TryGetProperty("generated", out var g) && g.ValueKind == JsonValueKind.Array
                ? g.EnumerateArray().Where(o => o.ValueKind == JsonValueKind.String).Select(o => Uri.TryCreate(o.GetString(), UriKind.Absolute, out var u) ? u : null).FirstOrDefault(u => u is not null)
                    ?? throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem resultado utilizável.")
                : throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Tarefa concluída sem resultado utilizável.");
        }
        // Sem credencial: a chave só vai ao host fixo da API. Só a primeira saída é baixada.
        return await ProviderJson.DownloadAsync(_handler, url, AllowedDownloadHosts, destinationDirectory, "magnific", providerTaskId, _options, MaxResultBytes, cancellationToken).ConfigureAwait(false);
    }

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9-]{7,63}$")]
    private static partial Regex UuidLike();

    [GeneratedRegex(@"^[A-Z_]{1,32}$")]
    private static partial Regex StatusPattern();

    public void Dispose() => _api.Dispose();
}
