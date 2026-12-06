// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

public sealed class KieAiProviderTests : IDisposable
{
    private const string Key = "kie-test-SEGREDO-123456";
    private readonly TempPaths _paths = new();
    private readonly ListLogger _log = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private KieAiProvider Provider(FakeHandler handler, string? key = Key, CloudHttpOptions? options = null)
    {
        var catalog = new CloudCatalogService(_paths);
        var provider = new KieAiProvider(new FakeSecrets(key), catalog, handler, options, _log);
        _disposables.Add(catalog);
        _disposables.Add(provider);
        return provider;
    }

    private static AiJobRequest Request(Dictionary<string, string>? parameters = null, IReadOnlyList<AiInputAsset>? inputs = null,
        string endpoint = "kie-ai-create-task-flux-2-pro", string model = "flux-2/pro-text-to-image") => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "kie-ai",
        EndpointId = endpoint,
        ProviderModelId = model,
        CapabilityId = "text-to-image",
        Parameters = parameters ?? new Dictionary<string, string> { ["prompt"] = "um farol ao amanhecer", ["aspect_ratio"] = "16:9", ["resolution"] = "1K" },
        Inputs = inputs ?? [],
    };

    private static string TaskJson(string state, string extra = "") =>
        $$$"""{"code":200,"msg":"success","data":{"taskId":"task_1","model":"m","state":"{{{state}}}"{{{extra}}}}}""";

    // ---- criação de tarefa ----------------------------------------------------------------------------------------------

    [Fact]
    public async Task Criar_tarefa_devolve_so_o_taskId_e_envia_modelo_e_input_tipado()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"code":200,"msg":"success","data":{"taskId":"task_abc"}}"""));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string>
        { ["prompt"] = "farol", ["aspect_ratio"] = "1:1", ["resolution"] = "2K", ["nsfw_checker"] = "false" }), default);

        Assert.True(result.Accepted);
        Assert.Equal("task_abc", result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.kie.ai", req.Uri.Host);
        Assert.Equal("/api/v1/jobs/createTask", req.Uri.AbsolutePath);
        Assert.Equal("Bearer " + Key, req.Header("Authorization"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("flux-2/pro-text-to-image", body.RootElement.GetProperty("model").GetString());
        var input = body.RootElement.GetProperty("input");
        Assert.Equal("farol", input.GetProperty("prompt").GetString());
        Assert.Equal(JsonValueKind.False, input.GetProperty("nsfw_checker").ValueKind);
        Assert.False(body.RootElement.TryGetProperty("callBackUrl", out _));
    }

    [Fact]
    public async Task Sucesso_na_criacao_nao_e_geracao_concluida()
    {
        var handler = new FakeHandler(r => r.Uri.AbsolutePath.EndsWith("createTask", StringComparison.Ordinal)
            ? FakeHandler.Json(200, """{"code":200,"data":{"taskId":"task_1"}}""")
            : FakeHandler.Json(200, TaskJson("waiting")));
        var provider = Provider(handler);
        var submit = await provider.SubmitAsync(Request(), default);
        var snapshot = await provider.GetJobAsync(submit.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Queued, snapshot.Status);
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync("task_1", _paths.Root, default));
    }

    [Theory]
    [InlineData(400, "bad-request")]
    [InlineData(401, "unauthorized")]
    [InlineData(403, "forbidden")]
    [InlineData(404, "not-found")]
    [InlineData(422, "validation")]
    public async Task Erros_http_definitivos_viram_envio_nao_aceito(int status, string code)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, """{"msg":"erro"}""")));
        var result = await provider.SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
    }

    [Theory]
    [InlineData(401, "unauthorized")]
    [InlineData(402, "billing")]
    [InlineData(422, "validation")]
    [InlineData(455, "maintenance")]
    public async Task Kie_responde_200_com_o_erro_dentro_do_corpo(int bodyCode, string expected)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, $$"""{"code":{{bodyCode}},"msg":"falhou"}""")));
        if (bodyCode == 455) // manutenção: vale esperar
        {
            var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
            Assert.Equal(expected, ex.Code);
            return;
        }
        var result = await provider.SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal(expected, result.SafeErrorCode);
    }

    [Theory]
    [InlineData(409, "conflict")]
    [InlineData(500, "server-error")]
    [InlineData(503, "server-error")]
    public async Task Erros_que_pedem_espera_sobem_como_excecao_e_5xx_e_ambiguo(int status, string code)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, "{}")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal(code, ex.Code);
        Assert.Equal(status >= 500, ex.Ambiguous);
    }

    [Fact]
    public async Task Limite_429_traz_retry_after_e_nao_e_ambiguo()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(429, "{}", TimeSpan.FromSeconds(12))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("rate-limited", ex.Code);
        Assert.Equal(TimeSpan.FromSeconds(12), ex.RetryAfter);
        Assert.False(ex.Ambiguous);
    }

    [Fact]
    public async Task Timeout_no_envio_e_ambiguo_para_o_orquestrador_consultar_antes_de_reenviar()
    {
        var handler = new FakeHandler(async (_, ct) =>
        {
            await Task.Delay(Timeout.Infinite, ct);
            return FakeHandler.Json(200, "{}");
        });
        var provider = Provider(handler, options: new CloudHttpOptions { RequestTimeout = TimeSpan.FromMilliseconds(100) });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("timeout", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Theory]
    [InlineData("""{"code":200,"data":{}}""")]
    [InlineData("""{"code":200,"data":{"taskId":""}}""")]
    [InlineData("""{"code":200,"data":{"taskId":123}}""")]
    [InlineData("""{"foo":"bar"}""")]
    [InlineData("<html>erro</html>")]
    public async Task Esquema_inesperado_no_envio_e_ambiguo(string body)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Parametros_fora_do_endpoint_nunca_chegam_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var provider = Provider(handler);
        var result = await provider.SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "x", ["aspect_ratio"] = "7:7", ["resolution"] = "1K" }), default);
        Assert.False(result.Accepted);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
        var extra = await provider.SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "x", ["aspect_ratio"] = "1:1", ["resolution"] = "1K", ["injetado"] = "1" }), default);
        Assert.Equal("invalid-parameters", extra.SafeErrorCode);
        var unknownEndpoint = await provider.SubmitAsync(Request(endpoint: "nao-existe"), default);
        Assert.Equal("invalid-parameters", unknownEndpoint.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Sem_chave_nada_e_enviado()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var provider = Provider(handler, key: null);
        var result = await provider.SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal("no-credential", result.SafeErrorCode);
        Assert.Empty(handler.Requests);
        Assert.Equal(ProviderConnectionStatus.NotConfigured, (await provider.ValidateConnectionAsync(default)).Status);
    }

    // ---- upload --------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Imagem_de_entrada_vai_ao_host_de_upload_e_a_tarefa_recebe_a_url()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "kieai.redpandaai.co"
            ? FakeHandler.Json(200, """{"success":true,"code":200,"data":{"downloadUrl":"https://tempfile.redpandaai.co/x/foto.png"}}""")
            : FakeHandler.Json(200, """{"code":200,"data":{"taskId":"task_2"}}"""));
        var asset = new AiInputAsset("image_urls", "foto do usuário.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        var provider = Provider(handler);
        var result = await provider.SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "p", ["aspect_ratio"] = "auto" }, [asset],
            "kie-ai-create-task-nano-banana-2-lite", "nano-banana-2-lite"), default);

        Assert.True(result.Accepted);
        Assert.Equal(["kieai.redpandaai.co", "api.kie.ai"], handler.Requests.Select(r => r.Uri.Host));
        Assert.Equal("/api/file-stream-upload", handler.Requests[0].Uri.AbsolutePath);
        Assert.Equal("Bearer " + Key, handler.Requests[0].Header("Authorization"));
        using var body = JsonDocument.Parse(handler.Requests[1].Body!);
        Assert.Equal("https://tempfile.redpandaai.co/x/foto.png", body.RootElement.GetProperty("input").GetProperty("image_urls")[0].GetString());
    }

    [Fact]
    public async Task Video_com_primeiro_quadro_envia_a_imagem_como_url_unica_e_os_tipos_certos()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "kieai.redpandaai.co"
            ? FakeHandler.Json(200, """{"success":true,"code":200,"data":{"downloadUrl":"https://tempfile.redpandaai.co/x/quadro.png"}}""")
            : FakeHandler.Json(200, """{"code":200,"data":{"taskId":"task_v"}}"""));
        var asset = new AiInputAsset("first_frame_url", "quadro.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string>
        { ["prompt"] = "ondas na praia", ["resolution"] = "480p", ["duration"] = "6", ["generate_audio"] = "false" }, [asset],
            "kie-ai-create-task-seedance-2-0-mini", "bytedance/seedance-2-mini"), default);

        Assert.True(result.Accepted);
        using var body = JsonDocument.Parse(handler.Requests[1].Body!);
        Assert.Equal("bytedance/seedance-2-mini", body.RootElement.GetProperty("model").GetString());
        var input = body.RootElement.GetProperty("input");
        Assert.Equal("https://tempfile.redpandaai.co/x/quadro.png", input.GetProperty("first_frame_url").GetString());
        Assert.Equal(6, input.GetProperty("duration").GetInt64());
        Assert.Equal(JsonValueKind.False, input.GetProperty("generate_audio").ValueKind);
        Assert.Equal("480p", input.GetProperty("resolution").GetString());
    }

    [Fact]
    public async Task Video_recusa_resolucao_fora_do_catalogo_antes_da_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"code":200,"data":{"taskId":"x"}}"""));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "p", ["resolution"] = "4k" }, null,
            "kie-ai-create-task-seedance-2-0-mini", "bytedance/seedance-2-mini"), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("video/mp4", 10)]
    [InlineData("image/png", 0)]
    [InlineData("image/png", 31 * 1024 * 1024)]
    public async Task Upload_recusa_tipo_e_tamanho_fora_do_limite(string mediaType, long size)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var asset = new AiInputAsset("image_urls", "a.png", mediaType, size, () => new MemoryStream());
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "p", ["aspect_ratio"] = "auto" }, [asset],
            "kie-ai-create-task-nano-banana-2-lite", "nano-banana-2-lite"), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    // ---- consulta ------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("waiting", AiJobStatus.Queued)]
    [InlineData("queuing", AiJobStatus.Queued)]
    [InlineData("generating", AiJobStatus.Running)]
    [InlineData("success", AiJobStatus.Completed)]
    public async Task Estados_da_tarefa_sao_mapeados(string state, AiJobStatus expected)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, TaskJson(state, ",\"creditsConsumed\":5"))));
        var snapshot = await provider.GetJobAsync("task_1", default);
        Assert.Equal(expected, snapshot.Status);
        if (state == "success") Assert.Equal(0.025m, snapshot.ReportedCost);
    }

    [Fact]
    public async Task Tarefa_que_falhou_traz_codigo_seguro_sem_o_texto_do_provedor()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, TaskJson("fail", ",\"failCode\":\"501\",\"failMsg\":\"conteúdo recusado com Bearer abc\""))));
        var snapshot = await provider.GetJobAsync("task_1", default);
        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Equal("generation-failed-501", snapshot.SafeErrorCode);
    }

    [Theory]
    [InlineData("""{"code":200,"data":{"state":"inventado"}}""")]
    [InlineData("""{"code":200,"data":{"taskId":"t"}}""")]
    [InlineData("""{"code":200}""")]
    public async Task Consulta_com_esquema_inesperado_falha(string body)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync("task_1", default));
        Assert.Equal("unexpected-schema", ex.Code);
    }

    [Theory]
    [InlineData("../../x")]
    [InlineData("a b")]
    [InlineData("")]
    public async Task Id_de_tarefa_invalido_e_recusado_antes_da_rede(string id)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).GetJobAsync(id, default));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Consulta_usa_get_com_taskId_na_query_e_422_vira_erro()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"code":422,"msg":"recordInfo is null"}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).GetJobAsync("task_1", default));
        Assert.Equal("validation", ex.Code);
        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("?taskId=task_1", handler.Requests[0].Uri.Query);
    }

    [Fact]
    public async Task Cancelamento_nao_e_confirmado_porque_a_documentacao_nao_tem_endpoint()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        Assert.False((await Provider(handler).CancelAsync("task_1", default)).Confirmed);
        Assert.Empty(handler.Requests);
    }

    // ---- download ------------------------------------------------------------------------------------------------------

    private static string Done(string resultJson) =>
        "{\"code\":200,\"data\":{\"taskId\":\"task_1\",\"state\":\"success\",\"resultJson\":" + JsonSerializer.Serialize(resultJson) + "}}";

    [Fact]
    public async Task Download_grava_o_resultado_sem_enviar_a_chave_ao_host_de_resultado()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "api.kie.ai"
            ? FakeHandler.Json(200, Done("""{"resultUrls":["https://tempfile.aiquickdraw.com/r/img.png"]}"""))
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([137, 80, 78, 71]) });
        var result = await Provider(handler).DownloadResultAsync("task_1", Path.Combine(_paths.Root, "saida"), default);

        Assert.Equal("image/png", result.DeclaredMediaType);
        Assert.Equal(4, result.SizeBytes);
        Assert.Equal([137, 80, 78, 71], await File.ReadAllBytesAsync(result.LocalPath));
        Assert.EndsWith("kie-task_1.png", result.LocalPath);
        var download = handler.Requests.Single(r => r.Uri.Host == "tempfile.aiquickdraw.com");
        Assert.Null(download.Header("Authorization"));
    }

    [Theory]
    [InlineData("""{"resultUrls":["https://evil.example/r/img.png"]}""")]
    [InlineData("""{"resultUrls":["http://tempfile.aiquickdraw.com/r/img.png"]}""")]
    public async Task Download_de_host_fora_da_lista_fixa_e_recusado(string resultJson)
    {
        var handler = new FakeHandler(r => FakeHandler.Json(200, Done(resultJson)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync("task_1", _paths.Root, default));
        Assert.Equal("host-not-allowed", ex.Code);
        Assert.DoesNotContain(handler.Requests, r => r.Uri.Host != "api.kie.ai");
    }

    [Theory]
    [InlineData("não é json")]
    [InlineData("""{"resultUrls":[]}""")]
    [InlineData("""{"outro":1}""")]
    public async Task Download_com_resultJson_inesperado_falha(string resultJson)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, Done(resultJson))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync("task_1", _paths.Root, default));
        Assert.Equal("unexpected-schema", ex.Code);
    }

    [Fact]
    public async Task Download_parcial_do_resultado_e_recusado()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "api.kie.ai"
            ? FakeHandler.Json(200, Done("""{"resultUrls":["https://tempfile.redpandaai.co/r/video.mp4"]}"""))
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ShortContent([1, 2, 3], 100) });
        var dir = Path.Combine(_paths.Root, "saida");
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync("task_1", dir, default));
        Assert.Equal("partial-download", ex.Code);
        Assert.Empty(Directory.GetFiles(dir));
    }

    // ---- conexão e segredos --------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(200, """{"code":200,"msg":"success","data":100.5}""", ProviderConnectionStatus.Connected)]
    [InlineData(200, """{"code":401,"msg":"unauthorized"}""", ProviderConnectionStatus.InvalidCredential)]
    [InlineData(401, "{}", ProviderConnectionStatus.InvalidCredential)]
    [InlineData(200, """{"code":402,"msg":"sem créditos"}""", ProviderConnectionStatus.Limited)]
    [InlineData(429, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(500, "{}", ProviderConnectionStatus.Unavailable)]
    [InlineData(200, "não é json", ProviderConnectionStatus.Unavailable)]
    public async Task Teste_de_conexao_traduz_o_resultado_sem_expor_a_conta(int status, string body, ProviderConnectionStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, body));
        var connection = await Provider(handler).ValidateConnectionAsync(default);
        Assert.Equal(expected, connection.Status);
        Assert.Null(connection.AccountLabel);
        Assert.Equal("/api/v1/chat/credit", handler.Requests[0].Uri.AbsolutePath);
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
    }

    [Fact]
    public async Task Saldo_vem_em_creditos_e_falha_vira_nulo()
    {
        var ok = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"code":200,"msg":"success","data":100.5}""")));
        Assert.Equal(new ProviderBalance(100.5m, ProviderBalance.Credits), await ok.GetBalanceAsync(default));
        Assert.Null(await Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"code":401,"msg":"x","data":null}"""))).GetBalanceAsync(default));
    }

    [Fact]
    public async Task A_chave_nunca_aparece_em_logs_nem_em_mensagens_de_erro()
    {
        var echo = $"{{\"code\":401,\"msg\":\"chave {Key} inválida; Authorization: Bearer {Key}\"}}";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, echo)));
        var submit = await provider.SubmitAsync(Request(), default);
        var connection = await provider.ValidateConnectionAsync(default);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync("task_1", default));

        Assert.False(submit.Accepted);
        Assert.DoesNotContain(Key, ex.Message);
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
        Assert.DoesNotContain(_log.Messages, m => m.Contains(Key, StringComparison.Ordinal));
    }
}
