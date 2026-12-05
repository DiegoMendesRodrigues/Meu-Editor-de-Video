// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Security.Cryptography;
using System.Text;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Application.AI;

/// <summary>Consentimento negado ou sem validade para o envio pedido; nada foi transmitido.</summary>
public sealed class CloudConsentDeniedException(string message) : Exception(message);

/// <summary>Decide, antes do consentimento, se uma operação na nuvem pode seguir: chave geral, provedor, cofre e chave guardada.</summary>
public static class CloudAiGate
{
    public static CloudAiAccess Evaluate(CloudAiSettings settings, string providerId, ISecretStore secrets)
    {
        if (!settings.Enabled) return CloudAiAccess.CloudDisabled;
        if (!settings.IsProviderEnabled(providerId)) return CloudAiAccess.ProviderDisabled;
        if (!secrets.IsAvailable) return CloudAiAccess.SecretStoreUnavailable;
        return secrets.Exists(new SecretKey(providerId)) ? CloudAiAccess.Allowed : CloudAiAccess.NoCredential;
    }
}

/// <summary>Impressão digital de um disclosure: o consentimento vale só para aquele conjunto de arquivos, modelo e finalidade.</summary>
public static class AiDisclosureFingerprint
{
    public static string Compute(AiDataDisclosure d)
    {
        var sb = new StringBuilder()
            .Append(d.ProviderId).Append('|').Append(d.ModelName).Append('|').Append(d.DestinationHost).Append('|')
            .Append(d.Purpose).Append('|').Append(d.SendsPrompt ? '1' : '0');
        foreach (var i in d.Inputs.OrderBy(x => x.Description, StringComparer.Ordinal))
            sb.Append('|').Append(i.Description).Append(':').Append(i.MediaType).Append(':').Append(i.SizeBytes);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()))).ToLowerInvariant();
    }
}

/// <summary>Garante o consentimento explícito antes de qualquer envio. Sem resposta ou com resposta de outro disclosure = negado.</summary>
public sealed class CloudConsentGuard(IAiConsentService consent)
{
    /// <summary>Pede o consentimento e devolve a decisão; lança <see cref="CloudConsentDeniedException"/> se negado.</summary>
    public async Task<ConsentDecision> RequireAsync(AiDataDisclosure disclosure, CancellationToken cancellationToken = default)
    {
        var expected = AiDisclosureFingerprint.Compute(disclosure);
        ConsentDecision decision;
        try
        {
            decision = await consent.RequestAsync(disclosure, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw new CloudConsentDeniedException("O envio foi cancelado.");
        }
        if (!decision.Granted) throw new CloudConsentDeniedException("O envio não foi autorizado.");
        if (!string.Equals(decision.DisclosureFingerprint, expected, StringComparison.Ordinal))
            throw new CloudConsentDeniedException("A autorização não vale para este envio (arquivos, modelo ou finalidade mudaram).");
        return decision;
    }
}
