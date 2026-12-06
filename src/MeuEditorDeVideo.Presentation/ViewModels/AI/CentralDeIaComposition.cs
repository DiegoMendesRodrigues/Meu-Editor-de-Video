// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>Registro da Central de IA. Na fase 3 a fonte é a de teste (fictícia, sem rede); a fase 4 registra a real antes desta.</summary>
public static class CentralDeIaComposition
{
    public static IServiceCollection AddCentralDeIa(this IServiceCollection services)
    {
        // Com o CloudAIEngine registrado, a Central usa o catálogo e os adaptadores reais; sem ele (testes), a fonte fictícia sem rede.
        services.TryAddSingleton<ICentralDeIaFonte>(sp =>
            sp.GetService<CloudAIEngine.Catalog.ICloudCatalogService>() is { } catalog && sp.GetService<ICloudProviderRegistry>() is { } registry
                ? new CentralDeIaFonteReal(catalog, registry)
                : new CentralDeIaFonteDeTeste());
        // Singleton: tarefas e consumo da sessão sobrevivem à troca de página. O cofre é opcional (ausente = nuvem indisponível).
        services.TryAddSingleton(sp => new CentralDeIaServico(
            sp.GetRequiredService<ICentralDeIaFonte>(), sp.GetRequiredService<ISettingsService>(), sp.GetRequiredService<IDialogService>(),
            sp.GetService<ISecretStore>(), sp.GetService<ICloudUsageStore>(), sp.GetService<ICloudJobStore>(), clock: null,
            importer: sp.GetService<Application.AI.GeneratedMediaImporter>(), timeline: sp.GetService<EditorTimelineAccessor>(), projects: sp.GetService<Application.Projects.IProjectService>(), library: sp.GetService<Application.AI.ResultLibrary>(), thumbnails: sp.GetService<Core.Media.IThumbnailProvider>(),
            resultsRoot: sp.GetService<IAppPaths>() is { } paths ? Path.Combine(paths.LocalData, "nuvem", "resultados") : null));
        services.TryAddSingleton<EditorTimelineAccessor>();
        services.AddTransient<CentralDeIaViewModel>();
        return services;
    }
}
