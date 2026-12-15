// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels.Media;
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>Modelo com pelo menos um provedor pronto para uso (chave cadastrada e provedor habilitado).</summary>
public sealed record ModeloHabilitado(string ModelId, string Name, IReadOnlyList<AcessoViewModel> Accesses)
{
    public override string ToString() => Name;

    /// <summary>O modelo tem algum acesso que declara a capacidade (usado pelo filtro "o que fazer").</summary>
    public bool Has(string capabilityId) => Accesses.Any(a => a.Info.DeclaredCapabilities.Contains(capabilityId));
}

/// <summary>
/// Aba IA do painel esquerdo do editor: usa os modelos dos provedores habilitados direto do projeto. O clipe selecionado na linha do tempo
/// (arquivo inteiro) e as mídias da aba Biblioteca entram como entradas; o envio passa pelo mesmo serviço da Central de IAs Remotas e na
/// Nuvem (consentimento, orçamento, tarefas e consumo aparecem lá como se tivessem sido feitos por lá); e o resultado é revisto no monitor.
/// </summary>
public sealed partial class IaRemotaEditorViewModel : ObservableObject, IDisposable
{
    private readonly CentralDeIaServico _servico;
    private readonly TimelineViewModel _timeline;
    private readonly MediaLibraryViewModel _library;
    private readonly INavigationService _navigation;
    private readonly IServiceProvider _services;
    private readonly HashSet<Guid> _sent = [];
    private readonly HashSet<Guid> _autoInserted = [];
    private bool _refreshing;

    private readonly EditorUiState? _state;
    private RemoteFormDraft? _restore;

    public IaRemotaEditorViewModel(CentralDeIaServico servico, TimelineViewModel timeline, MediaLibraryViewModel library, INavigationService navigation, IServiceProvider services, EditorUiState? state = null)
    {
        _state = state;
        _restore = state?.RemoteForm;
        _servico = servico;
        _timeline = timeline;
        _library = library;
        _navigation = navigation;
        _services = services;
        Animar = new AnimarImagemViewModel(servico, timeline, navigation, state);
        _servico.Changed += OnServiceChanged;
        _timeline.Invalidated += OnTimelineInvalidated;
        _library.PropertyChanged += OnLibraryChanged;
        Refresh();
    }

    /// <summary>"Animar esta imagem": imagem para vídeo por qualquer modelo do catálogo que declare a capacidade (card no topo da aba).</summary>
    public AnimarImagemViewModel Animar { get; }

    public ObservableCollection<ModeloHabilitado> Models { get; } = [];

    /// <summary>Ações do filtro que antecede o campo "Modelo" (as mesmas ações rápidas da Visão geral da Central).</summary>
    public IReadOnlyList<AcaoRapida> Categories { get; } = AcoesRapidas.All;

    [ObservableProperty]
    public partial AcaoRapida? SelectedCategory { get; set; }

    /// <summary>Modelos habilitados que servem à ação escolhida: as opções do campo "Modelo".</summary>
    public ObservableCollection<ModeloHabilitado> FilteredModels { get; } = [];

    /// <summary>O campo "Modelo" só fica ativo depois de escolher o que fazer.</summary>
    public bool CanChooseModel => SelectedCategory is not null;

    public bool NoModelsForCategory => SelectedCategory is not null && FilteredModels.Count == 0;

    partial void OnSelectedCategoryChanged(AcaoRapida? value) => ApplyFilter();

    private void ApplyFilter()
    {
        var keep = SelectedModel?.ModelId;
        FilteredModels.Clear();
        if (SelectedCategory is { } category)
        {
            foreach (var m in Models.Where(m => m.Has(category.CapabilityId))) FilteredModels.Add(m);
            // A caixa zera a escolha ao trocar a lista: o modelo escolhido é reposto se ainda serve à ação.
            SelectedModel = FilteredModels.FirstOrDefault(m => m.ModelId == keep);
        }
        OnPropertyChanged(nameof(CanChooseModel));
        OnPropertyChanged(nameof(NoModelsForCategory));
    }

    /// <summary>Execuções enviadas por esta aba (a lista completa está em Tarefas, na Central).</summary>
    public ObservableCollection<TarefaViewModel> Runs { get; } = [];

    [ObservableProperty]
    public partial ModeloHabilitado? SelectedModel { get; set; }

    [ObservableProperty]
    public partial AcessoViewModel? SelectedAccess { get; set; }

    [ObservableProperty]
    public partial FormularioEndpointViewModel? Form { get; set; }

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    public bool HasModels => Models.Count > 0;

    public bool HasRuns => Runs.Count > 0;

    public bool HasSeveralAccesses => SelectedModel?.Accesses.Count > 1;

    /// <summary>Texto do clipe selecionado (arquivo inteiro) ou o aviso de que não há nenhum.</summary>
    public string SelectionText => SelectedClipAsset() is { } a
        ? Translator.F("Clipe selecionado: {0}", a.Name)
        : Translator.T("Nenhum clipe selecionado na linha do tempo.");

    public bool CanUseClip => Form is not null && SelectedClipAsset() is not null;

    public bool CanUseLibraryItem => Form is not null && _library.SelectedItem is not null;

    public string LibrarySelectionText => _library.SelectedItem is { } i
        ? Translator.F("Mídia selecionada na Biblioteca: {0}", i.Name)
        : Translator.T("Nenhuma mídia selecionada na aba Biblioteca.");

    // ------------------------------------------------------------ modelos e formulário

    /// <summary>Provedores do modelo escolhido, do mais barato ao mais caro: as opções da caixa "Provedor".</summary>
    public ObservableCollection<AcessoViewModel> AccessOptions { get; } = [];

    // A lista é atualizada no lugar (e antes de escolher o provedor): a caixa de seleção mantém o item escolhido.
    private void SyncAccessOptions()
    {
        AccessOptions.Clear();
        foreach (var a in SelectedModel?.Accesses ?? []) AccessOptions.Add(a);
    }

    partial void OnSelectedModelChanged(ModeloHabilitado? value)
    {
        SyncAccessOptions();
        OnPropertyChanged(nameof(HasSeveralAccesses));
        if (_refreshing) return;
        SelectedAccess = value?.Accesses.FirstOrDefault(a => a.CanUse);
    }

    partial void OnSelectedAccessChanged(AcessoViewModel? value)
    {
        if (Form is not null) Form.PropertyChanged -= OnFormChanged;
        Form = value?.Info.Endpoint is null ? null : new FormularioEndpointViewModel(value, _servico) { FieldsPerRow = 1 };
        if (Form is not null)
        {
            Form.PropertyChanged += OnFormChanged;
            if (!_refreshing) TryUseSelectedClip();
            RestoreValues();
        }
        NotifyInputs();
    }

    private void OnFormChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(FormularioEndpointViewModel.LastJob) || Form?.LastJob is not { } job) return;
        _sent.Add(job.Id);
        Message = Translator.T("Enviado. Quando a tarefa terminar, o resultado será adicionado à biblioteca do projeto e à linha do tempo. O andamento também aparece em Tarefas, na Central de IAs Remotas e na Nuvem.");
        RebuildRuns();
    }

    private void NotifyInputs()
    {
        OnPropertyChanged(nameof(SelectionText));
        OnPropertyChanged(nameof(CanUseClip));
        OnPropertyChanged(nameof(LibrarySelectionText));
        OnPropertyChanged(nameof(CanUseLibraryItem));
    }

    private void OnTimelineInvalidated(object? sender, EventArgs e) => NotifyInputs();

    private void OnLibraryChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MediaLibraryViewModel.SelectedItem)) NotifyInputs();
    }

    private void OnServiceChanged(object? sender, EventArgs e) => Refresh();

    /// <summary>Relê quais modelos estão habilitados (chave e provedor ligados) e o estado das execuções.</summary>
    public void Refresh()
    {
        if (_refreshing) return;
        _refreshing = true;
        try
        {
            var keepModel = SelectedModel?.ModelId ?? _restore?.ModelId;
            var keepAccess = SelectedAccess?.Info.Access.Id ?? _restore?.AccessId;
            var groups = _servico.VisibleAccesses
                .Select(a => new AcessoViewModel(a, _servico))
                .Where(a => a.CanUse && a.Info.Endpoint is not null)
                .GroupBy(a => a.Info.Model.Id)
                .Select(g => new ModeloHabilitado(g.Key, g.First().Info.Model.Name, [.. g.OrderBy(a => a.Info.Price?.UnitPrice ?? decimal.MaxValue).ThenBy(a => a.ProviderName, StringComparer.CurrentCultureIgnoreCase)]))
                .OrderBy(m => m.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
            var same = groups.Count == Models.Count && groups.Zip(Models).All(p => p.First.ModelId == p.Second.ModelId && p.First.Accesses.Count == p.Second.Accesses.Count);
            if (!same)
            {
                Models.Clear();
                foreach (var m in groups) Models.Add(m);
                SelectedModel = Models.FirstOrDefault(m => m.ModelId == keepModel);
                SelectedAccess = SelectedModel?.Accesses.FirstOrDefault(a => a.Info.Access.Id == keepAccess) ?? SelectedModel?.Accesses.FirstOrDefault();
                ApplyFilter();
            }
            OnPropertyChanged(nameof(HasModels));
        }
        finally
        {
            _refreshing = false;
        }
        RebuildRuns();
        NotifyInputs();
    }

    private void RebuildRuns()
    {
        Runs.Clear();
        foreach (var job in _servico.Jobs.Where(j => _sent.Contains(j.Id)).OrderByDescending(j => j.CreatedAt)) Runs.Add(new TarefaViewModel(job, _servico));
        OnPropertyChanged(nameof(HasRuns));
        InsertCompletedRuns();
    }

    /// <summary>
    /// Tarefa enviada por esta aba que acabou de ser concluída: o resultado entra sozinho na biblioteca do projeto e no fim da linha do
    /// tempo (uma vez por tarefa; Desfazer volta atrás). O arquivo também fica na Biblioteca de resultados das IAs.
    /// </summary>
    private void InsertCompletedRuns()
    {
        foreach (var run in Runs.Where(r => r.Job.Status == AiJobStatus.Completed && _autoInserted.Add(r.Job.Id)).ToList())
            _ = InsertCompletedAsync(run.Job.Id);
    }

    private async Task InsertCompletedAsync(Guid jobId)
    {
        try
        {
            Message = await _servico.ImportAndInsertResultAsync(jobId);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Message = Translator.T("Não foi possível adicionar o resultado à linha do tempo: ") + ex.Message;
        }
    }

    // ------------------------------------------------------------ entradas

    private Domain.Model.MediaAsset? SelectedClipAsset()
    {
        var sequence = _timeline.Sequence;
        var project = _timeline.Project;
        if (sequence is null || project is null || _timeline.Selection.Count == 0) return null;
        var clip = sequence.Tracks.SelectMany(t => t.Clips).FirstOrDefault(c => _timeline.Selection.Contains(c.Id));
        if (clip is null) return null;
        var asset = clip.MediaAssetId is { } id ? project.FindMedia(id) : null;
        return asset is not null && !string.IsNullOrWhiteSpace(asset.OriginalPath) && File.Exists(asset.OriginalPath) ? asset : null;
    }

    /// <summary>Coloca o arquivo no primeiro campo de arquivo que o aceita e ainda não tem esse arquivo; devolve falso se nenhum campo serve.</summary>
    private bool AddToFirstField(string name, string path)
    {
        if (Form is null) return false;
        foreach (var field in Form.Fields.Where(f => f.IsAsset && f.Parameter.Type == CloudParameterType.Asset))
        {
            if (!EntradasDeArquivo.Accepts(field.Parameter, path)) continue;
            if (EntradasDeArquivo.Paths(field.Value).Contains(path, StringComparer.OrdinalIgnoreCase)) return true;
            if (!field.CanPickMore && field.Parameter.MaxItems <= 1 && field.HasFiles) continue;
            field.AddFromLibraryCommand.Execute(new ItemDaBiblioteca(name, path));
            return true;
        }
        return false;
    }

    private void TryUseSelectedClip()
    {
        if (SelectedClipAsset() is { } asset) AddToFirstField(asset.Name, asset.OriginalPath);
    }

    [RelayCommand]
    private void UseClip()
    {
        if (SelectedClipAsset() is not { } asset) return;
        Message = AddToFirstField(asset.Name, asset.OriginalPath)
            ? Translator.F("O clipe \"{0}\" foi colocado como entrada.", asset.Name)
            : Translator.T("Este modelo não aceita esse tipo de arquivo como entrada.");
    }

    [RelayCommand]
    private void UseLibraryItem()
    {
        if (_library.SelectedItem?.Asset is not { } asset) return;
        if (string.IsNullOrWhiteSpace(asset.OriginalPath) || !File.Exists(asset.OriginalPath))
        {
            Message = Translator.T("O arquivo desta mídia não foi encontrado no disco.");
            return;
        }
        Message = AddToFirstField(asset.Name, asset.OriginalPath)
            ? Translator.F("A mídia \"{0}\" foi colocada como entrada.", asset.Name)
            : Translator.T("Este modelo não aceita esse tipo de arquivo como entrada.");
    }

    [RelayCommand]
    private void OpenCentral() => _navigation.NavigateTo<CentralDeIaViewModel>();

    // ------------------------------------------------------------ resultado no monitor do editor

    /// <summary>Visualizador do resultado (projeto temporário só dele); nulo quando nada está sendo revisto.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsReviewing))]
    public partial VisualizadorDeTestes? ReviewViewer { get; set; }

    [ObservableProperty]
    public partial string ReviewTitle { get; set; } = "";

    [ObservableProperty]
    public partial Guid ReviewJobId { get; set; }

    [ObservableProperty]
    public partial string ReviewMessage { get; set; } = "";

    public bool IsReviewing => ReviewViewer is not null;

    /// <summary>Baixa o resultado (se preciso) e o mostra no monitor do editor, sem tocar na linha do tempo do projeto.</summary>
    [RelayCommand]
    private async Task ReviewAsync(TarefaViewModel run)
    {
        CloseReview();
        var viewer = new VisualizadorDeTestes(_services);
        var message = await _servico.AddToTestLineAsync(run.Job.Id, viewer);
        if (message.Length > 0)
        {
            viewer.Dispose();
            Message = message;
            return;
        }
        ReviewJobId = run.Job.Id;
        ReviewTitle = Translator.F("Resultado da IA: {0}", run.Model);
        ReviewMessage = "";
        ReviewViewer = viewer;
    }

    [RelayCommand]
    private void CloseReview()
    {
        var viewer = ReviewViewer;
        ReviewViewer = null;
        viewer?.Dispose();
    }

    /// <summary>Importa o resultado para a biblioteca do projeto e o insere no fim da linha do tempo (Desfazer volta atrás).</summary>
    [RelayCommand]
    private async Task InsertAsync(TarefaViewModel run) => Message = await _servico.ImportAndInsertResultAsync(run.Job.Id);

    [RelayCommand]
    private async Task InsertReviewedAsync()
    {
        if (ReviewJobId == Guid.Empty) return;
        ReviewMessage = await _servico.ImportAndInsertResultAsync(ReviewJobId);
    }

    /// <summary>Devolve ao formulário o que o usuário tinha digitado antes de sair da tela (uma vez, no mesmo modelo e acesso).</summary>
    private void RestoreValues()
    {
        if (_restore is not { } draft || Form is null || SelectedModel?.ModelId != draft.ModelId || SelectedAccess?.Info.Access.Id != draft.AccessId) return;
        _restore = null;
        foreach (var field in Form.Fields)
            if (draft.Values.TryGetValue(field.Parameter.Name, out var value)) field.Value = value;
    }

    private void SaveDraft()
    {
        if (_state is null) return;
        _state.RemoteForm = Form is null || SelectedModel is null || SelectedAccess is null
            ? _restore
            : new RemoteFormDraft(SelectedModel.ModelId, SelectedAccess.Info.Access.Id,
                Form.Fields.ToDictionary(f => f.Parameter.Name, f => f.Value ?? "", StringComparer.Ordinal));
    }

    public void Dispose()
    {
        SaveDraft();
        Animar.Dispose();
        _servico.Changed -= OnServiceChanged;
        _timeline.Invalidated -= OnTimelineInvalidated;
        _library.PropertyChanged -= OnLibraryChanged;
        if (Form is not null) Form.PropertyChanged -= OnFormChanged;
        CloseReview();
    }
}
