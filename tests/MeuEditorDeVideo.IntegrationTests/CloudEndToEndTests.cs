// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Reflection;
using System.Text;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Application.Media;
using MeuEditorDeVideo.Application.Projects;
using MeuEditorDeVideo.CloudAIEngine;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.IntegrationTests.Support;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.IntegrationTests;

/// <summary>
/// Nuvem de ponta a ponta com um provedor simulado (Kie.ai, sem rede): o serviço da Central de IA real, o gerenciador de tarefas, o
/// adaptador real, o catálogo real, o consentimento, o orçamento, o download, a importação para a biblioteca (ffmpeg de verdade) e a
/// inserção na linha do tempo, tudo com o DI do aplicativo. Só o servidor e o cofre são falsos.
/// </summary>
[Collection(IntegrationMediaCollection.Name)]
public sealed class CloudEndToEndTests : IDisposable
{
    private const string Key = "kie-e2e-SEGREDO-987654";
    private const string AccessEndpoint = "kie-ai-create-task-flux-2-pro";

    private readonly IntegrationMedia _media;
    private readonly AppContainer _app;
    private readonly List<IDisposable> _disposables = [];

    public CloudEndToEndTests(IntegrationMedia media)
    {
        _media = media;
        _app = new AppContainer(TempFiles.NewRoot("nuvem-ponta-a-ponta"));
    }

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _app.Dispose();
    }

    private IProjectService Projects => _app.Get<IProjectService>();

    private (CentralDeIaServico Service, FakeKieServer Server, RecordingDialogs Dialogs) Build(bool withKey = true, ResultLibrary? library = null)
    {
        var server = new FakeKieServer(File.ReadAllBytes(_media.Image));
        var secrets = new MemorySecrets(withKey ? Key : null);
        var catalog = new CloudCatalogService(_app.Paths);
        var provider = new KieAiProvider(secrets, catalog, server);
        _disposables.Add(catalog);
        _disposables.Add(provider);
        var fonte = new CentralDeIaFonteReal(new ValidatedCatalog(catalog), new CloudProviderRegistry([provider]));
        var dialogs = new RecordingDialogs();
        var service = new CentralDeIaServico(
            fonte, _app.Get<ISettingsService>(), dialogs.Proxy, secrets, _app.Get<ICloudUsageStore>(), _app.Get<ICloudJobStore>(), clock: null,
            importer: new GeneratedMediaImporter(_app.Get<IMediaImportService>()), timeline: null,
            resultsRoot: Path.Combine(_app.Paths.LocalData, "nuvem", "resultados"), projects: Projects, library: library, thumbnails: _app.Get<IThumbnailProvider>());
        return (service, server, dialogs);
    }

    /// <summary>Liga a nuvem e a Kie.ai e libera o envio com preço desconhecido (o preço deste acesso ainda não foi confirmado).</summary>
    private static async Task EnableAsync(CentralDeIaServico service, bool allowUnknownPrice = true)
    {
        await service.SetCloudEnabledAsync(true);
        await service.SetProviderEnabledAsync("kie-ai", true);
        if (allowUnknownPrice) await service.UpdateAsync(c => c with { BlockWhenPriceUnknown = false });
    }

    private static Dictionary<string, string> Values() => new() { ["prompt"] = "um farol ao amanhecer", ["aspect_ratio"] = "16:9", ["resolution"] = "1K" };

    [FFmpegFact]
    public void Catalogo_real_comeca_com_seed_de_1_a_10_e_output_format_png_em_imagem_e_mp4_em_video()
    {
        var (service, _, _) = Build();
        var checkedSeed = 0;
        var checkedFormat = 0;
        foreach (var info in service.Accesses.Where(a => a.Endpoint is not null))
        {
            var form = new FormularioEndpointViewModel(new AcessoViewModel(info, service), service);
            if (form.Fields.FirstOrDefault(f => f.Name == "seed" && f.IsNumeric) is { } seed)
            {
                Assert.InRange(int.Parse(seed.Value, System.Globalization.CultureInfo.InvariantCulture), 1, 10);
                checkedSeed++;
            }
            if (form.Fields.FirstOrDefault(f => f.Name == "output_format" && f.IsChoice) is { } format)
            {
                var expected = info.Model.Categories.Contains("image") ? "png" : info.Model.Categories.Contains("video") ? "mp4" : null;
                if (expected is not null && format.Choices.Contains(expected))
                {
                    Assert.Equal(expected, format.Value);
                    checkedFormat++;
                }
            }
        }
        Assert.True(checkedSeed > 0 && checkedFormat > 0, $"seed: {checkedSeed}, output_format: {checkedFormat}");
    }

    [FFmpegFact]
    public void Todo_parametro_de_todo_endpoint_do_catalogo_real_tem_ajuda()
    {
        var (service, _, _) = Build();
        var missing = service.Accesses.Where(a => a.Endpoint is not null)
            .SelectMany(a => a.Endpoint!.Parameters.Where(p => string.IsNullOrWhiteSpace(p.Help)).Select(p => $"{a.Endpoint.Id}: {p.Name}"))
            .Distinct().Order(StringComparer.Ordinal).ToList();
        Assert.True(missing.Count == 0, "Parâmetros sem ajuda: " + string.Join("; ", missing));
    }

    [FFmpegFact]
    public void Todo_parametro_do_catalogo_real_tem_nome_traduzivel()
    {
        var (service, _, _) = Build();
        var missing = service.Accesses.Where(a => a.Endpoint is not null)
            .SelectMany(a => a.Endpoint!.Parameters.Select(p => p.Name))
            .Where(n => NomesDeCampos.Lookup(n) is null)
            .Distinct().Order(StringComparer.Ordinal).ToList();
        Assert.True(missing.Count == 0, "Parâmetros sem nome em português: " + string.Join("; ", missing));
    }

    [FFmpegFact]
    public void Toda_opcao_de_toda_lista_do_catalogo_real_tem_explicacao()
    {
        var (service, _, _) = Build();
        var missing = new SortedSet<string>(StringComparer.Ordinal);
        var total = 0;
        foreach (var info in service.Accesses.Where(a => a.Endpoint is not null))
            foreach (var parameter in info.Endpoint!.Parameters.Where(p => p.Type == CloudParameterType.Choice))
                foreach (var choice in parameter.Choices)
                {
                    total++;
                    if (ExplicacaoDeOpcoes.For(parameter.Name, choice).Length == 0) missing.Add($"{parameter.Name} = {choice}");
                }
        Assert.True(total > 0);
        Assert.True(missing.Count == 0, "Opções sem explicação: " + string.Join("; ", missing));
    }

    [FFmpegFact]
    public async Task Tarefa_concluida_e_baixada_sozinha_para_a_biblioteca_com_o_nome_combinado()
    {
        Directory.CreateDirectory(_app.ProjectsDir);
        await Projects.CreateAsync(new NewProjectRequest("Biblioteca", _app.ProjectsDir, new ProjectSettings { Width = 640, Height = 360, FrameRate = FrameRate.Fps25 }, StorageMode.Linked));
        var library = new ResultLibrary(() => Path.Combine(_app.Root, "projetos-biblioteca"));
        var (service, server, _) = Build(library: library);
        service.EnsureLibraryFolders();
        Assert.True(Directory.Exists(Path.Combine(library.Root, "Kie ai")));
        await EnableAsync(service);
        var info = service.Accesses.First(a => a.Provider.Id == "kie-ai" && a.Endpoint?.Id == AccessEndpoint);
        await service.SendAsync(info, Values(), "Imagem de capa do vídeo");

        await service.RefreshJobsAsync(); // em andamento
        Assert.Empty(library.Entries());
        await service.RefreshJobsAsync(); // concluída: o download é automático

        var entry = Assert.Single(library.Entries());
        var job = Assert.Single(service.Jobs);
        Assert.Equal(AiJobStatus.Completed, job.Status);
        Assert.Equal(job.Id, entry.JobId);
        Assert.Equal("Image", entry.Kind);
        var path = library.FullPath(entry);
        Assert.True(File.Exists(path));
        Assert.Equal("Kie ai", Path.GetFileName(Path.GetDirectoryName(path)));
        Assert.Matches(@"^\d{2}-\d{2}-\d{4} \d{2}-\d{2}-\d{2} .+ Image .+\.png$", Path.GetFileName(path));
        Assert.Equal(Path.GetFileName(path), job.ResultFileName);

        // o botão da tarefa reaproveita o arquivo da biblioteca (sem baixar de novo)
        var message = await service.ImportResultAsync(job.Id);
        Assert.Contains("foi importado para a biblioteca", message);
        Assert.Single(library.Entries());

        // o que o editor faz sozinho ao concluir: importa para a biblioteca do projeto e coloca no fim da linha do tempo, sem baixar de novo
        Assert.Contains("Mídia inserida na linha do tempo", await service.ImportAndInsertResultAsync(job.Id));
        Assert.Single(library.Entries());
        Assert.Single(Projects.Current!.Project.Media);
        Assert.Single(Projects.Current.Project.MainSequence.Tracks.SelectMany(t => t.Clips));

        // miniatura da lista da Biblioteca: o próprio quadro da imagem (ffmpeg de verdade), com a largura pedida no máximo
        var thumb = await service.LibraryThumbnailAsync(entry, 160);
        Assert.NotNull(thumb);
        Assert.InRange(thumb!.Width, 1, 160);

        // um único download e um único arquivo no disco (o projeto aponta para o arquivo da biblioteca, não faz cópia)
        Assert.Equal(1, server.Requests.Count(r => r.Host == "tempfile.aiquickdraw.com"));
        Assert.Single(Directory.EnumerateFiles(library.Root, "*.png", SearchOption.AllDirectories));
        Assert.Equal(library.FullPath(entry), Projects.Current.Project.Media[0].OriginalPath);
    }

    [FFmpegFact]
    public async Task Enviar_acompanhar_baixar_importar_e_inserir_na_linha_do_tempo()
    {
        Directory.CreateDirectory(_app.ProjectsDir);
        await Projects.CreateAsync(new NewProjectRequest("Nuvem", _app.ProjectsDir,
            new ProjectSettings { Width = 640, Height = 360, FrameRate = FrameRate.Fps25 }, StorageMode.Linked));
        var (service, server, dialogs) = Build();
        await EnableAsync(service);
        var info = service.Accesses.First(a => a.Provider.Id == "kie-ai" && a.Endpoint?.Id == AccessEndpoint);
        Assert.True(info.IsUsable, "o acesso do catálogo precisa estar validado para este teste");

        // envio: consentimento mostrado uma vez, só o texto vai ao provedor
        var sent = await service.SendAsync(info, Values(), "Imagem de capa do vídeo");
        Assert.Equal(EnvioResultado.Enviado, sent.Resultado);
        Assert.Equal(1, dialogs.ConsentCount);
        Assert.NotNull(sent.Job);
        Assert.Equal("task_e2e", sent.Job!.ProviderTaskId);
        Assert.Equal(1, server.Count("POST", "api.kie.ai", "/api/v1/jobs/createTask"));

        // acompanhamento: primeiro "em andamento", depois "concluída"
        await service.RefreshJobsAsync();
        Assert.Equal(AiJobStatus.Running, Assert.Single(service.Jobs).Status);
        await service.RefreshJobsAsync();
        var job = Assert.Single(service.Jobs);
        Assert.Equal(AiJobStatus.Completed, job.Status);

        // o histórico gravou a tarefa e o consumo estimado
        Assert.Single(_app.Get<ICloudJobStore>().Load());
        Assert.NotEmpty(service.Usage);

        // baixar e importar para a biblioteca, com a origem gravada
        var message = await service.ImportResultAsync(job.Id);
        Assert.Contains("foi importado para a biblioteca", message);
        job = Assert.Single(service.Jobs);
        Assert.NotNull(job.ResultAssetId);
        var asset = Projects.Current!.Project.FindMedia(Guid.Parse(job.ResultAssetId!))!;
        Assert.Equal(GeneratedMediaImporter.Category, asset.Category);
        Assert.Equal(MediaKind.Image, asset.Kind);
        Assert.NotNull(asset.Origin);
        Assert.Equal("kie-ai", asset.Origin!.ProviderId);
        Assert.Equal(job.Id, asset.Origin.JobId);
        Assert.True(File.Exists(asset.OriginalPath));

        // inserir na linha do tempo (o mesmo comando que a Central usa), numa única ação que se desfaz
        var sequence = Projects.Current!.Project.MainSequence;
        Projects.Execute(new PlaceGeneratedMediaCommand(sequence.Id, asset.Id, MediaTime.Zero, MediaTime.FromSeconds(5)));
        var clips = Projects.Current!.Project.MainSequence.Tracks.SelectMany(t => t.Clips).ToList();
        var clip = Assert.Single(clips);
        Assert.Equal(asset.Id, clip.MediaAssetId);
        Assert.Equal(MediaTime.FromSeconds(5), clip.Duration);

        // destinos e credencial: só os hosts esperados; a chave só vai à API, nunca ao host do arquivo
        Assert.All(server.Requests, r => Assert.Contains(r.Host, new[] { "api.kie.ai", "tempfile.aiquickdraw.com" }));
        Assert.All(server.Requests.Where(r => r.Host == "api.kie.ai"), r => Assert.Equal("Bearer " + Key, r.Authorization));
        Assert.All(server.Requests.Where(r => r.Host != "api.kie.ai"), r => Assert.Null(r.Authorization));
        Assert.Equal(1, server.Count("GET", "tempfile.aiquickdraw.com", "/resultados/farol.png"));

        // a chave não foi parar em nenhum arquivo do aplicativo (tarefas, consumo, registros, projeto)
        foreach (var file in Directory.EnumerateFiles(_app.Root, "*", SearchOption.AllDirectories))
        {
            using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream, Encoding.Latin1);
            Assert.DoesNotContain(Key, reader.ReadToEnd());
        }
    }

    [Fact]
    public async Task Com_a_nuvem_desligada_nada_sai_do_computador()
    {
        var (service, server, dialogs) = Build();
        var info = service.Accesses.First(a => a.Provider.Id == "kie-ai" && a.Endpoint?.Id == AccessEndpoint);

        var result = await service.SendAsync(info, Values(), "teste");

        Assert.Equal(EnvioResultado.NuvemDesligada, result.Resultado);
        Assert.Empty(server.Requests);
        Assert.Equal(0, dialogs.ConsentCount);
        Assert.Empty(service.Jobs);
    }

    [Fact]
    public async Task Preco_desconhecido_bloqueia_o_envio_por_padrao()
    {
        var (service, server, dialogs) = Build();
        await EnableAsync(service, allowUnknownPrice: false);
        var info = service.Accesses.First(a => a.Provider.Id == "kie-ai" && a.Endpoint?.Id == AccessEndpoint);

        var result = await service.SendAsync(info, Values(), "teste");

        Assert.Equal(EnvioResultado.OrcamentoBloqueado, result.Resultado);
        Assert.Empty(server.Requests);
        Assert.Equal(0, dialogs.ConsentCount);
    }

    [Fact]
    public async Task Recusa_por_cobranca_mostra_a_dica_e_o_motivo_do_provedor_sem_a_chave()
    {
        var (service, server, _) = Build();
        server.CreateResponse = $$"""{"code":402,"msg":"Credits insufficient for {{Key}}. Please top up your plan."}""";
        await EnableAsync(service);
        var info = service.Accesses.First(a => a.Provider.Id == "kie-ai" && a.Endpoint?.Id == AccessEndpoint);

        var result = await service.SendAsync(info, Values(), "teste");

        Assert.Equal(EnvioResultado.Falhou, result.Resultado);
        Assert.Contains("Cobrança recusada", result.Mensagem);
        Assert.Contains("Motivo informado pelo provedor: Credits insufficient", result.Mensagem);
        Assert.DoesNotContain(Key, result.Mensagem); // a chave nunca aparece na tela
        var job = Assert.Single(service.Jobs);
        Assert.Equal("billing", job.SafeErrorCode);
        Assert.Contains("Credits insufficient", job.ProviderMessage);
        Assert.DoesNotContain(Key, job.ProviderMessage);
        Assert.DoesNotContain(Key, File.ReadAllText(Path.Combine(_app.Paths.LocalData, "nuvem", "jobs.json"))); // nem no histórico gravado
    }

    [Fact]
    public async Task Sem_consentimento_nada_e_enviado()
    {
        var (service, server, dialogs) = Build();
        dialogs.Grant = false;
        await EnableAsync(service);
        var info = service.Accesses.First(a => a.Provider.Id == "kie-ai" && a.Endpoint?.Id == AccessEndpoint);

        var result = await service.SendAsync(info, Values(), "teste");

        Assert.Equal(EnvioResultado.ConsentimentoNegado, result.Resultado);
        Assert.Equal(1, dialogs.ConsentCount);
        Assert.Empty(server.Requests);
        Assert.Empty(service.Jobs);
    }

    /// <summary>
    /// O catálogo de verdade, só com o acesso do teste marcado como validado e disponível. No catálogo embutido nenhum acesso da Kie.ai
    /// está validado ainda (isso exige uma chave real), então o aplicativo não envia a eles; aqui o resto do catálogo fica como é.
    /// </summary>
    private sealed class ValidatedCatalog(ICloudCatalogService real) : ICloudCatalogService
    {
        public CloudCatalog Current => real.Current with
        {
            Endpoints = [.. real.Current.Endpoints.Select(e => e.Id == AccessEndpoint ? e with { ValidatedAt = DateTimeOffset.UtcNow } : e)],
            Accesses = [.. real.Current.Accesses.Select(a => a.EndpointIds.Contains(AccessEndpoint) ? a with { Availability = CloudAvailability.Available } : a)],
        };

        public CloudCatalogOrigin Origin => real.Origin;

        public Task<CloudCatalogUpdateResult> UpdateAsync(CancellationToken cancellationToken = default) => real.UpdateAsync(cancellationToken);
    }

    // ---- simulações ------------------------------------------------------------------------------------------------------

    private sealed record Seen(string Method, string Host, string Path, string? Authorization);

    /// <summary>Kie.ai simulado: cria a tarefa, devolve "em andamento" uma vez e depois "concluída" com um arquivo de um host permitido.</summary>
    private sealed class FakeKieServer(byte[] png) : HttpMessageHandler
    {
        private int _polls;

        /// <summary>Resposta de criação da tarefa (padrão: sucesso). Os testes de recusa trocam por um erro do provedor.</summary>
        public string CreateResponse { get; set; } = """{"code":200,"msg":"success","data":{"taskId":"task_e2e"}}""";

        public List<Seen> Requests { get; } = [];

        public int Count(string method, string host, string path) => Requests.Count(r => r.Method == method && r.Host == host && r.Path == path);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var uri = request.RequestUri!;
            Requests.Add(new Seen(request.Method.Method, uri.Host, uri.AbsolutePath, request.Headers.Authorization?.ToString()));
            if (uri.Host == "api.kie.ai" && uri.AbsolutePath == "/api/v1/jobs/createTask")
                return Task.FromResult(Json(CreateResponse));
            if (uri.Host == "api.kie.ai" && uri.AbsolutePath == "/api/v1/jobs/recordInfo")
            {
                var done = Interlocked.Increment(ref _polls) >= 2;
                var body = done
                    ? """{"code":200,"msg":"success","data":{"taskId":"task_e2e","model":"flux-2/pro-text-to-image","state":"success","resultJson":"{\"resultUrls\":[\"https://tempfile.aiquickdraw.com/resultados/farol.png\"]}","costTime":12}}"""
                    : """{"code":200,"msg":"success","data":{"taskId":"task_e2e","model":"flux-2/pro-text-to-image","state":"generating"}}""";
                return Task.FromResult(Json(body));
            }
            if (uri.Host == "tempfile.aiquickdraw.com" && uri.AbsolutePath == "/resultados/farol.png")
            {
                var content = new ByteArrayContent(png);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
            }
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }

        private static HttpResponseMessage Json(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }

    private sealed class MemorySecrets(string? secret) : ISecretStore
    {
        private string? _value = secret;
        public bool IsAvailable => true;
        public void Save(SecretKey key, string value) => _value = value;
        public string? Get(SecretKey key) => _value;
        public bool Exists(SecretKey key) => _value is not null;
        public void Delete(SecretKey key) => _value = null;
    }

    /// <summary>Diálogos do aplicativo sem janela: o consentimento é decidido pelo teste e contado; o resto devolve o valor padrão.</summary>
    private sealed class RecordingDialogs
    {
        public RecordingDialogs() => Proxy = DispatchProxy.Create<IDialogService, Interceptor>();

        public IDialogService Proxy { get; }

        public int ConsentCount => ((Interceptor)(object)Proxy).Count;

        public bool Grant
        {
            get => ((Interceptor)(object)Proxy).Grant;
            set => ((Interceptor)(object)Proxy).Grant = value;
        }

        public class Interceptor : DispatchProxy
        {
            public int Count { get; private set; }
            public bool Grant { get; set; } = true;

            protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
            {
                if (targetMethod!.Name == nameof(IDialogService.AskAiConsent))
                {
                    Count++;
                    return new ConsentDecision(Grant, DateTimeOffset.UtcNow, CentralDeIaServico.Fingerprint((AiDataDisclosure)args![0]!));
                }
                var type = targetMethod.ReturnType;
                return type == typeof(void) || !type.IsValueType ? null : Activator.CreateInstance(type);
            }
        }
    }
}
