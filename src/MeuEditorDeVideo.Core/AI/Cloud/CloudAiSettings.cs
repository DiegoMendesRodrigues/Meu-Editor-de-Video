// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.RegularExpressions;

namespace MeuEditorDeVideo.Core.AI.Cloud;

/// <summary>
/// Preferências NÃO secretas da IA na nuvem (guardadas em <c>settings.json</c>). Padrão: nuvem desligada e nenhum provedor
/// habilitado; o usuário liga a chave geral e depois cada provedor. Chaves de API nunca ficam aqui (ver <see cref="ISecretStore"/>).
/// </summary>
public sealed record CloudAiSettings
{
    /// <summary>Chave geral: com ela desligada nenhum recurso de nuvem funciona e nada é enviado.</summary>
    public bool Enabled { get; init; }

    /// <summary>Provedores que o usuário habilitou (ids do catálogo).</summary>
    public IReadOnlyList<string> EnabledProviders { get; init; } = [];

    /// <summary>Limite de custo por operação, na <see cref="BudgetCurrency"/>; nulo = sem limite definido.</summary>
    public decimal? PerJobLimit { get; init; }

    public decimal? DailyLimit { get; init; }
    public decimal? MonthlyLimit { get; init; }
    public string BudgetCurrency { get; init; } = "USD";

    /// <summary>O usuário fechou a caixa "Informação do uso das IAs Remotas" da Visão geral: ela não volta a aparecer.</summary>
    public bool InfoNoticeDismissed { get; init; }

    /// <summary>Preço desconhecido bloqueia o envio (padrão) ou exige confirmação reforçada.</summary>
    public bool BlockWhenPriceUnknown { get; init; } = true;

    /// <summary>Modelos que o usuário escondeu (ids do catálogo): não aparecem nas listas de uso (IA remota, Animar), mas seguem no Catálogo, em "Ocultos".</summary>
    public IReadOnlyList<string> HiddenModels { get; init; } = [];

    public bool IsModelHidden(string modelId) => HiddenModels.Contains(modelId, StringComparer.Ordinal);

    public CloudAiSettings WithModelHidden(string modelId, bool hidden) => this with
    {
        HiddenModels = hidden
            ? [.. HiddenModels.Where(m => m != modelId), modelId]
            : [.. HiddenModels.Where(m => m != modelId)],
    };

    public bool IsProviderEnabled(string providerId) =>
        Enabled && EnabledProviders.Contains(providerId, StringComparer.Ordinal);

    public CloudAiSettings WithProvider(string providerId, bool enabled) => this with
    {
        EnabledProviders = enabled
            ? [.. EnabledProviders.Where(p => p != providerId), providerId]
            : [.. EnabledProviders.Where(p => p != providerId)],
    };
}

/// <summary>Por que uma operação na nuvem pode ou não seguir (antes mesmo do consentimento).</summary>
public enum CloudAiAccess
{
    Allowed,
    CloudDisabled,
    ProviderDisabled,
    SecretStoreUnavailable,
    NoCredential,
}

/// <summary>Remove segredos de textos que podem ir para logs, mensagens de erro ou relatórios.</summary>
public static partial class SecretRedactor
{
    public const string Mask = "[REDACTED]";

    [GeneratedRegex(@"(?i)\b(Bearer|Basic)\s+[A-Za-z0-9._~+/=-]{6,}")]
    private static partial Regex AuthScheme();

    [GeneratedRegex(@"(?i)\b(authorization|x-api-key|api-key|apikey|api_key|x-goog-api-key|token|secret|password)(\s*[:=]\s*[""']?)[^\s""'&,;}]+")]
    private static partial Regex NamedSecret();

    [GeneratedRegex(@"\b(sk|key|pk|fal|rw|kie)[-_][A-Za-z0-9_-]{12,}")]
    private static partial Regex KeyLike();

    [GeneratedRegex(@"(?i)([?&](?:key|api[-_]?key|token|signature|sig|x-amz-signature|x-goog-signature|access_token)=)[^&\s]+")]
    private static partial Regex QuerySecret();

    /// <summary>Troca por <see cref="Mask"/> cabeçalhos de autorização, chaves nomeadas, chaves com cara de chave e parâmetros de URL assinada.</summary>
    public static string Redact(string? text)
    {
        if (string.IsNullOrEmpty(text)) return text ?? "";
        text = AuthScheme().Replace(text, m => $"{m.Groups[1].Value} {Mask}");
        text = NamedSecret().Replace(text, m => $"{m.Groups[1].Value}{m.Groups[2].Value}{Mask}");
        text = QuerySecret().Replace(text, m => $"{m.Groups[1].Value}{Mask}");
        return KeyLike().Replace(text, Mask);
    }

    /// <summary>Máscara parcial para mostrar na interface o que foi guardado (nunca o valor inteiro).</summary>
    public static string MaskForDisplay(string? secret)
    {
        if (string.IsNullOrEmpty(secret)) return "";
        return secret.Length <= 8 ? new string('•', secret.Length) : $"{new string('•', 8)}{secret[^4..]}";
    }
}
