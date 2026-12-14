// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Application.Media;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels.AI;
using MeuEditorDeVideo.UnitTests.CloudAI;

namespace MeuEditorDeVideo.UnitTests.CentralDeIa;

/// <summary>
/// "Animar esta imagem" de ponta a ponta contra o adaptador REAL do Alibaba (catálogo-base real, regiões, Workspace, chave por região) com
/// HTTP falso: nenhuma rede, nenhuma chave verdadeira. O fluxo é o mesmo que qualquer provedor que declare imagem para vídeo usa.
/// </summary>
public sealed class AnimarImagemAlibabaTests : IDisposable
{
    private const string Key = "sk-ALIBABA-FALSA-000111";
    private const string TaskUuid = "86ecf553-d340-4e21-af6e-a0c6a421c010";
    private static readonly byte[] Mp4 = [0, 0, 0, 24, 102, 116, 121, 112, 105, 115, 111, 109, 0, 0, 2, 0];

    private readonly TempPaths _paths = new();
    private readonly List<IDisposable> _disposables = [];
    private readonly string _image;

    public AnimarImagemAlibabaTests()
    {
        _image = Path.Combine(_paths.Root, "foto.png");
        File.WriteAllBytes(_image, [137, 80, 78, 71, 13, 10, 26, 10, 9, 8, 7, 6, 5, 4, 3, 2]);
    }

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private sealed class MemorySettings : ISettingsService
    {
        public AppSettings Current { get; private set; } = new();

        public event EventHandler<AppSettings>? Changed;

        public Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
        {
            Current = settings;
            Changed?.Invoke(this, settings);
            return Task.CompletedTask;
        }
    }

    private sealed class Fonte(CloudCatalog catalog, ICloudProviderRegistry providers) : ICentralDeIaFonte
    {
        public CloudCatalog Catalog => catalog;
        public ICloudProviderRegistry Providers => providers;
        public bool IsTestData => false;
    }

    /// <summary>Importação falsa: devolve uma mídia com a origem recebida (a real analisa o arquivo com o FFmpeg).</summary>
    private sealed class FakeImport : IMediaImportService
    {
        public List<(string Path, AiOrigin? Origin)> Calls { get; } = [];

        public Task<MediaImportResult> ImportAsync(IReadOnlyList<string> paths, string? category = null, IProgress<ImportProgress>? progress = null,
            CancellationToken cancellationToken = default, AiOrigin? origin = null)
        {
            Calls.Add((paths[0], origin));
            var asset = new MediaAsset { Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = Path.GetFileName(paths[0]), OriginalPath = paths[0], Origin = origin };
            return Task.FromResult(new MediaImportResult([asset], [], 0));
        }

        public Task<MediaImportResult> ImportSequenceAsync(string anyFrame, MeuEditorDeVideo.Domain.Time.FrameRate? frameRate = null, string? category = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private sealed class Sessao
    {
        public required FakeHandler Handler { get; init; }
        public required CentralDeIaServico Servico { get; init; }
        public required CentralDeIaTests.DialogsProxy Dialogs { get; init; }
        public required FakeImport Import { get; init; }
        public required InMemoryCloudJobStore Jobs { get; init; }
        public required MemorySecretStore Secrets { get; init; }
        public required CloudCatalog Catalog { get; init; }
    }

    private static string TaskJson(string status, string extra = "") =>
        $$"""{"output":{"task_id":"{{TaskUuid}}","task_status":"{{status}}"{{extra}}},"request_id":"r"}""";

    /// <summary>Servidor falso: criação, consultas (pendente, em execução, sucesso) e download do resultado.</summary>
    private FakeHandler Server(params string[] pollBodies)
    {
        var polls = 0;
        return new FakeHandler(r =>
        {
            if (!r.Uri.Host.EndsWith("maas.aliyuncs.com", StringComparison.Ordinal)) return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(Mp4) };
            if (r.Method == HttpMethod.Post && r.Uri.AbsolutePath.EndsWith("/cancel", StringComparison.Ordinal))
                return FakeHandler.Json(400, """{"code":"InvalidParameter","message":"task status is not PENDING"}"""); // em execução: o provedor recusa
            if (r.Method == HttpMethod.Post) return FakeHandler.Json(200, TaskJson("PENDING"));
            if (r.Uri.AbsolutePath.EndsWith(TaskUuid, StringComparison.Ordinal))
                return FakeHandler.Json(200, pollBodies[Math.Min(polls++, pollBodies.Length - 1)]);
            return FakeHandler.Json(200, """{"output":{"task_status":"UNKNOWN"}}"""); // validação da região
        });
    }

    private static readonly string Success = TaskJson("SUCCEEDED", ",\"video_url\":\"https://dashscope-result-sgp.oss-ap-southeast-1.aliyuncs.com/a/b.mp4?Signature=abc\"");

    private async Task<Sessao> NewSessionAsync(FakeHandler handler, bool consent = true, InMemoryCloudJobStore? jobs = null, MemorySecretStore? secrets = null, bool saveRegion = true)
    {
        var catalog = new CloudCatalogService(_paths);
        var store = secrets ?? new MemorySecretStore();
        var alibaba = new AlibabaProvider(store, catalog, handler);
        _disposables.Add(alibaba);
        var dialog = DispatchProxy.Create<IDialogService, CentralDeIaTests.DialogsProxy>();
        var proxy = (CentralDeIaTests.DialogsProxy)(object)dialog;
        proxy.Answer = consent;
        var import = new FakeImport();
        var jobStore = jobs ?? new InMemoryCloudJobStore();
        var servico = new CentralDeIaServico(new Fonte(catalog.Current, new FakeProviderRegistry([alibaba])), new MemorySettings(), dialog, store,
            jobs: jobStore, importer: new GeneratedMediaImporter(import), resultsRoot: Path.Combine(_paths.Root, "resultados"), pollInterval: TimeSpan.FromHours(1)); // as consultas dos testes são manuais (RefreshJobsAsync)
        if (saveRegion) Assert.Equal((RegionSaveOutcome.Saved, (ProviderConnectionStatus?)ProviderConnectionStatus.Connected), await servico.SaveRegionAsync("alibaba", "sg", "ws-sg", Key));
        return new Sessao { Handler = handler, Servico = servico, Dialogs = proxy, Import = import, Jobs = jobStore, Secrets = store, Catalog = catalog.Current };
    }

    private static AcessoInfo Wan26(CentralDeIaServico servico) => servico.Accesses.First(a => a.Access.ProviderModelId == "wan2.6-i2v");

    private Dictionary<string, string> Values(AcessoInfo info) => new()
    {
        ["region"] = "sg", ["prompt"] = "A câmera se afasta devagar", ["resolution"] = "720P", ["duration"] = "5",
        [AnimarImagemViewModel.ImageParameterOf(info.Endpoint)!] = _image,
    };

    private static readonly AiJobEditContext Context = new(AiEditActions.AnimateImage, Guid.NewGuid(), Guid.NewGuid(), AiEditPlacements.LibraryOnly);

    private static int Posts(FakeHandler h) => h.Requests.Count(r => r.Method == HttpMethod.Post);

    // ------------------------------------------------------------------------------------------------------------------

    [Fact]
    public void Qualquer_acesso_do_catalogo_real_que_declara_imagem_para_video_tem_campo_de_imagem_e_funciona_no_mesmo_fluxo()
    {
        var catalog = new CloudCatalogService(_paths).Current;
        var accesses = catalog.Accesses.Where(a => catalog.Endpoints.FirstOrDefault(e => a.EndpointIds.Contains(e.Id)) is { } e
            && e.Capabilities.Any(c => c.CapabilityId == CloudCapabilities.ImageToVideo)).ToList();
        Assert.NotEmpty(accesses);
        var providers = accesses.Select(a => a.ProviderId).Distinct().ToList();
        Assert.Contains("alibaba", providers);
        Assert.Contains("byteplus", providers);
        Assert.Contains("vidu", providers);
        foreach (var a in accesses)
        {
            var endpoint = catalog.Endpoints.First(e => a.EndpointIds.Contains(e.Id));
            Assert.True(AnimarImagemViewModel.ImageParameterOf(endpoint) is not null, $"{a.Id}: sem campo de imagem para animar");
        }
        // Os campos variam por provedor (img_url, first_frame, ...): o nome vem do catálogo, não do código da interface.
        Assert.Equal("img_url", AnimarImagemViewModel.ImageParameterOf(catalog.Endpoints.Single(e => e.Id == "alibaba-create-wan-2-6-i2v")));
        Assert.Equal("first_frame", AnimarImagemViewModel.ImageParameterOf(catalog.Endpoints.Single(e => e.Id == "alibaba-create-wan-3-0")));
    }

    [Fact]
    public async Task Confirmacao_negada_nao_chama_o_provedor_e_confirmada_cria_a_tarefa_no_host_da_regiao_com_a_imagem_em_base64()
    {
        var s = await NewSessionAsync(Server(TaskJson("RUNNING"), Success), consent: false);
        var info = Wan26(s.Servico);
        var before = s.Handler.Requests.Count;

        var negado = await s.Servico.SendAsync(info, Values(info), "Animar a imagem \"foto.png\"", editContext: Context);

        Assert.Equal(EnvioResultado.ConsentimentoNegado, negado.Resultado);
        Assert.Equal(before, s.Handler.Requests.Count); // nem uma chamada além da validação da região
        Assert.Empty(s.Jobs.Load());
        var shown = Assert.Single(s.Dialogs.Shown);
        Assert.Equal("ws-sg.ap-southeast-1.maas.aliyuncs.com", shown.DestinationHost);
        Assert.Contains("Alibaba", shown.ProviderName);
        Assert.Equal("image/png", Assert.Single(shown.Inputs).MediaType);

        s.Dialogs.Answer = true;
        var enviado = await s.Servico.SendAsync(info, Values(info), "Animar a imagem \"foto.png\"", editContext: Context);

        Assert.Equal(EnvioResultado.Enviado, enviado.Resultado);
        Assert.Equal(1, Posts(s.Handler));
        var post = s.Handler.Requests.Single(r => r.Method == HttpMethod.Post);
        Assert.Equal("ws-sg.ap-southeast-1.maas.aliyuncs.com", post.Uri.Host);
        Assert.Equal("Bearer " + Key, post.Header("Authorization"));
        using var body = JsonDocument.Parse(post.Body!);
        Assert.Equal("wan2.6-i2v", body.RootElement.GetProperty("model").GetString());
        var input = body.RootElement.GetProperty("input");
        Assert.StartsWith("data:image/png;base64,", input.GetProperty("img_url").GetString(), StringComparison.Ordinal);
        Assert.Equal("A câmera se afasta devagar", input.GetProperty("prompt").GetString());
        Assert.Equal(5, body.RootElement.GetProperty("parameters").GetProperty("duration").GetInt32());
        Assert.False(body.RootElement.GetProperty("parameters").TryGetProperty("region", out _));
        var job = Assert.Single(s.Jobs.Load());
        Assert.Equal("sg." + TaskUuid, job.ProviderTaskId);
        Assert.Equal(Context, job.EditContext);
        Assert.Equal(CloudCapabilities.ImageToVideo, job.CapabilityId);
    }

    [Fact]
    public async Task Consulta_pendente_depois_sucesso_baixa_importa_como_midia_nova_com_origem_e_deixa_o_original_intacto()
    {
        var s = await NewSessionAsync(Server(TaskJson("PENDING"), TaskJson("RUNNING"), Success));
        var info = Wan26(s.Servico);
        var hashBefore = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(_image)));
        var sent = await s.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);
        var jobId = sent.Job!.Id;

        await s.Servico.RefreshJobsAsync();
        Assert.Equal(AiJobStatus.Queued, s.Servico.Jobs.Single().Status);
        await s.Servico.RefreshJobsAsync();
        Assert.Equal(AiJobStatus.Running, s.Servico.Jobs.Single().Status);
        await s.Servico.RefreshJobsAsync();
        Assert.Equal(AiJobStatus.Completed, s.Servico.Jobs.Single().Status);

        var message = await s.Servico.ImportResultAsync(jobId);

        Assert.Contains("foi importado", message);
        var (importedPath, origin) = Assert.Single(s.Import.Calls);
        Assert.NotEqual(_image, importedPath);
        Assert.Equal(Mp4, File.ReadAllBytes(importedPath));
        Assert.Equal("alibaba", origin!.ProviderId);
        Assert.Equal(info.Model.Id, origin.ModelId);
        Assert.Equal(jobId, origin.JobId);
        Assert.Null(origin.Prompt); // o prompt não vai para a origem por padrão
        Assert.NotNull(s.Servico.Jobs.Single().ResultAssetId);
        Assert.Equal(hashBefore, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(_image)))); // a imagem original não foi alterada
        Assert.DoesNotContain(s.Handler.Requests.Where(r => !r.Uri.Host.EndsWith("maas.aliyuncs.com", StringComparison.Ordinal)), r => r.Header("Authorization") is not null); // a chave não vai ao download
    }

    [Fact]
    public async Task Falha_do_provedor_deixa_a_tarefa_registrada_com_codigo_seguro_sem_importar_nada()
    {
        var s = await NewSessionAsync(Server(TaskJson("FAILED", ",\"code\":\"DataInspectionFailed\",\"message\":\"bloqueado " + Key + "\"")));
        var info = Wan26(s.Servico);
        await s.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);

        await s.Servico.RefreshJobsAsync();

        var job = s.Servico.Jobs.Single();
        Assert.Equal(AiJobStatus.Failed, job.Status);
        Assert.Equal("generation-failed-DataInspectionFailed", job.SafeErrorCode);
        Assert.DoesNotContain(Key, JsonSerializer.Serialize(job), StringComparison.Ordinal);
        Assert.Empty(s.Import.Calls);
        Assert.Contains("ainda não foi concluída", await s.Servico.ImportResultAsync(job.Id));
    }

    [Fact]
    public async Task Queda_de_rede_no_envio_deixa_a_tarefa_incerta_e_nunca_reenvia_sozinha()
    {
        var handler = new FakeHandler((r, _) => r.Method == HttpMethod.Post
            ? throw new HttpRequestException("sem rede")
            : Task.FromResult(FakeHandler.Json(200, """{"output":{"task_status":"UNKNOWN"}}""")));
        var s = await NewSessionAsync(handler);
        var info = Wan26(s.Servico);

        var response = await s.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);

        Assert.Equal(EnvioResultado.Incerto, response.Resultado);
        Assert.Equal(AiJobStatus.Unknown, s.Servico.Jobs.Single().Status);
        await s.Servico.RefreshJobsAsync();
        await s.Servico.RefreshJobsAsync();
        Assert.Equal(1, Posts(handler)); // um único envio: cobrança nunca é repetida sozinha
        Assert.Equal(Context, s.Servico.Jobs.Single().EditContext); // a tarefa fica registrada para o usuário decidir
    }

    [Fact]
    public async Task Consulta_com_erro_de_rede_repete_com_recuo_e_nao_derruba_a_tarefa()
    {
        var gets = 0;
        var handler = new FakeHandler((r, _) =>
        {
            if (!r.Uri.Host.EndsWith("maas.aliyuncs.com", StringComparison.Ordinal)) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(Mp4) });
            if (r.Method == HttpMethod.Post) return Task.FromResult(FakeHandler.Json(200, TaskJson("PENDING")));
            if (!r.Uri.AbsolutePath.EndsWith(TaskUuid, StringComparison.Ordinal)) return Task.FromResult(FakeHandler.Json(200, """{"output":{"task_status":"UNKNOWN"}}"""));
            return ++gets <= 1 ? throw new HttpRequestException("instável") : Task.FromResult(FakeHandler.Json(200, Success));
        });
        var s = await NewSessionAsync(handler);
        var info = Wan26(s.Servico);
        await s.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);

        await s.Servico.RefreshJobsAsync(); // a leitura falha uma vez e é repetida com recuo, sem nova criação da tarefa

        Assert.Equal(AiJobStatus.Completed, s.Servico.Jobs.Single().Status);
        Assert.Equal(2, gets);
        Assert.Equal(1, Posts(handler));
    }

    [Fact]
    public async Task Cancelar_tarefa_em_execucao_e_recusado_mas_o_acompanhamento_continua_e_o_video_e_baixado()
    {
        var s = await NewSessionAsync(Server(TaskJson("RUNNING"), TaskJson("RUNNING"), Success));
        var info = Wan26(s.Servico);
        var sent = await s.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);
        Assert.True(s.Catalog.Endpoints.Single(e => e.Id == info.Endpoint!.Id).SupportsCancel);
        var before = s.Handler.Requests.Count;

        var message = await s.Servico.CancelJobAsync(sent.Job!.Id);

        Assert.Contains("recusou o cancelamento", message);
        Assert.Equal(before + 1, s.Handler.Requests.Count); // o pedido de cancelamento foi enviado e recusado (só tarefa na fila cancela)
        var job = s.Servico.Jobs.Single();
        Assert.Equal(AiJobStatus.CancelRequested, job.Status);
        Assert.Equal(AiJobManager.CancelRefusedCode, job.SafeErrorCode);
        Assert.True(s.Servico.HasRunningJobs); // continua acompanhada

        await s.Servico.RefreshJobsAsync();
        Assert.Equal(AiJobStatus.CancelRequested, s.Servico.Jobs.Single().Status); // ainda em execução: o aviso permanece
        await s.Servico.RefreshJobsAsync();
        await s.Servico.RefreshJobsAsync();
        Assert.Equal(AiJobStatus.Completed, s.Servico.Jobs.Single().Status); // concluiu: o resultado é recebido
    }

    [Fact]
    public async Task Segundo_cancelar_depois_da_recusa_para_de_esperar()
    {
        var s = await NewSessionAsync(Server(TaskJson("RUNNING")));
        var info = Wan26(s.Servico);
        var sent = await s.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);
        await s.Servico.CancelJobAsync(sent.Job!.Id);
        var before = s.Handler.Requests.Count;

        var message = await s.Servico.CancelJobAsync(sent.Job.Id);

        Assert.Contains("pode concluir e cobrar", message);
        Assert.Equal(before, s.Handler.Requests.Count);
        Assert.Equal(AiJobManager.TrackingStoppedCode, s.Servico.Jobs.Single().SafeErrorCode);
        Assert.False(s.Servico.HasRunningJobs);
    }

    [Fact]
    public async Task Reiniciar_o_aplicativo_retoma_a_tarefa_pendente_pelo_registro_sem_novo_envio()
    {
        var handler = Server(TaskJson("RUNNING"), Success);
        var first = await NewSessionAsync(handler);
        var info = Wan26(first.Servico);
        await first.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);
        var json = JsonSerializer.Serialize(first.Jobs.Load());
        Assert.DoesNotContain(Key, json, StringComparison.Ordinal);
        Assert.DoesNotContain("data:image", json, StringComparison.Ordinal);
        Assert.DoesNotContain(_image, json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("câmera", json, StringComparison.OrdinalIgnoreCase);

        // "reiniciar": serviço novo, mesmo registro e mesmo cofre (as credenciais já estão salvas)
        var second = await NewSessionAsync(handler, jobs: first.Jobs, secrets: first.Secrets, saveRegion: false);
        var pending = Assert.Single(second.Servico.Jobs);
        Assert.Equal(AiJobStatus.Submitted, pending.Status);
        Assert.Equal(Context, pending.EditContext);
        var posts = Posts(handler);

        await second.Servico.ResumeAsync();
        await second.Servico.RefreshJobsAsync();

        Assert.Equal(AiJobStatus.Completed, second.Servico.Jobs.Single().Status);
        Assert.Equal(posts, Posts(handler)); // consultou, não reenviou
    }

    [Fact]
    public async Task Tarefa_que_passou_do_limite_deixa_de_ser_consultada_sozinha_mas_ainda_pode_ser_verificada_na_hora()
    {
        var handler = Server(TaskJson("RUNNING"), Success);
        var first = await NewSessionAsync(handler);
        var info = Wan26(first.Servico);
        await first.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);
        var old = first.Jobs.Load().Single() with { CreatedAt = DateTimeOffset.Now - CentralDeIaServico.AutoPollingLimit - TimeSpan.FromMinutes(1) };
        first.Jobs.Save([old]);

        var second = await NewSessionAsync(handler, jobs: first.Jobs, secrets: first.Secrets, saveRegion: false);

        Assert.False(second.Servico.HasRunningJobs); // o acompanhamento automático não começa
        Assert.True(CentralDeIaServico.AutoPollingExpired(second.Servico.Jobs.Single()));
        await second.Servico.RefreshJobsAsync(); // "Verificar agora" consulta mesmo assim
        await second.Servico.RefreshJobsAsync();
        Assert.Equal(AiJobStatus.Completed, second.Servico.Jobs.Single().Status);
    }

    [Fact]
    public async Task Sem_chave_na_regiao_ou_nuvem_desligada_nada_e_enviado()
    {
        var handler = Server(Success);
        var s = await NewSessionAsync(handler, saveRegion: false);
        var info = Wan26(s.Servico);

        var semChave = await s.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);
        Assert.Equal(EnvioResultado.NuvemDesligada, semChave.Resultado);
        Assert.Empty(s.Dialogs.Shown);
        Assert.Empty(handler.Requests);

        await s.Servico.UpdateAsync(c => (c with { Enabled = true }).WithProvider("alibaba", true));
        var semRegiao = await s.Servico.SendAsync(info, Values(info), "Animar", editContext: Context);
        Assert.Equal(EnvioResultado.SemChave, semRegiao.Resultado);
        Assert.Empty(s.Dialogs.Shown);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public void Registro_de_tarefas_em_disco_guarda_o_contexto_e_ainda_le_arquivos_antigos_sem_ele()
    {
        var store = new MeuEditorDeVideo.Infrastructure.Cloud.JsonCloudJobStore(_paths);
        var job = new AiJobRecord
        {
            Id = Guid.NewGuid(), ProviderId = "alibaba", ModelId = "wan-2-6-i2v", CapabilityId = CloudCapabilities.ImageToVideo, Status = AiJobStatus.Submitted,
            CreatedAt = DateTimeOffset.Now, UpdatedAt = DateTimeOffset.Now, ProviderTaskId = "sg." + TaskUuid, EditContext = Context,
        };
        store.Save([job]);
        var file = Path.Combine(_paths.LocalData, "nuvem", "jobs.json");
        var text = File.ReadAllText(file);
        Assert.Equal(Context, Assert.Single(store.Load()).EditContext);
        Assert.DoesNotContain(Key, text, StringComparison.Ordinal);
        Assert.DoesNotContain("http", text, StringComparison.OrdinalIgnoreCase); // nenhuma URL (assinada ou não) vai para o registro

        // arquivo gravado por uma versão anterior (sem editContext): continua legível
        File.WriteAllText(file, text.Replace(",\"editContext\":" + JsonSerializer.Serialize(Context, new JsonSerializerOptions(JsonSerializerDefaults.Web)), ""));
        Assert.Null(Assert.Single(store.Load()).EditContext);
    }
}
