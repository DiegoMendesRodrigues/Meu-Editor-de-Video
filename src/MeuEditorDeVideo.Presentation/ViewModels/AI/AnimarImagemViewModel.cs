// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>
/// Um acesso do catálogo que declara <see cref="CloudCapabilities.ImageToVideo"/>: o modelo, o provedor e qual parâmetro do endpoint recebe
/// a imagem. A escolha é por CAPACIDADE: nenhum provedor ou modelo é citado no código da interface.
/// </summary>
public sealed record OpcaoDeAnimacao(AcessoInfo Info, string ImageParameter, bool IsUsable)
{
    public override string ToString() => $"{Info.Model.Name} - {Info.ProviderLabel}";
}

/// <summary>Uma tarefa de animação (pendente, em andamento, concluída ou com falha) na lista da aba.</summary>
public sealed partial class AnimacaoViewModel(AiJobRecord job, CentralDeIaServico servico) : ObservableObject
{
    private readonly TarefaViewModel _task = new(job, servico);

    public AiJobRecord Job { get; } = job;

    public string Title => Translator.F("Animação com {0}", _task.Model);

    public string Provider => _task.Provider;

    public bool IsRunning => _task.IsRunning && !TrackingStopped;

    public string CostText => _task.CostText;

    /// <summary>Parou de acompanhar (cancelamento sem confirmação do provedor): o provedor ainda pode concluir e cobrar.</summary>
    public bool TrackingStopped => Job.Status == AiJobStatus.CancelRequested && Job.SafeErrorCode == AiJobManager.TrackingStoppedCode;

    public bool AutoPollingExpired => CentralDeIaServico.AutoPollingExpired(Job);

    public bool Imported => Job.ResultAssetId is not null;

    public string StatusText
    {
        get
        {
            if (_task.CancelRefused) return Translator.T("O provedor recusou o cancelamento: a tarefa continua e o vídeo será baixado ao concluir (pode ser cobrada).");
            if (TrackingStopped) return Translator.T("Acompanhamento interrompido: o provedor pode concluir e cobrar esta tarefa.");
            if (AutoPollingExpired) return Translator.T("Demorou mais que o esperado. Use \"Verificar agora\" para consultar o provedor.");
            if (Job.Status == AiJobStatus.Unknown)
                return Translator.T("Não foi possível confirmar o envio. Ele não será repetido sozinho: use \"Verificar agora\" para consultar o provedor.");
            if (Job.Status == AiJobStatus.Completed) return Imported ? Translator.T("Concluída: o vídeo está na biblioteca do projeto.") : Translator.T("Concluída. O vídeo ainda não foi importado.");
            if (Job.Status == AiJobStatus.Failed) return _task.ErrorText;
            return _task.StatusText;
        }
    }

    public bool CanCancel => !TrackingStopped && _task.CanCancel;

    public bool CanCheck => !MeuEditorDeVideo.Application.AI.AiJobManager.IsFinal(Job.Status) && Job.ProviderTaskId is not null;

    public bool CanImport => Job.Status == AiJobStatus.Completed && !Imported && servico.CanInsert;

    public bool CanDiscard => _task.CanDelete || TrackingStopped;
}

/// <summary>
/// "Animar esta imagem": transforma o clipe de imagem selecionado em vídeo por um modelo de IA remota que declare a capacidade
/// <see cref="CloudCapabilities.ImageToVideo"/> (qualquer provedor do catálogo com chave cadastrada, sem código novo aqui). Nada sai do
/// computador sem a confirmação do diálogo de consentimento (provedor, modelo, destino, custo, duração, resolução e aviso de envio à
/// nuvem). Tarefas são guardadas pelo gerenciador de tarefas (<c>nuvem/jobs.json</c>, sem chave nem prompt) e continuam depois de
/// reiniciar o aplicativo. O resultado vira uma NOVA mídia da biblioteca (com a origem gravada); o original não é tocado.
/// </summary>
public sealed partial class AnimarImagemViewModel : ObservableObject, IDisposable
{
    private static readonly string[] DurationNames = ["duration", "duracao"];
    private static readonly string[] ResolutionNames = ["resolution", "resolucao"];

    private readonly CentralDeIaServico _servico;
    private readonly TimelineViewModel _timeline;
    private readonly INavigationService _navigation;
    private readonly HashSet<Guid> _handled = [];
    private bool _refreshing;

    private readonly EditorUiState? _state;
    private string? _restoreOption;

    public AnimarImagemViewModel(CentralDeIaServico servico, TimelineViewModel timeline, INavigationService navigation, EditorUiState? state = null)
    {
        _state = state;
        if (state?.Animate is { } draft)
        {
            // Os valores entram antes da primeira leitura das opções: ela os mantém quando ainda valem para o modelo.
            _restoreOption = draft.AccessId;
            Prompt = draft.Prompt;
            Duration = draft.Duration;
            SelectedRegion = draft.Region;
            SelectedResolution = draft.Resolution;
        }
        _servico = servico;
        _timeline = timeline;
        _navigation = navigation;
        _servico.Changed += OnServiceChanged;
        _timeline.Invalidated += OnTimelineInvalidated;
        Refresh();
    }

    // ------------------------------------------------------------ opções (capacidade, não marca)

    /// <summary>Acessos do catálogo que declaram imagem para vídeo, têm um campo de imagem e estão prontos para uso (provedor ligado e com chave).</summary>
    public ObservableCollection<OpcaoDeAnimacao> Options { get; } = [];

    [ObservableProperty]
    public partial OpcaoDeAnimacao? SelectedOption { get; set; }

    /// <summary>Regiões com chave e Workspace guardados (só provedores que separam recursos por região, como o Alibaba Model Studio).</summary>
    public ObservableCollection<string> RegionOptions { get; } = [];

    [ObservableProperty]
    public partial string? SelectedRegion { get; set; }

    public bool HasRegions => RegionOptions.Count > 0;

    [ObservableProperty]
    public partial string Prompt { get; set; } = "";

    [ObservableProperty]
    public partial int Duration { get; set; }

    [ObservableProperty]
    public partial int MinDuration { get; set; }

    [ObservableProperty]
    public partial int MaxDuration { get; set; }

    public bool HasDuration => MaxDuration > 0;

    public ObservableCollection<string> Resolutions { get; } = [];

    [ObservableProperty]
    public partial string? SelectedResolution { get; set; }

    public bool HasResolutions => Resolutions.Count > 0;

    /// <summary>Insere o vídeo na linha do tempo logo depois do clipe original (padrão) ou só o guarda na biblioteca.</summary>
    [ObservableProperty]
    public partial bool InsertAfterClip { get; set; } = true;

    [ObservableProperty]
    public partial string EstimateText { get; set; } = "";

    [ObservableProperty]
    public partial string LimitsText { get; set; } = "";

    [ObservableProperty]
    public partial string DestinationText { get; set; } = "";

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    public bool HasOptions => Options.Count > 0;

    // ------------------------------------------------------------ a imagem selecionada

    private (Clip Clip, MediaAsset Asset)? SelectedClip()
    {
        var sequence = _timeline.Sequence;
        var project = _timeline.Project;
        if (sequence is null || project is null || _timeline.Selection.Count == 0) return null;
        var clip = sequence.Tracks.SelectMany(t => t.Clips).FirstOrDefault(c => _timeline.Selection.Contains(c.Id));
        var asset = clip?.MediaAssetId is { } id ? project.FindMedia(id) : null;
        return clip is null || asset is null ? null : (clip, asset);
    }

    /// <summary>Texto sobre a seleção: a imagem que será animada ou o motivo de não poder (só imagens; vídeo ainda não).</summary>
    public string SelectionText
    {
        get
        {
            if (SelectedClip() is not { } selected) return Translator.T("Selecione na linha do tempo um clipe de imagem para animar.");
            if (selected.Asset.Kind != MediaKind.Image)
                return Translator.T("Só imagens podem ser animadas por aqui. Para um vídeo, exporte o quadro como imagem e importe-o.");
            if (!CentralDeIaServico.IsLocalPath(selected.Asset.OriginalPath) || !File.Exists(selected.Asset.OriginalPath))
                return Translator.F("O arquivo da imagem \"{0}\" não foi encontrado no disco.", selected.Asset.Name);
            return Translator.F("Imagem selecionada: {0}", selected.Asset.Name);
        }
    }

    private MediaAsset? SelectedImage() =>
        SelectedClip() is { } s && s.Asset.Kind == MediaKind.Image && CentralDeIaServico.IsLocalPath(s.Asset.OriginalPath) && File.Exists(s.Asset.OriginalPath) ? s.Asset : null;

    /// <summary>Por que o botão está desabilitado agora (vazio = pode enviar).</summary>
    public string DisabledReason
    {
        get
        {
            if (!HasOptions) return NoOptionsReason();
            if (SelectedImage() is null) return SelectionText;
            if (SelectedOption is null) return Translator.T("Escolha o modelo.");
            if (RegionOptions.Count > 0 && SelectedRegion is null) return Translator.T("Escolha a região.");
            return "";
        }
    }

    public bool CanSend => DisabledReason.Length == 0;

    private string NoOptionsReason()
    {
        var candidates = Candidates().ToList();
        if (candidates.Count == 0) return Translator.T("Nenhum modelo do catálogo anima imagens.");
        var blocked = candidates.Select(c => new AcessoViewModel(c.Info, _servico).BlockedReason).FirstOrDefault(r => r.Length > 0);
        return Translator.T("Para animar uma imagem, ligue a nuvem e cadastre a chave de um provedor em Provedores.") + (blocked is { Length: > 0 } ? " " + Translator.T(blocked) : "");
    }

    // ------------------------------------------------------------ montagem das opções

    private IEnumerable<OpcaoDeAnimacao> Candidates() =>
        _servico.VisibleAccesses
            .Where(a => a.Endpoint is not null && a.DeclaredCapabilities.Contains(CloudCapabilities.ImageToVideo) && ImageParameterOf(a.Endpoint) is { } image && !NeedsOtherFile(a.Endpoint, image))
            .Select(a => new OpcaoDeAnimacao(a, ImageParameterOf(a.Endpoint!)!, new AcessoViewModel(a, _servico).CanUse));

    /// <summary>
    /// O endpoint exige outro arquivo além da imagem a animar (ex.: quadro final no primeiro/último quadro)? O cartão só tem uma imagem, então
    /// esse endpoint não serve aqui (ele continua disponível na aba IA remota, onde cada arquivo é escolhido).
    /// </summary>
    public static bool NeedsOtherFile(CloudEndpoint endpoint, string imageParameter) =>
        endpoint.Parameters.Any(p => p.Type == CloudParameterType.Asset && p.Required && !string.Equals(p.Name, imageParameter, StringComparison.Ordinal));

    /// <summary>
    /// O campo de imagem que recebe a imagem a animar: o primeiro campo de arquivo de imagem que não seja quadro final, referência ou
    /// imagem intermediária; se o endpoint só tem campos de referência, o primeiro deles. Os catálogos nomeiam o campo de formas diferentes
    /// (<c>first_frame</c>, <c>img_url</c>, <c>image_url</c>, <c>frameImages</c>…): o nome vem do catálogo, não da interface.
    /// </summary>
    public static string? ImageParameterOf(CloudEndpoint? endpoint)
    {
        var images = endpoint?.Parameters.Where(p => p.Type == CloudParameterType.Asset && (p.AssetKinds.Count == 0 || p.AssetKinds.Contains("image"))).ToList() ?? [];
        static bool Secondary(CloudEndpointParameter p) =>
            p.Name.Contains("last", StringComparison.OrdinalIgnoreCase) || p.Name.Contains("end", StringComparison.OrdinalIgnoreCase)
            || p.Name.Contains("ref", StringComparison.OrdinalIgnoreCase) || p.Name.Contains("middle", StringComparison.OrdinalIgnoreCase);
        return (images.FirstOrDefault(p => !Secondary(p)) ?? images.FirstOrDefault())?.Name;
    }

    /// <summary>Relê as opções (chave, provedor e região), as tarefas e a seleção. Chamado quando a Central ou a linha do tempo muda.</summary>
    public void Refresh()
    {
        if (_refreshing) return;
        _refreshing = true;
        try
        {
            var keep = SelectedOption?.Info.Access.Id ?? _restoreOption;
            var usable = Candidates().Where(o => o.IsUsable)
                .OrderBy(o => o.Info.Price?.UnitPrice ?? decimal.MaxValue).ThenBy(o => o.ToString(), StringComparer.CurrentCultureIgnoreCase).ToList();
            var same = usable.Count == Options.Count && usable.Zip(Options).All(p => p.First.Info.Access.Id == p.Second.Info.Access.Id);
            if (!same)
            {
                Options.Clear();
                foreach (var o in usable) Options.Add(o);
            }
            SelectedOption = Options.FirstOrDefault(o => o.Info.Access.Id == keep) ?? Options.FirstOrDefault();
            OnPropertyChanged(nameof(HasOptions));
        }
        finally
        {
            _refreshing = false;
        }
        ApplyOption();
        RebuildTasks();
        NotifySelection();
    }

    partial void OnSelectedOptionChanged(OpcaoDeAnimacao? value)
    {
        if (!_refreshing) ApplyOption();
    }

    private CloudEndpointParameter? Find(CloudEndpoint endpoint, string[] names) =>
        endpoint.Parameters.FirstOrDefault(p => names.Contains(p.Name, StringComparer.OrdinalIgnoreCase));

    /// <summary>Ajusta região, duração e resolução aos limites do modelo escolhido.</summary>
    private void ApplyOption()
    {
        var option = SelectedOption;
        RegionOptions.Clear();
        Resolutions.Clear();
        MinDuration = MaxDuration = 0;
        if (option?.Info.Endpoint is not { } endpoint)
        {
            SelectedRegion = null;
            SelectedResolution = null;
            LimitsText = "";
            UpdateTexts();
            return;
        }
        var providerId = option.Info.Provider.Id;
        if (endpoint.Parameters.FirstOrDefault(p => p.Name == "region" && p.Type == CloudParameterType.Choice) is { } region)
        {
            var adjusted = _servico.AdjustParameter(providerId, region);
            // Só regiões em que o modelo existe e que têm chave e Workspace guardados.
            foreach (var r in adjusted.Choices.Where(c => option.Info.Access.Regions.Count == 0 || option.Info.Access.Regions.Contains(c, StringComparer.Ordinal))) RegionOptions.Add(r);
            SelectedRegion = RegionOptions.Contains(SelectedRegion ?? "") ? SelectedRegion : RegionOptions.FirstOrDefault();
        }
        else
        {
            SelectedRegion = null;
        }
        if (Find(endpoint, DurationNames) is { Type: CloudParameterType.Integer } duration)
        {
            MinDuration = (int)(duration.Min ?? 1);
            MaxDuration = (int)(duration.Max ?? MinDuration);
            var wanted = int.TryParse(duration.Default, NumberStyles.Integer, CultureInfo.InvariantCulture, out var d) ? d : 5;
            Duration = Math.Clamp(Duration > 0 ? Duration : wanted, MinDuration, MaxDuration);
        }
        if (Find(endpoint, ResolutionNames) is { Type: CloudParameterType.Choice } resolution)
        {
            foreach (var c in resolution.Choices) Resolutions.Add(c);
            SelectedResolution = Resolutions.Contains(SelectedResolution ?? "") ? SelectedResolution : (resolution.Default is { } def && Resolutions.Contains(def) ? def : Resolutions.FirstOrDefault());
        }
        else
        {
            SelectedResolution = null;
        }
        OnPropertyChanged(nameof(HasRegions));
        OnPropertyChanged(nameof(HasDuration));
        OnPropertyChanged(nameof(HasResolutions));
        UpdateTexts();
    }

    partial void OnSelectedRegionChanged(string? value) => UpdateTexts();

    partial void OnDurationChanged(int value) => UpdateTexts();

    partial void OnSelectedResolutionChanged(string? value) => UpdateTexts();

    partial void OnPromptChanged(string value) => UpdateTexts();

    /// <summary>Os valores do pedido a partir da tela: padrões do endpoint, região, prompt, duração, resolução e a imagem (caminho que fica no aplicativo).</summary>
    private Dictionary<string, string>? BuildValues(string? imagePath)
    {
        if (SelectedOption?.Info.Endpoint is not { } endpoint) return null;
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var p in endpoint.Parameters.Where(p => p.Type != CloudParameterType.Asset && !string.IsNullOrWhiteSpace(p.Default)))
            values[p.Name] = p.Default!;
        if (SelectedRegion is { } region) values["region"] = region;
        if (!string.IsNullOrWhiteSpace(Prompt) && endpoint.Parameters.Any(p => p.Name == "prompt")) values["prompt"] = Prompt.Trim();
        if (Find(endpoint, DurationNames) is { } d && HasDuration) values[d.Name] = Duration.ToString(CultureInfo.InvariantCulture);
        if (Find(endpoint, ResolutionNames) is { } r && SelectedResolution is { } res) values[r.Name] = res;
        if (imagePath is not null) values[SelectedOption.ImageParameter] = imagePath;
        return values;
    }

    private void UpdateTexts()
    {
        if (SelectedOption is not { } option || BuildValues(null) is not { } values)
        {
            EstimateText = "";
            DestinationText = "";
            LimitsText = "";
            OnPropertyChanged(nameof(DisabledReason));
            OnPropertyChanged(nameof(CanSend));
            return;
        }
        var estimate = CentralDeIaServico.EstimateFor(option.Info, values);
        EstimateText = estimate.Expected is null
            ? Translator.T("Preço não confirmado: o provedor cobra no envio e o custo não pode ser estimado.")
            : Translator.F("Custo estimado: {0} (até {1}). A cobrança vem do provedor.", CentralDeIaTexto.Money(estimate.Expected.Value, estimate.Currency), CentralDeIaTexto.Money(estimate.Maximum ?? estimate.Expected.Value, estimate.Currency));
        var host = _servico.DestinationHost(option.Info, SelectedRegion);
        DestinationText = Translator.F("A imagem SERÁ ENVIADA ao provedor {0} (modelo {1}){2}.", option.Info.ProviderLabel, option.Info.Model.Name,
            host.Length > 0 ? Translator.F(", no endereço {0}", host) : "");
        LimitsText = HasDuration ? Translator.F("Duração de {0} a {1} segundos.", MinDuration, MaxDuration) : "";
        OnPropertyChanged(nameof(DisabledReason));
        OnPropertyChanged(nameof(CanSend));
    }

    private void NotifySelection()
    {
        OnPropertyChanged(nameof(SelectionText));
        OnPropertyChanged(nameof(DisabledReason));
        OnPropertyChanged(nameof(CanSend));
    }

    private void OnTimelineInvalidated(object? sender, EventArgs e) => NotifySelection();

    private void OnServiceChanged(object? sender, EventArgs e) => Refresh();

    // ------------------------------------------------------------ envio (com confirmação)

    /// <summary>
    /// Pede o consentimento (diálogo com provedor, modelo, destino, custo estimado, duração, resolução e o aviso de envio à nuvem) e só
    /// então envia. Recusa, falta de chave, nuvem desligada, orçamento e falhas de rede voltam como mensagem; nada é enviado sem o "sim".
    /// </summary>
    [RelayCommand]
    private async Task AnimateAsync()
    {
        if (!CanSend || SelectedOption is not { } option || SelectedClip() is not { } selected || SelectedImage() is not { } image || BuildValues(MeuEditorDeVideo.Presentation.Media.ImagemParaEnvio.Prepare(image.OriginalPath)) is not { } values)
        {
            Message = DisabledReason;
            return;
        }
        var seconds = HasDuration ? Translator.F("{0} s", Duration) : "";
        var details = string.Join(", ", new[] { seconds, SelectedResolution ?? "", SelectedRegion is { } r ? Translator.F("região {0}", r) : "" }.Where(t => t.Length > 0));
        var purpose = Translator.F("Animar a imagem \"{0}\" e gerar um vídeo ({1})", image.Name, details);
        var context = new AiJobEditContext(AiEditActions.AnimateImage, image.Id, selected.Clip.Id, InsertAfterClip ? AiEditPlacements.AfterClip : AiEditPlacements.LibraryOnly);
        var response = await _servico.SendAsync(option.Info, values, purpose, editContext: context);
        Message = Translator.T(response.Mensagem);
        if (response.Enviado)
            Message = Translator.T("Enviado ao provedor. Você pode continuar editando: quando o vídeo ficar pronto, ele entra na biblioteca do projeto e, se você escolheu, na linha do tempo. O andamento aparece abaixo e em Tarefas, na Central.");
        RebuildTasks();
    }

    [RelayCommand]
    private void OpenProviders() => _navigation.NavigateTo<CentralDeIaViewModel>();

    // ------------------------------------------------------------ tarefas (também as que sobraram de antes de reiniciar)

    public ObservableCollection<AnimacaoViewModel> Tasks { get; } = [];

    public bool HasTasks => Tasks.Count > 0;

    private void RebuildTasks()
    {
        Tasks.Clear();
        foreach (var job in _servico.Jobs.Where(j => j.EditContext?.Action == AiEditActions.AnimateImage).OrderByDescending(j => j.CreatedAt))
            Tasks.Add(new AnimacaoViewModel(job, _servico));
        OnPropertyChanged(nameof(HasTasks));
        ProcessCompleted();
    }

    /// <summary>
    /// Tarefa concluída cujo clipe de origem está no projeto aberto: importa o resultado como mídia nova e, se foi pedido, insere depois do
    /// clipe (uma tentativa por tarefa e sessão; falhas aparecem na mensagem e o botão "Importar" tenta de novo).
    /// </summary>
    private void ProcessCompleted()
    {
        foreach (var task in Tasks.Where(t => t.Job.Status == AiJobStatus.Completed && !t.Imported && _servico.HasSourceClip(t.Job) && _handled.Add(t.Job.Id)).ToList())
            _ = ImportAsync(task.Job.Id);
    }

    [RelayCommand]
    private async Task ImportAsync(Guid jobId)
    {
        try
        {
            var job = _servico.Jobs.FirstOrDefault(j => j.Id == jobId);
            if (job is null) return;
            var imported = await _servico.ImportResultAsync(jobId);
            if (_servico.Jobs.FirstOrDefault(j => j.Id == jobId)?.ResultAssetId is null)
            {
                Message = Translator.T(imported);
                return;
            }
            Message = job.EditContext?.Placement == AiEditPlacements.AfterClip ? _servico.InsertAfterSourceClip(jobId) : Translator.T("O vídeo foi importado para a biblioteca do projeto.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Message = Translator.T("Não foi possível importar o vídeo: ") + ex.Message;
        }
        RebuildTasks();
    }

    [RelayCommand]
    private async Task ImportTaskAsync(AnimacaoViewModel task) => await ImportAsync(task.Job.Id);

    /// <summary>Consulta o provedor agora (retomar uma tarefa que ficou pendente, sem esperar a próxima rodada).</summary>
    [RelayCommand]
    private async Task CheckAsync()
    {
        await _servico.RefreshJobsAsync();
        Message = Translator.T("Tarefas consultadas no provedor.");
    }

    [RelayCommand]
    private async Task CancelAsync(AnimacaoViewModel task)
    {
        var message = await _servico.CancelJobAsync(task.Job.Id);
        if (message.Length > 0) Message = Translator.T(message);
        RebuildTasks();
    }

    [RelayCommand]
    private async Task DiscardAsync(AnimacaoViewModel task)
    {
        var message = await _servico.RemoveJobAsync(task.Job.Id);
        if (message.Length > 0) Message = message;
        RebuildTasks();
    }

    public void Dispose()
    {
        if (_state is not null && SelectedOption is { } option)
            _state.Animate = new AnimateDraft(option.Info.Access.Id, SelectedRegion, Prompt, Duration, SelectedResolution);
        _servico.Changed -= OnServiceChanged;
        _timeline.Invalidated -= OnTimelineInvalidated;
    }
}
