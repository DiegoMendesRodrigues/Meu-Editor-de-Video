// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Application.Media;
using MeuEditorDeVideo.Application.Projects;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.ViewModels.Media;
using MeuEditorDeVideo.Presentation.ViewModels.Preview;
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>
/// Visualizador da página Tarefas: um monitor e uma linha do tempo (a "linha de tarefas") sobre um projeto temporário, só dele.
/// O usuário testa aqui os arquivos gerados pelas IAs sem tocar no projeto do editor. Nada é salvo; ao sair da página tudo é descartado.
/// </summary>
public sealed partial class VisualizadorDeTestes : ObservableObject, IDisposable
{
    private readonly ProjectService _projects;
    private readonly GeneratedMediaImporter _importer;

    public VisualizadorDeTestes(IServiceProvider services)
    {
        // Como o editor: criados fora do contêiner (ele guardaria uma referência a cada visita), com o projeto temporário em vez do aberto.
        _projects = ActivatorUtilities.CreateInstance<ProjectService>(services);
        _projects.CreateUntitled(Translator.T("Teste de IA"));
        var import = ActivatorUtilities.CreateInstance<MediaImportService>(services, _projects);
        _importer = new GeneratedMediaImporter(import);
        Library = ActivatorUtilities.CreateInstance<MediaLibraryViewModel>(services, _projects, import);
        Timeline = ActivatorUtilities.CreateInstance<TimelineViewModel>(services, _projects, Library);
        Preview = ActivatorUtilities.CreateInstance<PreviewViewModel>(services, _projects, Timeline);
    }

    /// <summary>Texto de um resultado (roteiro, legenda…) mostrado no lugar do monitor; vazio quando não há texto aberto.</summary>
    [ObservableProperty]
    public partial string Text { get; set; } = "";

    public bool HasText => Text.Length > 0;

    partial void OnTextChanged(string value) => OnPropertyChanged(nameof(HasText));

    /// <summary>Mostra um resultado de texto já validado. Devolve vazio quando deu certo, ou o motivo.</summary>
    public string ShowText(string path)
    {
        try
        {
            Text = GeneratedMediaValidator.ReadText(path);
            return "";
        }
        catch (Exception ex) when (ex is GeneratedMediaRejectedException or IOException or UnauthorizedAccessException)
        {
            return Translator.T("Não foi possível abrir o texto: ") + ex.Message;
        }
    }

    /// <summary>Fecha o texto e volta ao monitor.</summary>
    [RelayCommand]
    public void CloseText() => Text = "";

    public MediaLibraryViewModel Library { get; }

    public TimelineViewModel Timeline { get; }

    public PreviewViewModel Preview { get; }

    /// <summary>Coloca o arquivo (já baixado e validado, dentro de <paramref name="folder"/>) no fim da linha de tarefas. Devolve vazio quando deu certo.</summary>
    public async Task<string> AddAsync(AiJobRecord job, string path, string folder, CancellationToken ct = default)
    {
        var session = _projects.Current;
        if (session is null) return "O visualizador não está disponível neste momento.";
        var full = Path.GetFullPath(path);
        var asset = session.Project.Media.FirstOrDefault(m => string.Equals(m.OriginalPath, full, StringComparison.OrdinalIgnoreCase))
            ?? await _importer.ImportAsync(job, new ProviderResult(full, null, new FileInfo(full).Length), folder, prompt: null, ct);
        var at = Timeline.Duration;
        if (!Timeline.Execute(new PlaceGeneratedMediaCommand(Timeline.SequenceId, asset.Id, at, MediaTime.FromSeconds(5))))
            return "Não foi possível colocar na linha de tarefas.";
        Timeline.Playhead = at;
        return ""; // sem mensagem: o arquivo aparece no visualizador
    }

    public void Dispose()
    {
        Preview.Dispose();
        Timeline.Dispose();
        Library.Dispose();
    }
}
