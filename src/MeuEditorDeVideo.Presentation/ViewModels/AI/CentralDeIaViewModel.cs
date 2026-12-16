// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Services;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>Selo de origem do processamento: deixa claro se algo ficou no computador ou foi enviado a um provedor.</summary>
public sealed record OrigemSelo(string Text, bool IsCloud)
{
    public static OrigemSelo Local { get; } = new("Processado localmente", false);

    public static OrigemSelo Cloud(string providerName) => new($"Enviado ao provedor {providerName}", true);
}

/// <summary>Seção (aba) da Central de IA.</summary>
public abstract class SecaoCentralDeIaViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : ObservableObject
{
    protected CentralDeIaServico Servico { get; } = servico;

    protected CentralDeIaViewModel Page { get; } = page;

    public abstract string Title { get; }

    /// <summary>Há chave de API de pelo menos um provedor: libera as ações rápidas, o comparador e o simulador.</summary>
    public bool HasAnyKey => Servico.HasAnyKey;

    /// <summary>Dica dos controles desativados por falta de chave (nulo quando estão ativos, para não mostrar dica nenhuma).</summary>
    public string? NoProviderTip => HasAnyKey ? null : "Nenhum provedor habilitado";

    public void NotifyKeyState()
    {
        OnPropertyChanged(nameof(HasAnyKey));
        OnPropertyChanged(nameof(NoProviderTip));
    }

    /// <summary>Relê o estado (preferências, chaves, tarefas, consumo) depois de qualquer mudança.</summary>
    public virtual void Refresh()
    {
    }
}

/// <summary>
/// Central de IA: página aberta por Ferramentas › Central de IA. Reúne local e nuvem, mas separa os dois: a nuvem vem
/// desligada e nada é enviado sem consentimento. Os dados vêm de <see cref="ICentralDeIaFonte"/> (na fase 3, fictícios).
/// </summary>
public sealed partial class CentralDeIaViewModel : PageViewModel, IDisposable
{
    private readonly CentralDeIaServico _servico;
    private readonly INavigationService _navigation;

    private readonly IServiceProvider? _services;
    private VisualizadorDeTestes? _viewer;
    private VisualizadorDeTestes? _libraryViewer;

    public CentralDeIaViewModel(CentralDeIaServico servico, INavigationService navigation, IServiceProvider? services = null)
    {
        _servico = servico;
        _navigation = navigation;
        _services = services;
        Overview = new VisaoGeralViewModel(servico, this);
        Providers = new ProvedoresViewModel(servico, this);
        Catalog = new CatalogoViewModel(servico, this);
        Comparer = new ComparadorViewModel(servico, this);
        Simulator = new SimuladorViewModel(servico, this);
        History = new HistoricoViewModel(servico, this);
        Jobs = new TarefasViewModel(servico, this);
        Library = new BibliotecaViewModel(servico, this);
        Settings = new ConfiguracoesIaViewModel(servico, this);
        Sections = [Overview, Library, Providers, Catalog, Comparer, Simulator, History, Jobs, Settings];
        SelectedSection = Overview;
        Refresh();
    }

    public VisaoGeralViewModel Overview { get; }

    public ProvedoresViewModel Providers { get; }

    public CatalogoViewModel Catalog { get; }

    public ComparadorViewModel Comparer { get; }

    public SimuladorViewModel Simulator { get; }

    public HistoricoViewModel History { get; }

    public TarefasViewModel Jobs { get; }

    public BibliotecaViewModel Library { get; }

    public ConfiguracoesIaViewModel Settings { get; }

    public IReadOnlyList<SecaoCentralDeIaViewModel> Sections { get; }

    [ObservableProperty]
    public partial SecaoCentralDeIaViewModel SelectedSection { get; set; }

    [ObservableProperty]
    public partial string CloudStatus { get; set; } = "";

    [ObservableProperty]
    public partial string BudgetText { get; set; } = "";

    /// <summary>Gasto do mês sobre o limite mensal, de 0 a 100 (0 quando não há limite).</summary>
    [ObservableProperty]
    public partial double BudgetPercent { get; set; }

    public bool IsTestData => _servico.IsTestData;

    public string TestDataNotice => "Dados de teste: modelos, provedores e preços desta tela são fictícios, e o provedor é simulado (nada é enviado pela internet).";

    public override void OnNavigatedTo()
    {
        _servico.Changed += OnServiceChanged;
        _ = _servico.RefreshBalancesAsync();
        // O visualizador de testes é um projeto à parte, só da página: criado aqui e descartado ao sair (libera vídeo e áudio).
        if (_viewer is null && _services is not null)
        {
            _viewer = new VisualizadorDeTestes(_services);
            Jobs.Viewer = _viewer;
            // Cada aba tem a sua linha de tarefas: o que se insere numa não aparece na outra.
            _libraryViewer = new VisualizadorDeTestes(_services);
            Library.Viewer = _libraryViewer;
        }
        Refresh();
        // Depois de reiniciar, volta a acompanhar as tarefas que ficaram abertas (uma vez por sessão).
        _ = _servico.ResumeAsync();
    }

    public override void OnNavigatedFrom()
    {
        _servico.Changed -= OnServiceChanged;
        Dispose();
    }

    /// <summary>Descarta o visualizador de testes (libera vídeo e áudio).</summary>
    public void Dispose()
    {
        Jobs.Viewer = null;
        Library.Viewer = null;
        _viewer?.Dispose();
        _viewer = null;
        _libraryViewer?.Dispose();
        _libraryViewer = null;
    }

    private void OnServiceChanged(object? sender, EventArgs e) => Refresh();

    public void Refresh()
    {
        var cloud = _servico.Cloud;
        CloudStatus = cloud.Enabled ? "Nuvem ligada" : "Nuvem desligada";
        var spent = _servico.MonthSpent(DateTimeOffset.Now);
        var currency = cloud.BudgetCurrency;
        // "valor / mês (…)": o gasto do mês corrente, com o nome do mês no idioma da interface.
        var month = DateTime.Now.ToString("MMMM", System.Globalization.CultureInfo.CurrentUICulture);
        BudgetText = cloud.MonthlyLimit is { } limit
            ? Translator.F("{0} / {1} (limite {2})", CentralDeIaTexto.Money(spent, currency), month, CentralDeIaTexto.Money(limit, currency))
            : Translator.F("{0} / {1} (sem limite mensal)", CentralDeIaTexto.Money(spent, currency), month);
        BudgetPercent = cloud.MonthlyLimit is { } l and > 0 ? Math.Min(100, (double)(spent / l * 100)) : 0;
        foreach (var section in Sections)
        {
            section.Refresh();
            section.NotifyKeyState();
        }
    }

    public void Show(SecaoCentralDeIaViewModel section) => SelectedSection = section;

    [RelayCommand]
    private void BackToEditor() => _navigation.NavigateTo<EditorViewModel>();

    [RelayCommand]
    private void OpenSettings() => SelectedSection = Settings;

    [RelayCommand]
    private void OpenSimulator() => SelectedSection = Simulator;
}

// ================================================================== Visão geral

/// <summary>Atalho da visão geral: abre o catálogo já filtrado por uma capacidade.</summary>
public sealed record AcaoRapida(string Title, string Description, string CapabilityId);

/// <summary>Um grupo de ações rápidas, com o título que aparece acima dos botões.</summary>
public sealed record GrupoDeAcoes(string Title, IReadOnlyList<AcaoRapida> Actions);

/// <summary>As ações rápidas (grupos e capacidades): usadas pelos botões da Visão geral e pelo filtro da aba IA Remota do editor.</summary>
public static class AcoesRapidas
{
    public static IReadOnlyList<GrupoDeAcoes> Groups { get; } =
    [
        new("Criar",
        [
            new("Criar vídeo", "A partir de uma descrição", CloudCapabilities.TextToVideo),
            new("Criar imagem", "A partir de uma descrição", CloudCapabilities.TextToImage),
            new("Criar roteiro", "Roteiros e textos para narração", CloudCapabilities.TextGeneration),
            new("Narração (TTS)", "Gerar voz para o vídeo", CloudCapabilities.TextToSpeech),
            new("Criar música", "Trilha a partir de uma descrição", CloudCapabilities.MusicGeneration),
            new("Efeitos sonoros", "Sons a partir de uma descrição", CloudCapabilities.SoundEffects),
            new("Vídeo com avatar", "Um avatar falando o seu texto", CloudCapabilities.AvatarGeneration),
        ]),
        new("Transformar",
        [
            new("Animar imagem", "Transformar uma imagem em vídeo", CloudCapabilities.ImageToVideo),
            new("Transformar imagem", "Editar uma imagem que você tem", CloudCapabilities.ImageToImage),
            new("Transformar vídeo", "Editar ou estender um vídeo", CloudCapabilities.VideoToVideo),
            new("Ampliar", "Mais resolução e nitidez", CloudCapabilities.Upscale),
            new("Remover fundo", "De uma imagem ou de um vídeo", CloudCapabilities.BackgroundRemoval),
        ]),
        new("Voz e áudio",
        [
            new("Transcrever fala", "Legendas a partir do áudio", CloudCapabilities.SpeechToText),
            new("Isolar voz", "Separar a voz e reduzir o ruído", CloudCapabilities.AudioIsolation),
            new("Trocar a voz", "Refazer uma gravação com outra voz", CloudCapabilities.VoiceConversion),
            new("Sincronizar lábios", "Ajustar a boca a um novo áudio", CloudCapabilities.LipSync),
            new("Traduzir e dublar", "Um vídeo em outro idioma", CloudCapabilities.VideoTranslation),
        ]),
    ];

    /// <summary>Todas as ações, na ordem dos grupos.</summary>
    public static IReadOnlyList<AcaoRapida> All => [.. Groups.SelectMany(g => g.Actions)];
}

public sealed partial class VisaoGeralViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : SecaoCentralDeIaViewModel(servico, page)
{
    public override string Title => "Visão geral";

    public OrigemSelo LocalBadge => OrigemSelo.Local;

    public OrigemSelo CloudBadge => OrigemSelo.Cloud("escolhido");

    /// <summary>A caixa de informação aparece até o usuário fechá-la (a escolha fica gravada nas configurações).</summary>
    [ObservableProperty]
    public partial bool ShowInfoNotice { get; set; } = true;

    [RelayCommand]
    private async Task DismissInfoAsync()
    {
        await Servico.DismissInfoNoticeAsync();
        ShowInfoNotice = false;
    }

    public string LocalText => "IA local (remover fundo, legendas, rastreamento…) roda só neste computador e não envia nada pela internet.";

    public string CloudText => "IA na nuvem envia o texto, imagens ou trechos escolhidos a um provedor, só depois do seu consentimento a cada operação, e é cobrada pelo provedor.";

    public string SubscriptionNotice => CentralDeIaAvisos.Subscriptions;

    /// <summary>Mesma regra da tela Provedores: o aviso só aparece enquanto nenhuma chave de API foi guardada.</summary>
    [ObservableProperty]
    public partial bool ShowSubscriptionNotice { get; set; } = true;

    /// <summary>As ações rápidas em três grupos (criar, transformar, voz e áudio); cada botão abre o catálogo filtrado por uma capacidade.</summary>
    public IReadOnlyList<GrupoDeAcoes> QuickGroups => AcoesRapidas.Groups;

    /// <summary>Todos os botões, na ordem dos grupos.</summary>
    public IReadOnlyList<AcaoRapida> QuickActions => [.. QuickGroups.SelectMany(g => g.Actions)];

    [ObservableProperty]
    public partial string Summary { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CloudTitle))]
    public partial bool CloudEnabled { get; set; }

    /// <summary>Título do cartão da nuvem: acompanha o estado (a nuvem vem desligada, mas o usuário pode ligá-la).</summary>
    public string CloudTitle => CloudEnabled ? "Nuvem ligada" : "Nuvem desligada";

    public override void Refresh()
    {
        CloudEnabled = Servico.Cloud.Enabled;
        ShowInfoNotice = !Servico.Cloud.InfoNoticeDismissed;
        ShowSubscriptionNotice = !Servico.Catalog.Providers.Any(p => Servico.HasKey(p.Id));
        var providers = Servico.Catalog.Providers.Count(p => Servico.Access(p.Id) == Core.AI.Cloud.CloudAiAccess.Allowed && Servico.HasAdapter(p.Id));
        var usable = Servico.Accesses.Count(a => a.IsUsable && Servico.HasAdapter(a.Provider.Id));
        Summary = $"{providers} de {Servico.Catalog.Providers.Count} provedores conectados · {usable} acessos prontos";
    }

    [RelayCommand]
    private Task ToggleCloudAsync() => Servico.SetCloudEnabledAsync(!Servico.Cloud.Enabled);

    [RelayCommand]
    private void OpenAction(AcaoRapida action)
    {
        if (!HasAnyKey) return;
        Page.Catalog.FilterByCapability(action.CapabilityId);
        Page.Show(Page.Catalog);
    }

    [RelayCommand]
    private void OpenProviders() => Page.Show(Page.Providers);
}

/// <summary>Textos de aviso reaproveitados por mais de uma tela.</summary>
public static class CentralDeIaAvisos
{
    public const string Subscriptions =
        "Assinaturas como ChatGPT Plus/Pro e Claude Pro não dão acesso às APIs. " +
        "Para usar um provedor aqui, crie uma chave de API no site dele; a cobrança é separada da assinatura.";
}

// ================================================================== Provedores

public sealed partial class ProvedorCardViewModel : ObservableObject
{
    private readonly CentralDeIaServico _servico;
    private readonly Core.AI.Cloud.CloudProvider _provider;

    public ProvedorCardViewModel(CentralDeIaServico servico, Core.AI.Cloud.CloudProvider provider)
    {
        _servico = servico;
        _provider = provider;
        ModelsText = string.Join(", ", servico.Accesses.Where(a => a.Provider.Id == provider.Id).Select(a => Translator.T(a.Model.Name)).Distinct());
        if (servico.RegionalOf(provider.Id) is { } regional) Regional = new GerenciadorDeRegioesViewModel(servico, provider.Id, regional);
        Refresh();
    }

    public string Id => _provider.Id;

    public string Name => CentralDeIaTexto.ProviderLabel(_provider.Name);

    public string ModelsText { get; }

    /// <summary>Gerenciador de regiões (Alibaba): no lugar do campo único de chave, o cartão mostra região, Workspace ID e chave por região.</summary>
    public GerenciadorDeRegioesViewModel? Regional { get; }

    public bool IsRegional => Regional is not null;

    public bool IsNotRegional => Regional is null;

    [ObservableProperty]
    public partial string StatusText { get; set; } = "";

    [ObservableProperty]
    public partial bool IsConnected { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BordaPronto), nameof(BordaParado))]
    public partial bool Enabled { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BordaPronto), nameof(BordaParado), nameof(BordaSemChave))]
    public partial bool HasKey { get; set; }

    /// <summary>Cor da borda do cartão: verde (com chave e habilitado), laranja (com chave, não habilitado) ou vermelha (sem chave).</summary>
    public bool BordaPronto => HasKey && Enabled;

    public bool BordaParado => HasKey && !Enabled;

    public bool BordaSemChave => !HasKey;

    [ObservableProperty]
    public partial bool HasAdapter { get; set; }

    [ObservableProperty]
    public partial string Hint { get; set; } = "";

    /// <summary>Chave digitada. Vai direto ao cofre e é apagada daqui; nunca é lida de volta.</summary>
    [ObservableProperty]
    public partial string NewKey { get; set; } = "";

    [ObservableProperty]
    public partial string KeyMessage { get; set; } = "";

    public bool CanSaveKey => _servico.SecretStoreAvailable;

    public void Refresh()
    {
        var access = _servico.Access(Id);
        Enabled = _servico.Cloud.EnabledProviders.Contains(Id);
        HasKey = _servico.HasKey(Id);
        HasAdapter = _servico.HasAdapter(Id);
        var tested = _servico.ConnectionOf(Id);
        // "Conectado" só depois de o provedor aceitar a chave; chave guardada e ainda não testada, ou recusada, não é "conectado".
        IsConnected = access == Core.AI.Cloud.CloudAiAccess.Allowed && HasAdapter && tested == Core.AI.Cloud.ProviderConnectionStatus.Connected;
        StatusText = !HasAdapter ? "Aguardando validação"
            : IsConnected ? "Conectado"
            : tested is Core.AI.Cloud.ProviderConnectionStatus.InvalidCredential or Core.AI.Cloud.ProviderConnectionStatus.Limited or Core.AI.Cloud.ProviderConnectionStatus.Unavailable && HasKey
                ? CentralDeIaTexto.Connection(tested.Value)
            : !_servico.Cloud.Enabled || !Enabled ? "Desligado" : "Não conectado";
        Hint = !HasAdapter ? "Ainda não há adaptador validado para este provedor."
            : access == Core.AI.Cloud.CloudAiAccess.Allowed ? _servico.ReadyText(Id) : CentralDeIaServico.AccessText(access);
        OnPropertyChanged(nameof(CanSaveKey));
        Regional?.Refresh();
    }

    [RelayCommand]
    private Task ToggleEnabledAsync() => _servico.SetProviderEnabledAsync(Id, !_servico.Cloud.EnabledProviders.Contains(Id));

    [RelayCommand]
    private async Task SaveKeyAsync()
    {
        var key = NewKey;
        var prefix = CentralDeIaServico.KeyPrefix(Id);
        if (prefix.Length > 0 && !string.IsNullOrWhiteSpace(key) && !key.Trim().StartsWith(prefix, StringComparison.Ordinal))
        {
            // Chave errada (por exemplo o ID da chave): não grava; o campo continua preenchido para o usuário corrigir.
            KeyMessage = Translator.F("A chave deste provedor começa com \"{0}\". O valor digitado parece ser outro dado (como o ID da chave): copie a chave completa, que só aparece quando ela é criada ou renovada.", prefix);
            return;
        }
        NewKey = "";
        if (!_servico.SaveKey(Id, key))
        {
            KeyMessage = _servico.SecretStoreAvailable ? "Digite a chave de API." : "O cofre do sistema não está disponível: a chave não foi guardada.";
            return;
        }
        HasKey = _servico.HasKey(Id);
        KeyMessage = "Chave guardada no cofre do sistema.";
        // Informar a chave é pedir para usar o provedor: liga a chave geral da nuvem e este provedor. Cada envio continua pedindo consentimento.
        await _servico.UpdateAsync(c => (c with { Enabled = true }).WithProvider(Id, true));
        Refresh();
        // Testa a chave no provedor (só a chave, ao host fixo do adaptador): "Conectado" só aparece se ele a aceitar.
        await _servico.TestConnectionAsync(Id);
        Refresh();
    }

    [RelayCommand]
    private void RemoveKey()
    {
        _servico.RemoveKey(Id);
        HasKey = _servico.HasKey(Id);
        KeyMessage = "Chave removida.";
    }
}

public sealed partial class ProvedoresViewModel : SecaoCentralDeIaViewModel
{
    public ProvedoresViewModel(CentralDeIaServico servico, CentralDeIaViewModel page) : base(servico, page)
    {
        Cards = [.. servico.Catalog.Providers.Select(p => new ProvedorCardViewModel(servico, p))];
        foreach (var card in Cards)
            card.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(ProvedorCardViewModel.HasKey)) OnPropertyChanged(nameof(ShowSubscriptionNotice));
            };
    }

    public override string Title => "Provedores";

    public ObservableCollection<ProvedorCardViewModel> Cards { get; }

    public string SubscriptionNotice => CentralDeIaAvisos.Subscriptions;

    private bool _noticeDismissed;

    /// <summary>O aviso só faz sentido enquanto nenhuma chave foi guardada: depois disso o usuário já sabe que precisa de uma.</summary>
    public bool ShowSubscriptionNotice => !_noticeDismissed && !Cards.Any(c => c.HasKey);

    public bool SecretStoreUnavailable => !Servico.SecretStoreAvailable;

    public string SecretStoreNotice => "O cofre de credenciais do sistema não está disponível neste computador. Sem ele não é possível guardar chaves de API e a nuvem fica indisponível; o restante do editor funciona normalmente.";

    public override void Refresh()
    {
        foreach (var c in Cards) c.Refresh();
        OnPropertyChanged(nameof(SecretStoreUnavailable));
        OnPropertyChanged(nameof(ShowSubscriptionNotice));
    }

    [RelayCommand]
    private void DismissNotice()
    {
        _noticeDismissed = true;
        OnPropertyChanged(nameof(ShowSubscriptionNotice));
    }
}
