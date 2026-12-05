// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.CloudAIEngine;

public static class CloudAiEngineServiceCollectionExtensions
{
    /// <summary>
    /// Registra o módulo de IA na nuvem. A assinatura não expõe tipos de rede, para que o aplicativo não passe a depender de
    /// System.Net.Http (verificado pelo PrivacyTests). Adaptadores de provedor são acrescentados nas fases seguintes.
    /// </summary>
    public static IServiceCollection AddCloudAiEngine(this IServiceCollection services) =>
        services.AddSingleton<ICloudProviderRegistry, CloudProviderRegistry>();
}
