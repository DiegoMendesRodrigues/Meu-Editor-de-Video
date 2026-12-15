// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>Adaptadores do BytePlus ModelArk (Seedance) e da Vidu (Q3), com o catálogo-base real e HTTP simulado (nenhuma rede, nenhuma chave real).</summary>
public sealed class BytePlusEViduProviderTests : IDisposable
{
    private const string Key = "bp-SEGREDO-1234567890";
    private readonly TempPaths _paths = new();
    private readonly List<IDisposable> _disposables = [];
    private readonly ICloudCatalogService _catalog;

    public BytePlusEViduProviderTests() => _catalog = new CloudCatalogService(_paths);

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private BytePlusProvider BytePlus(FakeHandler h, string? key = Key) => Own(new BytePlusProvider(new FakeSecrets(key), _catalog, h));
    private ViduProvider Vidu(FakeHandler h, string? key = Key) => Own(new ViduProvider(new FakeSecrets(key), _catalog, h));

    private T Own<T>(T p) where T : IDisposable
    {
        _disposables.Add(p);
        return p;
    }

    private static AiJobRequest Request(string provider, string endpoint, string model, string capability, Dictionary<string, string> parameters,
        IReadOnlyList<AiInputAsset>? inputs = null) => new()
    {
        JobId = Guid.NewGuid(), ProviderId = provider, EndpointId = endpoint, ProviderModelId = model, CapabilityId = capability,
        Parameters = parameters, Inputs = inputs ?? [],
    };

    private static AiInputAsset Png(string parameter, byte[]? bytes = null)
    {
        bytes ??= [137, 80, 78, 71, 1, 2, 3];
        return new AiInputAsset(parameter, parameter + ".png", "image/png", bytes.Length, () => new MemoryStream(bytes));
    }

    // ---- catálogo ------------------------------------------------------------------------------------------------------

    [Fact]
    public void Catalogo_traz_os_tres_provedores_com_modelos_ids_oficiais_e_ajuda_em_todos_os_campos()
    {
        var catalog = _catalog.Current;
        Assert.Empty(CloudCatalogValidator.Validate(catalog, DateTimeOffset.UtcNow));
        foreach (var id in new[] { "alibaba", "byteplus", "vidu" })
        {
            Assert.Contains(catalog.Providers, p => p.Id == id);
            var accesses = catalog.Accesses.Where(a => a.ProviderId == id).ToList();
            Assert.NotEmpty(accesses);
            Assert.All(accesses, a => Assert.Equal(CloudAvailability.UnderEvaluation, a.Availability));
            Assert.All(catalog.Endpoints.Where(e => e.ProviderId == id), e =>
            {
                Assert.Null(e.ValidatedAt);
                Assert.All(e.Parameters, p => Assert.False(string.IsNullOrWhiteSpace(p.Help), $"{e.Id}/{p.Name} sem ajuda"));
            });
        }
        var byteplus = catalog.Accesses.Where(a => a.ProviderId == "byteplus").Select(a => a.ProviderModelId).ToList();
        Assert.Contains("dreamina-seedance-2-0-260128", byteplus);
        Assert.Contains("dreamina-seedance-2-5-260628", byteplus);
        Assert.Contains("seedance-1-0-pro-250528", byteplus);
        var vidu = catalog.Accesses.Where(a => a.ProviderId == "vidu").Select(a => a.ProviderModelId).ToHashSet();
        Assert.Contains("viduq3-turbo", vidu);
        Assert.Contains("viduq3-pro", vidu);
        Assert.Equal(["/ent/v2/img2video", "/ent/v2/reference2image", "/ent/v2/reference2video", "/ent/v2/start-end2video", "/ent/v2/text2audio", "/ent/v2/text2video", "/ent/v2/timing2audio"],
            catalog.Endpoints.Where(e => e.ProviderId == "vidu").Select(e => e.Path).Distinct().Order());
    }

    // ---- BytePlus ------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task BytePlus_cria_tarefa_com_corpo_exato_papel_da_imagem_e_cabecalho_bearer()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"cgt-20261213-abcde"}"""));
        var result = await BytePlus(handler).SubmitAsync(Request("byteplus", "byteplus-create-seedance-2-0", "dreamina-seedance-2-0-260128", "image-to-video",
            new() { ["prompt"] = "Uma praia", ["resolution"] = "720p", ["ratio"] = "16:9", ["duration"] = "5", ["generate_audio"] = "true", ["watermark"] = "false", ["seed"] = "7" },
            [Png("first_frame")]), default);

        Assert.True(result.Accepted);
        Assert.Equal("cgt-20261213-abcde", result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("ark.ap-southeast.bytepluses.com", req.Uri.Host);
        Assert.Equal("/api/v3/contents/generations/tasks", req.Uri.AbsolutePath);
        Assert.Equal("Bearer " + Key, req.Header("Authorization"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("dreamina-seedance-2-0-260128", body.RootElement.GetProperty("model").GetString());
        Assert.Equal("720p", body.RootElement.GetProperty("resolution").GetString());
        Assert.Equal(5, body.RootElement.GetProperty("duration").GetInt32());
        Assert.True(body.RootElement.GetProperty("generate_audio").GetBoolean());
        var content = body.RootElement.GetProperty("content");
        Assert.Equal("text", content[0].GetProperty("type").GetString());
        Assert.Equal("Uma praia", content[0].GetProperty("text").GetString());
        Assert.Equal("image_url", content[1].GetProperty("type").GetString());
        Assert.Equal("first_frame", content[1].GetProperty("role").GetString());
        Assert.StartsWith("data:image/png;base64,", content[1].GetProperty("image_url").GetProperty("url").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task BytePlus_recusa_parametro_fora_do_modelo_e_id_perigoso_sem_chamar_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"x"}"""));
        var provider = BytePlus(handler);
        // 1080p não existe no Seedance 2.0 Fast
        var invalid = await provider.SubmitAsync(Request("byteplus", "byteplus-create-seedance-2-0-fast", "dreamina-seedance-2-0-fast-260128", "text-to-video",
            new() { ["prompt"] = "x", ["resolution"] = "1080p" }), default);
        Assert.False(invalid.Accepted);
        var badModel = await provider.SubmitAsync(Request("byteplus", "byteplus-create-seedance-2-0", "../../admin", "text-to-video", new() { ["prompt"] = "x" }), default);
        Assert.False(badModel.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(401, "unauthorized")]
    [InlineData(400, "bad-request")]
    public async Task BytePlus_erros_definitivos_viram_recusa_sem_expor_a_chave(int status, string code)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, $$$"""{"error":{"code":"AuthenticationError","message":"bad {{{Key}}}"}}"""));
        var result = await BytePlus(handler).SubmitAsync(Request("byteplus", "byteplus-create-seedance-2-0", "dreamina-seedance-2-0-260128", "text-to-video", new() { ["prompt"] = "x" }), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
        Assert.DoesNotContain(Key, result.ProviderMessage ?? "", StringComparison.Ordinal);
    }

    [Fact]
    public async Task BytePlus_429_sobe_com_retry_after_e_503_no_envio_e_ambiguo()
    {
        var limited = BytePlus(new FakeHandler(_ => FakeHandler.Json(429, "{}", TimeSpan.FromSeconds(9))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => limited.SubmitAsync(Request("byteplus", "byteplus-create-seedance-2-0", "dreamina-seedance-2-0-260128", "text-to-video", new() { ["prompt"] = "x" }), default));
        Assert.Equal("rate-limited", ex.Code);
        Assert.Equal(TimeSpan.FromSeconds(9), ex.RetryAfter);

        var down = BytePlus(new FakeHandler(_ => FakeHandler.Json(503, "{}")));
        var ambiguous = await Assert.ThrowsAsync<CloudProviderException>(() => down.SubmitAsync(Request("byteplus", "byteplus-create-seedance-2-0", "dreamina-seedance-2-0-260128", "text-to-video", new() { ["prompt"] = "x" }), default));
        Assert.True(ambiguous.Ambiguous);
    }

    [Theory]
    [InlineData("queued", AiJobStatus.Queued)]
    [InlineData("running", AiJobStatus.Running)]
    [InlineData("succeeded", AiJobStatus.Completed)]
    [InlineData("cancelled", AiJobStatus.Cancelled)]
    [InlineData("expired", AiJobStatus.Failed)]
    [InlineData("failed", AiJobStatus.Failed)]
    public async Task BytePlus_mapeia_os_estados_da_tarefa(string status, AiJobStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"id":"cgt-1","status":"{{{status}}}","error":{"code":"SensitiveContentDetected","message":"m"}}"""));
        var snapshot = await BytePlus(handler).GetJobAsync("cgt-1", default);
        Assert.Equal(expected, snapshot.Status);
        Assert.Equal("/api/v3/contents/generations/tasks/cgt-1", handler.Requests[0].Uri.AbsolutePath);
        if (status == "failed") Assert.Equal("generation-failed-SensitiveContentDetected", snapshot.SafeErrorCode);
    }

    [Fact]
    public async Task BytePlus_cancela_so_tarefa_na_fila_com_DELETE_e_running_continua()
    {
        var queued = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        Assert.True((await BytePlus(queued).CancelAsync("cgt-1", default)).Confirmed);
        Assert.Equal(HttpMethod.Delete, queued.Requests[0].Method);

        var running = new FakeHandler(_ => FakeHandler.Json(409, """{"error":{"code":"InvalidAction","message":"running"}}"""));
        Assert.False((await BytePlus(running).CancelAsync("cgt-1", default)).Confirmed);
    }

    [Fact]
    public async Task BytePlus_baixa_o_video_so_de_subdominio_bytepluses_sem_a_chave()
    {
        var video = new byte[] { 0, 0, 0, 24, 102, 116, 121, 112, 9 };
        var handler = new FakeHandler(r => r.Uri.Host == "ark.ap-southeast.bytepluses.com"
            ? FakeHandler.Json(200, """{"id":"cgt-1","status":"succeeded","content":{"video_url":"https://ark-content-generation-ap-southeast.tos-ap-southeast.bytepluses.com/x/v.mp4?sig=1"}}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(video) });
        var result = await BytePlus(handler).DownloadResultAsync("cgt-1", Path.Combine(_paths.Root, "saida"), default);
        Assert.Equal("video/mp4", result.DeclaredMediaType);
        Assert.Equal(video, await File.ReadAllBytesAsync(result.LocalPath));
        Assert.Null(handler.Requests[1].Header("Authorization"));

        var evil = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"cgt-1","status":"succeeded","content":{"video_url":"https://evil.example.com/v.mp4"}}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => BytePlus(evil).DownloadResultAsync("cgt-1", _paths.Root, default));
        Assert.Equal("host-not-allowed", ex.Code);
    }

    [Theory]
    [InlineData("ModelNotOpen", 404, "model-not-activated")]
    [InlineData("OperationDenied.ServiceNotOpen", 403, "model-not-activated")]
    [InlineData("AccountOverdueError", 403, "billing")]
    public async Task BytePlus_modelo_nao_ativado_e_conta_em_atraso_viram_codigos_claros_sem_o_id_da_conta(string code, int status, string expected)
    {
        var body = $$$"""{"error":{"code":"{{{code}}}","message":"Your account 2100000000 has not activated the model x. {{{Key}}}"}}""";
        var result = await BytePlus(new FakeHandler(_ => FakeHandler.Json(status, body))).SubmitAsync(
            Request("byteplus", "byteplus-create-seedance-2-0-fast", "dreamina-seedance-2-0-fast-260128", "text-to-video", new() { ["prompt"] = "x" }), default);
        Assert.False(result.Accepted);
        Assert.Equal(expected, result.SafeErrorCode);
        Assert.DoesNotContain("2100000000", result.ProviderMessage ?? "", StringComparison.Ordinal);
        Assert.DoesNotContain(Key, result.ProviderMessage ?? "", StringComparison.Ordinal);
    }

    [Fact]
    public async Task BytePlus_baixa_o_video_do_armazenamento_volces_observado_em_uso_real()
    {
        var video = new byte[] { 0, 0, 0, 24, 102, 116, 121, 112, 9 };
        var handler = new FakeHandler(r => r.Uri.Host == "ark.ap-southeast.bytepluses.com"
            ? FakeHandler.Json(200, """{"id":"cgt-1","status":"succeeded","content":{"video_url":"https://ark-content-generation-ap-southeast-1.tos-ap-southeast-1.volces.com/x/v.mp4?sig=1"}}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(video) });
        var result = await BytePlus(handler).DownloadResultAsync("cgt-1", Path.Combine(_paths.Root, "saida-volces"), default);
        Assert.Equal(video, await File.ReadAllBytesAsync(result.LocalPath));
        Assert.Null(handler.Requests[1].Header("Authorization"));
    }

    [Fact]
    public async Task BytePlus_conexao_ok_e_chave_recusada_aparece_como_invalida()
    {
        Assert.Equal(ProviderConnectionStatus.Connected, (await BytePlus(new FakeHandler(_ => FakeHandler.Json(200, """{"items":[]}"""))).ValidateConnectionAsync(default)).Status);
        Assert.Equal(ProviderConnectionStatus.InvalidCredential, (await BytePlus(new FakeHandler(_ => FakeHandler.Json(401, "{}"))).ValidateConnectionAsync(default)).Status);
        Assert.Equal(ProviderConnectionStatus.NotConfigured, (await BytePlus(new FakeHandler(_ => FakeHandler.Json(200, "{}")), key: null).ValidateConnectionAsync(default)).Status);
    }

    // ---- Vidu ----------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Vidu_texto_para_video_usa_o_cabecalho_Token_e_o_corpo_da_documentacao()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"task_id":"900100200300","state":"created","credits":12}"""));
        var result = await Vidu(handler).SubmitAsync(Request("vidu", "vidu-create-q3-turbo-t2v", "viduq3-turbo", "text-to-video",
            new() { ["prompt"] = "Um gato", ["duration"] = "5", ["aspect_ratio"] = "16:9", ["resolution"] = "720p", ["audio"] = "true" }), default);

        Assert.True(result.Accepted);
        Assert.Equal("900100200300", result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.vidu.com", req.Uri.Host);
        Assert.Equal("/ent/v2/text2video", req.Uri.AbsolutePath);
        Assert.Equal("Token " + Key, req.Header("Authorization"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("viduq3-turbo", body.RootElement.GetProperty("model").GetString());
        Assert.Equal(5, body.RootElement.GetProperty("duration").GetInt32());
        Assert.True(body.RootElement.GetProperty("audio").GetBoolean());
        Assert.False(body.RootElement.TryGetProperty("images", out _));
    }

    [Fact]
    public async Task Vidu_inicio_e_fim_enviam_as_duas_imagens_na_ordem_e_o_prompt_do_turbo_tem_limite()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"task_id":"1","state":"created"}"""));
        var a = new byte[] { 137, 80, 78, 71, 1 };
        var b = new byte[] { 137, 80, 78, 71, 2 };
        var result = await Vidu(handler).SubmitAsync(Request("vidu", "vidu-create-q3-pro-se", "viduq3-pro", "keyframes", new() { ["resolution"] = "1080p" },
            [Png("end_image", b), Png("start_image", a)]), default);
        Assert.True(result.Accepted);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        var images = body.RootElement.GetProperty("images");
        Assert.Equal(2, images.GetArrayLength());
        Assert.EndsWith(Convert.ToBase64String(a), images[0].GetString(), StringComparison.Ordinal); // ordem do catálogo: início, depois fim
        Assert.EndsWith(Convert.ToBase64String(b), images[1].GetString(), StringComparison.Ordinal);

        var tooLong = await Vidu(handler).SubmitAsync(Request("vidu", "vidu-create-q3-turbo-t2v", "viduq3-turbo", "text-to-video", new() { ["prompt"] = new string('x', 5001) }), default);
        Assert.False(tooLong.Accepted);
    }

    [Fact]
    public async Task Vidu_fora_de_pico_com_audio_ligado_e_recusado_sem_chamar_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"task_id":"1"}"""));
        var provider = Vidu(handler);
        var denied = await provider.SubmitAsync(Request("vidu", "vidu-create-q3-turbo-t2v", "viduq3-turbo", "text-to-video", new() { ["prompt"] = "x", ["off_peak"] = "true" }), default);
        Assert.False(denied.Accepted);
        Assert.Empty(handler.Requests);
        var allowed = await provider.SubmitAsync(Request("vidu", "vidu-create-q3-turbo-t2v", "viduq3-turbo", "text-to-video", new() { ["prompt"] = "x", ["off_peak"] = "true", ["audio"] = "false" }), default);
        Assert.True(allowed.Accepted);
    }

    [Theory]
    [InlineData("created", AiJobStatus.Queued)]
    [InlineData("queueing", AiJobStatus.Queued)]
    [InlineData("processing", AiJobStatus.Running)]
    [InlineData("success", AiJobStatus.Completed)]
    [InlineData("failed", AiJobStatus.Failed)]
    public async Task Vidu_mapeia_os_estados_e_consulta_pela_rota_creations(string state, AiJobStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"id":"77","state":"{{{state}}}","err_code":"AuditSubmitIllegal","credits":12,"creations":[]}"""));
        var snapshot = await Vidu(handler).GetJobAsync("77", default);
        Assert.Equal(expected, snapshot.Status);
        Assert.Equal("/ent/v2/tasks/77/creations", handler.Requests[0].Uri.AbsolutePath);
        if (state == "failed") Assert.Equal("generation-failed-AuditSubmitIllegal", snapshot.SafeErrorCode);
    }

    [Fact]
    public async Task Vidu_cancela_pela_rota_da_documentacao_e_tarefa_agendada_continua()
    {
        var ok = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        Assert.True((await Vidu(ok).CancelAsync("77", default)).Confirmed);
        Assert.Equal(HttpMethod.Post, ok.Requests[0].Method);
        Assert.Equal("/ent/v2/tasks/77/cancel", ok.Requests[0].Uri.AbsolutePath);
        Assert.Contains("\"id\":\"77\"", ok.Requests[0].Body, StringComparison.Ordinal);

        var scheduled = new FakeHandler(_ => FakeHandler.Json(400, """{"code":400,"reason":"BadRequest","message":"task state is scheduled, can not cancel"}"""));
        Assert.False((await Vidu(scheduled).CancelAsync("77", default)).Confirmed);
    }

    [Theory]
    [InlineData(401, "unauthorized")]
    [InlineData(402, "billing")]
    public async Task Vidu_erros_definitivos_viram_recusa(int status, string code)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"code":401,"reason":"Unauthorized","message":"bad token"}"""));
        var result = await Vidu(handler).SubmitAsync(Request("vidu", "vidu-create-q3-turbo-t2v", "viduq3-turbo", "text-to-video", new() { ["prompt"] = "x" }), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
        var limited = Vidu(new FakeHandler(_ => FakeHandler.Json(429, "{}", TimeSpan.FromSeconds(3))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => limited.SubmitAsync(Request("vidu", "vidu-create-q3-turbo-t2v", "viduq3-turbo", "text-to-video", new() { ["prompt"] = "x" }), default));
        Assert.Equal("rate-limited", ex.Code);
    }

    [Fact]
    public async Task Vidu_saldo_soma_os_creditos_e_formato_desconhecido_fica_sem_saldo()
    {
        var ok = Vidu(new FakeHandler(_ => FakeHandler.Json(200, """{"remaining_credits":[{"type":"metered","credit_remain":120},{"type":"test","credit_remain":30}]}""")));
        var balance = await ok.GetBalanceAsync(default);
        Assert.Equal(new ProviderBalance(150, ProviderBalance.Credits), balance);
        Assert.Null(await Vidu(new FakeHandler(_ => FakeHandler.Json(200, """{"outra":1}"""))).GetBalanceAsync(default));
        Assert.Null(await Vidu(new FakeHandler(_ => FakeHandler.Json(401, "{}"))).GetBalanceAsync(default));
        Assert.Equal(ProviderConnectionStatus.InvalidCredential, (await Vidu(new FakeHandler(_ => FakeHandler.Json(401, "{}"))).ValidateConnectionAsync(default)).Status);
    }

    [Fact]
    public async Task Vidu_baixa_o_video_so_de_subdominio_vidu_com_e_sem_a_chave()
    {
        var video = new byte[] { 0, 0, 0, 24, 102, 116, 121, 112, 7 };
        var handler = new FakeHandler(r => r.Uri.Host == "api.vidu.com"
            ? FakeHandler.Json(200, """{"id":"77","state":"success","creations":[{"id":"c","url":"https://files.vidu.com/a/v.mp4?x=1","cover_url":"https://files.vidu.com/a/c.jpg"}]}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(video) });
        var result = await Vidu(handler).DownloadResultAsync("77", Path.Combine(_paths.Root, "saida"), default);
        Assert.Equal(video, await File.ReadAllBytesAsync(result.LocalPath));
        Assert.Null(handler.Requests[1].Header("Authorization"));

        var evil = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"77","state":"success","creations":[{"url":"https://vidu.com.evil.io/v.mp4"}]}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Vidu(evil).DownloadResultAsync("77", _paths.Root, default));
        Assert.Equal("host-not-allowed", ex.Code);
    }

    [Theory]
    [InlineData("cdn.vidu.com", true)]
    [InlineData("vidu.com", false)]
    [InlineData("evilvidu.com", false)]
    public void Vidu_hosts_de_resultado(string host, bool expected) =>
        Assert.Equal(expected, CloudHttpClient.HostAllowed(ViduProvider.AllowedDownloadHosts, host));
}
