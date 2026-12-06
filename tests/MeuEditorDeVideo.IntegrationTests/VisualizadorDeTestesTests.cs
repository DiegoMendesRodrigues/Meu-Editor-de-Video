// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Reflection;
using MeuEditorDeVideo.Application.Projects;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Infrastructure.Hosting;
using MeuEditorDeVideo.Infrastructure.Paths;
using MeuEditorDeVideo.IntegrationTests.Support;
using MeuEditorDeVideo.Presentation.Hosting;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MeuEditorDeVideo.IntegrationTests;

/// <summary>
/// Visualizador de testes da página Tarefas, com os serviços reais do aplicativo (ffmpeg de verdade): o arquivo gerado entra numa
/// linha de tarefas própria, num projeto temporário, sem tocar no projeto aberto no editor.
/// </summary>
[Collection(IntegrationMediaCollection.Name)]
public sealed class VisualizadorDeTestesTests(IntegrationMedia media) : IDisposable
{
    private readonly string _root = TempFiles.NewRoot("visualizador-de-testes");
    private IHost? _host;

    public void Dispose()
    {
        _host?.Dispose();
        Serilog.Log.CloseAndFlush();
        TempFiles.Delete(_root);
    }

    public class SemJanelas : DispatchProxy
    {
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            var type = targetMethod!.ReturnType;
            return type == typeof(void) || !type.IsValueType ? null : Activator.CreateInstance(type);
        }
    }

    private IServiceProvider Build(AppPaths paths)
    {
        _host = Host.CreateDefaultBuilder()
            .UseMeuEditorInfrastructure(paths)
            .ConfigureServices(s =>
            {
                s.AddMeuEditor();
                s.AddSingleton(DispatchProxy.Create<IDialogService, SemJanelas>());
            })
            .Build();
        return _host.Services;
    }

    [FFmpegFact]
    public async Task Arquivo_gerado_vai_para_a_linha_de_tarefas_sem_tocar_no_projeto_do_editor()
    {
        var paths = new AppPaths(Path.Combine(_root, "roaming"), Path.Combine(_root, "local"));
        var services = Build(paths);
        var editorProject = services.GetRequiredService<IProjectService>();
        editorProject.CreateUntitled("Editor");

        var job = new AiJobRecord
        {
            Id = Guid.NewGuid(), ProviderId = "kie-ai", ModelId = "m", CapabilityId = "text-to-video", Status = AiJobStatus.Completed,
            CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow,
        };
        var folder = Path.Combine(paths.LocalData, "nuvem", "resultados", job.Id.ToString("N"));
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, "resultado.mp4");
        File.Copy(media.Video, file);

        using var viewer = new VisualizadorDeTestes(services);
        Assert.False(viewer.Preview.HasContent);

        var first = await viewer.AddAsync(job, file, folder);
        Assert.Contains("resultado.mp4", first);
        Assert.True(viewer.Preview.HasContent);
        Assert.NotEmpty(viewer.Timeline.Tracks);
        var clips = viewer.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).ToList();
        Assert.NotEmpty(clips);

        // o mesmo arquivo de novo entra depois do que já está lá, sem duplicar a mídia do projeto temporário
        var before = viewer.Timeline.Duration;
        await viewer.AddAsync(job, file, folder);
        Assert.True(viewer.Timeline.Duration > before);
        Assert.Single(viewer.Timeline.Project!.Media);

        // o projeto do editor continua intacto
        Assert.Empty(editorProject.Current!.Project.Media);
        Assert.Empty(editorProject.Current.Project.MainSequence.Tracks.SelectMany(t => t.Clips));
    }
}
