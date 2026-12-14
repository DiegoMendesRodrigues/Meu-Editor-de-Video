// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Localization;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>Região na lista do gerenciador: o nome, o código da documentação, o endereço usado e a explicação em linguagem comum.</summary>
public sealed record RegiaoOpcaoViewModel(string Id, string Name, string ProviderCode, string Description, string HostPattern, int ModelCount)
{
    public string Label => $"{Translator.T(Name)} ({ProviderCode})";
}

/// <summary>Região já configurada: Workspace, endereço, situação da última validação e os modelos disponíveis nela.</summary>
public sealed partial class RegiaoConfiguradaViewModel(GerenciadorDeRegioesViewModel owner, RegiaoOpcaoViewModel region, string workspaceId, string host,
    string status, IReadOnlyList<string> models) : ObservableObject
{
    public string RegionId => region.Id;

    public string Title => region.Label;

    public string WorkspaceText => Translator.F("Workspace: {0}", workspaceId);

    public string HostText => Translator.F("Endereço usado: {0}", host);

    public string StatusText { get; } = status;

    public string ModelsText { get; } = models.Count == 0
        ? Translator.T("Nenhum modelo do catálogo nesta região.")
        : Translator.F("Modelos nesta região ({0}): {1}", models.Count, string.Join(", ", models));

    [RelayCommand]
    private Task ValidateAsync() => owner.ValidateAsync(region.Id);

    [RelayCommand]
    private void Remove() => owner.Remove(region.Id);
}

/// <summary>
/// Gerenciador de Regiões do Provedor (Alibaba Model Studio): o usuário escolhe a região, informa o Workspace ID e a chave; o aplicativo
/// mostra os modelos da região, associa o endereço certo (tabela fixa do adaptador, nunca digitada), valida a conexão e guarda a
/// credencial no cofre do sistema, uma por região. A mesma chave não é aceita em duas regiões. A chave digitada é apagada daqui ao guardar.
/// </summary>
public sealed partial class GerenciadorDeRegioesViewModel : ObservableObject
{
    private readonly CentralDeIaServico _servico;
    private readonly ICloudRegionalProvider _regional;
    private readonly string _providerId;

    public GerenciadorDeRegioesViewModel(CentralDeIaServico servico, string providerId, ICloudRegionalProvider regional)
    {
        _servico = servico;
        _providerId = providerId;
        _regional = regional;
        Regions = [.. regional.Regions.Select(r => new RegiaoOpcaoViewModel(r.Id, r.Name, r.ProviderCode, r.Description,
            r.HostPattern, servico.ModelsInRegion(providerId, r.Id).Count))];
        SelectedRegion = Regions[0];
        Refresh();
    }

    public IReadOnlyList<RegiaoOpcaoViewModel> Regions { get; }

    public ObservableCollection<RegiaoConfiguradaViewModel> Configured { get; } = [];

    public bool HasConfigured => Configured.Count > 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HostPreview), nameof(ModelsPreview))]
    public partial RegiaoOpcaoViewModel? SelectedRegion { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HostPreview))]
    public partial string WorkspaceId { get; set; } = "";

    /// <summary>Chave digitada. Vai direto ao cofre e é apagada daqui; nunca é lida de volta.</summary>
    [ObservableProperty]
    public partial string NewKey { get; set; } = "";

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    public bool CanSave => _servico.SecretStoreAvailable;

    /// <summary>Endereço que será usado, montado pelo aplicativo a partir da região e do Workspace (nunca digitado).</summary>
    public string HostPreview => SelectedRegion is null ? ""
        : Translator.F("Endereço da região: {0}", SelectedRegion.HostPattern.Replace("{WorkspaceId}", _regional.IsValidWorkspaceId(NormalizeWorkspace(WorkspaceId)) ? NormalizeWorkspace(WorkspaceId) : "{WorkspaceId}", StringComparison.Ordinal));

    /// <summary>Modelos do catálogo que existem na região escolhida.</summary>
    public string ModelsPreview
    {
        get
        {
            if (SelectedRegion is null) return "";
            var models = _servico.ModelsInRegion(_providerId, SelectedRegion.Id);
            return models.Count == 0
                ? Translator.T("Nenhum modelo do catálogo nesta região.")
                : Translator.F("Modelos disponíveis nesta região ({0}): {1}", models.Count, string.Join(", ", models));
        }
    }

    // ---- ajuda: os identificadores da documentação do provedor, com a explicação de cada um --------------------------------

    [ObservableProperty]
    public partial bool ShowRegionHelp { get; set; }

    [ObservableProperty]
    public partial bool ShowWorkspaceHelp { get; set; }

    [ObservableProperty]
    public partial bool ShowKeyHelp { get; set; }

    [RelayCommand]
    private void ToggleRegionHelp() => ShowRegionHelp = !ShowRegionHelp;

    [RelayCommand]
    private void ToggleWorkspaceHelp() => ShowWorkspaceHelp = !ShowWorkspaceHelp;

    [RelayCommand]
    private void ToggleKeyHelp() => ShowKeyHelp = !ShowKeyHelp;

    public string RegionHelpTitle => Translator.T("Região");

    /// <summary>Lista de todas as regiões com o código usado na documentação do provedor, o endereço e a explicação.</summary>
    public string RegionHelpText =>
        Translator.T("O Alibaba separa os recursos por região: a chave de API, os modelos habilitados e o endereço precisam ser da MESMA região, e uma chave de uma região não funciona em outra. Escolha a região em que você criou o Workspace. O aplicativo escolhe sozinho o endereço certo; você não digita endereço nenhum.")
        + "\n\n" + string.Join("\n\n", Regions.Select(r => $"{r.Label}\n{Translator.T(r.Description)}\n{Translator.F("Endereço: {0}", r.HostPattern)}"));

    public string WorkspaceHelpTitle => Translator.T("Workspace ID");

    public string WorkspaceHelpText => Translator.T("O Workspace ID identifica o seu espaço de trabalho no Alibaba Cloud Model Studio e é a primeira parte do endereço da API. Para achá-lo, entre no console do Model Studio, abra Gerenciamento de Workspaces (Workspace Management) na região escolhida e copie o ID do workspace; se ainda não houver um, crie-o ali, escolhendo a região. Use só letras, números e hífen; se preferir, cole o \"API Host\" inteiro e o aplicativo usa só o começo dele. Não é o AccessKey ID (que começa com LTAI). Tóquio e Hong Kong exigem um Workspace próprio; o Workspace de uma região não vale em outra.");

    public string KeyHelpTitle => Translator.T("Chave de API");

    public string KeyHelpText => Translator.T("A chave de API (API Key) é criada no console do Model Studio, na mesma região e no mesmo Workspace escolhidos acima. As chaves de regiões diferentes são independentes: guarde uma chave por região. A chave é guardada só no cofre de credenciais do sistema e não é mostrada de novo; o aplicativo recusa a mesma chave em duas regiões.");

    // ---- ações -------------------------------------------------------------------------------------------------------------

    public void Refresh()
    {
        Configured.Clear();
        foreach (var id in _regional.ConfiguredRegions())
        {
            var region = Regions.First(r => r.Id == id);
            Configured.Add(new RegiaoConfiguradaViewModel(this, region, _regional.WorkspaceIdOf(id) ?? "", _regional.HostFor(id),
                StatusOf(_servico.RegionStatusOf(_providerId, id), _servico.RegionErrorOf(_providerId, id)), _servico.ModelsInRegion(_providerId, id)));
        }
        OnPropertyChanged(nameof(HasConfigured));
        OnPropertyChanged(nameof(CanSave));
        OnPropertyChanged(nameof(ModelsPreview));
    }

    private static string StatusOf(ProviderConnectionStatus? status, string? code = null) => WithCode(status switch
    {
        null => Translator.T("Credencial guardada; ainda não validada nesta sessão."),
        ProviderConnectionStatus.Connected => Translator.T("Conectada: a região aceitou a chave."),
        ProviderConnectionStatus.InvalidCredential => Translator.T("A região recusou a chave ou o Workspace. Confira se são desta região."),
        ProviderConnectionStatus.Limited => Translator.T("A chave não tem permissão ou o limite de uso foi atingido."),
        _ => Translator.T("Não foi possível falar com a região agora. Verifique a conexão e confira o Workspace ID (o começo do \"API Host\" do Model Studio)."),
    }, status, code);

    /// <summary>Acrescenta o código técnico da falha (sem texto do provedor) para o suporte e o diagnóstico; some quando está tudo certo.</summary>
    private static string WithCode(string message, ProviderConnectionStatus? status, string? code) =>
        status is ProviderConnectionStatus.Connected || string.IsNullOrEmpty(code) ? message : $"{message} [{code}]";

    /// <summary>
    /// Aceita o Workspace ID puro ou o "API Host" colado inteiro (com ou sem https://): fica só o primeiro rótulo do endereço.
    /// </summary>
    public static string NormalizeWorkspace(string? text)
    {
        var value = (text ?? "").Trim();
        // Só um endereço do Model Studio colado é reduzido; um ID com ponto continua inválido (não entra no endereço).
        if (!value.Contains("://", StringComparison.Ordinal) && !value.Contains(".maas.aliyuncs.com", StringComparison.OrdinalIgnoreCase)) return value;
        var scheme = value.IndexOf("://", StringComparison.Ordinal);
        if (scheme >= 0) value = value[(scheme + 3)..];
        var slash = value.IndexOfAny(['/', '?', '#']);
        if (slash >= 0) value = value[..slash];
        var dot = value.IndexOf('.', StringComparison.Ordinal);
        return dot > 0 ? value[..dot] : value;
    }

    /// <summary>O AccessKey ID da Alibaba Cloud (começa com LTAI) é outra credencial e não serve como Workspace ID.</summary>
    public static bool LooksLikeAccessKeyId(string workspace) => workspace.StartsWith("LTAI", StringComparison.OrdinalIgnoreCase);

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (SelectedRegion is null || IsBusy) return;
        var key = NewKey;
        var workspace = NormalizeWorkspace(WorkspaceId);
        if (LooksLikeAccessKeyId(workspace))
        {
            Message = Translator.T("Isto parece um AccessKey ID da Alibaba Cloud (começa com LTAI), não um Workspace ID. O Workspace ID é o começo do \"API Host\" que aparece em Gerenciamento de Workspaces (Workspace Management) do Model Studio.");
            return;
        }
        // A chave sai do campo antes de qualquer espera; se não for guardada, o usuário digita de novo.
        NewKey = "";
        IsBusy = true;
        try
        {
            var (saved, validation) = await _servico.SaveRegionAsync(_providerId, SelectedRegion.Id, workspace, key);
            Message = saved switch
            {
                RegionSaveOutcome.Saved => validation switch
                {
                    ProviderConnectionStatus.Connected => Translator.F("Região {0} conectada. A credencial foi guardada no cofre do sistema.", Translator.T(SelectedRegion.Name)),
                    ProviderConnectionStatus.InvalidCredential => Translator.T("Credencial guardada, mas a região recusou a chave ou o Workspace. Confira se os dois são desta região."),
                    _ => WithCode(Translator.T("Credencial guardada, mas não foi possível validar a região agora."), validation, _servico.RegionErrorOf(_providerId, SelectedRegion.Id)),
                },
                RegionSaveOutcome.SecretStoreUnavailable => Translator.T("O cofre do sistema não está disponível: a chave não foi guardada."),
                RegionSaveOutcome.InvalidWorkspaceId => Translator.T("Informe o Workspace ID desta região (só letras, números e hífen)."),
                RegionSaveOutcome.EmptyKey => Translator.T("Digite a chave de API."),
                RegionSaveOutcome.KeyBelongsToAnotherRegion => Translator.T("Esta chave já está guardada para outra região. As chaves de regiões diferentes são independentes: use a chave criada nesta região."),
                _ => Translator.T("Região desconhecida."),
            };
            if (saved == RegionSaveOutcome.Saved) WorkspaceId = "";
        }
        finally
        {
            IsBusy = false;
        }
        Refresh();
    }

    public async Task ValidateAsync(string regionId)
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            var status = await _servico.ValidateRegionAsync(_providerId, regionId);
            Message = StatusOf(status, _servico.RegionErrorOf(_providerId, regionId));
        }
        finally
        {
            IsBusy = false;
        }
        Refresh();
    }

    public void Remove(string regionId)
    {
        _servico.RemoveRegion(_providerId, regionId);
        Message = Translator.T("Região removida: a chave e o Workspace foram apagados do cofre.");
        Refresh();
    }
}
