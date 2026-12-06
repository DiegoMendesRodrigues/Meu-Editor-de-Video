// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

/// <summary>
/// Adaptador de linguagem da API da Anthropic (Claude), operação síncrona <c>POST /v1/messages</c>. FONTES (documentação
/// oficial, consultada em 05/12/2026): https://platform.claude.com/docs/en/api/overview (host api.anthropic.com, cabeçalhos),
/// .../api/messages, .../api/errors (tipos de erro, <c>retry-after</c>, <c>request-id</c>), .../api/models/list,
/// .../about-claude/pricing (preços por milhão de tokens), https://www.anthropic.com/legal/commercial-terms (sem treinamento
/// com conteúdo do cliente) e https://privacy.claude.com/en/articles/7996866 (a API apaga entradas e saídas em até 30 dias).
/// Autenticação: <c>Authorization: Bearer</c> com a chave de API (a documentação trata <c>x-api-key</c> como alternativa
/// legada); <c>anthropic-version</c> usa o valor dos exemplos oficiais. NÃO foi validado com chave real nesta fase.
/// Sem idempotência e sem cancelamento de requisição não-streaming na documentação lida: o cancelamento devolve "não
/// confirmado" e um timeout após o envio é ambíguo. Como o contrato do Core é de jobs, o resultado do envio síncrono fica em
/// memória (id da mensagem como id da tarefa) até o <see cref="DownloadResultAsync"/> gravá-lo em arquivo de texto.
/// </summary>
internal sealed class AnthropicProvider : CloudProviderBase, IDisposable
{
    public const string Id = "anthropic";
    public const string ApiHost = "api.anthropic.com";

    /// <summary>Valor do cabeçalho <c>anthropic-version</c> dos exemplos oficiais de 05/12/2026.</summary>
    public const string ApiVersion = "2026-10-21";

    private const int MaxStoredResults = 64;

    private sealed record StoredResult(string Text, bool Refused);

    private readonly CloudHttpClient _api;
    private readonly ConcurrentDictionary<string, StoredResult> _results = new(StringComparer.Ordinal);

    public AnthropicProvider(ISecretStore? secrets, HttpMessageHandler? handler = null, CloudHttpOptions? options = null,
        ILogger? logger = null, Func<DateTimeOffset>? clock = null)
        : base(secrets, logger, clock)
    {
        _api = new CloudHttpClient(ApiHost, options ?? new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(180), MaxResponseBytes = 8 * 1024 * 1024 }, handler, logger);
    }

    public override string ProviderId => Id;
    public override string Host => ApiHost;

    private static Dictionary<string, string> Headers(string key) => new()
    {
        ["Authorization"] = "Bearer " + key,
        ["anthropic-version"] = ApiVersion,
    };

    public override async Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var key = RequireKey();
            var response = await _api.SendAsync(HttpMethod.Get, "/v1/models", "limit=1", null, Headers(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status != 200) throw FromResponse(response, key, ambiguousOnFailure: false);
            using var doc = ParseJson(response, ambiguous: false);
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A lista de modelos veio em formato inesperado.");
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
            if (!request.Parameters.TryGetValue("prompt", out var prompt) || string.IsNullOrWhiteSpace(prompt))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O prompt é obrigatório.");
            var maxTokens = 1024;
            if (request.Parameters.TryGetValue("max_tokens", out var raw) && !string.IsNullOrWhiteSpace(raw)
                && (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out maxTokens) || maxTokens is < 1 or > 8192))
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "max_tokens fora do intervalo permitido.");

            var body = new JsonObject
            {
                ["model"] = request.ProviderModelId,
                ["max_tokens"] = maxTokens,
                ["messages"] = new JsonArray(new JsonObject { ["role"] = "user", ["content"] = prompt }),
            };
            if (request.Parameters.TryGetValue("system", out var system) && !string.IsNullOrWhiteSpace(system)) body["system"] = system;

            using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
            var response = await _api.SendAsync(HttpMethod.Post, "/v1/messages", null, content, Headers(key), key, cancellationToken).ConfigureAwait(false);
            if (response.Status != 200) throw FromResponse(response, key, ambiguousOnFailure: true);

            using var doc = ParseJson(response, ambiguous: true);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || Str(root, "type") != "message" || !root.TryGetProperty("content", out var blocks) || blocks.ValueKind != JsonValueKind.Array)
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não é uma mensagem do Claude.", ambiguous: true);
            var text = new StringBuilder();
            foreach (var b in blocks.EnumerateArray())
                if (Str(b, "type") == "text" && Str(b, "text") is { } t) text.Append(t);
            var refused = Str(root, "stop_reason") == "refusal";
            if (text.Length == 0 && !refused)
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta veio sem texto.", ambiguous: true);

            var id = Str(root, "id");
            var taskId = id is { Length: > 0 and <= 128 } && id.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.') ? id : "msg_" + Guid.NewGuid().ToString("N");
            if (_results.Count >= MaxStoredResults) _results.Clear();
            _results[taskId] = new StoredResult(text.ToString(), refused);
            return new ProviderSubmitResult(true, taskId);
        }
        catch (CloudProviderException ex)
        {
            return RejectOrThrow(ex);
        }
    }

    public override Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken)
    {
        RequireTaskId(providerTaskId);
        if (!_results.TryGetValue(providerTaskId, out var stored))
            throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado (envio síncrono não sobrevive a reinício).");
        return Task.FromResult(stored.Refused
            ? new ProviderJobSnapshot(AiJobStatus.Failed, null, null, CloudErrorCodes.Refused)
            : new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, null, null));
    }

    /// <summary>Requisição síncrona não tem cancelamento na documentação: nada a confirmar.</summary>
    public override Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) =>
        Task.FromResult(new ProviderCancelResult(false));

    public override async Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken)
    {
        RequireTaskId(providerTaskId);
        if (!_results.TryGetValue(providerTaskId, out var stored))
            throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado.");
        if (stored.Refused) throw new CloudProviderException(CloudErrorCodes.Refused, "O modelo recusou a solicitação.");
        Directory.CreateDirectory(destinationDirectory);
        var path = Path.Combine(destinationDirectory, "claude-" + SafeFileStem(providerTaskId) + ".txt");
        var bytes = new UTF8Encoding(false).GetBytes(stored.Text);
        await File.WriteAllBytesAsync(path, bytes, cancellationToken).ConfigureAwait(false);
        _results.TryRemove(providerTaskId, out _);
        return new ProviderResult(path, "text/plain; charset=utf-8", bytes.Length);
    }

    private static JsonDocument ParseJson(CloudHttpResponse response, bool ambiguous)
    {
        try { return JsonDocument.Parse(response.Body); }
        catch (JsonException) { throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é JSON.", ambiguous); }
    }

    /// <summary>Erro da API: <c>{"type":"error","error":{"type","message"}}</c>. O texto do provedor só entra, redigido, na mensagem para log.</summary>
    private static CloudProviderException FromResponse(CloudHttpResponse response, string key, bool ambiguousOnFailure)
    {
        string? type = null, message = null;
        try
        {
            using var doc = JsonDocument.Parse(response.Body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
                (type, message) = (Str(error, "type"), Str(error, "message"));
        }
        catch (JsonException)
        {
            // corpo sem o formato de erro: só o status vale
        }
        var code = CloudErrorCodes.FromStatus(response.Status);
        var text = $"A API respondeu {response.Status}" + (type is null ? "" : $" ({CloudRedaction.Snippet(type, 40, key)})")
            + (message is null ? "." : ": " + CloudRedaction.Snippet(message, 160, key));
        var ambiguous = ambiguousOnFailure && (response.Status >= 500 || response.Status == 408);
        return new CloudProviderException(code, text, ambiguous, response.RetryAfter, response.Status).WithProviderMessage(message, key);
    }

    private static string? Str(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    public void Dispose() => _api.Dispose();
}
