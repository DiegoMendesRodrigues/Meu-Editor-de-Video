// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

public sealed class WaveSpeedProviderTests : IDisposable
{
    private const string Key = "ws-test-SEGREDO-123456";
    private const string FluxEndpoint = "wavespeed-create-flux-dev";
    private const string T2vEndpoint = "wavespeed-create-wan-2-2-t2v-720p";
    private const string I2vEndpoint = "wavespeed-create-wan-2-2-i2v-720p";
    private readonly TempPaths _paths = new();
    private readonly ListLogger _log = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    /// <summary>Catálogo falso com os endpoints do fragmento da WaveSpeedAI (o catálogo-base ainda não os traz).</summary>
    private sealed class FakeCatalog : ICloudCatalogService
    {
        public CloudCatalog Current { get; } = new()
        {
            SchemaVersion = 1,
            Version = 1,
            UpdatedAt = DateTimeOffset.UnixEpoch,
            Endpoints =
            [
                Endpoint(FluxEndpoint, "wavespeed-ai/flux-dev",
                [
                    new() { Name = "prompt", Type = CloudParameterType.Text, Required = true, MaxLength = 5000 },
                    new() { Name = "size", Type = CloudParameterType.Text, Default = "1024*1024", MaxLength = 9 },
                    new() { Name = "num_images", Type = CloudParameterType.Integer, Min = 1, Max = 4, Default = "1" },
                    new() { Name = "guidance_scale", Type = CloudParameterType.Number, Min = 1, Max = 20, Default = "3.5" },
                    new() { Name = "output_format", Type = CloudParameterType.Choice, Choices = ["jpeg", "png", "webp"], Default = "jpeg" },
                ]),
                Endpoint(T2vEndpoint, "wavespeed-ai/wan-2.2/t2v-720p",
                [
                    new() { Name = "prompt", Type = CloudParameterType.Text, Required = true, MaxLength = 5000 },
                    new() { Name = "size", Type = CloudParameterType.Choice, Choices = ["1280*720", "720*1280"], Default = "1280*720" },
                    new() { Name = "duration", Type = CloudParameterType.Choice, Choices = ["5", "8"], Default = "5" },
                ]),
                Endpoint(I2vEndpoint, "wavespeed-ai/wan-2.2/i2v-720p",
                [
                    new() { Name = "prompt", Type = CloudParameterType.Text, Required = true, MaxLength = 5000 },
                    new() { Name = "image", Type = CloudParameterType.Asset, Required = true, AssetKinds = ["image"] },
                    new() { Name = "duration", Type = CloudParameterType.Choice, Choices = ["5", "8"], Default = "5" },
                ]),
            ],
        };

        public CloudCatalogOrigin Origin => CloudCatalogOrigin.Embedded;
        public Task<CloudCatalogUpdateResult> UpdateAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();

        private static CloudEndpoint Endpoint(string id, string model, IReadOnlyList<CloudEndpointParameter> parameters) => new()
        {
            Id = id, ProviderId = "wavespeed", Operation = "submit", Path = "/api/v3/" + model, Parameters = parameters,
        };
    }

    private WaveSpeedProvider Provider(FakeHandler handler, string? key = Key, CloudHttpOptions? options = null)
    {
        var provider = new WaveSpeedProvider(new FakeSecrets(key), new FakeCatalog(), handler, options, _log);
        _disposables.Add(provider);
        return provider;
    }

    private static AiJobRequest Request(Dictionary<string, string>? parameters = null, IReadOnlyList<AiInputAsset>? inputs = null,
        string endpoint = FluxEndpoint, string model = "wavespeed-ai/flux-dev", string capability = "text-to-image") => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "wavespeed",
        EndpointId = endpoint,
        ProviderModelId = model,
        CapabilityId = capability,
        Parameters = parameters ?? new Dictionary<string, string> { ["prompt"] = "um farol ao amanhecer", ["size"] = "1024*1024" },
        Inputs = inputs ?? [],
    };

    private static string Created(string id = "pred_1") =>
        $$$"""{"code":200,"message":"success","data":{"id":"{{{id}}}","model":"m","status":"created","urls":{"get":"https://api.wavespeed.ai/api/v3/predictions/{{{id}}}/result"},"created_at":"2026-12-05T00:00:00Z"}}""";

    private static string Record(string status, string extra = "") =>
        $$$"""{"code":200,"message":"success","data":{"id":"pred_1","status":"{{{status}}}"{{{extra}}}}}""";

    // ---- criação de tarefa ----------------------------------------------------------------------------------------------

    [Fact]
    public async Task Criar_tarefa_devolve_so_o_id_e_envia_parametros_tipados_no_corpo_sem_envelope()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Created("pred_abc")));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string>
        { ["prompt"] = "farol", ["size"] = "512*768", ["num_images"] = "2", ["guidance_scale"] = "4.5", ["output_format"] = "png" }), default);

        Assert.True(result.Accepted);
        Assert.Equal("pred_abc", result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("api.wavespeed.ai", req.Uri.Host);
        Assert.Equal("/api/v3/wavespeed-ai/flux-dev", req.Uri.AbsolutePath);
        Assert.Equal("", req.Uri.Query); // sem enable_sync_mode, standard_webhook nem base64
        Assert.Equal("Bearer " + Key, req.Header("Authorization"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("farol", body.RootElement.GetProperty("prompt").GetString());
        Assert.Equal("512*768", body.RootElement.GetProperty("size").GetString());
        Assert.Equal(2, body.RootElement.GetProperty("num_images").GetInt32());
        Assert.Equal(4.5m, body.RootElement.GetProperty("guidance_scale").GetDecimal());
        Assert.False(body.RootElement.TryGetProperty("input", out _));
        Assert.False(body.RootElement.TryGetProperty("enable_sync_mode", out _));
    }

    [Fact]
    public async Task Texto_para_video_usa_o_caminho_do_modelo_com_barras()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Created()));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "ondas", ["size"] = "720*1280", ["duration"] = "8" },
            endpoint: T2vEndpoint, model: "wavespeed-ai/wan-2.2/t2v-720p", capability: "text-to-video"), default);
        Assert.True(result.Accepted);
        Assert.Equal("/api/v3/wavespeed-ai/wan-2.2/t2v-720p", handler.Requests[0].Uri.AbsolutePath);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal("720*1280", body.RootElement.GetProperty("size").GetString());
        Assert.Equal("8", body.RootElement.GetProperty("duration").GetString()); // Choice vai como texto, como declarado no catálogo
    }

    [Fact]
    public async Task Sucesso_na_criacao_nao_e_geracao_concluida()
    {
        var handler = new FakeHandler(r => r.Method == HttpMethod.Post ? FakeHandler.Json(200, Created("pred_1")) : FakeHandler.Json(200, Record("created", ",\"outputs\":[]")));
        var provider = Provider(handler);
        var submit = await provider.SubmitAsync(Request(), default);
        var snapshot = await provider.GetJobAsync(submit.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Queued, snapshot.Status);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync("pred_1", _paths.Root, default));
        Assert.Equal("result-not-ready", ex.Code);
    }

    [Theory]
    [InlineData(400, "bad-request")]
    [InlineData(401, "unauthorized")]
    [InlineData(402, "billing")]
    [InlineData(403, "forbidden")]
    [InlineData(404, "not-found")]
    public async Task Erros_http_definitivos_viram_envio_nao_aceito(int status, string code)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, """{"code":1,"message":"erro"}""")));
        var result = await provider.SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
    }

    [Theory]
    [InlineData(500, "server-error")]
    [InlineData(502, "server-error")]
    [InlineData(503, "server-error")]
    [InlineData(504, "timeout")]
    public async Task Erro_5xx_no_envio_sobe_como_excecao_ambigua_sem_reenviar(int status, string code)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, "{}"));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).SubmitAsync(Request(), default));
        Assert.Equal(code, ex.Code);
        Assert.True(ex.Ambiguous);
        Assert.Single(handler.Requests); // o POST cobrado nunca é reenviado sozinho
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
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Queda_de_conexao_no_envio_e_ambigua()
    {
        var provider = Provider(new FakeHandler(_ => throw new HttpRequestException("conexão caiu")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("network-error", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Theory]
    [InlineData("""{"code":200,"data":{}}""")]
    [InlineData("""{"code":200,"data":{"id":""}}""")]
    [InlineData("""{"code":200,"data":{"id":123}}""")]
    [InlineData("""{"code":200,"data":{"id":"../x"}}""")]
    [InlineData("""{"code":200}""")]
    [InlineData("""{"foo":"bar"}""")]
    [InlineData("[]")]
    [InlineData("<html>erro</html>")]
    public async Task Esquema_inesperado_no_envio_e_ambiguo(string body)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Creditos_insuficientes_no_corpo_viram_envio_nao_aceito_e_erro_5xx_no_corpo_e_ambiguo()
    {
        var billing = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"code":1407,"message":"insufficient_credits"}""")));
        var result = await billing.SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal("billing", result.SafeErrorCode);

        var server = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"code":503,"message":"indisponível"}""")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => server.SubmitAsync(Request(), default));
        Assert.Equal("server-error", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Parametros_fora_do_endpoint_nunca_chegam_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Created()));
        var provider = Provider(handler);
        string[] codes =
        [
            (await provider.SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "x", ["num_images"] = "9" }), default)).SafeErrorCode!,
            (await provider.SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "x", ["output_format"] = "bmp" }), default)).SafeErrorCode!,
            (await provider.SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "x", ["injetado"] = "1" }), default)).SafeErrorCode!,
            (await provider.SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "x", ["size"] = "grande" }), default)).SafeErrorCode!,
            (await provider.SubmitAsync(Request(endpoint: "nao-existe"), default)).SafeErrorCode!,
        ];
        Assert.All(codes, c => Assert.Equal("invalid-parameters", c));
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("wavespeed-ai/wan-2.2/t2v-720p")] // existe, mas o endpoint do pedido é do flux-dev: caminho do catálogo não confere
    [InlineData("wavespeed-ai/../flux-dev")]
    [InlineData("wavespeed-ai//flux-dev")]
    [InlineData("flux-dev")]
    [InlineData("https://evil.example/x")]
    [InlineData("wavespeed-ai/flux-dev?x=1")]
    public async Task Modelo_que_nao_corresponde_ao_endpoint_ou_foge_do_padrao_nao_chega_a_rede(string model)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Created()));
        var result = await Provider(handler).SubmitAsync(Request(model: model), default);
        Assert.False(result.Accepted);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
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
        Assert.Equal(ProviderConnectionStatus.NotConfigured, (await provider.ValidateConnectionAsync(default)).Status);
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync("pred_1", default));
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync("pred_1", _paths.Root, default));
        Assert.Empty(handler.Requests);
    }

    // ---- upload --------------------------------------------------------------------------------------------------------

    private static AiJobRequest ImageToVideo(AiInputAsset asset) =>
        Request(new Dictionary<string, string> { ["prompt"] = "câmera lenta" }, [asset], I2vEndpoint, "wavespeed-ai/wan-2.2/i2v-720p", "image-to-video");

    [Fact]
    public async Task Imagem_de_entrada_vai_ao_upload_legado_no_host_fixo_e_a_tarefa_recebe_a_url()
    {
        var handler = new FakeHandler(r => r.Uri.AbsolutePath == "/api/v3/media/upload/binary"
            ? FakeHandler.Json(200, """{"type":"image","download_url":"https://armazenamento.exemplo/media/images/x.png","filename":"x.png","size":4}""")
            : FakeHandler.Json(200, Created("pred_2")));
        var asset = new AiInputAsset("image", "foto do usuário.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        var result = await Provider(handler).SubmitAsync(ImageToVideo(asset), default);

        Assert.True(result.Accepted);
        Assert.Equal(["/api/v3/media/upload/binary", "/api/v3/wavespeed-ai/wan-2.2/i2v-720p"], handler.Requests.Select(r => r.Uri.AbsolutePath));
        Assert.All(handler.Requests, r => Assert.Equal("api.wavespeed.ai", r.Uri.Host));
        Assert.Equal("Bearer " + Key, handler.Requests[0].Header("Authorization"));
        using var body = JsonDocument.Parse(handler.Requests[1].Body!);
        Assert.Equal("https://armazenamento.exemplo/media/images/x.png", body.RootElement.GetProperty("image").GetString());
        Assert.False(body.RootElement.TryGetProperty("last_image", out _));
    }

    [Fact]
    public async Task Upload_aceita_metadados_dentro_de_data()
    {
        var handler = new FakeHandler(r => r.Uri.AbsolutePath == "/api/v3/media/upload/binary"
            ? FakeHandler.Json(200, """{"code":200,"message":"success","data":{"download_url":"https://armazenamento.exemplo/x.png"}}""")
            : FakeHandler.Json(200, Created("pred_2")));
        var asset = new AiInputAsset("image", "a.png", "image/png", 2, () => new MemoryStream([1, 2]));
        Assert.True((await Provider(handler).SubmitAsync(ImageToVideo(asset), default)).Accepted);
    }

    [Theory]
    [InlineData("video/mp4", 10)]
    [InlineData("image/png", 0)]
    [InlineData("image/png", 31 * 1024 * 1024)]
    public async Task Upload_recusa_tipo_e_tamanho_fora_do_limite(string mediaType, long size)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var asset = new AiInputAsset("image", "a.png", mediaType, size, () => new MemoryStream());
        var result = await Provider(handler).SubmitAsync(ImageToVideo(asset), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("""{"type":"image"}""")]
    [InlineData("""{"download_url":"http://inseguro.exemplo/x.png"}""")]
    [InlineData("""{"download_url":"não é url"}""")]
    public async Task Upload_sem_url_https_falha_e_nenhuma_tarefa_e_criada(string body)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, body));
        var asset = new AiInputAsset("image", "a.png", "image/png", 2, () => new MemoryStream([1, 2]));
        var result = await Provider(handler).SubmitAsync(ImageToVideo(asset), default);
        Assert.False(result.Accepted);
        Assert.Equal("unexpected-schema", result.SafeErrorCode);
        Assert.Single(handler.Requests);
    }

    // ---- consulta ------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("created", AiJobStatus.Queued)]
    [InlineData("processing", AiJobStatus.Running)]
    [InlineData("completed", AiJobStatus.Completed)]
    [InlineData("cancelled", AiJobStatus.Cancelled)]
    [InlineData("estado_novo", AiJobStatus.Running)] // a documentação manda continuar consultando em qualquer outro estado
    public async Task Estados_da_tarefa_sao_mapeados(string status, AiJobStatus expected)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, Record(status))));
        Assert.Equal(expected, (await provider.GetJobAsync("pred_1", default)).Status);
    }

    [Fact]
    public async Task Tarefa_que_falhou_traz_codigo_seguro_sem_o_texto_do_provedor()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, Record("failed", ",\"code\":1200,\"error\":\"conteúdo recusado com Bearer abc\""))));
        var snapshot = await provider.GetJobAsync("pred_1", default);
        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Equal("generation-failed-1200", snapshot.SafeErrorCode);
    }

    [Fact]
    public async Task Falha_sem_envelope_e_timeout_e_exclusao_sao_tratados()
    {
        var bare = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"id":"pred_1","status":"failed","code":1403,"error":"x","outputs":[]}""")));
        Assert.Equal("generation-failed-1403", (await bare.GetJobAsync("pred_1", default)).SafeErrorCode);
        var timeout = Provider(new FakeHandler(_ => FakeHandler.Json(200, Record("timeout"))));
        Assert.Equal(("timeout", AiJobStatus.Failed), ((await timeout.GetJobAsync("pred_1", default)).SafeErrorCode, (await timeout.GetJobAsync("pred_1", default)).Status));
        var deleted = Provider(new FakeHandler(_ => FakeHandler.Json(200, Record("deleted"))));
        Assert.Equal(AiJobStatus.Failed, (await deleted.GetJobAsync("pred_1", default)).Status);
    }

    [Theory]
    [InlineData("""{"code":200,"data":{"id":"t"}}""")]
    [InlineData("""{"code":200,"data":{"status":5}}""")]
    [InlineData("""{"code":200,"data":{"status":"Com Espaço"}}""")]
    [InlineData("""{"code":200}""")]
    [InlineData("""{"x":1}""")]
    public async Task Consulta_com_esquema_inesperado_falha(string body)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync("pred_1", default));
        Assert.Equal("unexpected-schema", ex.Code);
    }

    [Theory]
    [InlineData("../../x")]
    [InlineData("a b")]
    [InlineData("a/b")]
    [InlineData("")]
    public async Task Id_de_tarefa_invalido_e_recusado_antes_da_rede(string id)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).GetJobAsync(id, default));
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(401, "unauthorized")]
    [InlineData(402, "billing")]
    [InlineData(403, "forbidden")]
    [InlineData(404, "not-found")]
    [InlineData(429, "rate-limited")]
    [InlineData(503, "server-error")]
    public async Task Erros_http_na_consulta_sobem_como_excecao_sem_reenvio(int status, string code)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"code":1,"message":"erro"}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).GetJobAsync("pred_1", default));
        Assert.Equal(code, ex.Code);
        Assert.False(ex.Ambiguous); // consulta é GET: repetir é seguro
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Consulta_usa_get_no_caminho_de_resultado_do_id()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Record("processing")));
        await Provider(handler).GetJobAsync("pred_1", default);
        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("api.wavespeed.ai", handler.Requests[0].Uri.Host);
        Assert.Equal("/api/v3/predictions/pred_1/result", handler.Requests[0].Uri.AbsolutePath);
    }

    [Fact]
    public async Task Cancelamento_nao_e_confirmado_porque_a_documentacao_nao_tem_endpoint()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        Assert.False((await Provider(handler).CancelAsync("pred_1", default)).Confirmed);
        Assert.Empty(handler.Requests);
    }

    // ---- download ------------------------------------------------------------------------------------------------------

    private static string Done(string outputsJson) => Record("completed", ",\"outputs\":" + outputsJson);

    [Fact]
    public async Task Download_grava_o_resultado_sem_enviar_a_chave_ao_host_de_resultado()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "api.wavespeed.ai"
            ? FakeHandler.Json(200, Done("""["https://cdn.wavespeed.ai/outputs/img.png"]"""))
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([137, 80, 78, 71]) });
        var result = await Provider(handler).DownloadResultAsync("pred_1", Path.Combine(_paths.Root, "saida"), default);

        Assert.Equal("image/png", result.DeclaredMediaType);
        Assert.Equal(4, result.SizeBytes);
        Assert.Equal([137, 80, 78, 71], await File.ReadAllBytesAsync(result.LocalPath));
        Assert.EndsWith("wavespeed-pred_1.png", result.LocalPath);
        var download = handler.Requests.Single(r => r.Uri.Host == "cdn.wavespeed.ai");
        Assert.Null(download.Header("Authorization"));
    }

    [Fact]
    public async Task Download_aceita_qualquer_distribuicao_cloudfront_sem_enviar_a_chave()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "api.wavespeed.ai"
            ? FakeHandler.Json(200, Done("""["https://d2h7xmz5gqybh9.cloudfront.net/outputs/video.mp4"]"""))
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([0, 0, 0, 24]) });
        var result = await Provider(handler).DownloadResultAsync("pred_2", Path.Combine(_paths.Root, "saida"), default);

        Assert.Equal("video/mp4", result.DeclaredMediaType);
        Assert.Null(handler.Requests.Single(r => r.Uri.Host == "d2h7xmz5gqybh9.cloudfront.net").Header("Authorization"));
    }

    [Theory]
    [InlineData("""["https://evil.example/r/img.png"]""")]
    [InlineData("""["http://cdn.wavespeed.ai/outputs/img.png"]""")]
    [InlineData("""["https://cdn.wavespeed.ai.evil.example/img.png"]""")]
    [InlineData("""["https://cloudfront.net.evil.example/img.png"]""")]
    [InlineData("""["https://cloudfront.net/img.png"]""")]
    [InlineData("""["http://d2h7xmz5gqybh9.cloudfront.net/img.png"]""")]
    [InlineData("""["https://cdn.wavespeed.ai:8443/img.png"]""")]
    [InlineData("""["https://api.wavespeed.ai/api/v3/balance"]""")]
    public async Task Download_de_host_fora_da_lista_fixa_e_recusado(string outputs)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Done(outputs)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync("pred_1", _paths.Root, default));
        Assert.Equal("host-not-allowed", ex.Code);
        Assert.All(handler.Requests, r => Assert.Equal("/api/v3/predictions/pred_1/result", r.Uri.AbsolutePath));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("""[1,2]""")]
    [InlineData("""["não é url"]""")]
    [InlineData("\"https://cdn.wavespeed.ai/x.png\"")]
    public async Task Download_com_outputs_inesperado_falha(string outputs)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, Done(outputs))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync("pred_1", _paths.Root, default));
        Assert.Equal("unexpected-schema", ex.Code);
    }

    [Fact]
    public async Task Download_parcial_do_resultado_e_recusado()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "api.wavespeed.ai"
            ? FakeHandler.Json(200, Done("""["https://cdn.wavespeed.ai/outputs/video.mp4"]"""))
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ShortContent([1, 2, 3], 100) });
        var dir = Path.Combine(_paths.Root, "saida");
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync("pred_1", dir, default));
        Assert.Equal("partial-download", ex.Code);
        Assert.Empty(Directory.GetFiles(dir));
    }

    [Fact]
    public async Task Redirecionamento_no_download_e_recusado()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "api.wavespeed.ai"
            ? FakeHandler.Json(200, Done("""["https://cdn.wavespeed.ai/outputs/img.png"]"""))
            : new HttpResponseMessage(HttpStatusCode.Redirect) { Headers = { Location = new Uri("https://evil.example/x.png") } });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync("pred_1", _paths.Root, default));
        Assert.Equal("redirect-refused", ex.Code);
        Assert.DoesNotContain(handler.Requests, r => r.Uri.Host == "evil.example");
    }

    [Fact]
    public async Task Redirecionamento_na_api_e_recusado()
    {
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.Redirect) { Headers = { Location = new Uri("https://evil.example/") } });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).GetJobAsync("pred_1", default));
        Assert.Equal("redirect-refused", ex.Code);
        Assert.Single(handler.Requests);
    }

    // ---- conexão e segredos --------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(200, """{"code":200,"message":"success","data":{"balance":50.25}}""", ProviderConnectionStatus.Connected)]
    [InlineData(401, """{"code":401,"message":"invalid key"}""", ProviderConnectionStatus.InvalidCredential)]
    [InlineData(403, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(429, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(500, "{}", ProviderConnectionStatus.Unavailable)]
    [InlineData(200, """{"code":200,"data":{}}""", ProviderConnectionStatus.Unavailable)]
    [InlineData(200, "não é json", ProviderConnectionStatus.Unavailable)]
    public async Task Teste_de_conexao_traduz_o_resultado_sem_expor_a_conta(int status, string body, ProviderConnectionStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, body));
        var connection = await Provider(handler).ValidateConnectionAsync(default);
        Assert.Equal(expected, connection.Status);
        Assert.Null(connection.AccountLabel);
        Assert.Equal("/api/v3/balance", handler.Requests[0].Uri.AbsolutePath);
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
    }

    [Fact]
    public async Task Saldo_vem_em_dolares_e_falha_vira_nulo()
    {
        var ok = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"code":200,"message":"success","data":{"balance":50.25}}""")));
        Assert.Equal(new ProviderBalance(50.25m, "USD"), await ok.GetBalanceAsync(default));
        Assert.Null(await Provider(new FakeHandler(_ => FakeHandler.Json(401, """{"code":401,"message":"x"}"""))).GetBalanceAsync(default));
        Assert.Null(await Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"code":200,"data":{"balance":"muito"}}"""))).GetBalanceAsync(default));
    }

    [Fact]
    public async Task A_chave_nunca_aparece_em_logs_nem_em_mensagens_de_erro()
    {
        var echo = $"{{\"code\":401,\"message\":\"chave {Key} inválida; Authorization: Bearer {Key}\"}}";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(401, echo)));
        var okEcho = Provider(new FakeHandler(_ => FakeHandler.Json(200, echo)));
        var submit = await provider.SubmitAsync(Request(), default);
        var connection = await provider.ValidateConnectionAsync(default);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync("pred_1", default));
        var ex2 = await Assert.ThrowsAsync<CloudProviderException>(() => okEcho.GetJobAsync("pred_1", default));
        var submit2 = await okEcho.SubmitAsync(Request(), default);

        Assert.False(submit.Accepted);
        Assert.False(submit2.Accepted);
        Assert.DoesNotContain(Key, ex.Message);
        Assert.DoesNotContain(Key, ex2.Message);
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
        Assert.DoesNotContain(_log.Messages, m => m.Contains(Key, StringComparison.Ordinal));
    }

    [Fact]
    public void Id_e_host_do_adaptador_sao_fixos()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, "{}")));
        Assert.Equal("wavespeed", provider.ProviderId);
        Assert.Equal("api.wavespeed.ai", provider.Host);
        Assert.True(CloudIdRules.IsValid(provider.ProviderId));
    }
}
