// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Reflection;
using MeuEditorDeVideo.Application.AI;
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

        /// <summary>Executado quando o diálogo de consentimento está aberto (simula outro processo mexendo nos arquivos).</summary>
        public Action? WhileAsking { get; set; }

        /// <summary>Simula um diálogo que concede, mas com a impressão digital de outro conteúdo.</summary>
        public bool WrongFingerprint { get; set; }

        public List<AiDataDisclosure> Shown { get; } = [];

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            if (targetMethod?.Name != nameof(IDialogService.AskAiConsent)) return null;
            var disclosure = (AiDataDisclosure)args![0]!;
            Shown.Add(disclosure);
            WhileAsking?.Invoke();
            return new ConsentDecision(Answer, DateTimeOffset.Now, WrongFingerprint ? "de-outro-envio" : AiDisclosureFingerprint.Compute(disclosure));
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

        public Fixture(bool cloud = false, bool providerEnabled = false, bool key = false, bool secretStore = true, bool consent = true, TimeSpan? poll = null)
        {
            var cloudSettings = new CloudAiSettings { Enabled = cloud, EnabledProviders = providerEnabled ? ["prov-alfa", "prov-beta"] : [] };
            Settings = new MemorySettings(new AppSettings { CloudAi = cloudSettings });
            Secrets = new MemorySecrets(secretStore);
            if (key && secretStore) Secrets.Save(new SecretKey("prov-alfa"), "chave-de-teste-1234567890");
            DialogService = DispatchProxy.Create<IDialogService, DialogsProxy>();
            Dialogs = (DialogsProxy)(object)DialogService;
            Dialogs.Answer = consent;
            Service = new CentralDeIaServico(Fonte, Settings, DialogService, Secrets, pollInterval: poll);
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
    public async Task Com_tarefa_em_execucao_o_aplicativo_atualiza_sozinho_ate_ela_terminar()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true, poll: TimeSpan.FromMilliseconds(40));
        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "Gerar vídeo");
        Assert.Equal(EnvioResultado.Enviado, r.Resultado);
        Assert.True(f.Service.HasRunningJobs);

        // ninguém chama "Atualizar": a consulta periódica leva a tarefa a "Concluída" e para sozinha
        for (var i = 0; i < 100 && f.Service.HasRunningJobs; i++) await Task.Delay(40);

        Assert.False(f.Service.HasRunningJobs);
        Assert.Equal(AiJobStatus.Completed, Assert.Single(f.Service.Jobs).Status);
    }

    [Fact]
    public void Tarefa_em_andamento_mostra_o_icone_de_execucao_e_a_concluida_nao()
    {
        var running = new TarefaViewModel(new AiJobRecord { Id = Guid.NewGuid(), ProviderId = "p", EndpointId = "e", ModelId = "m", CapabilityId = "c", Status = AiJobStatus.Running, CreatedAt = DateTimeOffset.Now, UpdatedAt = DateTimeOffset.Now }, new Fixture().Service);
        var done = new TarefaViewModel(running.Job with { Status = AiJobStatus.Completed }, new Fixture().Service);
        Assert.True(running.IsRunning);
        Assert.False(done.IsRunning);
    }

    [Fact]
    public async Task Consentimento_com_impressao_digital_de_outro_conteudo_nao_envia()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        f.Dialogs.WrongFingerprint = true;

        var r = await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "Gerar vídeo");

        Assert.Equal(EnvioResultado.ConsentimentoNegado, r.Resultado);
        Assert.Equal(0, f.Fonte.FakeProvider.Submissions);
        Assert.Empty(f.Service.Jobs);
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
    public async Task Historico_mostra_modelo_provedor_e_valor_e_filtra_por_provedor_e_datas()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        await f.Service.SendAsync(f.VideoAlfa, Fixture.Video("10"), "Gerar vídeo");
        var page = new CentralDeIaViewModel(f.Service, new SemNavegacao());
        var history = page.History;

        // padrão: mês atual, todos os provedores
        Assert.Equal(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), history.DateFrom);
        Assert.Equal(DateTime.Today, history.DateTo);
        var entry = Assert.Single(history.Entries);
        Assert.StartsWith(entry.ModelName + " - " + entry.ProviderName, entry.LeftText);
        Assert.EndsWith(" - Estimado", entry.RightText);
        Assert.Contains("US$ 0,8", entry.RightText);
        Assert.All(history.Totals, t => Assert.DoesNotContain("•", t.Provider));

        // outro provedor: sem linhas; de volta a todos: volta a linha
        history.SelectedProvider = history.ProviderOptions.First(o => o.Id is not null && o.Id != entry.ProviderId);
        Assert.Empty(history.Entries);
        history.SelectedProvider = history.ProviderOptions[0];
        Assert.Single(history.Entries);

        // intervalo no passado: sem linhas
        history.DateFrom = DateTime.Today.AddYears(-2);
        history.DateTo = DateTime.Today.AddYears(-1);
        Assert.Empty(history.Entries);
    }

    [Fact]
    public async Task Tarefas_terminadas_ha_mais_de_48_horas_saem_do_historico_e_as_recentes_ficam()
    {
        var fonte = new CentralDeIaFonteDeTeste();
        var now = DateTimeOffset.Now;
        AiJobRecord Job(TimeSpan age, AiJobStatus status) => new()
        {
            Id = Guid.NewGuid(), ProviderId = "prov-alfa", ModelId = "modelo-video", CapabilityId = "text-to-video", Status = status, CreatedAt = now - age, UpdatedAt = now - age,
        };
        var store = new InMemoryCloudJobStore();
        var velha = Job(TimeSpan.FromHours(49), AiJobStatus.Completed);
        var recente = Job(TimeSpan.FromHours(47), AiJobStatus.Completed);
        var falhou = Job(TimeSpan.FromHours(60), AiJobStatus.Failed);
        store.Save([velha, recente, falhou]);
        var settings = new MemorySettings(new AppSettings());
        var service = new CentralDeIaServico(fonte, settings, DispatchProxy.Create<IDialogService, DialogsProxy>(), jobs: store);

        await service.PurgeOldJobsAsync();

        Assert.Equal([recente.Id], service.Jobs.Select(j => j.Id));
        Assert.Equal([recente.Id], store.Load().Select(j => j.Id));
    }

    private sealed class SemNavegacao : INavigationService
    {
        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel { }
    }

    private static string TempFile(string name, byte[] content)
    {
        var dir = Path.Combine(Path.GetTempPath(), "med-teste-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, name);
        File.WriteAllBytes(path, content);
        return path;
    }

    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4, 5, 6, 7, 8];

    [Fact]
    public async Task Arquivo_escolhido_vai_ao_provedor_e_o_consentimento_mostra_nome_tipo_e_tamanho_sem_a_pasta()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        var path = TempFile("foto da praia.png", PngBytes);
        try
        {
            var values = new Dictionary<string, string>(Fixture.Video()) { ["imagem"] = path };

            var r = await f.Service.SendAsync(f.VideoAlfa, values, "Animar imagem");

            Assert.Equal(EnvioResultado.Enviado, r.Resultado);
            var shown = Assert.Single(f.Dialogs.Shown);
            var input = Assert.Single(shown.Inputs);
            Assert.Contains("foto da praia.png", input.Description);
            Assert.DoesNotContain(Path.GetDirectoryName(path)!, input.Description);
            Assert.Equal("image/png", input.MediaType);
            Assert.Equal(PngBytes.Length, input.SizeBytes);
            var request = f.Fonte.FakeProvider.LastRequest!;
            var sent = Assert.Single(request.Inputs);
            Assert.Equal("imagem", sent.ParameterName);
            Assert.Equal("foto da praia.png", sent.FileName);
            Assert.Equal(PngBytes.Length, sent.SizeBytes);
            Assert.False(request.Parameters.ContainsKey("imagem")); // o caminho local não vai no pedido
            Assert.Equal(PngBytes, ReadAll(sent));
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(path)!, true);
        }
    }

    [Fact]
    public async Task Arquivo_trocado_por_outro_do_mesmo_tamanho_durante_o_consentimento_nao_e_enviado()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        var path = TempFile("foto.png", PngBytes);
        try
        {
            var other = (byte[])PngBytes.Clone();
            other[^1] ^= 0xFF; // mesmo tamanho e mesmo cabeçalho, conteúdo diferente
            f.Dialogs.WhileAsking = () => File.WriteAllBytes(path, other);

            var r = await f.Service.SendAsync(f.VideoAlfa, new Dictionary<string, string>(Fixture.Video()) { ["imagem"] = path }, "Animar imagem");

            Assert.Equal(EnvioResultado.Invalido, r.Resultado);
            Assert.Equal(0, f.Fonte.FakeProvider.Submissions);
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(path)!, true);
        }
    }

    [Fact]
    public async Task Arquivo_trocado_depois_da_conferencia_interrompe_a_leitura_do_adaptador()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        var path = TempFile("foto.png", PngBytes);
        try
        {
            var r = await f.Service.SendAsync(f.VideoAlfa, new Dictionary<string, string>(Fixture.Video()) { ["imagem"] = path }, "Animar imagem");
            Assert.Equal(EnvioResultado.Enviado, r.Resultado);
            var sent = Assert.Single(f.Fonte.FakeProvider.LastRequest!.Inputs);
            Assert.Equal(PngBytes, ReadAll(sent)); // sem mudança, a leitura verificada entrega o conteúdo

            var other = (byte[])PngBytes.Clone();
            other[^1] ^= 0xFF;
            File.WriteAllBytes(path, other); // trocado entre a conferência e a leitura do adaptador
            Assert.Throws<IOException>(() => ReadAll(sent));
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(path)!, true);
        }
    }

    private static byte[] ReadAll(AiInputAsset asset)
    {
        using var stream = asset.OpenRead();
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    [Fact]
    public async Task Arquivo_renomeado_ausente_ou_de_tipo_errado_e_recusado_antes_do_consentimento()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        var fake = TempFile("falso.png", "isto nao e uma imagem"u8.ToArray());
        var video = TempFile("clipe.mp4", [0, 0, 0, 24, 0x66, 0x74, 0x79, 0x70, 1, 2, 3, 4]);
        var unknown = TempFile("dados.xyz", [1, 2, 3]);
        var empty = TempFile("vazia.png", []);
        try
        {
            foreach (var path in new[] { fake, video, unknown, empty, Path.Combine(Path.GetDirectoryName(fake)!, "nao-existe.png") })
            {
                var values = new Dictionary<string, string>(Fixture.Video()) { ["imagem"] = path };
                var r = await f.Service.SendAsync(f.VideoAlfa, values, "Animar imagem");
                Assert.Equal(EnvioResultado.Invalido, r.Resultado);
            }
            Assert.Empty(f.Dialogs.Shown);
            Assert.Equal(0, f.Fonte.FakeProvider.Submissions);
        }
        finally
        {
            foreach (var p in new[] { fake, video, unknown, empty }) Directory.Delete(Path.GetDirectoryName(p)!, true);
        }
    }

    [Fact]
    public void Campo_de_arquivo_respeita_o_limite_de_itens_e_escolhe_pelo_seletor()
    {
        var parameter = new CloudEndpointParameter { Name = "refs", Type = CloudParameterType.Asset, AssetKinds = ["image"], MaxItems = 2 };
        var endpoint = new CloudEndpoint
        {
            Id = "e", ProviderId = "p", ModelId = "m", Operation = "o", Path = "/x", Parameters = [parameter],
        };
        Assert.Empty(CloudEndpointValidator.Validate(endpoint, new Dictionary<string, string> { ["refs"] = "a.png\nb.png" }));
        Assert.Single(CloudEndpointValidator.Validate(endpoint, new Dictionary<string, string> { ["refs"] = "a.png\nb.png\nc.png" }));

        var single = parameter with { MaxItems = 1 };
        Assert.Single(CloudEndpointValidator.Validate(endpoint with { Parameters = [single] }, new Dictionary<string, string> { ["refs"] = "a.png\nb.png" }));

        var picks = new Queue<IReadOnlyList<string>>([["x.png", "y.png"], ["y.png", "z.png"]]);
        var field = new CampoViewModel(parameter, () => picks.Dequeue());
        field.PickFilesCommand.Execute(null);
        Assert.Equal("x.png\ny.png", field.Value);
        Assert.False(field.CanPickMore);
        field.PickFilesCommand.Execute(null); // já cheio: o excedente é ignorado e o campo avisa
        Assert.Equal("x.png\ny.png", field.Value);
        Assert.NotEmpty(field.Error);
        field.ClearFilesCommand.Execute(null);
        Assert.False(field.HasFiles);
        Assert.Equal("Nenhum arquivo escolhido", field.FilesText);
    }

    [Fact]
    public async Task Campo_com_opcoes_do_provedor_so_consulta_ao_clicar_e_escolher_preenche_o_campo()
    {
        var parameter = new CloudEndpointParameter { Name = "voice_id", Type = CloudParameterType.Text, MaxLength = 128 };
        var calls = 0;
        var answer = ((IReadOnlyList<ProviderFieldOption>)[new("v1", "Ana (pt-BR, female)", false), new("v2", "Minha voz", true)], (string?)null);
        var field = new CampoViewModel(parameter, null, null, () => { calls++; return Task.FromResult(answer); });
        Assert.True(field.CanLoadOptions);
        Assert.Equal(0, calls); // nada é consultado ao abrir o formulário
        Assert.False(field.HasSuggestions);

        await field.LoadOptionsCommand.ExecuteAsync(null);
        Assert.Equal(1, calls);
        Assert.Equal(["v1", "v2"], field.Suggestions.Select(s => s.Value));
        Assert.Equal(["Pública do provedor", "Da sua conta"], field.Suggestions.Select(s => s.Origin));
        Assert.True(field.HasSuggestions);
        Assert.Equal("", field.OptionsMessage);

        field.SelectedSuggestion = field.Suggestions[1];
        Assert.Equal("v2", field.Value);
        field.Value = "digitado-a-mao"; // o campo continua aceitando outro valor
        Assert.Equal("digitado-a-mao", field.Value);
    }

    [Fact]
    public async Task Campo_com_opcoes_mostra_o_problema_quando_o_provedor_nao_responde_e_campo_comum_nao_oferece_o_botao()
    {
        var parameter = new CloudEndpointParameter { Name = "voice_id", Type = CloudParameterType.Text };
        var field = new CampoViewModel(parameter, null, null, () => Task.FromResult(((IReadOnlyList<ProviderFieldOption>)[], (string?)"Sem conexão.")));
        await field.LoadOptionsCommand.ExecuteAsync(null);
        Assert.Equal("Sem conexão.", field.OptionsMessage);
        Assert.False(field.HasSuggestions);
        Assert.False(new CampoViewModel(parameter).CanLoadOptions);
    }

    [Fact]
    public void Campo_de_arquivo_oferece_as_midias_da_biblioteca_e_atualiza_a_lista_ao_abrir()
    {
        var parameter = new CloudEndpointParameter { Name = "imagens", Type = CloudParameterType.Asset, AssetKinds = ["image"], MaxItems = 3 };
        IReadOnlyList<ItemDaBiblioteca> library = [];
        var field = new CampoViewModel(parameter, null, () => library);
        Assert.False(field.HasLibraryItems); // sem projeto ou sem mídia: o botão fica escondido

        // Caminhos montados pelo sistema: o separador de pasta muda entre Windows e Linux.
        var praia = Path.Combine(Path.GetTempPath(), "midia", "praia.png");
        var casa = Path.Combine(Path.GetTempPath(), "midia", "casa.png");
        library = [new ItemDaBiblioteca("praia.png", praia), new ItemDaBiblioteca("casa.png", casa)];
        field.LoadLibraryCommand.Execute(null); // o botão recarrega a lista ao abrir
        Assert.True(field.HasLibraryItems);
        Assert.Equal(["praia.png", "casa.png"], field.LibraryItems.Select(i => i.Name));

        field.AddFromLibraryCommand.Execute(field.LibraryItems[0]);
        field.AddFromLibraryCommand.Execute(field.LibraryItems[1]);
        field.AddFromLibraryCommand.Execute(field.LibraryItems[0]); // repetida: não entra de novo
        Assert.Equal(praia + "\n" + casa, field.Value);
        Assert.Equal("praia.png, casa.png", field.FilesText); // só os nomes aparecem na tela
    }

    [Theory]
    [InlineData("image/png", new byte[] { 0x89, 0x50, 0x4E, 0x47, 0, 0, 0, 0 }, true)]
    [InlineData("image/png", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0, 0, 0, 0 }, false)]
    [InlineData("video/mp4", new byte[] { 0, 0, 0, 24, 0x66, 0x74, 0x79, 0x70 }, true)]
    [InlineData("audio/mpeg", new byte[] { 0x49, 0x44, 0x33, 4, 0, 0, 0, 0 }, true)]
    [InlineData("audio/wav", new byte[] { 0x52, 0x49, 0x46, 0x46, 1, 0, 0, 0, 0x57, 0x41, 0x56, 0x45 }, true)]
    [InlineData("audio/wav", new byte[] { 0x52, 0x49, 0x46, 0x46, 1, 0, 0, 0, 0x41, 0x56, 0x49, 0x20 }, false)]
    [InlineData("video/webm", new byte[] { 0x1A, 0x45, 0xDF, 0xA3 }, true)]
    public void Conteudo_do_arquivo_precisa_corresponder_ao_tipo(string mime, byte[] header, bool expected) =>
        Assert.Equal(expected, EntradasDeArquivo.MatchesContent(mime, header));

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
    public async Task Ocultar_um_modelo_tira_das_listas_de_uso_mas_ele_volta_em_Ocultos_e_pode_ser_reexibido()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        var modelId = f.VideoAlfa.Model.Id;
        Assert.Contains(f.Service.VisibleAccesses, a => a.Model.Id == modelId);

        await f.Service.SetModelHiddenAsync(modelId, true);
        Assert.True(f.Service.IsModelHidden(modelId));
        Assert.DoesNotContain(f.Service.VisibleAccesses, a => a.Model.Id == modelId);
        Assert.Contains(f.Service.Accesses, a => a.Model.Id == modelId); // o catálogo segue completo

        var catalog = new CentralDeIaViewModel(f.Service, Nav()).Catalog;
        catalog.SelectedShow = "Todos os modelos";
        Assert.Contains(catalog.Rows, r => r.Model.Id == modelId && r.IsHidden);
        catalog.SelectedShow = "Habilitados";
        Assert.DoesNotContain(catalog.Rows, r => r.Model.Id == modelId);
        catalog.SelectedShow = "Ocultos";
        var row = Assert.Single(catalog.Rows, r => r.Model.Id == modelId);

        // reexibir: o mesmo botão do detalhe do modelo
        catalog.SelectedRow = row;
        await ((CommunityToolkit.Mvvm.Input.IAsyncRelayCommand)catalog.Detail!.ToggleHiddenCommand).ExecuteAsync(null);
        Assert.False(f.Service.IsModelHidden(modelId));
        Assert.Contains(f.Service.VisibleAccesses, a => a.Model.Id == modelId);
    }

    [Fact]
    public async Task Cancelamento_sem_suporte_do_endpoint_mantem_o_acompanhamento_e_avisa()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        await f.Service.SendAsync(f.VideoAlfa, Fixture.Video(), "x");

        var message = await f.Service.CancelJobAsync(f.Service.Jobs[0].Id);

        Assert.Contains("recusou o cancelamento", message);
        // sem confirmação do provedor a tarefa nunca vira "Cancelada": o provedor ainda pode concluir e cobrar
        Assert.Equal(AiJobStatus.CancelRequested, f.Service.Jobs[0].Status);
    }

    [Fact]
    public void Catalogo_mostra_cada_modelo_uma_vez_com_os_acessos_e_filtra_por_capacidade()
    {
        var page = new CentralDeIaViewModel(new Fixture().Service, Nav());
        var catalog = page.Catalog;
        Assert.Equal("Habilitados", catalog.SelectedShow); // abre só com o que pode ser usado (aqui, nada: a nuvem está desligada)
        catalog.SelectedShow = catalog.ShowOptions[0];

        Assert.Equal(4, catalog.Rows.Count);
        var video = catalog.Rows.Single(r => r.Model.Id == "modelo-video");
        Assert.Equal(3, video.Accesses.Count);

        catalog.FilterByCapability(CloudCapabilities.TextToSpeech);
        Assert.Equal("Voz Teste", Assert.Single(catalog.Rows).Name);

        catalog.SelectedRow = catalog.Rows[0];
        Assert.NotNull(catalog.Detail?.Form);
        catalog.ClearFiltersCommand.Execute(null);
        Assert.Equal("Habilitados", catalog.SelectedShow); // limpar os filtros volta ao padrão
        catalog.SelectedShow = catalog.ShowOptions[0];
        Assert.Equal(4, catalog.Rows.Count);
    }

    [Fact]
    public void Acesso_sem_adaptador_nao_tem_formulario_nem_pode_ser_usado()
    {
        var f = new Fixture();
        var gama = f.Service.Accesses.Single(a => a.Access.Id == "acc-video-gama");
        Assert.False(f.Service.HasAdapter(gama.Provider.Id)); // sem adaptador do provedor, nada é enviado

        var page = new CentralDeIaViewModel(f.Service, Nav());
        page.Catalog.SelectedShow = page.Catalog.ShowOptions[0];
        page.Catalog.SelectedRow = page.Catalog.Rows.Single(r => r.Model.Id == "modelo-video");
        page.Catalog.Detail!.SelectedAccess = page.Catalog.Detail.Row.Accesses.Single(a => a.Info.Access.Id == "acc-video-gama");
        Assert.Null(page.Catalog.Detail.Form);
        Assert.Contains("Aguardando validação", page.Catalog.Detail.SelectedAccess!.BlockedReason);
    }

    [Fact]
    public void Acessos_do_detalhe_vao_do_mais_barato_ao_mais_caro_e_o_inicial_e_o_mais_barato_utilizavel()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        var page = new CentralDeIaViewModel(f.Service, Nav());
        page.Catalog.SelectedRow = page.Catalog.Rows.Single(r => r.Model.Id == "modelo-video");
        var detail = page.Catalog.Detail!;
        var prices = detail.OrderedAccesses.Select(a => a.Info.Price?.UnitPrice ?? decimal.MaxValue).ToList();
        Assert.Equal(prices.Order(), prices);
        Assert.Equal(detail.OrderedAccesses.First(a => a.CanUse), detail.SelectedAccess);
        Assert.All(detail.OrderedAccesses, a => Assert.StartsWith(a.ProviderName + " - ", a.OptionText, StringComparison.Ordinal));
    }

    [Fact]
    public void Parametros_curtos_seguidos_ficam_ate_tres_por_linha_e_texto_longo_ocupa_a_linha_inteira()
    {
        static CampoViewModel Campo(string nome, CloudParameterType tipo, int? maxLength = null) =>
            new(new CloudEndpointParameter { Name = nome, Type = tipo, MaxLength = maxLength });
        var campos = new[]
        {
            Campo("prompt", CloudParameterType.Text), Campo("width", CloudParameterType.Integer), Campo("height", CloudParameterType.Integer),
            Campo("steps", CloudParameterType.Integer), Campo("formato", CloudParameterType.Choice), Campo("voice_id", CloudParameterType.Text, 64),
            Campo("seed", CloudParameterType.Integer), Campo("negative_prompt", CloudParameterType.Text), Campo("nsfw", CloudParameterType.Boolean),
        };
        Assert.Equal(
            ["prompt", "width,height,steps", "formato,voice_id,seed", "negative_prompt", "nsfw"],
            FormularioEndpointViewModel.RowsOf(campos, 3).Select(l => string.Join(",", l.Fields.Select(f => f.Name))));
        // painel estreito (aba IA do editor): um campo por linha
        Assert.All(FormularioEndpointViewModel.RowsOf(campos, 1), l => Assert.Single(l.Fields));
    }

    [Theory]
    [InlineData("image", "image")]
    [InlineData("Vídeo", "video")]
    [InlineData("video", "video")]
    [InlineData("Áudio / Voz", "audio")]
    [InlineData("language", "text")]
    [InlineData("Texto / Roteiro", "text")]
    [InlineData("outra", null)]
    public void Modalidade_do_modelo_sai_das_categorias_do_catalogo(string categoria, string? esperado) =>
        Assert.Equal(esperado, FormularioEndpointViewModel.ModalityOf([categoria]));

    [Fact]
    public void Botao_de_envio_diz_o_que_o_modelo_gera_e_o_catalogo_abre_em_habilitados()
    {
        var f = new Fixture(cloud: true, providerEnabled: true, key: true);
        var page = new CentralDeIaViewModel(f.Service, Nav());
        Assert.Equal("Habilitados", page.Catalog.SelectedShow);
        page.Catalog.SelectedRow = page.Catalog.Rows.Single(r => r.Model.Id == "modelo-video");
        Assert.Equal("Gerar vídeo", page.Catalog.Detail!.Form!.SubmitText);
        page.Catalog.SelectedRow = page.Catalog.Rows.Single(r => r.Model.Id == "modelo-imagem");
        Assert.Equal("Gerar imagem", page.Catalog.Detail!.Form?.SubmitText ?? "Gerar imagem");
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

    [Theory]
    [InlineData(@"\\servidor\pasta\a.png", false)]
    [InlineData("//servidor/pasta/a.png", false)]
    [InlineData("relativo/a.png", false)]
    public void Biblioteca_ignora_caminhos_de_rede_e_relativos(string path, bool expected) =>
        Assert.Equal(expected, CentralDeIaServico.IsLocalPath(path));

    [Fact]
    public void Biblioteca_aceita_caminho_de_unidade_local()
    {
        var local = Path.Combine(Path.GetTempPath(), "a.png");
        Assert.True(CentralDeIaServico.IsLocalPath(local));
    }

    [Fact]
    public void Sem_chave_de_API_acoes_comparador_e_simulador_ficam_desativados_com_a_dica()
    {
        var f = new Fixture(cloud: false, providerEnabled: false, key: false);
        var page = new CentralDeIaViewModel(f.Service, Nav());
        page.OnNavigatedTo();

        Assert.False(page.Overview.HasAnyKey);
        Assert.False(page.Comparer.HasAnyKey);
        Assert.False(page.Simulator.HasAnyKey);
        Assert.Equal("Nenhum provedor habilitado", page.Overview.NoProviderTip);
        Assert.Equal("Nenhum provedor habilitado", page.Comparer.NoProviderTip);
        Assert.Equal("Nenhum provedor habilitado", page.Simulator.NoProviderTip);
        Assert.All(page.Catalog.Rows, r => Assert.Equal("Não habilitado", r.EnabledText));
    }

    [Fact]
    public void Chave_do_ElevenLabs_tem_de_comecar_com_sk_e_os_outros_provedores_nao_tem_regra()
    {
        Assert.Equal("sk_", CentralDeIaServico.KeyPrefix("elevenlabs"));
        Assert.Equal("", CentralDeIaServico.KeyPrefix("prov-alfa"));
        Assert.Equal("", CentralDeIaServico.KeyPrefix("openai"));
    }

    [Fact]
    public async Task Informar_a_chave_liga_a_nuvem_e_o_provedor_e_libera_as_telas()
    {
        var f = new Fixture(cloud: false, providerEnabled: false, key: false);
        var page = new CentralDeIaViewModel(f.Service, Nav());
        page.OnNavigatedTo();
        Assert.False(page.Comparer.HasAnyKey);

        var card = page.Providers.Cards.Single(c => c.Id == "prov-alfa");
        card.NewKey = "chave-de-teste-1234567890";
        await card.SaveKeyCommand.ExecuteAsync(null);

        Assert.True(page.Overview.HasAnyKey);
        Assert.True(page.Comparer.HasAnyKey);
        Assert.True(page.Simulator.HasAnyKey);
        Assert.Null(page.Overview.NoProviderTip);
        Assert.True(f.Service.Cloud.Enabled);
        Assert.Contains("prov-alfa", f.Service.Cloud.EnabledProviders);
        page.Catalog.SelectedShow = page.Catalog.ShowOptions[0];
        Assert.Contains(page.Catalog.Rows, r => r.EnabledText == "Habilitado"); // modelos do provedor com chave
        Assert.Contains(page.Catalog.Rows, r => r.EnabledText == "Não habilitado"); // modelos só de provedores sem chave

        // filtro "Exibir:"
        Assert.Equal(["Todos os modelos", "Habilitados", "Não habilitados", "Ocultos"], page.Catalog.ShowOptions);
        var all = page.Catalog.Rows.Count;
        page.Catalog.SelectedShow = "Habilitados";
        Assert.NotEmpty(page.Catalog.Rows);
        Assert.All(page.Catalog.Rows, r => Assert.True(r.IsEnabled));
        page.Catalog.SelectedShow = "Não habilitados";
        Assert.NotEmpty(page.Catalog.Rows);
        Assert.All(page.Catalog.Rows, r => Assert.False(r.IsEnabled));
        page.Catalog.SelectedShow = "Todos os modelos";
        Assert.Equal(all, page.Catalog.Rows.Count);
    }

    [Fact]
    public async Task Fechar_a_caixa_de_informacao_grava_a_escolha_e_ela_nao_volta()
    {
        var f = new Fixture(cloud: false, providerEnabled: false, key: false);
        var page = new CentralDeIaViewModel(f.Service, Nav());
        page.OnNavigatedTo();
        Assert.True(page.Overview.ShowInfoNotice);

        await page.Overview.DismissInfoCommand.ExecuteAsync(null);

        Assert.False(page.Overview.ShowInfoNotice);
        Assert.True(f.Service.Cloud.InfoNoticeDismissed);
        var again = new CentralDeIaViewModel(f.Service, Nav()); // abrir a tela de novo
        again.OnNavigatedTo();
        Assert.False(again.Overview.ShowInfoNotice);
    }

    private static CampoViewModel Campo(CloudParameterType type, string name = "campo", decimal? min = null, decimal? max = null, string? help = null, int? maxLength = null) =>
        new(new CloudEndpointParameter { Name = name, Type = type, Min = min, Max = max, Help = help, MaxLength = maxLength });

    [Theory]
    [InlineData("prompt", true)]
    [InlineData("negative_prompt", true)]
    [InlineData("positivePrompt", true)]
    [InlineData("system", true)]
    [InlineData("language_code", false)]
    [InlineData("voice_id", false)]
    public void Campos_de_prompt_tem_caixa_de_varias_linhas_e_os_demais_textos_uma_linha(string name, bool multiline)
    {
        var field = Campo(CloudParameterType.Text, name);
        Assert.Equal(multiline, field.IsMultiline);
        Assert.Equal(!multiline, field.IsSingleLineText);
        Assert.False(field.IsNumeric);
    }

    [Fact]
    public void Campo_numerico_so_aceita_valores_dentro_dos_limites_e_inteiros_para_inteiro()
    {
        var seed = Campo(CloudParameterType.Integer, "num_images", min: 1, max: 4);
        Assert.True(seed.IsNumeric);
        Assert.False(seed.IsSingleLineText);
        Assert.Equal(1m, seed.NumMin);
        Assert.Equal(4m, seed.NumMax);
        Assert.Equal("0", seed.NumFormat);

        seed.NumberValue = 9; // acima do máximo
        Assert.Equal("4", seed.Value);
        seed.NumberValue = -3; // abaixo do mínimo
        Assert.Equal("1", seed.Value);
        seed.NumberValue = 2.6m; // inteiro: arredonda
        Assert.Equal("3", seed.Value);
        seed.NumberValue = null; // campo opcional esvaziado
        Assert.Equal("", seed.Value);

        var scale = Campo(CloudParameterType.Number, "guidance_scale", min: 1, max: 20);
        scale.NumberValue = 3.5m;
        Assert.Equal("3.5", scale.Value);
        Assert.Equal(3.5m, scale.NumberValue);
        Assert.Equal("0.##", scale.NumFormat);
    }

    [Fact]
    public void Campo_com_ajuda_mostra_e_esconde_o_texto()
    {
        var field = Campo(CloudParameterType.Text, "language_code", help: "Idioma falado no áudio, em código ISO.");
        Assert.True(field.HasHelp);
        Assert.False(field.ShowHelp);
        field.ToggleHelpCommand.Execute(null);
        Assert.True(field.ShowHelp);
        Assert.Contains("código ISO", field.HelpText);
        Assert.False(Campo(CloudParameterType.Text, "x").HasHelp);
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
    [Fact]
    public void Secoes_de_filtro_abrem_e_fecham_e_o_provedor_comeca_fechado()
    {
        var page = new CentralDeIaViewModel(new Fixture().Service, Nav());
        var catalog = page.Catalog;
        Assert.True(catalog.CategoryOpen);
        Assert.True(catalog.CapabilityOpen);
        Assert.False(catalog.ProviderOpen);
        Assert.Equal(["\u25BE", "\u25BE", "\u25B8"], [catalog.CategoryGlyph, catalog.CapabilityGlyph, catalog.ProviderGlyph]);

        catalog.ToggleProviderCommand.Execute(null);
        catalog.ToggleCategoryCommand.Execute(null);
        Assert.True(catalog.ProviderOpen);
        Assert.False(catalog.CategoryOpen);
        Assert.Equal("\u25BE", catalog.ProviderGlyph);
        Assert.Equal("\u25B8", catalog.CategoryGlyph);

        catalog.ClearFiltersCommand.Execute(null); // limpar os filtros não mexe em quais seções estão abertas
        Assert.True(catalog.ProviderOpen);
        Assert.False(catalog.CategoryOpen);
    }
}
