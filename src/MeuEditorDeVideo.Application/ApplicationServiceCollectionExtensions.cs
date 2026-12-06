// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Application.Export;
using MeuEditorDeVideo.Application.Media;
using MeuEditorDeVideo.Application.Projects;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddMeuEditorApplication(this IServiceCollection services)
    {
        services.AddSingleton<IProjectService, ProjectService>();
        services.AddSingleton<AutosaveScheduler>();
        services.AddSingleton<IMediaImportService, MediaImportService>();
        services.AddSingleton<IRenderQueueService, RenderQueueService>();
        services.AddSingleton<Core.Projects.IContentPackStore, Packs.ContentPackStore>();
        services.AddSingleton<Help.HelpAssistantService>();
        services.AddSingleton<Languages.LanguagePackInstaller>();
        services.AddSingleton<AI.ProviderConnectionService>();
        services.AddSingleton<AI.GeneratedMediaImporter>();
        services.AddSingleton(sp =>
        {
            var settings = sp.GetRequiredService<Core.Abstractions.ISettingsService>();
            return new AI.ResultLibrary(() => settings.Current.DefaultProjectsDirectory
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos, Environment.SpecialFolderOption.DoNotVerify), "Meu Editor de Vídeo"));
        });
        services.AddSingleton<Core.AI.Cloud.IAiExecutionPlanner, AI.AiExecutionPlanner>();
        return services;
    }
}
