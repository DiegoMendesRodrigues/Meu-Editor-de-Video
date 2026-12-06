// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>Testes do adaptador do fal.ai só com handler falso: nenhuma rede, nenhuma chave real, nenhuma API paga.</summary>
public sealed class FalAiProviderTests : IDisposable
{
    private const string Key = "fal-test-SEGREDO-123456:abcdef";
    private const string RequestId = "764cabcf-b745-4b3e-ae38-1200304cf45b";
    private const string TaskId = "fal-ai~flux~" + RequestId;
    private const string VideoTaskId = "fal-ai~kling-video~" + RequestId;

    private readonly TempPaths _paths = new();
    private readonly ListLogger _log = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    /// <summary>Catálogo mínimo só para os testes (o fragmento real do fal.ai é integrado em outra entrega).</summary>
    private sealed class FakeCatalog : ICloudCatalogService
    {
        public CloudCatalog Current { get; } = new()
        {
            SchemaVersion = 1, Version = 1, UpdatedAt = DateTimeOffset.UnixEpoch,
            Endpoints =
            [
                new CloudEndpoint
                {
                    Id = "fal-ai-submit-flux-schnell", ProviderId = "fal-ai", Operation = "submit", Path = "/fal-ai/flux/schnell",
                    Parameters =
                    [
                        new CloudEndpointParameter { Name = "prompt", Type = CloudParameterType.Text, Required = true, MaxLength = 5000 },
                        new CloudEndpointParameter { Name = "image_size", Type = CloudParameterType.Choice, Choices = ["square_hd", "landscape_4_3"] },
                        new CloudEndpointParameter { Name = "seed", Type = CloudParameterType.Integer },
                        new CloudEndpointParameter { Name = "enable_safety_checker", Type = CloudParameterType.Boolean },
                    ],
                },
                new CloudEndpoint
                {
                    Id = "fal-ai-submit-kling-2-6-pro-t2v", ProviderId = "fal-ai", Operation = "submit", Path = "/fal-ai/kling-video/v2.6/pro/text-to-video",
                    Parameters =
                    [
                        new CloudEndpointParameter { Name = "prompt", Type = CloudParameterType.Text, Required = true },
                        new CloudEndpointParameter { Name = "duration", Type = CloudParameterType.Choice, Choices = ["5", "10"] },
                        new CloudEndpointParameter { Name = "cfg_scale", Type = CloudParameterType.Number },
                        new CloudEndpointParameter { Name = "generate_audio", Type = CloudParameterType.Boolean },
                        new CloudEndpointParameter { Name = "image_url", Type = CloudParameterType.Asset, AssetKinds = ["image"] },
                    ],
                },
            ],
        };

        public CloudCatalogOrigin Origin => CloudCatalogOrigin.Embedded;
        public Task<CloudCatalogUpdateResult> UpdateAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }

    private FalAiProvider Provider(FakeHandler handler, string? key = Key, CloudHttpOptions? options = null)
    {
        var provider = new FalAiProvider(new FakeSecrets(key), new FakeCatalog(), handler, options, _log);
        _disposables.Add(provider);
        return provider;
    }

    private static AiJobRequest Request(Dictionary<string, string>? parameters = null, IReadOnlyList<AiInputAsset>? inputs = null,
        string endpoint = "fal-ai-submit-flux-schnell", string model = "fal-ai/flux/schnell") => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "fal-ai",
        EndpointId = endpoint,
        ProviderModelId = model,
        CapabilityId = "text-to-image",
        Parameters = parameters ?? new Dictionary<string, string> { ["prompt"] = "um farol ao amanhecer", ["image_size"] = "landscape_4_3" },
        Inputs = inputs ?? [],
    };

    private static string SubmitJson(string id = RequestId) =>
        $$"""{"request_id":"{{id}}","response_url":"https://queue.fal.run/fal-ai/flux/requests/{{id}}","status_url":"https://queue.fal.run/fal-ai/flux/requests/{{id}}/status","cancel_url":"https://queue.fal.run/fal-ai/flux/requests/{{id}}/cancel","queue_position":0}""";

    // ---- envio ---------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Envio_vai_ao_host_fixo_da_fila_com_esquema_Key_e_devolve_so_o_id_da_tarefa()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SubmitJson()));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string>
        { ["prompt"] = "farol", ["image_size"] = "square_hd", ["seed"] = "42", ["enable_safety_checker"] = "true" }), default);

        Assert.True(result.Accepted);
        Assert.Equal(TaskId, result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("queue.fal.run", req.Uri.Host);
        Assert.Equal("/fal-ai/flux/schnell", req.Uri.AbsolutePath);
        Assert.Equal("", req.Uri.Query); // sem fal_webhook: o aplicativo só consulta
        Assert.Equal("Key " + Key, req.Header("Authorization"));
        Assert.Contains("86400", req.Header("X-Fal-Object-Lifecycle-Preference"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("farol", body.RootElement.GetProperty("prompt").GetString());
        Assert.Equal("square_hd", body.RootElement.GetProperty("image_size").GetString());
        Assert.Equal(42, body.RootElement.GetProperty("seed").GetInt64());
        Assert.Equal(JsonValueKind.True, body.RootElement.GetProperty("enable_safety_checker").ValueKind);
    }

    [Fact]
    public async Task Modelo_de_video_envia_numero_booleano_e_escolha_como_texto()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SubmitJson()));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string>
        { ["prompt"] = "ondas", ["duration"] = "5", ["cfg_scale"] = "0.5", ["generate_audio"] = "false" },
            endpoint: "fal-ai-submit-kling-2-6-pro-t2v", model: "fal-ai/kling-video/v2.6/pro/text-to-video"), default);

        Assert.Equal(VideoTaskId, result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("/fal-ai/kling-video/v2.6/pro/text-to-video", req.Uri.AbsolutePath);
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("5", body.RootElement.GetProperty("duration").GetString());
        Assert.Equal(0.5m, body.RootElement.GetProperty("cfg_scale").GetDecimal());
        Assert.Equal(JsonValueKind.False, body.RootElement.GetProperty("generate_audio").ValueKind);
    }

    [Fact]
    public async Task Sucesso_na_criacao_nao_e_geracao_concluida()
    {
        var handler = new FakeHandler(r => r.Method == HttpMethod.Post
            ? FakeHandler.Json(200, SubmitJson())
            : FakeHandler.Json(202, """{"status":"IN_QUEUE","queue_position":2}"""));
        var provider = Provider(handler);
        var submit = await provider.SubmitAsync(Request(), default);
        var snapshot = await provider.GetJobAsync(submit.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Queued, snapshot.Status);
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync(submit.ProviderTaskId!, _paths.Root, default));
    }

    [Fact]
    public async Task Urls_devolvidas_pela_api_sao_ignoradas_e_nada_sai_do_host_da_fila()
    {
        var evil = $$"""{"request_id":"{{RequestId}}","status_url":"https://evil.example/s","response_url":"https://evil.example/r","cancel_url":"https://evil.example/c"}""";
        var handler = new FakeHandler(r => r.Method == HttpMethod.Post ? FakeHandler.Json(200, evil) : FakeHandler.Json(202, """{"status":"IN_PROGRESS","logs":[]}"""));
        var provider = Provider(handler);
        var submit = await provider.SubmitAsync(Request(), default);
        await provider.GetJobAsync(submit.ProviderTaskId!, default);
        Assert.All(handler.Requests, r => Assert.Equal("queue.fal.run", r.Uri.Host));
    }

    [Theory]
    [InlineData(400, "bad-request")]
    [InlineData(401, "unauthorized")]
    [InlineData(402, "billing")]
    [InlineData(403, "forbidden")]
    [InlineData(404, "not-found")]
    [InlineData(422, "validation")]
    public async Task Erros_http_definitivos_viram_envio_nao_aceito(int status, string code)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, """{"detail":"erro"}""")));
        var result = await provider.SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
    }

    [Fact]
    public async Task Conflito_409_sobe_como_excecao_que_pede_espera_e_nao_e_ambiguo()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(409, "{}")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("conflict", ex.Code);
        Assert.False(ex.Ambiguous);
    }

    [Fact]
    public async Task Limite_429_traz_retry_after_e_nao_e_ambiguo()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(429, """{"detail":"limite","type":"concurrent_requests_limit","data":{"limit":2,"notify":true}}""", TimeSpan.FromSeconds(12))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("rate-limited", ex.Code);
        Assert.Equal(TimeSpan.FromSeconds(12), ex.RetryAfter);
        Assert.False(ex.Ambiguous);
    }

    [Theory]
    [InlineData(500, "server-error")]
    [InlineData(502, "server-error")]
    [InlineData(503, "server-error")]
    [InlineData(504, "timeout")]
    public async Task Erros_5xx_no_envio_sao_ambiguos_e_nunca_reenviam(int status, string code)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"detail":"x","error_type":"internal_error"}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).SubmitAsync(Request(), default));
        Assert.Equal(code, ex.Code);
        Assert.True(ex.Ambiguous);
        Assert.Single(handler.Requests); // um envio cobrado nunca é repetido sozinho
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
        var handler = new FakeHandler(_ => throw new HttpRequestException("conexão caiu"));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).SubmitAsync(Request(), default));
        Assert.Equal("network-error", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Redirecionamento_e_recusado()
    {
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.Redirect) { Headers = { Location = new Uri("https://evil.example/x") } });
        var result = await Provider(handler).SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal("redirect-refused", result.SafeErrorCode);
        Assert.Single(handler.Requests); // o destino do redirecionamento nunca é contatado
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).GetJobAsync(TaskId, default));
        Assert.Equal("redirect-refused", ex.Code);
        Assert.DoesNotContain(handler.Requests, r => r.Uri.Host == "evil.example");
    }

    [Theory]
    [InlineData("""{}""")]
    [InlineData("""{"request_id":""}""")]
    [InlineData("""{"request_id":123}""")]
    [InlineData("""{"request_id":"../../x"}""")]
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
    public async Task Parametros_e_modelos_invalidos_nunca_chegam_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var provider = Provider(handler);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "x", ["image_size"] = "7x7" }), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "x", ["injetado"] = "1" }), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(endpoint: "nao-existe"), default)).SafeErrorCode);
        // o id do modelo é a URL: não pode apontar para outro lugar nem divergir do endpoint do catálogo
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(model: "fal-ai/outro/modelo"), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(model: "fal-ai/../etc"), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(model: "https://evil.example/x"), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Request(model: "apenas-um-segmento"), default)).SafeErrorCode);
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
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(TaskId, default));
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.CancelAsync(TaskId, default));
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync(TaskId, _paths.Root, default));
        Assert.Empty(handler.Requests);
    }

    // ---- consulta ------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(202, """{"status":"IN_QUEUE","queue_position":3,"request_id":"x"}""", AiJobStatus.Queued)]
    [InlineData(202, """{"status":"IN_PROGRESS","logs":[]}""", AiJobStatus.Running)]
    [InlineData(200, """{"status":"COMPLETED","metrics":{"inference_time":3.4}}""", AiJobStatus.Completed)]
    public async Task Estados_da_fila_sao_mapeados(int http, string body, AiJobStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(http, body));
        var snapshot = await Provider(handler).GetJobAsync(TaskId, default);
        Assert.Equal(expected, snapshot.Status);
        Assert.Null(snapshot.ReportedCost);
        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, req.Method);
        // status usa só owner e app, nunca o caminho completo do modelo (que dá 405)
        Assert.Equal($"/fal-ai/flux/requests/{RequestId}/status", req.Uri.AbsolutePath);
        Assert.Equal("Key " + Key, req.Header("Authorization"));
    }

    [Fact]
    public async Task Tarefa_concluida_com_erro_falhou_e_traz_codigo_seguro_sem_o_texto_do_provedor()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"status":"COMPLETED","error":"conteúdo recusado com Authorization: Key abc","error_type":"runner_server_error"}""")));
        var snapshot = await provider.GetJobAsync(TaskId, default);
        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Equal("generation-failed-runner_server_error", snapshot.SafeErrorCode);
        Assert.Equal(0m, snapshot.ReportedCost); // erro de infraestrutura não é cobrado
    }

    [Fact]
    public async Task Tipo_de_erro_desconhecido_vira_codigo_generico_e_custo_desconhecido()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"status":"COMPLETED","error":"x","error_type":"<script>"}""")));
        var snapshot = await provider.GetJobAsync(TaskId, default);
        Assert.Equal("generation-failed", snapshot.SafeErrorCode);
        Assert.Null(snapshot.ReportedCost);
    }

    [Theory]
    [InlineData("""{"status":"INVENTADO"}""")]
    [InlineData("""{"queue_position":1}""")]
    [InlineData("""{"status":5}""")]
    [InlineData("[]")]
    [InlineData("não é json")]
    public async Task Consulta_com_esquema_inesperado_falha(string body)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(TaskId, default));
        Assert.Equal("unexpected-schema", ex.Code);
    }

    [Theory]
    [InlineData("../../x")]
    [InlineData("a b")]
    [InlineData("")]
    [InlineData("fal-ai~flux")]
    [InlineData("fal-ai~..~764cabcf-b745")]
    [InlineData("fal-ai~flux~../x")]
    [InlineData("so-o-request-id-764cabcf-b745-4b3e-ae38-1200304cf45b")]
    public async Task Id_de_tarefa_invalido_e_recusado_antes_da_rede(string id)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var provider = Provider(handler);
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(id, default));
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.CancelAsync(id, default));
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync(id, _paths.Root, default));
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(404, "not-found")]
    [InlineData(401, "unauthorized")]
    [InlineData(429, "rate-limited")]
    [InlineData(503, "server-error")]
    public async Task Erros_na_consulta_sobem_com_codigo_seguro(int status, string code)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, """{"status":"NOT_FOUND"}""", status == 429 ? TimeSpan.FromSeconds(3) : null)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(TaskId, default));
        Assert.Equal(code, ex.Code);
        if (status == 429) Assert.Equal(TimeSpan.FromSeconds(3), ex.RetryAfter);
    }

    // ---- cancelamento --------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(200, """{"status":"OK"}""", true)]
    [InlineData(202, """{"status":"CANCELLATION_REQUESTED"}""", false)]
    [InlineData(400, """{"status":"ALREADY_COMPLETED"}""", false)]
    [InlineData(404, """{"status":"NOT_FOUND"}""", false)]
    public async Task Cancelamento_so_e_confirmado_quando_a_fila_remove_a_tarefa(int status, string body, bool confirmed)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, body));
        var result = await Provider(handler).CancelAsync(TaskId, default);
        Assert.Equal(confirmed, result.Confirmed);
        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Put, req.Method);
        Assert.Equal($"/fal-ai/flux/requests/{RequestId}/cancel", req.Uri.AbsolutePath);
    }

    [Fact]
    public async Task Cancelamento_com_erro_de_servidor_sobe_excecao()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(503, "{}")));
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.CancelAsync(TaskId, default));
    }

    // ---- download ------------------------------------------------------------------------------------------------------

    private static FakeHandler ResultHandler(string resultJson, Func<RecordedRequest, HttpResponseMessage> cdn) => new(r =>
    {
        if (r.Uri.Host != "queue.fal.run") return cdn(r);
        return r.Uri.AbsolutePath.EndsWith("/status", StringComparison.Ordinal)
            ? FakeHandler.Json(200, """{"status":"COMPLETED","metrics":{"inference_time":1.2}}""")
            : FakeHandler.Json(200, resultJson);
    });

    private static HttpResponseMessage Bytes(params byte[] data) => new(HttpStatusCode.OK) { Content = new ByteArrayContent(data) };

    [Fact]
    public async Task Imagem_de_entrada_vai_como_data_uri_no_campo_do_endpoint_sem_outro_host()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SubmitJson()));
        var asset = new AiInputAsset("image_url", "quadro.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "ondas", ["duration"] = "5" }, [asset],
            "fal-ai-submit-kling-2-6-pro-t2v", "fal-ai/kling-video/v2.6/pro/text-to-video"), default);

        Assert.True(result.Accepted);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("queue.fal.run", req.Uri.Host);
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("data:image/png;base64," + Convert.ToBase64String([1, 2, 3, 4]), body.RootElement.GetProperty("image_url").GetString());
    }

    [Fact]
    public async Task Arquivo_em_campo_que_nao_e_de_arquivo_ou_repetido_nunca_chega_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SubmitJson()));
        var provider = Provider(handler);
        var other = new AiInputAsset("prompt", "a.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        var one = new AiInputAsset("image_url", "a.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        foreach (var inputs in new[] { new[] { other }, new[] { one, one } })
        {
            var result = await provider.SubmitAsync(Request(null, inputs, "fal-ai-submit-kling-2-6-pro-t2v", "fal-ai/kling-video/v2.6/pro/text-to-video"), default);
            Assert.False(result.Accepted);
        }
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("video/mp4", 4)]
    [InlineData("image/svg+xml", 4)]
    [InlineData("image/png", 0)]
    [InlineData("image/png", 7 * 1024 * 1024)]
    public async Task Imagem_de_entrada_recusa_tipo_e_tamanho_fora_do_limite(string mediaType, long size)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SubmitJson()));
        var asset = new AiInputAsset("image_url", "a.bin", mediaType, size, () => new MemoryStream([1]));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "p" }, [asset],
            "fal-ai-submit-kling-2-6-pro-t2v", "fal-ai/kling-video/v2.6/pro/text-to-video"), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Imagem_de_entrada_com_tamanho_que_nao_confere_e_recusada()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SubmitJson()));
        var asset = new AiInputAsset("image_url", "a.png", "image/png", 10, () => new MemoryStream([1, 2, 3]));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "p" }, [asset],
            "fal-ai-submit-kling-2-6-pro-t2v", "fal-ai/kling-video/v2.6/pro/text-to-video"), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Download_de_imagem_grava_o_arquivo_sem_enviar_a_chave_ao_cdn()
    {
        var handler = ResultHandler("""{"images":[{"url":"https://v3.fal.media/files/a/img.png","width":512,"height":512,"content_type":"image/png"}],"seed":1,"has_nsfw_concepts":[false],"prompt":"x"}""", _ => Bytes(137, 80, 78, 71));
        var result = await Provider(handler).DownloadResultAsync(TaskId, Path.Combine(_paths.Root, "saida"), default);

        Assert.Equal("image/png", result.DeclaredMediaType);
        Assert.Equal(4, result.SizeBytes);
        Assert.Equal([137, 80, 78, 71], await File.ReadAllBytesAsync(result.LocalPath));
        Assert.EndsWith($"fal-{RequestId}.png", result.LocalPath);
        var cdn = handler.Requests.Single(r => r.Uri.Host == "v3.fal.media");
        Assert.Null(cdn.Header("Authorization"));
        Assert.Equal($"/fal-ai/flux/requests/{RequestId}", handler.Requests.Single(r => r.Uri.Host == "queue.fal.run" && !r.Uri.AbsolutePath.EndsWith("/status", StringComparison.Ordinal)).Uri.AbsolutePath);
    }

    [Fact]
    public async Task Download_de_video_usa_o_objeto_video()
    {
        var handler = ResultHandler("""{"video":{"url":"https://v3b.fal.media/files/b/output.mp4","content_type":"video/mp4","file_name":"output.mp4","file_size":3}}""", _ => Bytes(1, 2, 3));
        var result = await Provider(handler).DownloadResultAsync(VideoTaskId, Path.Combine(_paths.Root, "saida"), default);
        Assert.Equal("video/mp4", result.DeclaredMediaType);
        Assert.EndsWith(".mp4", result.LocalPath);
    }

    [Theory]
    [InlineData("""{"images":[{"url":"https://evil.example/r/img.png"}]}""")]
    [InlineData("""{"images":[{"url":"http://v3.fal.media/r/img.png"}]}""")]
    [InlineData("""{"video":{"url":"https://v3.fal.media.evil.example/r.mp4"}}""")]
    [InlineData("""{"video":{"url":"https://v3.fal.media:8443/r.mp4"}}""")]
    [InlineData("""{"video":{"url":"https://storage.googleapis.com/falserverless/r.mp4"}}""")]
    public async Task Download_de_host_fora_da_lista_fixa_e_recusado(string resultJson)
    {
        var handler = ResultHandler(resultJson, _ => Bytes(1));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync(TaskId, _paths.Root, default));
        Assert.Equal("host-not-allowed", ex.Code);
        Assert.DoesNotContain(handler.Requests, r => r.Uri.Host != "queue.fal.run");
    }

    [Theory]
    [InlineData("""{}""")]
    [InlineData("""{"images":[]}""")]
    [InlineData("""{"images":[{"width":1}]}""")]
    [InlineData("""{"video":"https://v3.fal.media/x.mp4"}""")]
    [InlineData("""{"outro":{"url":"https://v3.fal.media/x.png"}}""")]
    public async Task Download_com_resultado_inesperado_falha(string resultJson)
    {
        var provider = Provider(ResultHandler(resultJson, _ => Bytes(1)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync(TaskId, _paths.Root, default));
        Assert.Equal("unexpected-schema", ex.Code);
    }

    [Fact]
    public async Task Download_de_tarefa_que_falhou_ou_nao_terminou_e_recusado_sem_buscar_o_resultado()
    {
        var failed = new FakeHandler(_ => FakeHandler.Json(200, """{"status":"COMPLETED","error":"x","error_type":"bad_request"}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(failed).DownloadResultAsync(TaskId, _paths.Root, default));
        Assert.Equal("result-not-ready", ex.Code);
        Assert.Single(failed.Requests);
    }

    [Fact]
    public async Task Download_parcial_do_resultado_e_recusado_e_nao_deixa_arquivo()
    {
        var handler = ResultHandler("""{"video":{"url":"https://v3b.fal.media/files/b/output.mp4","content_type":"video/mp4"}}""",
            _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ShortContent([1, 2, 3], 100) });
        var dir = Path.Combine(_paths.Root, "saida");
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync(VideoTaskId, dir, default));
        Assert.Equal("partial-download", ex.Code);
        Assert.Empty(Directory.GetFiles(dir));
    }

    [Fact]
    public async Task Resultado_expirado_404_sobe_como_nao_encontrado()
    {
        var handler = new FakeHandler(r => r.Uri.AbsolutePath.EndsWith("/status", StringComparison.Ordinal)
            ? FakeHandler.Json(200, """{"status":"COMPLETED"}""")
            : FakeHandler.Json(404, """{"detail":"Request not found or expired"}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync(TaskId, _paths.Root, default));
        Assert.Equal("not-found", ex.Code);
    }

    // ---- conexão e segredos --------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(200, """{"prices":[{"endpoint_id":"fal-ai/flux/schnell","unit_price":0.003,"unit":"image","currency":"USD"}],"next_cursor":null,"has_more":false}""", ProviderConnectionStatus.Connected)]
    [InlineData(200, """{"foo":1}""", ProviderConnectionStatus.Unavailable)]
    [InlineData(200, "não é json", ProviderConnectionStatus.Unavailable)]
    [InlineData(401, """{"error":{"type":"authorization_error","message":"Authentication required"}}""", ProviderConnectionStatus.InvalidCredential)]
    [InlineData(403, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(429, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(500, "{}", ProviderConnectionStatus.Unavailable)]
    public async Task Teste_de_conexao_usa_a_consulta_de_precos_sem_expor_a_conta(int status, string body, ProviderConnectionStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, body));
        var connection = await Provider(handler).ValidateConnectionAsync(default);
        Assert.Equal(expected, connection.Status);
        Assert.Null(connection.AccountLabel);
        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, req.Method);
        Assert.Equal("api.fal.ai", req.Uri.Host);
        Assert.Equal("/v1/models/pricing", req.Uri.AbsolutePath);
        Assert.Equal("Key " + Key, req.Header("Authorization"));
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
    }

    [Fact]
    public async Task Saldo_vem_dos_creditos_da_conta_e_chave_sem_permissao_vira_nulo()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"username":"u","credits":{"current_balance":24.5,"currency":"USD"}}"""));
        Assert.Equal(new ProviderBalance(24.5m, "USD"), await Provider(handler).GetBalanceAsync(default));
        Assert.Equal("/v1/account/billing", handler.Requests[0].Uri.AbsolutePath);
        Assert.Null(await Provider(new FakeHandler(_ => FakeHandler.Json(403, """{"error":{"type":"forbidden","message":"x"}}"""))).GetBalanceAsync(default));
    }

    [Fact]
    public async Task A_chave_nunca_aparece_em_logs_nem_em_mensagens_de_erro()
    {
        var echo = $"{{\"detail\":\"chave {Key} invalida; Authorization: Key {Key}\",\"error_type\":\"bad_request\"}}";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(401, echo)));
        var submit = await provider.SubmitAsync(Request(), default);
        var connection = await provider.ValidateConnectionAsync(default);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync(TaskId, default));
        var cancel = await Assert.ThrowsAsync<CloudProviderException>(() => provider.CancelAsync(TaskId, default));
        var download = await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync(TaskId, _paths.Root, default));

        Assert.False(submit.Accepted);
        Assert.DoesNotContain(Key, ex.Message);
        Assert.DoesNotContain(Key, cancel.Message);
        Assert.DoesNotContain(Key, download.Message);
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
        Assert.DoesNotContain(_log.Messages, m => m.Contains(Key, StringComparison.Ordinal));
        Assert.DoesNotContain(_log.Messages, m => m.Contains("SEGREDO", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Falha_de_rede_com_a_chave_no_texto_da_excecao_nao_vaza()
    {
        var handler = new FakeHandler(_ => throw new HttpRequestException($"proxy recusou Authorization: Key {Key}"));
        var provider = Provider(handler);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.DoesNotContain(Key, ex.Message);
        Assert.DoesNotContain(_log.Messages, m => m.Contains(Key, StringComparison.Ordinal));
    }
}
