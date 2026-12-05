// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.CloudAIEngine;

/// <summary>Localiza os adaptadores de provedor registrados. Sem adaptador para um id, <see cref="Find"/> devolve <c>null</c>.</summary>
public sealed class CloudProviderRegistry : ICloudProviderRegistry
{
    private readonly Dictionary<string, ICloudAiProvider> _providers;

    public CloudProviderRegistry(IEnumerable<ICloudAiProvider> providers)
    {
        _providers = new Dictionary<string, ICloudAiProvider>(StringComparer.Ordinal);
        foreach (var p in providers)
        {
            if (!CloudIdRules.IsValid(p.ProviderId)) throw new ArgumentException($"Id de provedor inválido: '{p.ProviderId}'.", nameof(providers));
            if (!_providers.TryAdd(p.ProviderId, p)) throw new ArgumentException($"Provedor repetido: '{p.ProviderId}'.", nameof(providers));
        }
    }

    public IReadOnlyList<string> ProviderIds => [.. _providers.Keys];

    public ICloudAiProvider? Find(string providerId) => _providers.GetValueOrDefault(providerId);
}
