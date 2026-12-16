// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Localization;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

// ================================================================== Comparador de preços

public sealed record LinhaDePreco(string Model, string Provider, string PriceText, bool IsCheapest);

/// <summary>Preços de uma mesma unidade de cobrança: só se comparam métricas da mesma unidade.</summary>
public sealed record GrupoDePreco(string Unit, IReadOnlyList<LinhaDePreco> Rows);

public sealed record OpcaoDeCapacidade(string Id, string Name);

public sealed partial class ComparadorViewModel : SecaoCentralDeIaViewModel
{
    public ComparadorViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : base(servico, page)
    {
        Capabilities = [.. servico.Accesses.SelectMany(a => a.Capabilities).Distinct().Order()];
        CapabilityOptions = [.. Capabilities.Select(c => new OpcaoDeCapacidade(c, CentralDeIaTexto.Capability(c)))];
        SelectedCapability = Capabilities.FirstOrDefault();
    }

    public override string Title => "Comparador";

    public IReadOnlyList<string> Capabilities { get; }

    /// <summary>Capacidades com o nome em linguagem comum, para a caixa de seleção.</summary>
    public IReadOnlyList<OpcaoDeCapacidade> CapabilityOptions { get; }

    public OpcaoDeCapacidade? SelectedOption
    {
        get => CapabilityOptions.FirstOrDefault(o => o.Id == SelectedCapability);
        set => SelectedCapability = value?.Id;
    }

    public string CapabilityName(string id) => CentralDeIaTexto.Capability(id);

    public string Note => "Só se comparam preços na mesma unidade de cobrança (por segundo, por imagem, por mil tokens…). Preços são estimativas; a cobrança vem do provedor.";

    [ObservableProperty]
    public partial string? SelectedCapability { get; set; }

    public ObservableCollection<GrupoDePreco> Groups { get; } = [];

    [ObservableProperty]
    public partial string Empty { get; set; } = "";

    partial void OnSelectedCapabilityChanged(string? value)
    {
        OnPropertyChanged(nameof(SelectedOption));
        Refresh();
    }

    public override void Refresh()
    {
        Groups.Clear();
        if (SelectedCapability is not { } capability) return;
        var candidates = Servico.Accesses.Where(a => a.IsUsable && Servico.HasAdapter(a.Provider.Id) && a.Price is not null && a.Capabilities.Contains(capability)).ToList();
        foreach (var g in candidates.GroupBy(a => (a.Price!.Unit, a.Price.Currency)).OrderBy(g => g.Key.Unit))
        {
            var ordered = g.OrderBy(a => a.Price!.UnitPrice).ToList();
            var cheapest = ordered[0].Price!.UnitPrice;
            Groups.Add(new GrupoDePreco(Translator.F("Por {0}", CentralDeIaTexto.Unit(g.Key.Unit)),
                [.. ordered.Select(a => new LinhaDePreco(Translator.T(a.Model.Name), a.ProviderLabel, a.PriceText, a.Price!.UnitPrice == cheapest))]));
        }
        Empty = Groups.Count == 0 ? "Nenhum acesso validado com preço para esta capacidade." : "";
    }
}

// ================================================================== Simulador de custos

public sealed partial class SimuladorViewModel : SecaoCentralDeIaViewModel
{
    public SimuladorViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : base(servico, page)
    {
        Options = [.. servico.Accesses.Where(a => a.IsUsable && servico.HasAdapter(a.Provider.Id))];
        Selected = Options.FirstOrDefault();
        Update();
    }

    public override string Title => "Simulador de custos";

    public IReadOnlyList<AcessoInfo> Options { get; }

    public string OptionLabel(AcessoInfo a) => $"{Translator.T(a.Model.Name)} — {a.ProviderLabel}";

    [ObservableProperty]
    public partial AcessoInfo? Selected { get; set; }

    /// <summary>Quantidade na unidade de cobrança do acesso (segundos, imagens, mil tokens…).</summary>
    [ObservableProperty]
    public partial decimal Quantity { get; set; } = 10;

    [ObservableProperty]
    public partial decimal Runs { get; set; } = 1;

    [ObservableProperty]
    public partial string UnitText { get; set; } = "";

    [ObservableProperty]
    public partial string ResultText { get; set; } = "";

    [ObservableProperty]
    public partial string AssumptionsText { get; set; } = "";

    [ObservableProperty]
    public partial string BudgetText { get; set; } = "";

    partial void OnSelectedChanged(AcessoInfo? value) => Update();

    partial void OnQuantityChanged(decimal value) => Update();

    partial void OnRunsChanged(decimal value) => Update();

    public override void Refresh() => Update();

    private void Update()
    {
        if (Selected is null)
        {
            ResultText = "Escolha um acesso para simular.";
            return;
        }
        UnitText = Selected.Price is null ? "" : UnidadeDeCobranca.AfterQuantity(Quantity, Selected.Price.Unit);
        var estimate = CentralDeIaServico.EstimateFor(Selected.Price, Math.Max(0, Quantity) * Math.Max(0, Runs));
        ResultText = estimate.Expected is null
            ? "Preço desconhecido: não é possível estimar."
            : $"Estimado: {CentralDeIaTexto.Money(estimate.Expected.Value, estimate.Currency)} (até {CentralDeIaTexto.Money(estimate.Maximum!.Value, estimate.Currency)})";
        AssumptionsText = string.Join(" ", estimate.Assumptions);
        var cloud = Servico.Cloud;
        BudgetText = cloud.MonthlyLimit is { } limit && estimate.Expected is { } expected
            ? $"Gasto no mês: {CentralDeIaTexto.Money(Servico.MonthSpent(DateTimeOffset.Now), cloud.BudgetCurrency)} de {CentralDeIaTexto.Money(limit, cloud.BudgetCurrency)}. " +
              (Servico.MonthSpent(DateTimeOffset.Now) + expected > limit ? "Esta simulação passaria do limite mensal." : "Dentro do limite mensal.")
            : "Sem limite mensal definido (Configurações de IA).";
    }
}

// ================================================================== Histórico de consumo

public sealed record TotalPorProvedor(string Provider, string Total);

/// <summary>Opção do filtro de provedor do histórico de consumo; <paramref name="Id"/> nulo = todos.</summary>
public sealed record FiltroProvedor(string? Id, string Name)
{
    public override string ToString() => Name;
}

public sealed partial class HistoricoViewModel : SecaoCentralDeIaViewModel
{
    public HistoricoViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : base(servico, page) => Refresh();

    public override string Title => "Histórico de consumo";

    public ObservableCollection<UsoRegistro> Entries { get; } = [];

    public ObservableCollection<TotalPorProvedor> Totals { get; } = [];

    /// <summary>Provedores do filtro: o primeiro item é "todos".</summary>
    public ObservableCollection<FiltroProvedor> ProviderOptions { get; } = [];

    /// <summary>Início do intervalo (padrão: primeiro dia do mês atual).</summary>
    [ObservableProperty]
    public partial DateTime? DateFrom { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

    /// <summary>Fim do intervalo, inclusive (padrão: hoje).</summary>
    [ObservableProperty]
    public partial DateTime? DateTo { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial FiltroProvedor? SelectedProvider { get; set; }

    private bool _loading;

    partial void OnDateFromChanged(DateTime? value) => Refresh();

    partial void OnDateToChanged(DateTime? value) => Refresh();

    partial void OnSelectedProviderChanged(FiltroProvedor? value) => Refresh();

    [ObservableProperty]
    public partial string MonthTotal { get; set; } = "";

    [ObservableProperty]
    public partial string Empty { get; set; } = "";

    public override void Refresh()
    {
        if (_loading) return;
        _loading = true;
        try
        {
            if (ProviderOptions.Count == 0 || ProviderOptions.Count != Servico.Catalog.Providers.Count + 1)
            {
                var keep = SelectedProvider?.Id;
                ProviderOptions.Clear();
                ProviderOptions.Add(new FiltroProvedor(null, Translator.T("Todos os provedores")));
                foreach (var p in Servico.Catalog.Providers.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)) ProviderOptions.Add(new FiltroProvedor(p.Id, CentralDeIaTexto.ProviderLabel(p.Name)));
                SelectedProvider = ProviderOptions.FirstOrDefault(o => o.Id == keep) ?? ProviderOptions[0];
            }
            var from = DateFrom ?? DateTime.MinValue.AddYears(1);
            var to = (DateTo ?? DateTime.MaxValue.AddYears(-1).Date).Date.AddDays(1);
            if (to <= from) to = from.Date.AddDays(1);
            var offset = DateTimeOffset.Now.Offset;
            var fromOffset = new DateTimeOffset(from.Date, offset);
            var toOffset = new DateTimeOffset(to, offset);
            var wanted = SelectedProvider?.Id;
            var entries = Servico.UsageBetween(fromOffset, toOffset).Where(u => wanted is null || u.ProviderId == wanted).ToList();
            Entries.Clear();
            foreach (var e in entries) Entries.Add(e);
            Totals.Clear();
            foreach (var g in entries.Where(u => u.Amount is not null).GroupBy(u => (u.ProviderName, u.Currency)))
                Totals.Add(new TotalPorProvedor(g.Key.ProviderName, CentralDeIaTexto.Money(g.Sum(u => u.Amount!.Value), g.Key.Currency)));
            MonthTotal = string.Join(" + ", entries.Where(u => u.Amount is not null).GroupBy(u => u.Currency)
                .Select(g => CentralDeIaTexto.Money(g.Sum(u => u.Amount!.Value), g.Key)).DefaultIfEmpty(CentralDeIaTexto.Money(0, Servico.Cloud.BudgetCurrency)));
            Empty = entries.Count == 0 ? "Nenhum consumo registrado neste período. Nada foi enviado à nuvem." : "";
        }
        finally
        {
            _loading = false;
        }
    }
}

// ================================================================== Tarefas

public sealed partial class TarefaViewModel(AiJobRecord job, CentralDeIaServico servico) : ObservableObject
{
    public AiJobRecord Job { get; } = job;

    public string Model => servico.Catalog.Models.FirstOrDefault(m => m.Id == Job.ModelId)?.Name ?? Job.ModelId;

    public string Provider => servico.Catalog.Providers.FirstOrDefault(p => p.Id == Job.ProviderId)?.Name ?? Job.ProviderId ?? "";

    public string StatusText => CentralDeIaTexto.JobStatus(Job.Status);

    /// <summary>Tarefa em execução: mostra o ícone girando ao lado do estado.</summary>
    public bool IsRunning => !TrackingStopped && Job.Status is AiJobStatus.Queued or AiJobStatus.Submitted or AiJobStatus.Running or AiJobStatus.Downloading or AiJobStatus.CancelRequested;

    /// <summary>Parou de acompanhar (o provedor não confirmou o cancelamento): ele ainda pode concluir e cobrar.</summary>
    public bool TrackingStopped => Job.Status == AiJobStatus.CancelRequested && Job.SafeErrorCode == MeuEditorDeVideo.Application.AI.AiJobManager.TrackingStoppedCode;

    public OrigemSelo Badge => OrigemSelo.Cloud(Provider);

    public string CostText => Job.ActualCost is { } a ? $"{CentralDeIaTexto.Money(a, Job.Currency)} (reportado)"
        : Job.EstimatedCost is { } e ? $"{CentralDeIaTexto.Money(e, Job.Currency)} (estimado)" : "";

    /// <summary>Tipo e nome do arquivo gerado (vazios até o resultado ser baixado).</summary>
    public string FileKindText => Enum.TryParse<MeuEditorDeVideo.Domain.Model.MediaKind>(Job.ResultMediaKind, out var kind)
        ? kind switch
        {
            MeuEditorDeVideo.Domain.Model.MediaKind.Video => Translator.T("Vídeo"),
            MeuEditorDeVideo.Domain.Model.MediaKind.Audio => Translator.T("Áudio"),
            MeuEditorDeVideo.Domain.Model.MediaKind.AnimatedGif => Translator.T("GIF animado"),
            _ => Translator.T("Imagem"),
        }
        : "";

    public string FileText => Job.ResultFileName is { Length: > 0 } name
        ? (FileKindText.Length > 0 ? FileKindText + " · " : "") + name
        : "";

    public bool HasFile => FileText.Length > 0;

    /// <summary>Concluída: o arquivo pode ir para a linha de tarefas (visualizador de testes).</summary>
    public bool CanTest => Job.Status == AiJobStatus.Completed;

    /// <summary>Concluída e com o editor aberto: importa para a biblioteca, se preciso, e insere na linha do tempo.</summary>
    public bool CanInsert => Job.Status == AiJobStatus.Completed && servico.CanInsert;

    /// <summary>Tarefa terminada (concluída, falha ou cancelada): pode ser excluída do histórico.</summary>
    public bool CanDelete => MeuEditorDeVideo.Application.AI.AiJobManager.IsFinal(Job.Status) || TrackingStopped;

    public bool CanCancel => Job.Status is AiJobStatus.Submitted or AiJobStatus.Running or AiJobStatus.Queued or AiJobStatus.Unknown || CancelRefused;

    /// <summary>O provedor recusou o cancelamento: a tarefa segue acompanhada.</summary>
    public bool CancelRefused => Job.Status == AiJobStatus.CancelRequested && Job.SafeErrorCode == MeuEditorDeVideo.Application.AI.AiJobManager.CancelRefusedCode;

    public string ErrorText => Job.SafeErrorCode switch
    {
        null => "",
        "offline" => "Sem conexão com a internet.",
        MeuEditorDeVideo.Application.AI.AiJobManager.CancelRefusedCode => Translator.T("O provedor recusou o cancelamento: a tarefa continua e o vídeo será baixado ao concluir (pode ser cobrada)."),
        MeuEditorDeVideo.Application.AI.AiJobManager.TrackingStoppedCode => Translator.T("O provedor não confirmou o cancelamento: a tarefa pode concluir e ser cobrada."),
        _ => Translator.T("O provedor não concluiu a tarefa.") + CentralDeIaTexto.ReasonSuffix(Job),
    };
}

public sealed partial class TarefasViewModel : SecaoCentralDeIaViewModel
{
    public TarefasViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : base(servico, page) => Refresh();

    public override string Title => "Tarefas";

    public ObservableCollection<TarefaViewModel> Items { get; } = [];

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    [ObservableProperty]
    public partial string Empty { get; set; } = "";

    public override void Refresh()
    {
        Items.Clear();
        var limit = DateTimeOffset.Now - CentralDeIaServico.JobRetention;
        foreach (var j in Servico.Jobs.Where(j => !MeuEditorDeVideo.Application.AI.AiJobManager.IsFinal(j.Status) || j.CreatedAt >= limit)) Items.Add(new TarefaViewModel(j, Servico));
        Empty = Items.Count == 0 ? "Nenhuma tarefa na nuvem. As operações locais não aparecem aqui." : "";
    }

    [RelayCommand]
    private async Task RefreshJobsAsync() => await Servico.RefreshJobsAsync();

    [RelayCommand]
    private async Task DeleteAsync(TarefaViewModel item)
    {
        var message = await Servico.RemoveJobAsync(item.Job.Id);
        if (message.Length > 0) Message = message;
    }

    [RelayCommand]
    private async Task ClearFinishedAsync()
    {
        var message = await Servico.RemoveFinishedJobsAsync();
        if (message.Length > 0) Message = message;
    }

    [RelayCommand]
    private async Task ClearFailedAsync()
    {
        var message = await Servico.RemoveFailedJobsAsync();
        if (message.Length > 0) Message = message;
    }

    [RelayCommand]
    private async Task CancelAsync(TarefaViewModel item) => Message = await Servico.CancelJobAsync(item.Job.Id);

    /// <summary>Visualizador de testes (monitor e linha de tarefas) da página; nulo quando a página não o criou.</summary>
    [ObservableProperty]
    public partial VisualizadorDeTestes? Viewer { get; set; }

    [RelayCommand]
    private async Task AddToTestLineAsync(TarefaViewModel item) => Message = await Servico.AddToTestLineAsync(item.Job.Id, Viewer);

    [RelayCommand]
    private async Task InsertResultAsync(TarefaViewModel item) => Message = await Servico.ImportAndInsertResultAsync(item.Job.Id);
}

// ================================================================== Configurações de IA

public sealed partial class ConfiguracoesIaViewModel : SecaoCentralDeIaViewModel
{
    public ConfiguracoesIaViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : base(servico, page) => Refresh();

    public override string Title => "Configurações de IA";

    [ObservableProperty]
    public partial bool CloudEnabled { get; set; }

    [ObservableProperty]
    public partial decimal? PerJobLimit { get; set; }

    [ObservableProperty]
    public partial decimal? DailyLimit { get; set; }

    [ObservableProperty]
    public partial decimal? MonthlyLimit { get; set; }

    [ObservableProperty]
    public partial bool BlockWhenPriceUnknown { get; set; } = true;

    [ObservableProperty]
    public partial string SecretStoreText { get; set; } = "";

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    public string CloudNotice => "A IA na nuvem vem desligada. Ligada, ainda é preciso habilitar cada provedor e cadastrar a chave de API dele; cada envio pede o seu consentimento.";

    public override void Refresh()
    {
        var c = Servico.Cloud;
        CloudEnabled = c.Enabled;
        PerJobLimit = c.PerJobLimit;
        DailyLimit = c.DailyLimit;
        MonthlyLimit = c.MonthlyLimit;
        BlockWhenPriceUnknown = c.BlockWhenPriceUnknown;
        SecretStoreText = Servico.SecretStoreAvailable
            ? "Cofre de credenciais do sistema disponível: as chaves de API ficam só nele."
            : "Cofre de credenciais do sistema indisponível: a nuvem não pode ser usada.";
    }

    [RelayCommand]
    private async Task ToggleCloudAsync()
    {
        await Servico.SetCloudEnabledAsync(!Servico.Cloud.Enabled);
        Message = Servico.Cloud.Enabled ? "Nuvem ligada." : "Nuvem desligada.";
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        await Servico.UpdateAsync(c => c with
        {
            PerJobLimit = PerJobLimit, DailyLimit = DailyLimit, MonthlyLimit = MonthlyLimit, BlockWhenPriceUnknown = BlockWhenPriceUnknown,
        });
        Message = "Configurações salvas.";
    }
}
