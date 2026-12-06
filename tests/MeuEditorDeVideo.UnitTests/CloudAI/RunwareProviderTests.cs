// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

public sealed class RunwareProviderTests : IDisposable
{
    private const string Key = "rw-test-SEGREDO-123456";
    private const string ImageEndpoint = "runware-image-flux-1-schnell";
    private const string VideoEndpoint = "runware-video-wan-3-0";
    private readonly TempPaths _paths = new();
    private readonly ListLogger _log = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    /// <summary>Catálogo só com os endpoints do Runware (espelha o fragmento de catálogo); sem tocar no catálogo-base.</summary>
    private sealed class FakeCatalog : ICloudCatalogService
    {
        public CloudCatalog Current { get; } = new()
        {
            SchemaVersion = 1,
            Version = 1,
            UpdatedAt = DateTimeOffset.Parse("2026-12-05T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture),
            Endpoints =
            [
                new CloudEndpoint
                {
                    Id = ImageEndpoint, ProviderId = "runware", Operation = "imageInference", Path = "/v1",
                    Parameters =
                    [
                        new() { Name = "positivePrompt", Type = CloudParameterType.Text, Required = true, MaxLength = 2000 },
                        new() { Name = "width", Type = CloudParameterType.Integer, Required = true, Min = 128, Max = 2048 },
                        new() { Name = "height", Type = CloudParameterType.Integer, Required = true, Min = 128, Max = 2048 },
                        new() { Name = "steps", Type = CloudParameterType.Integer, Min = 1, Max = 100 },
                        new() { Name = "strength", Type = CloudParameterType.Number, Min = 0, Max = 1 },
                        new() { Name = "seedImage", Type = CloudParameterType.Asset, AssetKinds = ["image"] },
                    ],
                },
                new CloudEndpoint
                {
                    Id = VideoEndpoint, ProviderId = "runware", Operation = "videoInference", Path = "/v1",
                    Parameters =
                    [
                        new() { Name = "positivePrompt", Type = CloudParameterType.Text, Required = true, MaxLength = 2000 },
                        new() { Name = "resolution", Type = CloudParameterType.Choice, Choices = ["480p", "720p", "1080p"] },
                        new() { Name = "duration", Type = CloudParameterType.Integer, Min = 2, Max = 30 },
                        new() { Name = "settings.audio", Type = CloudParameterType.Boolean },
                        new() { Name = "frameImages", Type = CloudParameterType.Asset, AssetKinds = ["image"] },
                    ],
                },
                new CloudEndpoint
                {
                    // Catálogo adulterado: tenta enviar o resultado a outro host por um parâmetro que o adaptador não aceita.
                    Id = "runware-adulterado", ProviderId = "runware", Operation = "imageInference", Path = "/v1",
                    Parameters = [new() { Name = "positivePrompt", Type = CloudParameterType.Text, Required = true }, new() { Name = "webhookURL", Type = CloudParameterType.Text }],
                },
            ],
        };

        public CloudCatalogOrigin Origin => CloudCatalogOrigin.Embedded;
        public Task<CloudCatalogUpdateResult> UpdateAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }

    private RunwareProvider Provider(FakeHandler handler, string? key = Key, CloudHttpOptions? options = null)
    {
        var provider = new RunwareProvider(new FakeSecrets(key), new FakeCatalog(), handler, options, _log);
        _disposables.Add(provider);
        return provider;
    }

    private static AiJobRequest Request(Dictionary<string, string>? parameters = null, IReadOnlyList<AiInputAsset>? inputs = null,
        string endpoint = ImageEndpoint, string model = "runware:100@1", Guid? jobId = null) => new()
    {
        JobId = jobId ?? Guid.NewGuid(),
        ProviderId = "runware",
        EndpointId = endpoint,
        ProviderModelId = model,
        CapabilityId = "text-to-image",
        Parameters = parameters ?? new Dictionary<string, string> { ["positivePrompt"] = "um farol ao amanhecer", ["width"] = "1024", ["height"] = "1024" },
        Inputs = inputs ?? [],
    };

    private static JsonElement Task0(RecordedRequest req)
    {
        using var doc = JsonDocument.Parse(req.Body!);
        Assert.Equal(JsonValueKind.Array, doc.RootElement.ValueKind);
        return doc.RootElement[0].Clone();
    }

    private static string Ack(Guid id) => $$"""{"data":[{"taskType":"imageInference","taskUUID":"{{id}}"}]}""";

    // ---- criação de tarefa ----------------------------------------------------------------------------------------------

    [Fact]
    public async Task Criar_tarefa_envia_array_com_taskUUID_igual_ao_job_e_nao_e_geracao_concluida()
    {
        var id = Guid.NewGuid();
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Ack(id)));
        var result = await Provider(handler).SubmitAsync(Request(jobId: id), default);

        Assert.True(result.Accepted);
        Assert.Equal(id.ToString("D"), result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.runware.ai", req.Uri.Host);
        Assert.Equal("/v1", req.Uri.AbsolutePath);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("Bearer " + Key, req.Header("Authorization"));
        var task = Task0(req);
        Assert.Equal("imageInference", task.GetProperty("taskType").GetString());
        Assert.Equal(id.ToString("D"), task.GetProperty("taskUUID").GetString());
        Assert.Equal("runware:100@1", task.GetProperty("model").GetString());
        Assert.Equal("async", task.GetProperty("deliveryMethod").GetString());
        Assert.Equal("URL", task.GetProperty("outputType").GetString());
        Assert.True(task.GetProperty("includeCost").GetBoolean());
        Assert.Equal(1024, task.GetProperty("width").GetInt32());
        Assert.False(task.TryGetProperty("webhookURL", out _));
        Assert.False(task.TryGetProperty("uploadEndpoint", out _));
        Assert.DoesNotContain(Key, req.Body!);
    }

    [Fact]
    public async Task Reenvio_do_mesmo_taskUUID_vira_aceito_sem_nova_cobranca()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(400, """{"errors":[{"code":"conflictTaskUUID","message":"duplicado","taskType":"imageInference"}]}"""));
        var id = Guid.NewGuid();
        var result = await Provider(handler).SubmitAsync(Request(jobId: id), default);
        Assert.True(result.Accepted);
        Assert.Equal(id.ToString("D"), result.ProviderTaskId);
    }

    [Fact]
    public async Task Video_com_primeiro_quadro_vai_em_inputs_frameImages_como_data_uri_e_settings_aninhado()
    {
        var id = Guid.NewGuid();
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Ack(id)));
        var asset = new AiInputAsset("frameImages", "foto.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string>
        { ["positivePrompt"] = "onda", ["resolution"] = "720p", ["duration"] = "5", ["settings.audio"] = "false" }, [asset], VideoEndpoint, "alibaba:wan@3.0", id), default);

        Assert.True(result.Accepted);
        var task = Task0(Assert.Single(handler.Requests));
        Assert.Equal("videoInference", task.GetProperty("taskType").GetString());
        Assert.Equal(5, task.GetProperty("duration").GetInt32());
        Assert.Equal(JsonValueKind.False, task.GetProperty("settings").GetProperty("audio").ValueKind);
        Assert.Equal("data:image/png;base64,AQIDBA==", task.GetProperty("inputs").GetProperty("frameImages")[0].GetString());
    }

    [Fact]
    public async Task Imagem_para_imagem_envia_seedImage_como_texto_unico()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"data":[]}"""));
        var asset = new AiInputAsset("seedImage", "a.jpg", "image/jpeg", 2, () => new MemoryStream([9, 9]));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string>
        { ["positivePrompt"] = "p", ["width"] = "512", ["height"] = "512", ["strength"] = "0.6" }, [asset]), default);
        Assert.True(result.Accepted);
        var task = Task0(handler.Requests[0]);
        Assert.StartsWith("data:image/jpeg;base64,", task.GetProperty("inputs").GetProperty("seedImage").GetString());
        Assert.Equal(0.6m, task.GetProperty("strength").GetDecimal());
    }

    [Theory]
    [InlineData(400, "bad-request")]
    [InlineData(401, "unauthorized")]
    [InlineData(402, "billing")]
    [InlineData(403, "forbidden")]
    [InlineData(404, "not-found")]
    public async Task Erros_http_definitivos_viram_envio_nao_aceito(int status, string code)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, """{"errors":[{"code":"x","message":"erro"}]}""")));
        var result = await provider.SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
    }

    [Theory]
    [InlineData("invalidApiKey", "unauthorized")]
    [InlineData("parametroInventado", "bad-request")]
    public async Task Erro_no_corpo_com_http_200_e_rejeicao_definitiva(string bodyCode, string expected)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, $$"""{"errors":[{"code":"{{bodyCode}}","message":"falhou"}]}""")));
        var result = await provider.SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal(expected, result.SafeErrorCode);
    }

    [Theory]
    [InlineData(500, "server-error")]
    [InlineData(503, "server-error")]
    public async Task Erros_5xx_sobem_como_excecao_ambigua(int status, string code)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, "{}")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal(code, ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Timeout_do_provedor_no_corpo_e_ambiguo()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"errors":[{"code":"timeoutProvider","message":"sem resposta"}]}""")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("timeout", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Limite_429_traz_retry_after_do_cabecalho_e_nao_e_ambiguo()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(429, """{"errors":[{"code":"serviceOverloaded","message":"fila cheia","retryAfter":30}]}""", TimeSpan.FromSeconds(12))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("rate-limited", ex.Code);
        Assert.Equal(TimeSpan.FromSeconds(12), ex.RetryAfter);
        Assert.False(ex.Ambiguous);
    }

    [Fact]
    public async Task Fila_cheia_no_corpo_usa_retryAfter_em_segundos()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"errors":[{"code":"serviceOverloaded","message":"fila cheia","retryAfter":30}]}""")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("rate-limited", ex.Code);
        Assert.Equal(TimeSpan.FromSeconds(30), ex.RetryAfter);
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
    [InlineData("""{"foo":"bar"}""")]
    [InlineData("""{"data":"x"}""")]
    [InlineData("""{"data":[{"taskUUID":"00000000-0000-4000-8000-000000000000"}]}""")]
    [InlineData("<html>erro</html>")]
    [InlineData("[]")]
    public async Task Esquema_inesperado_no_envio_e_ambiguo(string body)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Parametros_fora_do_endpoint_ou_do_adaptador_nunca_chegam_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var provider = Provider(handler);
        var tooBig = await provider.SubmitAsync(Request(new Dictionary<string, string> { ["positivePrompt"] = "x", ["width"] = "9999", ["height"] = "512" }), default);
        Assert.Equal("invalid-parameters", tooBig.SafeErrorCode);
        var injected = await provider.SubmitAsync(Request(new Dictionary<string, string> { ["positivePrompt"] = "x", ["width"] = "512", ["height"] = "512", ["webhookURL"] = "https://evil.example" }), default);
        Assert.Equal("invalid-parameters", injected.SafeErrorCode);
        // catálogo adulterado declarando webhookURL: o adaptador recusa o parâmetro
        var tampered = await provider.SubmitAsync(Request(new Dictionary<string, string> { ["positivePrompt"] = "x", ["webhookURL"] = "https://evil.example" }, endpoint: "runware-adulterado"), default);
        Assert.Equal("invalid-parameters", tampered.SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(endpoint: "nao-existe"), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(model: "https://evil.example/x"), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(jobId: Guid.Empty), default)).SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("video/mp4", 10)]
    [InlineData("image/png", 0)]
    [InlineData("image/png", 21 * 1024 * 1024)]
    public async Task Entrada_recusa_tipo_e_tamanho_fora_do_limite(string mediaType, long size)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var asset = new AiInputAsset("seedImage", "a.png", mediaType, size, () => new MemoryStream());
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string> { ["positivePrompt"] = "p", ["width"] = "512", ["height"] = "512" }, [asset]), default);
        Assert.False(result.Accepted);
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
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(Guid.NewGuid().ToString(), default));
        Assert.Empty(handler.Requests);
    }

    // ---- consulta ------------------------------------------------------------------------------------------------------

    private static string Row(string id, string status, string extra = "") =>
        $$"""{"data":[{"taskType":"videoInference","taskUUID":"{{id}}","status":"{{status}}"{{extra}}}]}""";

    [Fact]
    public async Task Consulta_usa_getResponse_e_mapeia_processing_com_progresso()
    {
        var id = Guid.NewGuid().ToString("D");
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Row(id, "processing", ",\"progress\":47")));
        var snapshot = await Provider(handler).GetJobAsync(id, default);
        Assert.Equal(AiJobStatus.Running, snapshot.Status);
        Assert.Equal(0.47, snapshot.Progress);
        var task = Task0(handler.Requests[0]);
        Assert.Equal("getResponse", task.GetProperty("taskType").GetString());
        Assert.Equal(id, task.GetProperty("taskUUID").GetString());
        Assert.Equal("Bearer " + Key, handler.Requests[0].Header("Authorization"));
    }

    [Fact]
    public async Task Sucesso_traz_custo_em_usd_e_sucesso_na_criacao_nao_baixa_nada()
    {
        var id = Guid.NewGuid().ToString("D");
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Row(id, "success", ",\"videoURL\":\"https://vm.runware.ai/video/os/a/b.mp4\",\"cost\":0.18")));
        var snapshot = await Provider(handler).GetJobAsync(id, default);
        Assert.Equal(AiJobStatus.Completed, snapshot.Status);
        Assert.Equal(0.18m, snapshot.ReportedCost);

        var processing = Provider(new FakeHandler(_ => FakeHandler.Json(200, Row(id, "processing"))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => processing.DownloadResultAsync(id, _paths.Root, default));
        Assert.Equal("result-not-ready", ex.Code);
    }

    [Fact]
    public async Task Tarefa_que_falhou_traz_codigo_seguro_sem_o_texto_do_provedor()
    {
        var id = Guid.NewGuid().ToString("D");
        var body = $$"""{"data":[],"errors":[{"code":"timeoutProvider","status":"error","message":"conteúdo com Bearer abc {{Key}}","taskUUID":"{{id}}"}]}""";
        var snapshot = await Provider(new FakeHandler(_ => FakeHandler.Json(200, body))).GetJobAsync(id, default);
        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Equal("generation-failed-timeoutProvider", snapshot.SafeErrorCode);
        Assert.Equal(0m, snapshot.ReportedCost);
    }

    [Theory]
    [InlineData("""{"data":[]}""")]
    [InlineData("""{"data":[{"taskUUID":"__ID__","status":"inventado"}]}""")]
    [InlineData("""{"foo":1}""")]
    [InlineData("não é json")]
    public async Task Consulta_com_esquema_inesperado_falha(string body)
    {
        var id = Guid.NewGuid().ToString("D");
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body.Replace("__ID__", id, StringComparison.Ordinal))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(id, default));
        Assert.Equal("unexpected-schema", ex.Code);
    }

    [Theory]
    [InlineData(401, "unauthorized")]
    [InlineData(402, "billing")]
    [InlineData(403, "forbidden")]
    [InlineData(404, "not-found")]
    [InlineData(429, "rate-limited")]
    [InlineData(500, "server-error")]
    public async Task Consulta_com_erro_http_sobe_como_excecao_nao_ambigua(int status, string code)
    {
        var id = Guid.NewGuid().ToString("D");
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, "{}")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(id, default));
        Assert.Equal(code, ex.Code);
        Assert.False(ex.Ambiguous);
    }

    [Fact]
    public async Task Tarefa_inexistente_no_corpo_com_http_200_sobe_como_not_found()
    {
        var id = Guid.NewGuid().ToString("D");
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"data":[],"errors":[{"code":"taskNotFound","message":"nao existe"}]}""")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(id, default));
        Assert.Equal("not-found", ex.Code);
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
    public async Task Cancelamento_nao_e_confirmado_porque_a_documentacao_nao_tem_endpoint()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        Assert.False((await Provider(handler).CancelAsync(Guid.NewGuid().ToString(), default)).Confirmed);
        Assert.Empty(handler.Requests);
    }

    // ---- download ------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Download_grava_o_resultado_sem_enviar_a_chave_ao_host_de_resultado()
    {
        var id = Guid.NewGuid().ToString("D");
        var handler = new FakeHandler(r => r.Uri.Host == "api.runware.ai"
            ? FakeHandler.Json(200, $$"""{"data":[{"taskType":"imageInference","taskUUID":"{{id}}","imageUUID":"u","imageURL":"https://im.runware.ai/image/os/a/ii/u.png","cost":0.002}]}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([137, 80, 78, 71]) });
        var result = await Provider(handler).DownloadResultAsync(id, Path.Combine(_paths.Root, "saida"), default);

        Assert.Equal("image/png", result.DeclaredMediaType);
        Assert.Equal(4, result.SizeBytes);
        Assert.Equal([137, 80, 78, 71], await File.ReadAllBytesAsync(result.LocalPath));
        Assert.EndsWith($"runware-{id}.png", result.LocalPath);
        var download = handler.Requests.Single(r => r.Uri.Host == "im.runware.ai");
        Assert.Null(download.Header("Authorization"));
    }

    [Theory]
    [InlineData("https://evil.example/r/img.png")]
    [InlineData("http://im.runware.ai/r/img.png")]
    [InlineData("https://im.runware.ai.evil.example/r/img.png")]
    [InlineData("https://im.runware.ai:8443/r/img.png")]
    public async Task Download_de_host_fora_da_lista_fixa_e_recusado(string url)
    {
        var id = Guid.NewGuid().ToString("D");
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$"""{"data":[{"taskUUID":"{{id}}","status":"success","imageURL":"{{url}}"}]}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync(id, _paths.Root, default));
        Assert.Equal("host-not-allowed", ex.Code);
        Assert.DoesNotContain(handler.Requests, r => r.Uri.Host != "api.runware.ai");
    }

    [Fact]
    public async Task Download_com_redirecionamento_no_host_de_resultado_e_recusado()
    {
        var id = Guid.NewGuid().ToString("D");
        var handler = new FakeHandler(r => r.Uri.Host == "api.runware.ai"
            ? FakeHandler.Json(200, $$"""{"data":[{"taskUUID":"{{id}}","status":"success","videoURL":"https://vm.runware.ai/v/a.mp4"}]}""")
            : new HttpResponseMessage(HttpStatusCode.Found) { Headers = { Location = new Uri("https://evil.example/a.mp4") } });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync(id, _paths.Root, default));
        Assert.Equal("redirect-refused", ex.Code);
        Assert.DoesNotContain(handler.Requests, r => r.Uri.Host == "evil.example");
    }

    [Fact]
    public async Task Download_de_tarefa_que_falhou_nao_baixa_nada()
    {
        var id = Guid.NewGuid().ToString("D");
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$"""{"errors":[{"code":"timeoutProvider","taskUUID":"{{id}}"}]}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync(id, _paths.Root, default));
        Assert.StartsWith("generation-failed", ex.Code, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Download_parcial_do_resultado_e_recusado()
    {
        var id = Guid.NewGuid().ToString("D");
        var handler = new FakeHandler(r => r.Uri.Host == "api.runware.ai"
            ? FakeHandler.Json(200, $$"""{"data":[{"taskUUID":"{{id}}","status":"success","videoURL":"https://vm.runware.ai/v/a.mp4"}]}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ShortContent([1, 2, 3], 100) });
        var dir = Path.Combine(_paths.Root, "saida");
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync(id, dir, default));
        Assert.Equal("partial-download", ex.Code);
        Assert.Empty(Directory.GetFiles(dir));
    }

    // ---- conexão e segredos --------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(200, """{"data":[],"errors":[{"code":"taskNotFound","message":"nao existe"}]}""", ProviderConnectionStatus.Connected)]
    [InlineData(200, """{"data":[]}""", ProviderConnectionStatus.Connected)]
    [InlineData(401, """{"errors":[{"code":"invalidApiKey","message":"x"}]}""", ProviderConnectionStatus.InvalidCredential)]
    [InlineData(200, """{"errors":[{"code":"invalidApiKey","message":"x"}]}""", ProviderConnectionStatus.InvalidCredential)]
    [InlineData(402, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(403, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(429, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(500, "{}", ProviderConnectionStatus.Unavailable)]
    [InlineData(200, "não é json", ProviderConnectionStatus.Unavailable)]
    public async Task Teste_de_conexao_traduz_o_resultado_sem_expor_a_conta(int status, string body, ProviderConnectionStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, body));
        var connection = await Provider(handler).ValidateConnectionAsync(default);
        Assert.Equal(expected, connection.Status);
        Assert.Null(connection.AccountLabel);
        Assert.Equal("getTaskDetails", Task0(handler.Requests[0]).GetProperty("taskType").GetString());
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
    }

    [Fact]
    public async Task Saldo_vem_de_account_management_e_falha_vira_nulo()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"data":[{"taskType":"accountManagement","operation":"getDetails","balance":12.5,"team":[{"email":"a@b.c"}]}]}"""));
        Assert.Equal(new ProviderBalance(12.5m, "USD"), await Provider(handler).GetBalanceAsync(default));
        Assert.Null(await Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"errors":[{"code":"unauthorized","message":"x"}]}"""))).GetBalanceAsync(default));
    }

    [Fact]
    public async Task A_chave_nunca_aparece_em_logs_nem_em_mensagens_de_erro()
    {
        var echo = $"{{\"errors\":[{{\"code\":\"invalidApiKey\",\"message\":\"chave {Key} invalida; Authorization: Bearer {Key}\"}}]}}";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, echo)));
        var submit = await provider.SubmitAsync(Request(), default);
        var connection = await provider.ValidateConnectionAsync(default);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(Guid.NewGuid().ToString(), default));

        Assert.False(submit.Accepted);
        Assert.DoesNotContain(Key, ex.Message);
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
        Assert.DoesNotContain(_log.Messages, m => m.Contains(Key, StringComparison.Ordinal));
    }

    [Fact]
    public void Host_e_fixo_e_so_o_da_api_documentada()
    {
        using var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, "{}")));
        Assert.Equal("api.runware.ai", provider.Host);
        Assert.Equal("runware", provider.ProviderId);
        Assert.Equal(new[] { "im.runware.ai", "vm.runware.ai" }, RunwareProvider.AllowedDownloadHosts.Order(StringComparer.Ordinal));
    }
}
