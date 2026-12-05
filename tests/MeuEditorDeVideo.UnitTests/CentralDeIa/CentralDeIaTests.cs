// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Reflection;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.UnitTests.CentralDeIa;

/// <summary>Central de IA com o provedor falso: nuvem desligada, cofre, consentimento, validação, orçamento e offline.</summary>
public sealed class CentralDeIaTests
{
    private sealed class MemorySettings(AppSettings? initial = null) : ISettingsService
    {
        public AppSettings Current { get; private set; } = initial ?? new AppSettings();

        public event EventHandler<AppSettings>? Changed;

        public Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
        {
            Current = settings;
            Changed?.Invoke(this, settings);
            return Task.CompletedTask;
        }
    }

    private sealed class MemorySecrets(bool available = true) : ISecretStore
    {
        private readonly Dictionary<SecretKey, string> _values = [];

        public bool IsAvailable => available;

        public void Save(SecretKey key, string secret) => _values[key] = secret;

        public string? Get(SecretKey key) => _values.GetValueOrDefault(key);

        public bool Exists(SecretKey key) => _values.ContainsKey(key);

        public void Delete(SecretKey key) => _values.Remove(key);
    }

    /// <summary>IDialogService de mentira: só o consentimento responde; o resto devolve o padrão.</summary>
    public class DialogsProxy : DispatchProxy
    {
        public bool Answer { get; set; }

        public List<AiDataDisclosure> Shown { get; } = [];

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            if (targetMethod?.Name != nameof(IDialogService.AskAiConsent)) return null;
            var disclosure = (AiDataDisclosure)args![0]!;
            Shown.Add(disclosure);
            return new ConsentDecision(Answer, DateTimeOffset.Now, "teste");
        }
    }

    private sealed class Fixture
    {
        public CentralDeIaFonteDeTeste Fonte { get; } = new();
        public MemorySettings Settings { get; }
        public MemorySecrets Secrets { get; }
        public DialogsProxy Dialogs { get; }
        public CentralDeIaServico Service { get; }
        public IDialogService DialogService { get; }

        public Fixture(bool cloud = false, bool providerEnabled = false, bool key = false, bool secretStore = true, bool consent = true)
        {
            var cloudSettings = new CloudAiSettings { Enabled = cloud, EnabledProviders = providerEnabled ? ["prov-alfa", "prov-beta"] : [] };
            Settings = new MemorySettings(new AppSettings { CloudAi = cloudSettings });
            Secrets = new MemorySecrets(secretStore);
            if (key && secretStore) Secrets.Save(new SecretKey("prov-alfa"), "chave-de-teste-1234567890");
            DialogService = DispatchProxy.Create<IDialogService, DialogsProxy>();
            Dialogs = (DialogsProxy)(object)DialogService;
            Dialogs.Answer = consent;
            Service = new CentralDeIaServico(Fonte, Settings, DialogService, Secrets);
        }

        public AcessoInfo VideoAlfa => Service.Accesses.First(a => a.Access.Id == "acc-video-alfa");

        public static IReadOnlyDictionary<string, string> Video(string duration = "5") =>
            new Dictionary<string, string> { ["prompt"] = "Uma praia ao amanhecer", ["duracao"] = duration, ["resolucao"] = "720p" };
    }

    [Fact]
    public void Catalogo_de_teste_e_valido()
    {
        var errors = CloudCatalogValidator.Validate(CatalogoDeTeste.Create(), DateTimeOffset.Now);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task Nuvem_desligada_por_padrao_nao_envia_nem_pede_consentimento()
    {
        var f = new Fixture();
        Assert.False(f.Service.Cloud.Enabled);
        Assert.Equal(CloudAiAccess.CloudDisabled, f.Service.Access("prov-alfa"));

        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "teste");

        Assert.Equal(EnvioResultado.NuvemDesligada, r.Resultado);
        Assert.Empty(f.Dialogs.Shown);
        Assert.Equal(0, f.Fonte.FakeProvider.Submissions);
    }

    [Fact]
    public async Task Provedor_desligado_com_a_nuvem_ligada_nao_envia()
    {
        var f = new Fixture(cloud: true);
        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "teste");
        Assert.Equal(EnvioResultado.ProvedorDesligado, r.Resultado);
        Assert.Equal(0, f.Fonte.FakeProvider.Submissions);
    }

    [Fact]
    public async Task Sem_cofre_a_nuvem_fica_indisponivel_e_a_chave_nao_e_guardada()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, secretStore: false);
        Assert.False(f.Service.SecretStoreAvailable);
        Assert.False(f.Service.SaveKey("prov-alfa", "qualquer-chave-123456"));

        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "teste");

        Assert.Equal(EnvioResultado.SemCofre, r.Resultado);
        Assert.Equal(0, f.Fonte.FakeProvider.Submissions);
    }

    [Fact]
    public async Task Sem_chave_cadastrada_nao_envia()
    {
        var f = new Fixture(cloud: true, providerEnabled: true);
        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "teste");
        Assert.Equal(EnvioResultado.SemChave, r.Resultado);
    }

    [Fact]
    public async Task Consentimento_negado_nao_envia_nada_ao_provedor()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true, consent: false);

        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "Gerar vídeo");

        Assert.Equal(EnvioResultado.ConsentimentoNegado, r.Resultado);
        Assert.Equal(0, f.Fonte.FakeProvider.Submissions);
        Assert.Empty(f.Service.Jobs);
        Assert.Empty(f.Service.Usage);
        var shown = Assert.Single(f.Dialogs.Shown);
        Assert.Equal("Provedor Alfa (fictício)", shown.ProviderName);
        Assert.Equal(f.Fonte.FakeProvider.Host, shown.DestinationHost);
        Assert.True(shown.SendsPrompt);
        Assert.NotNull(shown.Estimate?.Expected);
    }

    [Fact]
    public async Task Consentimento_concedido_envia_registra_tarefa_e_custo_estimado_e_depois_reportado()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);

        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video("10"), "Gerar vídeo");

        Assert.Equal(EnvioResultado.Enviado, r.Resultado);
        Assert.Equal(1, f.Fonte.FakeProvider.Submissions);
        var job = Assert.Single(f.Service.Jobs);
        Assert.Equal(AiJobStatus.Submitted, job.Status);
        Assert.Equal(0.8m, job.EstimatedCost); // 10 s × US$ 0,08
        Assert.Equal("estimado", f.Service.Usage[0].Kind.ToLowerInvariant());

        await f.Service.RefreshJobsAsync();
        Assert.Equal(AiJobStatus.Running, f.Service.Jobs[0].Status);
        await f.Service.RefreshJobsAsync();
        Assert.Equal(AiJobStatus.Completed, f.Service.Jobs[0].Status);
        Assert.Contains(f.Service.Usage, u => u.Reported is not null);
    }

    [Fact]
    public async Task Offline_falha_sem_cobranca_e_sem_travar()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        f.Fonte.FakeProvider.Offline = true;

        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "Gerar vídeo");

        Assert.Equal(EnvioResultado.Offline, r.Resultado);
        Assert.Equal(AiJobStatus.Failed, Assert.Single(f.Service.Jobs).Status);
        Assert.Empty(f.Service.Usage);
    }

    [Fact]
    public async Task Formulario_invalido_pelo_esquema_do_endpoint_nao_envia()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);

        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video("99"), "Gerar vídeo");

        Assert.Equal(EnvioResultado.Invalido, r.Resultado);
        Assert.Contains("duracao", r.Mensagem);
        Assert.Empty(f.Dialogs.Shown);
    }

    [Fact]
    public async Task Limite_por_operacao_bloqueia_antes_do_consentimento()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        await f.Service.UpdateAsync(c => c with { PerJobLimit = 0.1m });

        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video("10"), "Gerar vídeo");

        Assert.Equal(EnvioResultado.OrcamentoBloqueado, r.Resultado);
        Assert.Empty(f.Dialogs.Shown);
    }

    [Fact]
    public async Task Cancelamento_sem_suporte_do_endpoint_diz_que_so_o_acompanhamento_parou()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "x");

        var message = await f.Service.CancelJobAsync(f.Service.Jobs[0].Id);

        Assert.Contains("Acompanhamento interrompido", message);
        // sem confirmação do provedor a tarefa nunca vira "Cancelada": o provedor ainda pode concluir e cobrar
        Assert.Equal(AiJobStatus.CancelRequested, f.Service.Jobs[0].Status);
    }

    [Fact]
    public void Catalogo_mostra_cada_modelo_uma_vez_com_os_acessos_e_filtra_por_capacidade()
    {
        var page = new CentralDeIaViewModel(new Fixture().Service, Nav());
        var catalog = page.Catalog;

        Assert.Equal(4, catalog.Rows.Count);
        var video = catalog.Rows.Single(r => r.Model.Id == "modelo-video");
        Assert.Equal(3, video.Accesses.Count);

        catalog.FilterByCapability(CloudCapabilities.TextToSpeech);
        Assert.Equal("Voz Teste", Assert.Single(catalog.Rows).Name);

        catalog.SelectedRow = catalog.Rows[0];
        Assert.NotNull(catalog.Detail?.Form);
        catalog.ClearFiltersCommand.Execute(null);
        Assert.Equal(4, catalog.Rows.Count);
    }

    [Fact]
    public void Acesso_aguardando_validacao_nao_tem_capacidade_nem_formulario()
    {
        var f = new Fixture();
        var gama = f.Service.Accesses.Single(a => a.Access.Id == "acc-video-gama");
        Assert.False(gama.IsUsable);
        Assert.Empty(gama.Capabilities);

        var page = new CentralDeIaViewModel(f.Service, Nav());
        page.Catalog.SelectedRow = page.Catalog.Rows.Single(r => r.Model.Id == "modelo-video");
        page.Catalog.Detail!.SelectedAccess = page.Catalog.Detail.Row.Accesses.Single(a => a.Info.Access.Id == "acc-video-gama");
        Assert.Null(page.Catalog.Detail.Form);
        Assert.Contains("Aguardando validação", page.Catalog.Detail.SelectedAccess!.BlockedReason);
    }

    [Fact]
    public void Formulario_e_montado_pelo_esquema_e_mostra_o_selo_de_envio()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        var page = new CentralDeIaViewModel(f.Service, Nav());
        page.Catalog.SelectedRow = page.Catalog.Rows.Single(r => r.Model.Id == "modelo-video");
        var form = page.Catalog.Detail!.SelectedAccess!.Info.Provider.Id == "prov-alfa" ? page.Catalog.Detail.Form! : null;
        Assert.NotNull(form);

        Assert.Equal(["prompt", "imagem", "duracao", "resolucao", "audio"], form.Fields.Select(x => x.Name));
        Assert.Equal("Enviado ao provedor Provedor Alfa (fictício)", form.Badge.Text);
        Assert.True(form.Badge.IsCloud);
        Assert.Equal("Processado localmente", OrigemSelo.Local.Text);

        form.Fields.Single(x => x.Name == "duracao").Value = "500";
        Assert.False(form.Validate());
        Assert.NotEmpty(form.Fields.Single(x => x.Name == "duracao").Error);
    }

    [Fact]
    public void Provedores_guardam_a_chave_no_cofre_e_limpam_o_campo()
    {
        var f = new Fixture(cloud: true, providerEnabled: true);
        var page = new CentralDeIaViewModel(f.Service, Nav());
        page.OnNavigatedTo();
        var card = page.Providers.Cards.Single(c => c.Id == "prov-alfa");
        Assert.False(card.IsConnected);

        card.NewKey = "chave-de-teste-1234567890";
        card.SaveKeyCommand.Execute(null);

        Assert.Equal("", card.NewKey);
        Assert.True(f.Secrets.Exists(new SecretKey("prov-alfa")));
        Assert.True(card.IsConnected);
        Assert.Equal("Conectado", card.StatusText);

        card.RemoveKeyCommand.Execute(null);
        Assert.False(card.IsConnected);

        var gama = page.Providers.Cards.Single(c => c.Id == "prov-gama");
        Assert.Equal("Aguardando validação", gama.StatusText);
    }

    [Fact]
    public void Provedores_avisam_que_assinaturas_nao_dao_acesso_as_apis()
    {
        var page = new CentralDeIaViewModel(new Fixture().Service, Nav());
        Assert.True(page.Providers.ShowSubscriptionNotice);
        Assert.Contains("ChatGPT Plus", page.Providers.SubscriptionNotice);
        Assert.Contains("Claude Pro", page.Providers.SubscriptionNotice);
        Assert.Contains("não dão acesso às APIs", page.Providers.SubscriptionNotice);
        page.Providers.DismissNoticeCommand.Execute(null);
        Assert.False(page.Providers.ShowSubscriptionNotice);
    }

    [Fact]
    public void Comparador_agrupa_por_unidade_marca_o_menor_preco_e_ignora_acessos_nao_validados()
    {
        var page = new CentralDeIaViewModel(new Fixture().Service, Nav());
        page.Comparer.SelectedCapability = CloudCapabilities.TextToVideo;

        var group = Assert.Single(page.Comparer.Groups);
        Assert.Equal("Por segundo", group.Unit);
        Assert.Equal(2, group.Rows.Count); // o acesso do provedor Gama está aguardando validação
        Assert.Equal("Provedor Beta (fictício)", group.Rows.Single(r => r.IsCheapest).Provider);
    }

    [Fact]
    public void Simulador_calcula_estimativa_e_compara_com_o_limite_mensal()
    {
        var f = new Fixture();
        var page = new CentralDeIaViewModel(f.Service, Nav());
        var sim = page.Simulator;
        sim.Selected = sim.Options.First(a => a.Access.Id == "acc-video-alfa");
        sim.Quantity = 10;
        sim.Runs = 2;

        Assert.Contains("US$ 1,60", sim.ResultText);
        Assert.Contains("Sem limite mensal", sim.BudgetText);
    }

    [Fact]
    public async Task Configuracoes_ligam_a_nuvem_e_salvam_limites()
    {
        var f = new Fixture();
        var page = new CentralDeIaViewModel(f.Service, Nav());
        page.OnNavigatedTo();
        Assert.Equal("Nuvem desligada", page.CloudStatus);

        page.Settings.ToggleCloudCommand.Execute(null);
        Assert.True(f.Settings.Current.CloudAi.Enabled);
        Assert.Equal("Nuvem ligada", page.CloudStatus);

        page.Settings.MonthlyLimit = 50;
        await page.Settings.SaveCommand.ExecuteAsync(null);
        Assert.Equal(50m, f.Settings.Current.CloudAi.MonthlyLimit);
        Assert.Contains("US$ 50,00", page.BudgetText);
    }

    [Fact]
    public void Nenhum_view_model_recebe_nem_expoe_a_chave_de_api()
    {
        var types = typeof(CentralDeIaViewModel).Assembly.GetTypes()
            .Where(t => t.Namespace == typeof(CentralDeIaViewModel).Namespace && t != typeof(CentralDeIaServico) && t != typeof(CentralDeIaComposition));
        foreach (var type in types)
        {
            var members = type.GetConstructors().SelectMany(c => c.GetParameters().Select(p => p.ParameterType))
                .Concat(type.GetProperties().Select(p => p.PropertyType))
                .Concat(type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Select(x => x.FieldType));
            Assert.DoesNotContain(typeof(ISecretStore), members);
        }
    }

    [Fact]
    public void Voltar_ao_editor_navega_para_o_editor()
    {
        var nav = new FakeNavigation();
        var page = new CentralDeIaViewModel(new Fixture().Service, nav);
        page.BackToEditorCommand.Execute(null);
        Assert.Equal(typeof(EditorViewModel), nav.Last);
    }

    private sealed class FakeNavigation : INavigationService
    {
        public Type? Last { get; private set; }

        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel => Last = typeof(TViewModel);
    }

    private static INavigationService Nav() => new FakeNavigation();
}
