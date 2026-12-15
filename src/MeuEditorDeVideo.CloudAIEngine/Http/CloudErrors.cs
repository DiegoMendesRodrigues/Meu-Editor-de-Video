// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.RegularExpressions;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.CloudAIEngine.Http;

/// <summary>Códigos de erro seguros (sem segredos nem conteúdo do usuário) que saem do motor de nuvem.</summary>
internal static class CloudErrorCodes
{
    public const string BadRequest = "bad-request";
    public const string Unauthorized = "unauthorized";
    public const string Billing = "billing";

    /// <summary>O modelo existe, mas a conta do usuário ainda não o ativou no provedor (ex.: BytePlus ModelNotOpen).</summary>
    public const string ModelNotActivated = "model-not-activated";
    public const string Forbidden = "forbidden";
    public const string NotFound = "not-found";
    public const string Conflict = "conflict";
    public const string TooLarge = "request-too-large";
    public const string Validation = "validation";
    public const string RateLimited = "rate-limited";
    public const string Maintenance = "maintenance";
    public const string Timeout = "timeout";
    public const string ServerError = "server-error";
    public const string Overloaded = "overloaded";
    public const string Network = "network-error";
    public const string RedirectRefused = "redirect-refused";
    public const string ResponseTooLarge = "response-too-large";
    public const string UnexpectedSchema = "unexpected-schema";
    public const string NoCredential = "no-credential";
    public const string HostNotAllowed = "host-not-allowed";
    public const string InvalidPath = "invalid-path";
    public const string PartialDownload = "partial-download";
    public const string InvalidParameters = "invalid-parameters";
    public const string GenerationFailed = "generation-failed";
    public const string Refused = "refused-by-model";
    public const string NotReady = "result-not-ready";

    /// <summary>Código de erro de um status HTTP (ou do código no corpo, quando o provedor responde 200 com erro dentro).</summary>
    public static string FromStatus(int status) => status switch
    {
        400 => BadRequest,
        401 => Unauthorized,
        402 => Billing,
        403 => Forbidden,
        404 => NotFound,
        408 or 504 => Timeout,
        409 => Conflict,
        413 => TooLarge,
        422 => Validation,
        429 => RateLimited,
        455 => Maintenance,
        529 => Overloaded,
        >= 500 => ServerError,
        _ => $"http-{status}",
    };

    /// <summary>Vale tentar de novo mais tarde (com espera)?</summary>
    public static bool IsRetryable(int status) => status is 408 or 409 or 429 or 455 or >= 500;
}

/// <summary>
/// Falha de uma chamada ao provedor. <see cref="Ambiguous"/> = a requisição pode ter chegado ao provedor (timeout, queda de
/// conexão, 5xx): o chamador deve consultar antes de reenviar, para não duplicar cobrança. Só tem código e mensagem já redigidos.
/// </summary>
internal sealed class CloudProviderException : CloudCallFailedException
{
    public CloudProviderException(string code, string message, bool ambiguous = false, TimeSpan? retryAfter = null, int? httpStatus = null, Exception? inner = null)
        : base(code, message, ambiguous, retryAfter,
            httpStatus is { } s ? CloudErrorCodes.IsRetryable(s) : code is CloudErrorCodes.Timeout or CloudErrorCodes.Network, inner)
    {
        HttpStatus = httpStatus;
    }

    public int? HttpStatus { get; }

    /// <summary>Anexa o motivo informado pelo provedor, redigido (sem a chave) e curto.</summary>
    public CloudProviderException WithProviderMessage(string? message, string? secret = null)
    {
        ProviderMessage = string.IsNullOrWhiteSpace(message) ? null : CloudRedaction.Snippet(message, 160, secret);
        return this;
    }
}

/// <summary>Redação de segredos para logs e mensagens: a chave de API nunca aparece em texto.</summary>
internal static partial class CloudRedaction
{
    public const string Mask = "***";

    private static readonly HashSet<string> SensitiveHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Authorization", "x-api-key", "api-key", "Proxy-Authorization", "Cookie", "Set-Cookie", "x-goog-api-key",
    };

    public static bool IsSensitiveHeader(string name) => SensitiveHeaders.Contains(name);

    /// <summary>Texto de um cabeçalho para log: valores sensíveis viram <see cref="Mask"/>.</summary>
    public static string HeaderForLog(string name, string value) => IsSensitiveHeader(name) ? $"{name}: {Mask}" : $"{name}: {value}";

    /// <summary>Remove tokens Bearer, pares chave/valor de credenciais, chaves no formato sk-... e os segredos informados.</summary>
    public static string Redact(string? text, params string?[] secrets)
    {
        if (string.IsNullOrEmpty(text)) return "";
        var result = text;
        foreach (var s in secrets)
            if (!string.IsNullOrEmpty(s) && s.Length >= 4) result = result.Replace(s, Mask, StringComparison.Ordinal);
        result = BearerPattern().Replace(result, "Bearer " + Mask);
        result = KeyValuePattern().Replace(result, m => m.Groups[1].Value + Mask);
        result = SkPattern().Replace(result, Mask);
        return result;
    }

    /// <summary>Redige e limita o tamanho (mensagens de erro do provedor entram só em logs, nunca na interface).</summary>
    public static string Snippet(string? text, int max = 200, params string?[] secrets)
    {
        var redacted = Redact(text, secrets).ReplaceLineEndings(" ");
        return redacted.Length <= max ? redacted : redacted[..max] + "…";
    }

    [GeneratedRegex(@"Bearer\s+[A-Za-z0-9._~+/=-]+", RegexOptions.IgnoreCase)]
    private static partial Regex BearerPattern();

    [GeneratedRegex("""((?:x-api-key|api[-_]?key|authorization|access[-_]?token|secret|password)["']?\s*[:=]\s*["']?)[^\s"',;}]+""", RegexOptions.IgnoreCase)]
    private static partial Regex KeyValuePattern();

    [GeneratedRegex(@"\bsk-[A-Za-z0-9_-]{8,}")]
    private static partial Regex SkPattern();
}
