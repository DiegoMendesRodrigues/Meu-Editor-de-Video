// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Application.AI;

/// <summary>
/// Conectar, testar e desconectar provedores de IA na nuvem. A chave vai direto ao cofre do sistema: não é gravada em
/// configurações, não é registrada em log e não volta para a interface (só status e mensagens sanitizadas).
/// </summary>
public sealed class ProviderConnectionService(ISecretStore secrets, ICloudProviderRegistry registry, ISettingsService settings)
{
    /// <summary>Liga ou desliga a chave geral da IA na nuvem.</summary>
    public Task SetCloudEnabledAsync(bool enabled, CancellationToken cancellationToken = default) =>
        settings.SaveAsync(settings.Current with { CloudAi = settings.Current.CloudAi with { Enabled = enabled } }, cancellationToken);

    /// <summary>Habilita ou desabilita um provedor (sem apagar a chave guardada).</summary>
    public Task SetProviderEnabledAsync(string providerId, bool enabled, CancellationToken cancellationToken = default) =>
        settings.SaveAsync(settings.Current with { CloudAi = settings.Current.CloudAi.WithProvider(providerId, enabled) }, cancellationToken);

    /// <summary>Guarda a chave no cofre, testa a conexão e, se válida, habilita o provedor. Chave inválida é apagada do cofre.</summary>
    public async Task<ProviderConnection> ConnectAsync(string providerId, string apiKey, CancellationToken cancellationToken = default)
    {
        if (!CloudIdRules.IsValid(providerId)) throw new ArgumentException("Provedor inválido.", nameof(providerId));
        if (string.IsNullOrWhiteSpace(apiKey))
            return new ProviderConnection(providerId, ProviderConnectionStatus.NotConfigured, ErrorCode: "empty-key", SafeErrorMessage: "Informe a chave de API.");
        if (!secrets.IsAvailable)
            return new ProviderConnection(providerId, ProviderConnectionStatus.Unavailable, ErrorCode: "secret-store-unavailable",
                SafeErrorMessage: "O cofre de credenciais do sistema não está disponível; a IA na nuvem não pode ser usada neste computador.");

        var provider = registry.Find(providerId);
        if (provider is null)
            return new ProviderConnection(providerId, ProviderConnectionStatus.Unavailable, ErrorCode: "adapter-missing",
                SafeErrorMessage: "A integração com este provedor ainda não foi validada.");

        var key = new SecretKey(providerId);
        var previous = secrets.Get(key);
        secrets.Save(key, apiKey.Trim());
        ProviderConnection result;
        try
        {
            result = await provider.ValidateConnectionAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Restore(key, previous);
            // Só o código vai adiante (e uma mensagem fixa): o texto da exceção é diagnóstico interno e não chega à tela.
            return new ProviderConnection(providerId, ProviderConnectionStatus.Unavailable,
                ErrorCode: ex is CloudCallFailedException call ? call.Code : "validation-failed",
                SafeErrorMessage: "Não foi possível validar a conexão com o provedor.");
        }
        catch (OperationCanceledException)
        {
            Restore(key, previous);
            throw;
        }

        if (result.Status is ProviderConnectionStatus.Connected or ProviderConnectionStatus.Limited)
            await SetProviderEnabledAsync(providerId, true, cancellationToken).ConfigureAwait(false);
        else
            Restore(key, previous);
        return result with { SafeErrorMessage = result.SafeErrorMessage is null ? null : SecretRedactor.Redact(result.SafeErrorMessage) };
    }

    /// <summary>Apaga a chave do cofre e desabilita o provedor.</summary>
    public async Task DisconnectAsync(string providerId, CancellationToken cancellationToken = default)
    {
        secrets.Delete(new SecretKey(providerId));
        await SetProviderEnabledAsync(providerId, false, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Há chave guardada para o provedor? (Nunca devolve a chave.)</summary>
    public bool HasCredential(string providerId) => secrets.IsAvailable && secrets.Exists(new SecretKey(providerId));

    private void Restore(SecretKey key, string? previous)
    {
        if (previous is null) secrets.Delete(key);
        else secrets.Save(key, previous);
    }
}
