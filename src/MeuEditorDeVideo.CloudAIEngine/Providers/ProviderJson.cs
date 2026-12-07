// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

/// <summary>Peças comuns dos adaptadores de respostas JSON (Magnific, Higgsfield, HeyGen): leitura segura, erros e download.</summary>
internal static class ProviderJson
{
    /// <summary>Permite compartilhar um mesmo handler (testes) entre clientes sem que o primeiro Dispose o feche.</summary>
    internal sealed class SharedHandler(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        protected override void Dispose(bool disposing) => base.Dispose(false);
    }

    /// <summary>Qualquer 2xx com um objeto JSON; os demais status viram erro (texto do provedor só redigido e curto).</summary>
    public static JsonDocument Parse(CloudHttpResponse response, string key, bool ambiguousOnFailure, Func<int, string?>? codeOverride = null)
    {
        if (response.Status is < 200 or >= 300) throw FromStatus(response.Status, response, key, ambiguousOnFailure, BodyMessage(response.Body), codeOverride);
        JsonDocument doc;
        try { doc = JsonDocument.Parse(response.Body); }
        catch (JsonException) { throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é JSON.", ambiguous: ambiguousOnFailure); }
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            doc.Dispose();
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "Resposta do provedor não é um objeto JSON.", ambiguous: ambiguousOnFailure);
        }
        return doc;
    }

    public static CloudProviderException FromStatus(int status, CloudHttpResponse response, string key, bool ambiguousOnFailure, string? message, Func<int, string?>? codeOverride = null)
    {
        var code = codeOverride?.Invoke(status) ?? CloudErrorCodes.FromStatus(status);
        var text = $"O provedor respondeu {status}" + (message is null ? "." : ": " + CloudRedaction.Snippet(message, 160, key));
        // 5xx/408: a tarefa pode ter sido criada e cobrada. 4xx (e 429): rejeitada antes de criar.
        var ambiguous = ambiguousOnFailure && (status >= 500 || status == 408);
        return new CloudProviderException(code, text, ambiguous, response.RetryAfter, status).WithProviderMessage(message, key);
    }

    /// <summary>Mensagem de erro do corpo: <c>message</c>, <c>detail</c> ou <c>error</c> (texto ou objeto com <c>message</c>).</summary>
    public static string? BodyMessage(byte[] body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return null;
            foreach (var name in new[] { "message", "detail", "error" })
            {
                if (!root.TryGetProperty(name, out var v)) continue;
                if (v.ValueKind == JsonValueKind.String) return v.GetString();
                if (v.ValueKind == JsonValueKind.Object && Text(v, "message") is { } m) return m;
            }
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    /// <summary>Valor do formulário no tipo declarado pelo catálogo (inteiro, número, booleano ou texto).</summary>
    public static JsonNode Typed(CloudEndpointParameter p, string raw, bool numericChoice = false) => p.Type switch
    {
        CloudParameterType.Integer => JsonValue.Create(long.Parse(raw, CultureInfo.InvariantCulture)),
        CloudParameterType.Number => JsonValue.Create(decimal.Parse(raw, NumberStyles.Number, CultureInfo.InvariantCulture)),
        CloudParameterType.Boolean => JsonValue.Create(raw == "true"),
        CloudParameterType.Choice when numericChoice && long.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var n) => JsonValue.Create(n),
        _ => JsonValue.Create(raw),
    };

    public static readonly Dictionary<string, string> MediaTypes = new(StringComparer.Ordinal)
    {
        [".png"] = "image/png", [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".webp"] = "image/webp", [".gif"] = "image/gif",
        [".mp4"] = "video/mp4", [".mov"] = "video/quicktime", [".webm"] = "video/webm", [".mp3"] = "audio/mpeg", [".wav"] = "audio/wav",
    };

    /// <summary>Baixa o resultado (HTTPS, só hosts da lista fixa, sem credencial) e devolve o arquivo com o tipo deduzido da extensão.</summary>
    public static async Task<ProviderResult> DownloadAsync(HttpMessageHandler? handler, Uri url, IReadOnlySet<string> hosts, string directory,
        string prefix, string taskId, CloudHttpOptions options, long maxBytes, CancellationToken ct)
    {
        var extension = Path.GetExtension(url.AbsolutePath).ToLowerInvariant();
        string? mediaType = null;
        if (!MediaTypes.TryGetValue(extension, out mediaType)) extension = ".bin";
        Directory.CreateDirectory(directory);
        var destination = Path.Combine(directory, prefix + "-" + SafeStem(taskId) + extension);
        try
        {
            var size = await CloudHttpClient.DownloadAsync(handler is null ? null : new SharedHandler(handler), url, hosts, destination, maxBytes, options, ct).ConfigureAwait(false);
            return new ProviderResult(destination, mediaType, size);
        }
        catch (CloudProviderException ex) when (ex.Code == CloudErrorCodes.HostNotAllowed)
        {
            ex.WithProviderMessage(url.Host); // só o nome do host (não é segredo): mostra qual foi recusado
            throw;
        }
    }

    private static string SafeStem(string id) => string.Concat(id.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' ? c : '_'));
}
