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
/// Adaptador da API oficial da Vidu (Shengshu): vídeo (Q4 Preview, Q3, Q2, Q1 e 2.0), imagem (viduq2, viduq1) e áudio (audio1.0), todos
/// em tarefa assíncrona com consulta. FONTES (documentação oficial, consultada em 15/12/2026), sob https://platform.vidu.com/docs/:
/// api-reference/video-models/vidu-q4-preview/image-to-video, vidu-q3/{text-to-video, image-to-video, start-end-to-video, reference-to-video},
/// vidu-q2/* e vidu-q1/*, api-reference/image-generation, api-reference/audio-generation/{text-to-audio, timing-to-audio, text-to-speech,
/// voice-clone}, api-reference/solutions/effects/motion-control, api-reference/task-management/{cancel-task, account-balance},
/// api-reference/other-documentation/error-codes, overview/{model-map, function-list, pricing} e api-reference/updates.
/// Fatos usados: base <c>https://api.vidu.com/ent/v2</c> com <c>Authorization: Token {chave}</c>; criar em <c>/text2video</c>,
/// <c>/img2video</c>, <c>/start-end2video</c>, <c>/reference2video</c> (imagens de referência em <c>images</c>), <c>/reference2image</c>
/// (texto para imagem sem <c>images</c>, referência para imagem com 1 a 7), <c>/text2audio</c> e <c>/timing2audio</c>; as imagens locais vão em
/// Base64 (<c>data:</c>) no array <c>images</c>, com corpo HTTP de até 20 MB; consultar <c>GET /tasks/{id}/creations</c> (created, queueing,
/// processing, success, failed; <c>creations[].url</c> vale 24 horas, igual para vídeo, imagem e áudio); cancelar
/// <c>POST /tasks/{id}/cancel</c> com o id no corpo (resposta <c>{}</c>); saldo <c>GET /credits</c>. Erros de moderação e de crédito
/// (<c>reason</c> AuditSubmitIllegal, TaskPromptPolicyViolation, CreationPolicyViolation, CreditInsufficient) viram códigos seguros.
/// Preço: o catálogo traz a tabela oficial em créditos (1 crédito = US$ 0,005); o Q2 cobra "1º segundo + X por segundo" (métrica
/// <c>-first</c>) e soma 15 créditos com o áudio direto ligado (métrica <c>extra-audio</c>).
/// NÃO IMPLEMENTADO (fora, de propósito): extensão de vídeo (1 a 7 s), ampliação Ultra HD, multiquadros inteligentes e sincronia labial,
/// que aparecem só na lista de funções e na tabela de preços, sem página de API na documentação consultada; sincronia de movimento
/// (<c>/template</c>, motion_control), cuja página trata o vídeo de referência como <c>video_urls</c> sem dizer que aceita Base64 (exigiria
/// URL pública); síntese de fala (<c>/audio-tts</c>), que exige um <c>voice_id</c> da lista de vozes (não consultada) e clonagem de voz; vídeo de
/// referência do viduq2-pro, subjects/voice_id/áudio de referência (<c>sounds</c>, viduq3-mix), modo fora de pico e Q4 Preview por referência
/// (sem página de API).
/// NÃO CONFIRMADO: host das URLs de resultado (aceitos só subdomínios de vidu.com, em HTTPS e sem a chave) e a extensão/tipo do arquivo
/// de imagem e de áudio (sem extensão conhecida, o tipo é deduzido dos primeiros bytes); formato exato do saldo (a documentação mostra
/// <c>remaining_credits</c> e <c>remains</c>; a leitura é tolerante e, sem número reconhecível, o saldo fica desconhecido); parâmetros do
/// <c>start-end2video</c> do Q3 (a página só mostra o caminho e os modelos); o vidu2.0 (só aparece no mapa de modelos, na tabela de preços e
/// numa nota de resolução, sem página: usamos os campos do Q1 e só as combinações 4 s em 360/720/1080p e 8 s em 720p); o corpo de
/// <c>reference2video</c> sem <c>subjects</c> para viduq3-turbo, viduq2 e viduq1 (a página mostra só exemplos de resposta com <c>images</c>); o
/// viduq2-pro-fast em <c>img2video</c> (citado nas novidades e nos preços, ausente da página); <c>timing_prompts</c> como array JSON (a
/// página o tipa como texto, mas a resposta de exemplo traz um array); o número máximo de eventos em <c>timing_prompts</c> (limitado aqui a 20).
/// </summary>
internal sealed partial class ViduProvider : CloudProviderBase, ICloudBalanceProvider, IDisposable
{
    public const string Id = "vidu";
    public const string ApiHost = "api.vidu.com";
    public const string PathPrefix = "/ent/v2/";

    private static readonly HashSet<string> CreatePaths = ["text2video", "img2video", "start-end2video", "reference2video", "reference2image", "text2audio", "timing2audio"];

    public static readonly IReadOnlySet<string> AllowedDownloadHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "*.vidu.com" };

    private const long MaxImageBytes = 10L * 1024 * 1024; // a documentação limita o Base64 decodificado a 10 MB
    private const long MaxBodyBytes = 20L * 1024 * 1024; // a documentação limita o corpo HTTP a 20 MB
    private const long MaxResultBytes = 2048L * 1024 * 1024;
    private const int MaxTimingEvents = 20;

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
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O endpoint do catálogo não corresponde a um serviço da Vidu.");

            CheckInputs(endpoint, request.Inputs);
            var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
            foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
            if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");
            // Regra da documentação: o modo fora de pico não aceita áudio ligado.
            if (request.Parameters.GetValueOrDefault("off_peak") == "true" && request.Parameters.GetValueOrDefault("audio") != "false")
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O modo fora de pico exige o áudio desligado.");
            CheckCombination(endpoint, request.ProviderModelId, values);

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
                    body[p.Name] = p.Name == "timing_prompts" ? TimingPrompts(raw, values.GetValueOrDefault("duration") ?? p.Default) : ProviderJson.Typed(p, raw);
            }
            if (images.Count > 0) body["images"] = images;

            var json = body.ToJsonString();
            if (Encoding.UTF8.GetByteCount(json) > MaxBodyBytes)
                throw new CloudProviderException(CloudErrorCodes.TooLarge, "As imagens passam do limite de 20 MB por pedido da Vidu.");
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _api.SendAsync(HttpMethod.Post, endpoint.Path, null, content, AuthHeaders(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status is >= 400 and < 500 && ReasonCode(Reason(response.Body)) is { } known)
                throw new CloudProviderException(known, known == CloudErrorCodes.Billing ? "A conta da Vidu está sem créditos." : "A Vidu recusou o conteúdo enviado (moderação).", httpStatus: response.Status)
                    .WithProviderMessage("Vidu: " + Reason(response.Body), key); // só o código curto (ex.: CreditInsufficient), nunca o texto livre do corpo
            // 4xx sem mensagem legível: o corpo da Vidu traz só "reason" (ex.: "BadRequest", "InvalidModel"); mostra-o para o usuário saber o motivo.
            if (response.Status is >= 400 and < 500 && ProviderJson.BodyMessage(response.Body) is null && Reason(response.Body) is { Length: > 0 } reason)
                throw ProviderJson.FromStatus(response.Status, response, key, false, reason);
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

    /// <summary>Regras que o catálogo não expressa: combinações de parâmetros e a lista de efeitos sonoros temporizados.</summary>
    private static void CheckCombination(CloudEndpoint endpoint, string model, IReadOnlyDictionary<string, string> values)
    {
        string? Value(string name) => values.TryGetValue(name, out var v) && !string.IsNullOrWhiteSpace(v) ? v : endpoint.Parameters.FirstOrDefault(p => p.Name == name)?.Default;
        // vidu2.0: 4 s em 360p, 720p ou 1080p e 8 s só em 720p (mapa de modelos e tabela de preços).
        if (model == "vidu2.0")
        {
            var seconds = Value("duration");
            if (seconds is not ("4" or "8")) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O Vidu 2.0 gera vídeos de 4 ou 8 segundos.");
            if (seconds == "8" && Value("resolution") != "720p") throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O Vidu 2.0 gera 8 segundos só em 720p.");
        }
    }

    /// <summary>Converte o texto do formulário (lista JSON de eventos) no array <c>timing_prompts</c>, conferindo tempos e tamanhos antes de enviar.</summary>
    private static JsonArray TimingPrompts(string raw, string? durationText)
    {
        var duration = decimal.TryParse(durationText, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : 10m;
        JsonNode? node;
        try { node = JsonNode.Parse(raw); }
        catch (JsonException) { throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "A lista de efeitos sonoros não é um JSON válido."); }
        if (node is not JsonArray list || list.Count is 0 or > MaxTimingEvents)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"Informe de 1 a {MaxTimingEvents} efeitos sonoros.");
        var result = new JsonArray();
        foreach (var item in list)
        {
            if (item is not JsonObject o || !TryNumber(o["from"], out var from) || !TryNumber(o["to"], out var to)
                || o["prompt"] is not JsonValue pv || !pv.TryGetValue<string>(out var text) || string.IsNullOrWhiteSpace(text))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Cada efeito precisa de 'from', 'to' (segundos) e 'prompt'.");
            if (from < 0 || to <= from || to > duration)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Os tempos dos efeitos precisam estar dentro da duração do áudio.");
            if (text.Length > 1500) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "A descrição de um efeito passa de 1500 caracteres.");
            result.Add(new JsonObject { ["from"] = from, ["to"] = to, ["prompt"] = text });
        }
        return result;
    }

    private static bool TryNumber(JsonNode? node, out decimal value)
    {
        value = 0;
        return node is JsonValue v && v.TryGetValue<decimal>(out value);
    }

    /// <summary><c>reason</c> do corpo de erro da Vidu (<c>{"code":400,"reason":"CreditInsufficient",...}</c>).</summary>
    private static string? Reason(byte[] body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            return ProviderJson.Text(doc.RootElement, "reason");
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string? ReasonCode(string? reason) => reason switch
    {
        "CreditInsufficient" => CloudErrorCodes.Billing,
        "AuditSubmitIllegal" or "TaskPromptPolicyViolation" or "CreationPolicyViolation" or "PhotoAuditNotPass" or "AuditFailed" => CloudErrorCodes.Refused,
        _ => null,
    };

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
        var result = await ProviderJson.DownloadAsync(_handler, url, AllowedDownloadHosts, destinationDirectory, "vidu", providerTaskId, _options, MaxResultBytes, cancellationToken).ConfigureAwait(false);
        return WithSniffedType(result);
    }

    /// <summary>Imagem e áudio podem vir sem extensão conhecida: o tipo sai dos primeiros bytes (PNG, JPEG, WEBP, WAV, MP3) e o arquivo ganha a extensão certa.</summary>
    private static ProviderResult WithSniffedType(ProviderResult result)
    {
        if (result.DeclaredMediaType is not null) return result;
        var head = new byte[12];
        int read;
        using (var stream = File.OpenRead(result.LocalPath)) read = stream.Read(head, 0, head.Length);
        (string Extension, string MediaType)? kind = read switch
        {
            >= 8 when head[0] == 0x89 && head[1] == 'P' && head[2] == 'N' && head[3] == 'G' => (".png", "image/png"),
            >= 3 when head[0] == 0xFF && head[1] == 0xD8 && head[2] == 0xFF => (".jpg", "image/jpeg"),
            >= 12 when head[0] == 'R' && head[1] == 'I' && head[2] == 'F' && head[3] == 'F' && head[8] == 'W' && head[9] == 'E' && head[10] == 'B' && head[11] == 'P' => (".webp", "image/webp"),
            >= 12 when head[0] == 'R' && head[1] == 'I' && head[2] == 'F' && head[3] == 'F' && head[8] == 'W' && head[9] == 'A' && head[10] == 'V' && head[11] == 'E' => (".wav", "audio/wav"),
            >= 3 when (head[0] == 'I' && head[1] == 'D' && head[2] == '3') || (head[0] == 0xFF && (head[1] & 0xE0) == 0xE0) => (".mp3", "audio/mpeg"),
            _ => null,
        };
        if (kind is not { } k) return result;
        var target = Path.ChangeExtension(result.LocalPath, k.Extension);
        File.Move(result.LocalPath, target, overwrite: true);
        return result with { LocalPath = target, DeclaredMediaType = k.MediaType };
    }

    private static bool TaskIdOk(string id) => id.Length <= 64 && TaskIdRegex().IsMatch(id);

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$")]
    private static partial Regex TaskIdRegex();

    [GeneratedRegex(@"^(viduq[0-9][a-z0-9-]{0,40}|vidu2\.0|audio1\.0)$")]
    private static partial Regex ModelPattern();

    [GeneratedRegex(@"^[a-z]{1,24}$")]
    private static partial Regex StatePattern();

    [GeneratedRegex(@"^[A-Za-z0-9._-]{1,64}$")]
    private static partial Regex FailCodePattern();

    public void Dispose() => _api.Dispose();
}
