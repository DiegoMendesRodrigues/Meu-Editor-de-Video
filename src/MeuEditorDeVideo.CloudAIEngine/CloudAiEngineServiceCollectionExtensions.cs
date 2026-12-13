// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine;

public static class CloudAiEngineServiceCollectionExtensions
{
    /// <summary>
    /// Registra o módulo de IA na nuvem: catálogo (<see cref="ICloudCatalogService"/>), adaptadores de provedor
    /// (Kie.ai, Anthropic, OpenAI, fal.ai, Runware, WaveSpeedAI, ElevenLabs, Magnific, HeyGen, Alibaba, BytePlus e Vidu) e o <see cref="ICloudProviderRegistry"/>. A assinatura não expõe tipos de rede, para que o
    /// aplicativo não passe a depender de System.Net.Http (verificado pelo PrivacyTests). Precisa de <see cref="IAppPaths"/>;
    /// <see cref="ISecretStore"/> é opcional (sem ele nenhum provedor tem chave e nada é enviado).
    /// </summary>
    public static IServiceCollection AddCloudAiEngine(this IServiceCollection services)
    {
        services.AddSingleton<ICloudCatalogService>(sp => new CloudCatalogService(
            sp.GetRequiredService<IAppPaths>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("CloudCatalog")));
        services.AddSingleton<ICloudAiProvider>(sp => new KieAiProvider(
            sp.GetService<ISecretStore>(), sp.GetRequiredService<ICloudCatalogService>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("KieAi")));
        services.AddSingleton<ICloudAiProvider>(sp => new AnthropicProvider(
            sp.GetService<ISecretStore>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("Anthropic")));
        services.AddSingleton<ICloudAiProvider>(sp => new OpenAiProvider(
            sp.GetService<ISecretStore>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("OpenAi")));
        services.AddSingleton<ICloudAiProvider>(sp => new FalAiProvider(
            sp.GetService<ISecretStore>(), sp.GetRequiredService<ICloudCatalogService>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("FalAi")));
        services.AddSingleton<ICloudAiProvider>(sp => new RunwareProvider(
            sp.GetService<ISecretStore>(), sp.GetRequiredService<ICloudCatalogService>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("Runware")));
        services.AddSingleton<ICloudAiProvider>(sp => new WaveSpeedProvider(
            sp.GetService<ISecretStore>(), sp.GetRequiredService<ICloudCatalogService>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("WaveSpeed")));
        services.AddSingleton<ICloudAiProvider>(sp => new ElevenLabsProvider(
            sp.GetService<ISecretStore>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("ElevenLabs")));
        services.AddSingleton<ICloudAiProvider>(sp => new MagnificProvider(
            sp.GetService<ISecretStore>(), sp.GetRequiredService<ICloudCatalogService>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("Magnific")));
        services.AddSingleton<ICloudAiProvider>(sp => new HeyGenProvider(
            sp.GetService<ISecretStore>(), sp.GetRequiredService<ICloudCatalogService>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("HeyGen")));
        services.AddSingleton<ICloudAiProvider>(sp => new AlibabaProvider(
            sp.GetService<ISecretStore>(), sp.GetRequiredService<ICloudCatalogService>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("Alibaba")));
        services.AddSingleton<ICloudAiProvider>(sp => new BytePlusProvider(
            sp.GetService<ISecretStore>(), sp.GetRequiredService<ICloudCatalogService>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("BytePlus")));
        services.AddSingleton<ICloudAiProvider>(sp => new ViduProvider(
            sp.GetService<ISecretStore>(), sp.GetRequiredService<ICloudCatalogService>(), logger: sp.GetService<ILoggerFactory>()?.CreateLogger("Vidu")));
        services.AddSingleton<ICloudProviderRegistry, CloudProviderRegistry>();
        return services;
    }
}
