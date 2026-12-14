// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Reflection;
using System.Text.Json;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;
using MeuEditorDeVideo.UnitTests.CloudAI;

namespace MeuEditorDeVideo.UnitTests.CentralDeIa;

/// <summary>
/// Gerenciador de Regiões do Provedor (Alibaba) na Central de IA: catálogo real, adaptador real do Alibaba com HTTP simulado e cofre em
/// memória. Confere o fluxo região, Workspace, chave, modelos da região, validação, persistência segura e o envio na região escolhida.
/// </summary>
public sealed class GerenciadorDeRegioesTests : IDisposable
{
    private const string Key = "sk-ALIBABA-SEGREDO-123456";
    private const string TaskUuid = "86ecf553-d340-4e21-af6e-a0c6a421c010";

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

    private sealed class Fonte(ICloudCatalogService catalog, ICloudAiProvider provider) : ICentralDeIaFonte
    {
        public CloudCatalog Catalog => catalog.Current;
        public ICloudProviderRegistry Providers { get; } = new FakeProviderRegistry([provider]);
        public bool IsTestData => false;
    }

    private sealed class Nav : INavigationService
    {
        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel { }
    }

    private readonly TempPaths _paths = new();
    private readonly MemorySecretStore _secrets = new();
    private readonly AlibabaProvider _provider;
    private readonly FakeHandler _handler;
    private readonly MemorySettings _settings = new();
    private readonly CentralDeIaServico _service;
    private readonly CentralDeIaTests.DialogsProxy _dialogs;

    public GerenciadorDeRegioesTests()
    {
        var catalog = new CloudCatalogService(_paths);
        _handler = new FakeHandler(r => r.Uri.AbsolutePath.StartsWith("/api/v1/services/", StringComparison.Ordinal)
            ? FakeHandler.Json(200, $$$"""{"output":{"task_status":"PENDING","task_id":"{{{TaskUuid}}}"}}""")
            : FakeHandler.Json(200, """{"output":{"task_status":"UNKNOWN"}}"""));
        _provider = new AlibabaProvider(_secrets, catalog, _handler);
        var dialog = DispatchProxy.Create<IDialogService, CentralDeIaTests.DialogsProxy>();
        _dialogs = (CentralDeIaTests.DialogsProxy)(object)dialog;
        _dialogs.Answer = true;
        _service = new CentralDeIaServico(new Fonte(catalog, _provider), _settings, dialog, _secrets);
    }

    public void Dispose()
    {
        _provider.Dispose();
        _paths.Dispose();
    }

    private (CentralDeIaViewModel Page, ProvedorCardViewModel Card) Open()
    {
        var page = new CentralDeIaViewModel(_service, new Nav());
        page.OnNavigatedTo();
        return (page, page.Providers.Cards.Single(c => c.Id == "alibaba"));
    }

    private async Task SaveAsync(GerenciadorDeRegioesViewModel manager, string region, string workspace, string key)
    {
        manager.SelectedRegion = manager.Regions.Single(r => r.Id == region);
        manager.WorkspaceId = workspace;
        manager.NewKey = key;
        await manager.SaveCommand.ExecuteAsync(null);
    }

    [Fact]
    public void Cartao_do_alibaba_tem_o_gerenciador_e_os_demais_provedores_seguem_com_o_campo_unico_de_chave()
    {
        var (_, card) = Open();
        Assert.True(card.IsRegional);
        Assert.False(card.IsNotRegional);
        Assert.Equal(6, card.Regional!.Regions.Count);
        Assert.False(card.HasKey);
        Assert.Contains("Wan 3.0", card.ModelsText, StringComparison.Ordinal);
        Assert.All(card.Regional.Regions, r => Assert.True(r.ModelCount > 0));
    }

    [Fact]
    public void Ao_escolher_a_regiao_o_aplicativo_mostra_o_endereco_montado_e_os_modelos_dela()
    {
        var manager = Open().Card.Regional!;
        manager.SelectedRegion = manager.Regions.Single(r => r.Id == "us");
        manager.WorkspaceId = "meu-ws";
        Assert.Contains("meu-ws.us-east-1.maas.aliyuncs.com", manager.HostPreview, StringComparison.Ordinal);
        Assert.Contains("Wan 3.0", manager.ModelsPreview, StringComparison.Ordinal);
        Assert.DoesNotContain("Wan 2.7", manager.ModelsPreview, StringComparison.Ordinal); // o Wan 2.7 só existe em Singapura e Pequim
        manager.SelectedRegion = manager.Regions.Single(r => r.Id == "sg");
        Assert.Contains("Wan 2.7", manager.ModelsPreview, StringComparison.Ordinal);
        // Workspace com ponto não entra no endereço
        manager.WorkspaceId = "evil.com";
        Assert.Contains("{WorkspaceId}", manager.HostPreview, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Guardar_valida_na_regiao_liga_o_provedor_apaga_a_chave_da_tela_e_nao_grava_a_chave_nas_configuracoes()
    {
        var (_, card) = Open();
        var manager = card.Regional!;

        await SaveAsync(manager, "sg", "ws-sg", Key);

        Assert.Equal("", manager.NewKey);
        Assert.True(card.HasKey);
        Assert.True(card.IsConnected);
        Assert.Equal("Conectado", card.StatusText);
        var region = Assert.Single(manager.Configured);
        Assert.Equal("sg", region.RegionId);
        Assert.Contains("ws-sg.ap-southeast-1.maas.aliyuncs.com", region.HostText, StringComparison.Ordinal);
        Assert.Contains("Wan 3.0", region.ModelsText, StringComparison.Ordinal);
        Assert.Contains("alibaba", _service.Cloud.EnabledProviders);
        Assert.True(_service.Cloud.Enabled);
        // a chave e o Workspace ficam só no cofre, uma entrada por região
        Assert.Equal(Key, _secrets.Values[new SecretKey("alibaba", "region-sg")]);
        Assert.DoesNotContain(Key, JsonSerializer.Serialize(_settings.Current), StringComparison.Ordinal);
        Assert.DoesNotContain(Key, manager.Message, StringComparison.Ordinal);
        Assert.Contains("ws-sg.ap-southeast-1.maas.aliyuncs.com", _handler.Requests.Last().Uri.Host, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(400, true)]  // o serviço autenticou e só recusou o id de teste da consulta
    [InlineData(404, true)]
    [InlineData(401, false)] // chave inválida ou de outra região
    public async Task Validacao_da_regiao_aceita_400_e_404_da_consulta_de_teste_mas_nao_o_401(int status, bool connected)
    {
        using var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"code":"InvalidParameter","message":"x"}"""));
        using var provider = new AlibabaProvider(_secrets, new CloudCatalogService(_paths), handler);
        Assert.Equal(RegionSaveOutcome.Saved, provider.SaveRegion("sg", "ws-sg", Key));

        var result = await provider.ValidateRegionAsync("sg", CancellationToken.None);

        Assert.Equal(connected ? ProviderConnectionStatus.Connected : ProviderConnectionStatus.InvalidCredential, result.Status);
    }

    [Fact]
    public async Task Validacao_da_regiao_recusa_o_400_que_diz_que_o_endpoint_do_workspace_e_invalido()
    {
        using var handler = new FakeHandler(_ => FakeHandler.Json(400, """{"code":"InvalidParameter","message":"Workspace endpoint is invalid."}"""));
        using var provider = new AlibabaProvider(_secrets, new CloudCatalogService(_paths), handler);
        Assert.Equal(RegionSaveOutcome.Saved, provider.SaveRegion("sg", "ws-errado", Key));

        var result = await provider.ValidateRegionAsync("sg", CancellationToken.None);

        Assert.Equal(ProviderConnectionStatus.InvalidCredential, result.Status);
        Assert.Equal("workspace-endpoint", result.ErrorCode);
    }

    [Fact]
    public async Task Api_Host_colado_inteiro_vira_o_workspace_id_e_o_accesskey_id_e_recusado()
    {
        Assert.Equal("llm-abc123", GerenciadorDeRegioesViewModel.NormalizeWorkspace("https://llm-abc123.us-east-1.maas.aliyuncs.com/compatible-mode/v1"));
        Assert.Equal("llm-abc123", GerenciadorDeRegioesViewModel.NormalizeWorkspace("  llm-abc123.ap-southeast-1.maas.aliyuncs.com "));
        Assert.Equal("meu-ws", GerenciadorDeRegioesViewModel.NormalizeWorkspace("meu-ws"));
        Assert.Equal("ws.invalido", GerenciadorDeRegioesViewModel.NormalizeWorkspace("ws.invalido")); // continua inválido
        Assert.True(GerenciadorDeRegioesViewModel.LooksLikeAccessKeyId("LTAI5tCEqztHd3QL4SFcCuK6"));
        Assert.False(GerenciadorDeRegioesViewModel.LooksLikeAccessKeyId("llm-abc123"));

        var manager = Open().Card.Regional!;
        await SaveAsync(manager, "us", "LTAI5tCEqztHd3QL4SFcCuK6", Key);
        Assert.Contains("AccessKey", manager.Message, StringComparison.Ordinal);
        Assert.Empty(_secrets.Values); // nada foi guardado e nenhuma chamada saiu
        Assert.Empty(manager.Configured);

        await SaveAsync(manager, "us", "https://llm-abc123.us-east-1.maas.aliyuncs.com", Key);
        Assert.Contains("llm-abc123.us-east-1.maas.aliyuncs.com", _handler.Requests.Last().Uri.Host, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Combinacoes_invalidas_mostram_o_motivo_e_nada_e_guardado()
    {
        var manager = Open().Card.Regional!;

        await SaveAsync(manager, "sg", "ws.invalido", Key);
        Assert.Contains("Workspace", manager.Message, StringComparison.Ordinal);
        await SaveAsync(manager, "sg", "ws", "   ");
        Assert.Contains("chave", manager.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(_secrets.Values);
        Assert.Empty(manager.Configured);

        await SaveAsync(manager, "sg", "ws", Key);
        await SaveAsync(manager, "bj", "ws-bj", Key); // chave de Singapura na região de Pequim
        Assert.Contains("outra região", manager.Message, StringComparison.Ordinal);
        Assert.Equal(["sg"], manager.Configured.Select(c => c.RegionId));
    }

    [Fact]
    public async Task Varias_regioes_podem_ficar_configuradas_e_remover_apaga_so_a_escolhida()
    {
        var (_, card) = Open();
        var manager = card.Regional!;
        await SaveAsync(manager, "sg", "ws-sg", Key);
        await SaveAsync(manager, "fra", "ws-fra", "sk-OUTRA-CHAVE-654321");
        Assert.Equal(["sg", "fra"], manager.Configured.Select(c => c.RegionId));

        manager.Configured.Single(c => c.RegionId == "sg").RemoveCommand.Execute(null);

        Assert.Equal(["fra"], manager.Configured.Select(c => c.RegionId));
        Assert.True(card.HasKey); // ainda há uma região
        Assert.False(_secrets.Values.ContainsKey(new SecretKey("alibaba", "region-sg")));
        manager.Configured.Single().RemoveCommand.Execute(null);
        card.Refresh();
        Assert.False(card.HasKey);
    }

    [Fact]
    public async Task Regiao_que_recusa_a_chave_aparece_como_credencial_invalida()
    {
        var catalog = new CloudCatalogService(_paths);
        var handler = new FakeHandler(_ => FakeHandler.Json(401, """{"code":"InvalidApiKey","message":"x"}"""));
        using var provider = new AlibabaProvider(_secrets, catalog, handler);
        var service = new CentralDeIaServico(new Fonte(catalog, provider), new MemorySettings(), DispatchProxy.Create<IDialogService, CentralDeIaTests.DialogsProxy>(), _secrets);
        var manager = new GerenciadorDeRegioesViewModel(service, "alibaba", provider);

        await SaveAsync(manager, "us", "ws-us", Key);

        Assert.Contains("recusou", manager.Message, StringComparison.Ordinal);
        Assert.Contains("recusou", manager.Configured.Single().StatusText, StringComparison.Ordinal);
        Assert.Equal(ProviderConnectionStatus.InvalidCredential, service.RegionStatusOf("alibaba", "us"));
    }

    [Fact]
    public void Ajuda_dos_identificadores_lista_cada_regiao_com_codigo_e_endereco_e_explica_workspace_e_chave()
    {
        var manager = Open().Card.Regional!;
        foreach (var code in new[] { "ap-southeast-1", "us-east-1", "eu-central-1", "ap-northeast-1", "cn-hongkong", "cn-beijing" })
            Assert.Contains(code, manager.RegionHelpText, StringComparison.Ordinal);
        Assert.Contains("{WorkspaceId}.cn-beijing.maas.aliyuncs.com", manager.RegionHelpText, StringComparison.Ordinal);
        Assert.Contains("MESMA região", manager.RegionHelpText, StringComparison.Ordinal);
        Assert.Contains("Workspace", manager.WorkspaceHelpText, StringComparison.Ordinal);
        Assert.Contains("cofre", manager.KeyHelpText, StringComparison.Ordinal);

        Assert.False(manager.ShowRegionHelp);
        manager.ToggleRegionHelpCommand.Execute(null);
        manager.ToggleWorkspaceHelpCommand.Execute(null);
        manager.ToggleKeyHelpCommand.Execute(null);
        Assert.True(manager.ShowRegionHelp && manager.ShowWorkspaceHelp && manager.ShowKeyHelp);
        manager.ToggleRegionHelpCommand.Execute(null);
        Assert.False(manager.ShowRegionHelp);
    }

    [Fact]
    public void Descricoes_das_regioes_aparecem_na_lista_do_campo_region_do_formulario()
    {
        foreach (var region in AlibabaProvider.RegionTable)
            Assert.NotEqual("", ExplicacaoDeOpcoes.For("region", region.Id));
    }

    [Fact]
    public async Task Formulario_do_modelo_so_oferece_as_regioes_configuradas_e_a_primeira_e_a_padrao()
    {
        var (page, card) = Open();
        await SaveAsync(card.Regional!, "fra", "ws-fra", Key);
        await SaveAsync(card.Regional!, "sg", "ws-sg", "sk-OUTRA-CHAVE-654321");
        var access = _service.Accesses.First(a => a.Access.ProviderModelId == "wan3.0-video");

        var form = new FormularioEndpointViewModel(new AcessoViewModel(access, _service), _service);

        var region = form.Fields.Single(f => f.Name == "region");
        Assert.Equal(["sg", "fra"], region.Choices); // na ordem do catálogo, só as configuradas
        Assert.Equal("sg", region.Value);
        Assert.All(region.Options, o => Assert.True(o.HasDescription));
        Assert.True(page.Providers.Cards.Single(c => c.Id == "alibaba").HasKey);
    }

    [Fact]
    public async Task Envio_mostra_o_host_da_regiao_no_consentimento_e_vai_ao_endereco_da_mesma_regiao()
    {
        var (_, card) = Open();
        await SaveAsync(card.Regional!, "sg", "ws-sg", Key);
        await SaveAsync(card.Regional!, "bj", "ws-bj", "sk-OUTRA-CHAVE-654321");
        _handler.Requests.Clear();
        var access = _service.Accesses.First(a => a.Access.ProviderModelId == "wan3.0-video");
        var values = new Dictionary<string, string> { ["region"] = "bj", ["prompt"] = "Uma praia", ["resolution"] = "720P", ["duration"] = "5" };

        var result = await _service.SendAsync(access, values, "teste");

        Assert.Equal(EnvioResultado.Enviado, result.Resultado);
        Assert.Equal("ws-bj.cn-beijing.maas.aliyuncs.com", Assert.Single(_dialogs.Shown).DestinationHost);
        Assert.Equal("bj." + TaskUuid, result.Job!.ProviderTaskId);
        var req = Assert.Single(_handler.Requests);
        Assert.Equal("ws-bj.cn-beijing.maas.aliyuncs.com", req.Uri.Host);
        Assert.Equal("Bearer sk-OUTRA-CHAVE-654321", req.Header("Authorization")); // a chave de Pequim, nunca a de Singapura
    }

    [Fact]
    public async Task Envio_para_regiao_sem_credencial_ou_com_modelo_fora_da_regiao_e_recusado_antes_do_consentimento()
    {
        var (_, card) = Open();
        await SaveAsync(card.Regional!, "us", "ws-us", Key);
        _handler.Requests.Clear();
        var wan3 = _service.Accesses.First(a => a.Access.ProviderModelId == "wan3.0-video");
        var semChave = await _service.SendAsync(wan3, new Dictionary<string, string> { ["region"] = "sg", ["prompt"] = "x", ["resolution"] = "720P" }, "teste");
        Assert.Equal(EnvioResultado.SemChave, semChave.Resultado);

        var wan27 = _service.Accesses.First(a => a.Access.ProviderModelId == "wan2.7-t2v");
        var foraDaRegiao = await _service.SendAsync(wan27, new Dictionary<string, string> { ["region"] = "us", ["prompt"] = "x", ["resolution"] = "720P" }, "teste");
        Assert.NotEqual(EnvioResultado.Enviado, foraDaRegiao.Resultado);

        Assert.Empty(_dialogs.Shown);
        Assert.Empty(_handler.Requests);
    }
}
