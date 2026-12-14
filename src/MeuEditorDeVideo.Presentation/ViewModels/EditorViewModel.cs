// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels.Export;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;
using MeuEditorDeVideo.Presentation.ViewModels.Media;
using MeuEditorDeVideo.Application.Export;
using MeuEditorDeVideo.Presentation.ViewModels.Preview;
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;
using MeuEditorDeVideo.Application.Projects;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Domain.Editing;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.Presentation.ViewModels;

/// <summary>Seções do painel A (biblioteca), conforme protótipo.</summary>
public enum LibrarySection
{
    Media,
    Videos,
    Images,
    Audio,
    Graphics,
    Texts,
    Transitions,
    Effects,
    Color,
    Filters,
}

/// <summary>Item do painel de histórico (RF014). Index = quantidade de ações aplicadas após clicar.</summary>
public sealed record HistoryItem(int Index, string Description, string Time, bool IsCurrent, bool IsUndone)
{
    /// <summary>Texto lido por leitores de tela (itens de lista usam o texto do objeto).</summary>
    public override string ToString() => Description;
}

/// <summary>Tela principal de edição (§5.3).</summary>
public sealed partial class EditorViewModel(
    IThemeService themes,
    ISettingsService settings,
    IProjectService projects,
    IProjectWorkflow workflow,
    ShellViewModel shell,
    IServiceProvider services)
    : PageViewModel
{
    private ProjectSession? _session;

    /// <summary>
    /// Estado do painel de Propriedades (lado direito). A tela é recriada ao voltar de outra página (ex.: Central de IA), então o
    /// estado fica aqui: só o usuário abre ou oculta o painel.
    /// </summary>
    public bool PropertiesPanelOpen { get; set; }

    /// <summary>Largura do painel quando aberto (0 = a padrão).</summary>
    public double PropertiesPanelWidth { get; set; }

    /// <summary>Aba aberta no painel de Propriedades.</summary>
    public int PropertiesTabIndex { get; set; }

    /// <summary>Biblioteca de mídias (painel A). Existe enquanto a tela de edição está aberta.</summary>
    [ObservableProperty]
    public partial MediaLibraryViewModel? Library { get; set; }

    /// <summary>Monitor de pré-visualização (painel B).</summary>
    [ObservableProperty]
    public partial PreviewViewModel? Preview { get; set; }

    /// <summary>Linha do tempo (painel D).</summary>
    [ObservableProperty]
    public partial TimelineViewModel? Timeline { get; set; }

    /// <summary>Propriedades do clipe selecionado (painel C: Vídeo, Efeitos, Cor).</summary>
    [ObservableProperty]
    public partial ClipInspectorViewModel? Inspector { get; set; }

    /// <summary>Propriedades de áudio do clipe selecionado (painel C: Áudio — F7).</summary>
    [ObservableProperty]
    public partial AudioInspectorViewModel? AudioInspector { get; set; }

    /// <summary>Propriedades do texto/legenda selecionado (painel C: Texto — F8).</summary>
    [ObservableProperty]
    public partial TextInspectorViewModel? TextInspector { get; set; }

    /// <summary>Aba Composição: elemento gráfico, máscaras, rastreamento, vínculo e estabilização (F9).</summary>
    [ObservableProperty]
    public partial CompositionInspectorViewModel? CompositionInspector { get; set; }

    /// <summary>Aba IA do painel esquerdo: modelos dos provedores habilitados, com o clipe e a Biblioteca como entradas, e o resultado no monitor.</summary>
    [ObservableProperty]
    public partial AI.IaRemotaEditorViewModel? IaRemota { get; set; }

    /// <summary>Aba IA: recursos de inteligência artificial local do clipe selecionado (F10).</summary>
    [ObservableProperty]
    public partial AiInspectorViewModel? AiInspector { get; set; }

    /// <summary>Seção Elementos gráficos da biblioteca: formas vetoriais e SVG (F9).</summary>
    [ObservableProperty]
    public partial GraphicsLibraryViewModel? GraphicsLibrary { get; set; }

    /// <summary>Gravação de tela e pacotes de conteúdo (figurinhas, títulos salvos, modelos de projeto).</summary>
    [ObservableProperty]
    public partial CreativeToolsViewModel? CreativeTools { get; set; }

    /// <summary>Seção Textos da biblioteca: modelos e legendas (F8).</summary>
    [ObservableProperty]
    public partial TextLibraryViewModel? TextLibrary { get; set; }

    partial void OnSelectedSectionChanged(LibrarySection value)
    {
        if (Library is not null) Library.Filter = FilterFor(value);
        OnPropertyChanged(nameof(IsMediaSection));
        OnPropertyChanged(nameof(IsEffectSection));
        OnPropertyChanged(nameof(IsVideoEffectSection));
        OnPropertyChanged(nameof(IsFilterSection));
        OnPropertyChanged(nameof(IsColorSection));
        OnPropertyChanged(nameof(IsTextSection));
        OnPropertyChanged(nameof(IsGraphicsSection));
        OnPropertyChanged(nameof(SectionItems));
    }

    partial void OnInspectorChanged(ClipInspectorViewModel? value) => OnPropertyChanged(nameof(SectionItems));

    /// <summary>Categorias da seção Efeitos (nome traduzido; o valor é a chave pt-BR das predefinições).</summary>
    public IReadOnlyList<Inspector.Option<string>> EffectCategories { get; } =
        VideoEffectPresets.Categories.Select(c => new Inspector.Option<string>(c, Localization.Translator.T(c))).ToList();

    /// <summary>Categoria mostrada na seção Efeitos.</summary>
    public Inspector.Option<string>? SelectedEffectCategory
    {
        get => field ??= EffectCategories[0];
        set
        {
            if (SetProperty(ref field, value)) OnPropertyChanged(nameof(SectionItems));
        }
    }

    /// <summary>Categorias da seção Cor: predefinições e ferramentas (as duas listas da aba Cor das propriedades).</summary>
    public IReadOnlyList<Inspector.Option<string>> ColorCategories { get; } =
        new[] { ClipInspectorViewModel.ColorPresetsCategory, ClipInspectorViewModel.ColorToolsCategory }.Select(c => new Inspector.Option<string>(c, Localization.Translator.T(c))).ToList();

    public Inspector.Option<string>? SelectedColorCategory
    {
        get => field ??= ColorCategories[0];
        set
        {
            if (SetProperty(ref field, value)) OnPropertyChanged(nameof(SectionItems));
        }
    }

    /// <summary>Seção Cor: mostra a escolha de categoria.</summary>
    public bool IsColorSection => SelectedSection == LibrarySection.Color;

    /// <summary>Categorias da seção Filtros (nome traduzido; o valor é a chave pt-BR).</summary>
    public IReadOnlyList<Inspector.Option<string>> FilterCategories { get; } =
        FilterPresets.Categories.Select(c => new Inspector.Option<string>(c, Localization.Translator.T(c))).ToList();

    /// <summary>Categoria mostrada na seção Filtros.</summary>
    public Inspector.Option<string>? SelectedFilterCategory
    {
        get => field ??= FilterCategories[0];
        set
        {
            if (SetProperty(ref field, value)) OnPropertyChanged(nameof(SectionItems));
        }
    }

    /// <summary>Seção Filtros: mostra a escolha de categoria dos filtros.</summary>
    public bool IsFilterSection => SelectedSection == LibrarySection.Filters;

    /// <summary>Seções de mídia mostram a biblioteca.</summary>
    public bool IsMediaSection => SelectedSection is LibrarySection.Media or LibrarySection.Videos or LibrarySection.Images or LibrarySection.Audio;

    /// <summary>Transições, efeitos e cor: catálogo aplicável ao clipe selecionado (F6).</summary>
    public bool IsEffectSection => SelectedSection is LibrarySection.Transitions or LibrarySection.Effects or LibrarySection.Filters or LibrarySection.Color;

    /// <summary>Seção Efeitos: mostra a escolha de categoria.</summary>
    public bool IsVideoEffectSection => SelectedSection == LibrarySection.Effects;

    /// <summary>Textos, títulos, créditos, tarjas e legendas (F8).</summary>
    public bool IsTextSection => SelectedSection == LibrarySection.Texts;

    /// <summary>Elementos gráficos: formas vetoriais e SVG (F9).</summary>
    public bool IsGraphicsSection => SelectedSection == LibrarySection.Graphics;

    public IReadOnlyList<LibraryEffectItem> SectionItems => (SelectedSection, Inspector) switch
    {
        (LibrarySection.Transitions, { } i) => i.LibraryTransitions,
        (LibrarySection.Effects, { } i) => i.LibraryEffects.Where(e => e.Category == (SelectedEffectCategory?.Value ?? VideoEffectPresets.Categories[0])).ToList(),
        (LibrarySection.Filters, { } i) => i.LibraryFilters.Where(e => e.Category == (SelectedFilterCategory?.Value ?? FilterPresets.Categories[0])).ToList(),
        (LibrarySection.Color, { } i) => i.LibraryColorAll.Where(e => e.Category == (SelectedColorCategory?.Value ?? ClipInspectorViewModel.ColorPresetsCategory)).ToList(),
        _ => [],
    };

    /// <summary>Aplica o item da biblioteca de efeitos/cor/transições ao clipe selecionado.</summary>
    [RelayCommand]
    private void ApplySectionItem(LibraryEffectItem? item)
    {
        if (item is null || Inspector is null) return;
        if (SelectedSection == LibrarySection.Transitions) Inspector.ApplyLibraryTransitionCommand.Execute(item.Key);
        else if (SelectedSection == LibrarySection.Color && item.Key.StartsWith("preset:", StringComparison.Ordinal)) Inspector.ApplyColorPresetCommand.Execute(item.Key["preset:".Length..]);
        else Inspector.AddEffectCommand.Execute(item.Key);
    }

    private static MediaFilter FilterFor(LibrarySection s) => s switch
    {
        LibrarySection.Videos => MediaFilter.Videos,
        LibrarySection.Images => MediaFilter.Images,
        LibrarySection.Audio => MediaFilter.Audio,
        _ => MediaFilter.All,
    };

    [ObservableProperty]
    public partial string ProjectName { get; set; } = "Sem título";

    [ObservableProperty]
    public partial bool IsDirty { get; set; }

    [ObservableProperty]
    public partial LibrarySection SelectedSection { get; set; } = LibrarySection.Media;

    [ObservableProperty]
    public partial string UndoToolTip { get; set; } = "Desfazer (Ctrl+Z)";

    [ObservableProperty]
    public partial string RedoToolTip { get; set; } = "Refazer (Ctrl+Y)";

    [ObservableProperty]
    public partial int MissingMediaCount { get; set; }

    /// <summary>Resumo das configurações técnicas: "1920 × 1080 · 30 FPS · Rec. 709".</summary>
    [ObservableProperty]
    public partial string ProjectSummary { get; set; } = "";

    public ObservableCollection<HistoryItem> HistoryItems { get; } = [];

    public bool IsDarkTheme => themes.Current != AppTheme.Light;

    public override void OnNavigatedTo()
    {
        // Criada fora do contêiner: se ele a criasse (transitória descartável), guardaria uma referência a cada volta ao editor
        // até o fim do programa. Quem a descarta é o OnNavigatedFrom.
        Library = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<MediaLibraryViewModel>(services);
        Library.Filter = FilterFor(SelectedSection);
        Timeline = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<TimelineViewModel>(services, Library);
        if (services.GetService(typeof(AI.EditorTimelineAccessor)) is AI.EditorTimelineAccessor accessor) accessor.Current = Timeline;
        Preview = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<PreviewViewModel>(services, Timeline);
        Inspector = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<ClipInspectorViewModel>(services, Timeline, Preview);
        AudioInspector = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<AudioInspectorViewModel>(services, Timeline);
        TextInspector = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<TextInspectorViewModel>(services, Timeline);
        TextLibrary = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<TextLibraryViewModel>(services, Timeline);
        CompositionInspector = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(services, Timeline);
        AiInspector = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<AiInspectorViewModel>(services, Timeline);
        IaRemota = services.GetService(typeof(AI.CentralDeIaServico)) is null
            ? null
            : Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<AI.IaRemotaEditorViewModel>(services, Timeline, Library);
        // Ao rever um resultado no monitor, a reprodução da linha do tempo para (dois áudios ao mesmo tempo atrapalham).
        if (IaRemota is not null) IaRemota.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(AI.IaRemotaEditorViewModel.IsReviewing) && IaRemota?.IsReviewing == true && Preview is { IsPlaying: true } preview)
                preview.PlayPauseCommand.Execute(null);
        };
        GraphicsLibrary = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<GraphicsLibraryViewModel>(services, Timeline, Library);
        CreativeTools = Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<CreativeToolsViewModel>(services, Timeline);
        CreativeTools.Refresh();
        projects.SessionChanged += OnSessionChanged;
        projects.Saved += OnSaved;
        AttachSession();
    }

    public override void OnNavigatedFrom()
    {
        projects.SessionChanged -= OnSessionChanged;
        projects.Saved -= OnSaved;
        if (_session is not null) _session.History.Changed -= OnHistoryChanged;
        _session = null;
        shell.Title = AppInfo.ProductName;
        Inspector?.Dispose();
        Inspector = null;
        AudioInspector?.Dispose();
        AudioInspector = null;
        TextInspector?.Dispose();
        TextInspector = null;
        TextLibrary = null;
        CompositionInspector?.Dispose();
        CompositionInspector = null;
        AiInspector?.Dispose();
        AiInspector = null;
        IaRemota?.Dispose();
        IaRemota = null;
        GraphicsLibrary = null;
        CreativeTools = null;
        Preview?.Dispose();
        Preview = null;
        Timeline?.Dispose();
        Timeline = null;
        Library?.Dispose();
        Library = null;
    }

    private void OnSessionChanged(object? sender, EventArgs e) => AttachSession();

    private void OnSaved(object? sender, EventArgs e) => Refresh();

    private void OnHistoryChanged(object? sender, EventArgs e) => Refresh();

    private void AttachSession()
    {
        if (!ReferenceEquals(_session, projects.Current))
        {
            if (_session is not null) _session.History.Changed -= OnHistoryChanged;
            _session = projects.Current;
            if (_session is not null) _session.History.Changed += OnHistoryChanged;
        }
        Refresh();
    }

    /// <summary>Linhas da aba "Projeto" do painel de propriedades.</summary>
    [ObservableProperty]
    public partial IReadOnlyList<MediaInfoLine> ProjectInfoLines { get; set; } = [];

    internal static IReadOnlyList<MediaInfoLine> BuildProjectInfo(ProjectSession? s)
    {
        if (s is null) return [];
        var project = s.Project;
        var p = project.Settings;
        var seq = project.MainSequence;
        var dur = TimeSpan.FromSeconds(Math.Round(seq.Duration.TotalSeconds));
        var clips = seq.Tracks.Sum(t => t.Clips.Count);
        var br = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");
        return
        [
            new("Nome", project.Name),
            new("Resolução", $"{p.Width} × {p.Height}"),
            new("Taxa de quadros", $"{p.FrameRate.ToString().Replace('.', ',')} FPS"),
            new("Duração", dur.ToString(@"hh\:mm\:ss")),
            new("Mídias", project.Media.Count.ToString(br)),
            new("Trilhas", seq.Tracks.Count.ToString(br)),
            new("Clipes", clips.ToString(br)),
            new("Criado em", project.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm", br)),
            new("Modificado em", project.ModifiedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm", br)),
            new("Arquivo", s.FilePath ?? MeuEditorDeVideo.Presentation.Localization.Translator.T("Ainda não salvo")),
        ];
    }

    private void Refresh()
    {
        var s = _session;
        // Projeto salvo: o título é o nome do arquivo (projetos antigos guardavam "Sem título" como nome interno).
        ProjectName = s?.FilePath is { } file && System.IO.Path.GetFileNameWithoutExtension(file) is { Length: > 0 } fileName
            ? fileName
            : s?.Project.Name ?? MeuEditorDeVideo.Presentation.Localization.Translator.T("Sem título");
        IsDirty = s?.IsDirty ?? false;
        MissingMediaCount = s?.Media.Missing.Count() ?? 0;
        shell.Title = s is null
            ? AppInfo.ProductName
            : $"{(IsDirty ? "• " : "")}{ProjectName} — {AppInfo.ProductName}";

        if (s is not null)
        {
            var p = s.Project.Settings;
            ProjectSummary = $"{p.Width} × {p.Height} · {p.FrameRate.ToString().Replace('.', ',')} FPS";
        }
        ProjectInfoLines = BuildProjectInfo(s);

        var history = s?.History;
        UndoToolTip = history?.UndoDescription is { } u ? $"Desfazer: {u} (Ctrl+Z)" : "Desfazer (Ctrl+Z)";
        RedoToolTip = history?.RedoDescription is { } r ? $"Refazer: {r} (Ctrl+Y)" : "Refazer (Ctrl+Y)";
        RebuildHistory(history);

        UndoCommand.NotifyCanExecuteChanged();
        RedoCommand.NotifyCanExecuteChanged();
        SaveCommand.NotifyCanExecuteChanged();
        SaveAsCommand.NotifyCanExecuteChanged();
        PackageMediaCommand.NotifyCanExecuteChanged();
        ImportMediaCommand.NotifyCanExecuteChanged();
        ImportSequenceCommand.NotifyCanExecuteChanged();
        CreateBackupCommand.NotifyCanExecuteChanged();
        ShowMissingMediaCommand.NotifyCanExecuteChanged();
        GoToHistoryCommand.NotifyCanExecuteChanged();
        ExportCommand.NotifyCanExecuteChanged();
    }

    private void RebuildHistory(EditHistory? history)
    {
        HistoryItems.Clear();
        if (history is null) return;
        HistoryItems.Add(new HistoryItem(0, "Estado inicial", "", history.AppliedCount == 0, false));
        var entries = history.Entries;
        for (var i = 0; i < entries.Count; i++)
        {
            var applied = i + 1;
            HistoryItems.Add(new HistoryItem(applied, entries[i].Description, entries[i].At.LocalDateTime.ToString("HH:mm:ss"),
                applied == history.AppliedCount, applied > history.AppliedCount));
        }
    }

    private bool HasSession => _session is not null;

    /// <summary>Até 5 projetos recentes que ainda existem, para o menu Arquivo (o mais recente primeiro).</summary>
    public IReadOnlyList<string> RecentProjectsForMenu() =>
        [.. settings.Current.RecentProjects.Where(System.IO.File.Exists).Take(5)];

    /// <summary>Arquivo › projeto recente: abre o projeto (pergunta antes se houver alterações não salvas).</summary>
    [RelayCommand]
    private Task OpenRecent(string? path) => path is null ? Task.CompletedTask : workflow.OpenAsync(path);

    [RelayCommand]
    private void SelectSection(LibrarySection section) => SelectedSection = section;

    [RelayCommand]
    private async Task ToggleTheme()
    {
        var next = IsDarkTheme ? AppTheme.Light : AppTheme.Dark;
        themes.Apply(next);
        await settings.SaveAsync(settings.Current with { Theme = next });
        OnPropertyChanged(nameof(IsDarkTheme));
    }

    [RelayCommand(CanExecute = nameof(HasSession))]
    private Task ImportMedia() => Library?.ImportFilesCommand.ExecuteAsync(null) ?? Task.CompletedTask;

    [RelayCommand(CanExecute = nameof(HasSession))]
    private Task ImportSequence() => Library?.ImportSequenceCommand.ExecuteAsync(null) ?? Task.CompletedTask;

    [RelayCommand]
    private Task NewProject() => workflow.NewProjectAsync();

    [RelayCommand]
    private Task Open() => workflow.OpenAsync();

    [RelayCommand(CanExecute = nameof(HasSession))]
    private Task Save() => workflow.SaveAsync();

    [RelayCommand(CanExecute = nameof(HasSession))]
    private Task SaveAs() => workflow.SaveAsAsync();

    [RelayCommand(CanExecute = nameof(HasSession))]
    private Task PackageMedia() => workflow.PackageMediaAsync();

    [RelayCommand(CanExecute = nameof(HasSession))]
    private Task CreateBackup() => workflow.CreateBackupAsync();

    private bool HasMissingMedia() => MissingMediaCount > 0;

    [RelayCommand(CanExecute = nameof(HasMissingMedia))]
    private void ShowMissingMedia() => workflow.ShowMissingMedia();

    private bool CanUndo() => _session?.History.CanUndo == true;

    [RelayCommand(CanExecute = nameof(CanUndo))]
    private void Undo() => _session?.History.Undo();

    private bool CanRedo() => _session?.History.CanRedo == true;

    [RelayCommand(CanExecute = nameof(CanRedo))]
    private void Redo() => _session?.History.Redo();

    private bool CanGoToHistory(HistoryItem? item) => item is not null && _session is not null && !item.IsCurrent;

    [RelayCommand(CanExecute = nameof(CanGoToHistory))]
    private void GoToHistory(HistoryItem? item)
    {
        if (item is not null) _session?.History.GoTo(item.Index);
    }

    /// <summary>Usado pela janela principal ao fechar o aplicativo.</summary>
    public Task<bool> ConfirmCloseAsync() => workflow.ConfirmDiscardOrSaveAsync();

    private bool CanExport() => _session is not null && Timeline is { } t && t.Duration > Domain.Time.MediaTime.Zero;

    /// <summary>Tela de exportação (§5.4); o trabalho vai para a fila e é acompanhado na janela da fila.</summary>
    [RelayCommand(CanExecute = nameof(CanExport))]
    private void Export()
    {
        if (Preview?.IsPlaying == true) Preview.PlayPauseCommand.Execute(null);
        var vm = ActivatorUtilities.CreateInstance<ExportViewModel>(services, Timeline?.Playhead ?? Domain.Time.MediaTime.Zero);
        var dialogs = services.GetRequiredService<IDialogService>();
        if (!dialogs.ShowExport(vm) || vm.CreatedJob is not { } job) return;

        if (vm.Background)
        {
            ShowRenderQueue();
            return;
        }

        // Sem segundo plano: a fila fica aberta (modal) até esta exportação terminar.
        var queue = ActivatorUtilities.CreateInstance<RenderQueueViewModel>(services);
        queue.FollowJob = job.Id;
        if (dialogs.ShowExportProgress(queue) is { } finished) ReportFinished(dialogs, finished);
    }

    private static void ReportFinished(IDialogService dialogs, RenderJob job)
    {
        switch (job.Status)
        {
            case RenderJobStatus.Completed:
                dialogs.ShowInfo("Exportação concluída", "Arquivo gerado:\n" + string.Join("\n", job.Files));
                break;
            case RenderJobStatus.Failed:
                dialogs.ShowInfo("Não foi possível exportar", job.Error ?? "Erro desconhecido.");
                break;
        }
    }

    /// <summary>Fila de renderização em segundo plano (não modal).</summary>
    [RelayCommand]
    private void ShowRenderQueue() =>
        services.GetRequiredService<IDialogService>().ShowRenderQueue(() => ActivatorUtilities.CreateInstance<RenderQueueViewModel>(services));

    partial void OnMissingMediaCountChanged(int value) => ShowMissingMediaCommand.NotifyCanExecuteChanged();
}
