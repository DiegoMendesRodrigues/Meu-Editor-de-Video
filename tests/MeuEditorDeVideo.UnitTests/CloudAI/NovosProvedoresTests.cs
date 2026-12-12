// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>Adaptadores do Magnific e da HeyGen, com o catálogo-base real e HTTP simulado (nenhuma rede, nenhuma chave real).</summary>
public sealed class NovosProvedoresTests : IDisposable
{
    private const string Uuid = "0b1c2d3e-4f50-6789-abcd-ef0123456789";
    private readonly TempPaths _paths = new();
    private readonly List<IDisposable> _disposables = [];
    private readonly ICloudCatalogService _catalog;

    public NovosProvedoresTests() => _catalog = new CloudCatalogService(_paths);

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private T Own<T>(T provider) where T : IDisposable
    {
        _disposables.Add(provider);
        return provider;
    }

    private MagnificProvider Magnific(FakeHandler h, string? key = "mg-SEGREDO-1") => Own(new MagnificProvider(new FakeSecrets(key), _catalog, h));
    private HeyGenProvider HeyGen(FakeHandler h, string? key = "hg-SEGREDO-1") => Own(new HeyGenProvider(new FakeSecrets(key), _catalog, h));

    private static AiJobRequest Request(string provider, string endpoint, string model, string capability, Dictionary<string, string> parameters,
        IReadOnlyList<AiInputAsset>? inputs = null) => new()
    {
        JobId = Guid.Parse("11111111-2222-3333-4444-555555555555"),
        ProviderId = provider,
        EndpointId = endpoint,
        ProviderModelId = model,
        CapabilityId = capability,
        Parameters = parameters,
        Inputs = inputs ?? [],
    };

    [Fact]
    public void Catalogo_traz_os_dois_provedores_validos_sem_endpoint_validado_nem_preco_inventado()
    {
        foreach (var id in new[] { "magnific", "heygen" })
        {
            Assert.Contains(_catalog.Current.Providers, p => p.Id == id);
            var accesses = _catalog.Current.Accesses.Where(a => a.ProviderId == id).ToList();
            Assert.NotEmpty(accesses);
            Assert.All(accesses, a =>
            {
                Assert.Equal(CloudAvailability.UnderEvaluation, a.Availability);
                Assert.Null(a.PricingProfileId); // preço não confirmado na documentação: desconhecido, nunca inventado
            });
            Assert.All(_catalog.Current.Endpoints.Where(e => e.ProviderId == id), e => Assert.Null(e.ValidatedAt));
        }
        Assert.Empty(CloudCatalogValidator.Validate(_catalog.Current, DateTimeOffset.UtcNow));
    }

    // ---- Magnific ------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Magnific_upscaler_envia_imagem_em_base64_com_o_cabecalho_proprio_e_so_os_campos_conhecidos()
    {
        var png = new byte[] { 137, 80, 78, 71, 1, 2, 3 };
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{Uuid}}}","status":"CREATED","generated":[]}}"""));
        var asset = new AiInputAsset("image", "foto.png", "image/png", png.Length, () => new MemoryStream(png));
        var result = await Magnific(handler).SubmitAsync(Request("magnific", "magnific-upscaler-creative", "image-upscaler", "image-to-image",
            new() { ["scale_factor"] = "4x", ["creativity"] = "3" }, [asset]), default);

        Assert.True(result.Accepted);
        Assert.Equal("upscaler~" + Uuid, result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.magnific.com", req.Uri.Host);
        Assert.Equal("/v1/ai/image-upscaler", req.Uri.AbsolutePath);
        Assert.Equal("mg-SEGREDO-1", req.Header("x-magnific-api-key"));
        Assert.Null(req.Header("Authorization"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal(Convert.ToBase64String(png), body.RootElement.GetProperty("image").GetString());
        Assert.Equal("4x", body.RootElement.GetProperty("scale_factor").GetString());
        Assert.Equal(3, body.RootElement.GetProperty("creativity").GetInt32());
        Assert.False(body.RootElement.TryGetProperty("webhook_url", out _));
    }

    [Fact]
    public async Task Magnific_consulta_pelo_caminho_do_tipo_e_baixa_so_do_host_permitido_sem_a_chave()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "api.magnific.com"
            ? FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{Uuid}}}","status":"COMPLETED","generated":["https://ai-statics.freepik.com/x/out.png"]}}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([137, 80, 78, 71]) });
        var provider = Magnific(handler);
        var snapshot = await provider.GetJobAsync("mystic~" + Uuid, default);
        Assert.Equal(AiJobStatus.Completed, snapshot.Status);
        Assert.Equal("/v1/ai/mystic/" + Uuid, handler.Requests[0].Uri.AbsolutePath);

        var result = await provider.DownloadResultAsync("mystic~" + Uuid, Path.Combine(_paths.Root, "saida"), default);
        Assert.Equal("image/png", result.DeclaredMediaType);
        Assert.Null(handler.Requests.Single(r => r.Uri.Host == "ai-statics.freepik.com").Header("x-magnific-api-key"));
    }

    [Fact]
    public async Task Magnific_recusa_host_de_resultado_desconhecido_e_id_de_tarefa_malformado()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{Uuid}}}","status":"COMPLETED","generated":["https://exemplo.invalid/out.png"]}}"""));
        var provider = Magnific(handler);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync("mystic~" + Uuid, _paths.Root, default));
        Assert.Equal(CloudErrorCodes.HostNotAllowed, ex.Code);
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync("../../x", default));
    }

    [Theory]
    [InlineData(401, CloudErrorCodes.Unauthorized)]
    [InlineData(402, CloudErrorCodes.Billing)]
    public async Task Magnific_mapeia_recusas_definitivas_para_nao_aceito(int status, string code)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"message":"negado"}"""));
        var result = await Magnific(handler).SubmitAsync(Request("magnific", "magnific-mystic", "mystic", "text-to-image", new() { ["prompt"] = "farol" }), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
    }

    [Fact]
    public async Task Magnific_5xx_no_envio_e_ambiguo_e_sem_chave_nada_e_enviado()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(502, "{}"));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Magnific(handler).SubmitAsync(
            Request("magnific", "magnific-mystic", "mystic", "text-to-image", new() { ["prompt"] = "farol" }), default));
        Assert.True(ex.Ambiguous);

        var none = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var noKey = await Magnific(none, key: null).SubmitAsync(
            Request("magnific", "magnific-mystic", "mystic", "text-to-image", new() { ["prompt"] = "farol" }), default);
        Assert.False(noKey.Accepted);
        Assert.Equal(CloudErrorCodes.NoCredential, noKey.SafeErrorCode);
        Assert.Empty(none.Requests);
    }

    [Theory]
    [InlineData(200, ProviderConnectionStatus.Connected)]
    [InlineData(401, ProviderConnectionStatus.InvalidCredential)]
    public async Task Magnific_teste_de_conexao_usa_a_listagem_documentada_do_upscaler(int status, ProviderConnectionStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"data":[]}"""));
        var connection = await Magnific(handler).ValidateConnectionAsync(default);
        Assert.Equal(expected, connection.Status);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("/v1/ai/image-upscaler", req.Uri.AbsolutePath);
        Assert.Equal("mg-SEGREDO-1", req.Header("x-magnific-api-key"));
    }

    [Fact]
    public async Task Magnific_mystic_fluid_so_aceita_as_cinco_proporcoes_documentadas()
    {
        var ok = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{Uuid}}}","status":"CREATED","generated":[]}}"""));
        Assert.True((await Magnific(ok).SubmitAsync(Request("magnific", "magnific-mystic", "mystic", "text-to-image",
            new() { ["prompt"] = "farol", ["model"] = "fluid", ["aspect_ratio"] = "widescreen_16_9" }), default)).Accepted);

        var refused = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var result = await Magnific(refused).SubmitAsync(Request("magnific", "magnific-mystic", "mystic", "text-to-image",
            new() { ["prompt"] = "farol", ["model"] = "fluid", ["aspect_ratio"] = "horizontal_2_1" }), default);
        Assert.False(result.Accepted);
        Assert.Equal(CloudErrorCodes.InvalidParameters, result.SafeErrorCode);
        Assert.Empty(refused.Requests); // nada sai do aplicativo

        var other = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{Uuid}}}","status":"CREATED","generated":[]}}"""));
        Assert.True((await Magnific(other).SubmitAsync(Request("magnific", "magnific-mystic", "mystic", "text-to-image",
            new() { ["prompt"] = "farol", ["model"] = "realism", ["aspect_ratio"] = "horizontal_2_1" }), default)).Accepted);
    }

    [Fact]
    public async Task Magnific_tarefa_com_falha_e_resultado_vazio_nao_geram_download()
    {
        var failed = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{Uuid}}}","status":"FAILED","generated":[]}}"""));
        var snapshot = await Magnific(failed).GetJobAsync("mystic~" + Uuid, default);
        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Equal(CloudErrorCodes.GenerationFailed, snapshot.SafeErrorCode);

        var empty = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{Uuid}}}","status":"COMPLETED","generated":[]}}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Magnific(empty).DownloadResultAsync("mystic~" + Uuid, _paths.Root, default));
        Assert.Equal(CloudErrorCodes.UnexpectedSchema, ex.Code);
    }

    [Theory]
    [InlineData(403, CloudErrorCodes.Forbidden)]
    [InlineData(429, CloudErrorCodes.RateLimited)]
    public async Task Magnific_403_e_429_na_consulta_viram_o_codigo_proprio(int status, string code)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"message":"negado"}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Magnific(handler).GetJobAsync("mystic~" + Uuid, default));
        Assert.Equal(code, ex.Code);
    }

    private static byte[] PngHeader(int width, int height)
    {
        var b = new List<byte> { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, 0x49, 0x48, 0x44, 0x52 };
        foreach (var v in new[] { width, height }) b.AddRange([(byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v]);
        b.AddRange([8, 6, 0, 0, 0]);
        return [.. b];
    }

    private static byte[] JpegHeader(int width, int height) =>
        [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x04, 0, 0, 0xFF, 0xC0, 0x00, 0x11, 8, (byte)(height >> 8), (byte)height, (byte)(width >> 8), (byte)width, 3, 1, 0x22, 0, 2, 0x11, 1, 3, 0x11, 1];

    [Fact]
    public void Magnific_le_a_dimensao_de_png_e_jpeg_pelo_cabecalho()
    {
        Assert.True(MagnificProvider.TryReadSize(PngHeader(1920, 1080), out var w, out var h));
        Assert.Equal((1920, 1080), (w, h));
        Assert.True(MagnificProvider.TryReadSize(JpegHeader(4000, 3000), out w, out h));
        Assert.Equal((4000, 3000), (w, h));
        Assert.False(MagnificProvider.TryReadSize([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24], out _, out _));
    }

    [Theory]
    [InlineData(1000, 1000, "4x", true)]   // 16 milhões de pixels
    [InlineData(2000, 2000, "4x", false)]  // 64 milhões: acima do limite de 25,3
    [InlineData(3000, 3000, "2x", false)]  // 36 milhões
    [InlineData(3000, 2000, "2x", true)]   // 24 milhões
    public async Task Magnific_upscaler_recusa_antes_do_envio_o_resultado_acima_de_25_milhoes_de_pixels(int width, int height, string scale, bool accepted)
    {
        var png = PngHeader(width, height);
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{Uuid}}}","status":"CREATED","generated":[]}}"""));
        var asset = new AiInputAsset("image", "foto.png", "image/png", png.Length, () => new MemoryStream(png));
        var result = await Magnific(handler).SubmitAsync(Request("magnific", "magnific-upscaler-creative", "image-upscaler", "image-to-image",
            new() { ["scale_factor"] = scale }, [asset]), default);
        Assert.Equal(accepted, result.Accepted);
        if (!accepted)
        {
            Assert.Equal(CloudErrorCodes.InvalidParameters, result.SafeErrorCode);
            Assert.Empty(handler.Requests); // nada sai do aplicativo
        }
    }

    // ---- HeyGen --------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task HeyGen_cria_video_de_avatar_na_v3_com_corpo_exato_e_idempotencia()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"data":{"video_id":"vid_abc123","status":"waiting"}}"""));
        var result = await HeyGen(handler).SubmitAsync(Request("heygen", "heygen-avatar-video", "avatar", "avatar-generation",
            new() { ["avatar_id"] = "look_1", ["script"] = "Olá, mundo!", ["resolution"] = "1080p", ["aspect_ratio"] = "9:16" }), default);

        Assert.True(result.Accepted);
        Assert.Equal("vid_abc123", result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.heygen.com", req.Uri.Host);
        Assert.Equal("/v3/videos", req.Uri.AbsolutePath);
        Assert.Equal("hg-SEGREDO-1", req.Header("X-Api-Key"));
        Assert.Equal("11111111222233334444555555555555", req.Header("Idempotency-Key"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("avatar", body.RootElement.GetProperty("type").GetString());
        Assert.Equal("look_1", body.RootElement.GetProperty("avatar_id").GetString());
        Assert.Equal(["type", "avatar_id", "script", "resolution", "aspect_ratio"], body.RootElement.EnumerateObject().Select(p => p.Name));
    }

    [Fact]
    public async Task HeyGen_recusa_texto_de_mais_e_id_com_caracteres_perigosos_sem_chamar_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var provider = HeyGen(handler);
        var tooLong = await provider.SubmitAsync(Request("heygen", "heygen-avatar-video", "avatar", "avatar-generation",
            new() { ["avatar_id"] = "look_1", ["script"] = new string('a', 5001) }), default);
        var badId = await provider.SubmitAsync(Request("heygen", "heygen-avatar-video", "avatar", "avatar-generation",
            new() { ["avatar_id"] = "../x", ["script"] = "oi" }), default);
        Assert.False(tooLong.Accepted);
        Assert.False(badId.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("pending", AiJobStatus.Queued)]
    [InlineData("waiting", AiJobStatus.Queued)]
    [InlineData("processing", AiJobStatus.Running)]
    [InlineData("completed", AiJobStatus.Completed)]
    [InlineData("failed", AiJobStatus.Failed)]
    public async Task HeyGen_mapeia_os_estados_e_trata_desconhecido_como_em_andamento(string status, AiJobStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"data":{"id":"vid_abc123","status":"{{{status}}}"}}"""));
        Assert.Equal(expected, (await HeyGen(handler).GetJobAsync("vid_abc123", default)).Status);
        Assert.Equal("/v3/videos/vid_abc123", handler.Requests[0].Uri.AbsolutePath);
    }

    [Fact]
    public async Task HeyGen_falha_por_moderacao_vira_recusa_e_download_so_dos_hosts_da_documentacao()
    {
        var moderation = new FakeHandler(_ => FakeHandler.Json(200, """{"data":{"status":"failed","failure_code":"moderation_rejected","failure_message":"texto livre"}}"""));
        var snapshot = await HeyGen(moderation).GetJobAsync("vid_abc123", default);
        Assert.Equal(CloudErrorCodes.Refused, snapshot.SafeErrorCode);

        var handler = new FakeHandler(r => r.Uri.Host == "api.heygen.com"
            ? FakeHandler.Json(200, """{"data":{"status":"completed","video_url":"https://resource2.heygen.ai/videos/x/video.mp4"}}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([0, 0, 0, 24]) });
        var result = await HeyGen(handler).DownloadResultAsync("vid_abc123", Path.Combine(_paths.Root, "saida"), default);
        Assert.Equal("video/mp4", result.DeclaredMediaType);
        Assert.Null(handler.Requests.Single(r => r.Uri.Host == "resource2.heygen.ai").Header("X-Api-Key"));

        var other = new FakeHandler(_ => FakeHandler.Json(200, """{"data":{"status":"completed","video_url":"https://exemplo.invalid/v.mp4"}}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => HeyGen(other).DownloadResultAsync("vid_abc123", _paths.Root, default));
        Assert.Equal(CloudErrorCodes.HostNotAllowed, ex.Code);
    }

    [Theory]
    [InlineData("resource2.heygen.ai", true)]
    [InlineData("qualquer-outro.heygen.ai", true)]
    [InlineData("a.b.heygen.ai", true)]
    [InlineData("heygen.ai", false)]
    [InlineData("xheygen.ai", false)]
    [InlineData("heygen.ai.exemplo.invalid", false)]
    [InlineData("heygen.com", false)]
    public void HeyGen_libera_o_dominio_heygen_ai_e_so_os_subdominios(string host, bool expected) =>
        Assert.Equal(expected, CloudHttpClient.HostAllowed(HeyGenProvider.AllowedDownloadHosts, host));

    [Theory]
    [InlineData("""{"data":{"billing_type":"wallet","wallet":{"remaining_balance":12.5,"currency":"usd"}}}""", 12.5, "USD")]
    [InlineData("""{"data":{"billing_type":"wallet","wallet":{"remaining_balance":300,"currency":"credits"}}}""", 300, "credits")]
    [InlineData("""{"data":{"billing_type":"subscription","subscription":{"credits":{"premium_credits":{"remaining":40}}}}}""", 40, "credits")]
    public async Task HeyGen_saldo_da_carteira_ou_da_assinatura(string json, decimal amount, string unit)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, json));
        var balance = await HeyGen(handler).GetBalanceAsync(default);
        Assert.Equal(new ProviderBalance(amount, unit), balance);
        Assert.Equal("/v3/users/me", handler.Requests[0].Uri.AbsolutePath);
    }

    [Fact]
    public async Task HeyGen_conta_por_uso_nao_tem_saldo_e_chave_recusada_aparece_como_invalida()
    {
        var usage = new FakeHandler(_ => FakeHandler.Json(200, """{"data":{"billing_type":"usage_based","usage_based":{"spending_current_usd":1}}}"""));
        Assert.Null(await HeyGen(usage).GetBalanceAsync(default));
        var denied = new FakeHandler(_ => FakeHandler.Json(401, """{"error":{"code":"unauthorized","message":"x"}}"""));
        Assert.Equal(ProviderConnectionStatus.InvalidCredential, (await HeyGen(denied).ValidateConnectionAsync(default)).Status);
    }
    // ---- HeyGen: vozes da conta ---------------------------------------------------------------------------------------------

    [Fact]
    public async Task HeyGen_lista_as_vozes_da_conta_e_as_publicas_ativas_seguindo_o_cursor()
    {
        var handler = new FakeHandler(r =>
        {
            var query = r.Uri.Query;
            if (query.Contains("type=private"))
                return FakeHandler.Json(200, """{"data":[{"voice_id":"minha-1","name":"Minha voz","language":"pt","gender":"female","status":"ACTIVE"},{"voice_id":"minha-2","name":"Em treino","status":"PENDING"}],"has_more":false,"next_token":null}""");
            return query.Contains("token=pag%202")
                ? FakeHandler.Json(200, """{"data":[{"voice_id":"pub-2","name":"Carlos","locale":"es-MX","gender":"male","status":"ACTIVE"},{"voice_id":"minha-1","name":"Repetida","status":"ACTIVE"}],"has_more":false}""")
                : FakeHandler.Json(200, """{"data":[{"voice_id":"pub-1","name":"Ana","locale":"pt-BR","gender":"female","status":"ACTIVE"},{"voice_id":"../mau","name":"Id inválido","status":"ACTIVE"}],"has_more":true,"next_token":"pag 2"}""");
        });
        var provider = HeyGen(handler);
        Assert.True(provider.HasOptions("voice_id"));
        Assert.False(provider.HasOptions("script"));

        var options = await provider.GetOptionsAsync("voice_id", default);

        Assert.Equal(
            [("minha-1", "Minha voz (pt, female)", true), ("pub-1", "Ana (pt-BR, female)", false), ("pub-2", "Carlos (es-MX, male)", false)],
            options.Select(o => (o.Value, o.Label, o.IsOwn)));
        Assert.All(handler.Requests, r =>
        {
            Assert.Equal(HttpMethod.Get, r.Method);
            Assert.Equal("api.heygen.com", r.Uri.Host);
            Assert.Equal("/v3/models/audio/voices", r.Uri.AbsolutePath);
            Assert.Equal("hg-SEGREDO-1", r.Header("X-Api-Key"));
            Assert.Null(r.Body);
        });
        Assert.Contains("type=private&limit=100", handler.Requests[0].Uri.Query);
        Assert.Contains("type=public&limit=50", handler.Requests[1].Uri.Query);
        Assert.Equal(3, handler.Requests.Count);
    }

    [Fact]
    public async Task HeyGen_vozes_param_desconhecido_nao_chama_a_rede_e_chave_recusada_lanca_falha_de_chamada()
    {
        var none = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        Assert.Empty(await HeyGen(none).GetOptionsAsync("script", default));
        Assert.Empty(none.Requests);

        var denied = new FakeHandler(_ => FakeHandler.Json(401, """{"error":{"code":"unauthorized","message":"x"}}"""));
        await Assert.ThrowsAnyAsync<CloudCallFailedException>(() => HeyGen(denied).GetOptionsAsync("voice_id", default));
        var noKey = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        await Assert.ThrowsAnyAsync<CloudCallFailedException>(() => HeyGen(noKey, key: null).GetOptionsAsync("voice_id", default));
        Assert.Empty(noKey.Requests);
    }
    // ---- Magnific: efeitos sonoros, Kling 2.6 Pro e isolamento de áudio ------------------------------------------------------

    private const string TaskUuid = "0f6c2d9e-1a2b-4c3d-8e4f-5a6b7c8d9e0f";

    private static AiInputAsset Bytes(string parameter, string name, string type, int size = 4) =>
        new(parameter, name, type, size, () => new MemoryStream(new byte[size]));

    [Fact]
    public async Task Magnific_efeitos_sonoros_enviam_o_corpo_documentado_e_consultam_no_proprio_caminho()
    {
        var handler = new FakeHandler(r => r.Method == HttpMethod.Post
            ? FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{TaskUuid}}}","status":"CREATED","generated":[]}}""")
            : FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{TaskUuid}}}","status":"IN_PROGRESS","generated":[]}}"""));
        var provider = Magnific(handler);

        var result = await provider.SubmitAsync(Request("magnific", "magnific-sound-effects", "sound-effects", "sound-effects",
            new() { ["text"] = "trovão distante", ["duration_seconds"] = "6", ["loop"] = "true", ["prompt_influence"] = "0.5" }), default);

        Assert.True(result.Accepted);
        Assert.Equal("sfx~" + TaskUuid, result.ProviderTaskId);
        var post = handler.Requests[0];
        Assert.Equal("/v1/ai/sound-effects", post.Uri.AbsolutePath);
        Assert.Equal("mg-SEGREDO-1", post.Header("x-magnific-api-key"));
        using var body = JsonDocument.Parse(post.Body!);
        Assert.Equal("trovão distante", body.RootElement.GetProperty("text").GetString());
        Assert.Equal(6, body.RootElement.GetProperty("duration_seconds").GetDecimal());
        Assert.True(body.RootElement.GetProperty("loop").GetBoolean());

        var job = await provider.GetJobAsync(result.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Running, job.Status);
        Assert.Equal("/v1/ai/sound-effects/" + TaskUuid, handler.Requests[1].Uri.AbsolutePath);
    }

    [Fact]
    public async Task Magnific_kling_cria_em_kling_v2_6_pro_e_consulta_em_kling_v2_6_sem_o_pro()
    {
        var handler = new FakeHandler(r => r.Method == HttpMethod.Post
            ? FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{TaskUuid}}}","status":"CREATED","generated":[]}}""")
            : FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{TaskUuid}}}","status":"COMPLETED","generated":["https://ai-statics.freepik.com/x/out.mp4"]}}"""));
        var provider = Magnific(handler);

        var result = await provider.SubmitAsync(Request("magnific", "magnific-kling-2-6-pro", "kling-v2-6-pro", "image-to-video",
            new() { ["prompt"] = "ondas", ["duration"] = "5" }, [Bytes("image", "praia.png", "image/png")]), default);

        Assert.True(result.Accepted);
        Assert.Equal("/v1/ai/image-to-video/kling-v2-6-pro", handler.Requests[0].Uri.AbsolutePath);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal(JsonValueKind.String, body.RootElement.GetProperty("image").ValueKind); // base64 no corpo
        Assert.Equal("5", body.RootElement.GetProperty("duration").GetString());

        var job = await provider.GetJobAsync(result.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Completed, job.Status);
        Assert.Equal("/v1/ai/image-to-video/kling-v2-6/" + TaskUuid, handler.Requests[1].Uri.AbsolutePath);
    }

    [Fact]
    public async Task Magnific_isolamento_de_audio_envia_o_audio_em_base64_e_recusa_tipo_de_imagem()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"data":{"task_id":"{{{TaskUuid}}}","status":"CREATED","generated":[]}}"""));
        var provider = Magnific(handler);
        var parameters = new Dictionary<string, string> { ["description"] = "a voz da apresentadora" };

        var ok = await provider.SubmitAsync(Request("magnific", "magnific-audio-isolation", "audio-isolation", "audio-isolation", parameters, [Bytes("audio", "fala.mp3", "audio/mpeg")]), default);
        Assert.True(ok.Accepted);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal("a voz da apresentadora", body.RootElement.GetProperty("description").GetString());
        Assert.Equal(JsonValueKind.String, body.RootElement.GetProperty("audio").ValueKind);

        var refused = await provider.SubmitAsync(Request("magnific", "magnific-audio-isolation", "audio-isolation", "audio-isolation", parameters, [Bytes("audio", "foto.png", "image/png")]), default);
        Assert.False(refused.Accepted);
        Assert.Single(handler.Requests); // o tipo errado nem sai do computador
    }

    // ---- HeyGen: voz, sincronização labial, tradução e vídeo por modelo ------------------------------------------------------

    [Fact]
    public async Task HeyGen_voz_e_sincrona_e_o_resultado_vem_da_audio_url()
    {
        var handler = new FakeHandler(r => r.Uri.Host == "api.heygen.com"
            ? FakeHandler.Json(200, """{"data":{"audio_url":"https://files.heygen.ai/voz.mp3","duration":3.2}}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([.. "ID3"u8, 4, 0, 0, 0, 0, 0, 0, 1, 2, 3]) });
        var provider = HeyGen(handler);

        var result = await provider.SubmitAsync(Request("heygen", "heygen-tts", "heygen-voice-1", "text-to-speech",
            new() { ["voice_id"] = "voz_abc", ["text"] = "Olá, mundo.", ["model"] = "heygen-voice-1", ["speed"] = "1.1" }), default);

        Assert.True(result.Accepted);
        Assert.StartsWith("tts~", result.ProviderTaskId);
        var post = handler.Requests[0];
        Assert.Equal("/v3/models/audio/tts", post.Uri.AbsolutePath);
        using var body = JsonDocument.Parse(post.Body!);
        Assert.Equal("voz_abc", body.RootElement.GetProperty("voice_id").GetString());
        Assert.Equal(1.1m, body.RootElement.GetProperty("speed").GetDecimal());
        Assert.Equal(AiJobStatus.Completed, (await provider.GetJobAsync(result.ProviderTaskId!, default)).Status);

        var file = await provider.DownloadResultAsync(result.ProviderTaskId!, Path.Combine(_paths.Root, "saida-tts"), default);
        Assert.EndsWith(".mp3", file.LocalPath);
        Assert.True(File.Exists(file.LocalPath));
    }

    [Fact]
    public async Task HeyGen_sincronizacao_labial_envia_os_arquivos_para_a_conta_e_cria_com_asset_id()
    {
        var uploads = 0;
        var handler = new FakeHandler(r => r.Uri.AbsolutePath switch
        {
            "/v3/assets" => FakeHandler.Json(200, "{\"data\":{\"asset_id\":\"asset_" + ++uploads + "\",\"url\":\"https://files.heygen.ai/a\",\"mime_type\":\"video/mp4\",\"size_bytes\":4}}"),
            "/v3/lipsyncs" when r.Method == HttpMethod.Post => FakeHandler.Json(200, """{"data":{"lipsync_id":"lip_77"}}"""),
            _ => FakeHandler.Json(200, """{"data":{"id":"lip_77","status":"running"}}"""),
        });
        var provider = HeyGen(handler);

        var result = await provider.SubmitAsync(Request("heygen", "heygen-lipsync", "lipsync", "lip-sync", new() { ["mode"] = "precision" },
            [Bytes("video", "cena.mp4", "video/mp4"), Bytes("audio", "fala.mp3", "audio/mpeg")]), default);

        Assert.True(result.Accepted);
        Assert.Equal("ls~lip_77", result.ProviderTaskId);
        Assert.Equal(["/v3/assets", "/v3/assets", "/v3/lipsyncs"], handler.Requests.Select(r => r.Uri.AbsolutePath));
        using var body = JsonDocument.Parse(handler.Requests[2].Body!);
        Assert.Equal("asset_id", body.RootElement.GetProperty("video").GetProperty("type").GetString());
        Assert.Equal("asset_1", body.RootElement.GetProperty("video").GetProperty("asset_id").GetString());
        Assert.Equal("asset_2", body.RootElement.GetProperty("audio").GetProperty("asset_id").GetString());
        Assert.Equal("precision", body.RootElement.GetProperty("mode").GetString());

        var job = await provider.GetJobAsync(result.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Running, job.Status);
        Assert.Equal("/v3/lipsyncs/lip_77", handler.Requests[3].Uri.AbsolutePath);
    }

    [Fact]
    public async Task HeyGen_traducao_manda_um_idioma_em_output_languages_e_consulta_pelo_primeiro_id()
    {
        var handler = new FakeHandler(r => r.Uri.AbsolutePath switch
        {
            "/v3/assets" => FakeHandler.Json(200, """{"data":{"asset_id":"asset_9","url":"https://files.heygen.ai/a"}}"""),
            "/v3/video-translations" when r.Method == HttpMethod.Post => FakeHandler.Json(200, """{"data":{"video_translation_ids":["vt_1","vt_2"]}}"""),
            _ => FakeHandler.Json(200, """{"data":{"id":"vt_1","status":"pending"}}"""),
        });
        var provider = HeyGen(handler);

        var result = await provider.SubmitAsync(Request("heygen", "heygen-video-translation", "video-translation", "video-translation",
            new() { ["output_language"] = "Spanish (Spain)", ["translate_audio_only"] = "true" }, [Bytes("video", "aula.mp4", "video/mp4")]), default);

        Assert.True(result.Accepted);
        Assert.Equal("vt~vt_1", result.ProviderTaskId);
        using var body = JsonDocument.Parse(handler.Requests[1].Body!);
        Assert.Equal("Spanish (Spain)", Assert.Single(body.RootElement.GetProperty("output_languages").EnumerateArray()).GetString());
        Assert.True(body.RootElement.GetProperty("translate_audio_only").GetBoolean());
        Assert.False(body.RootElement.TryGetProperty("output_language", out _));
        Assert.Equal(AiJobStatus.Queued, (await provider.GetJobAsync(result.ProviderTaskId!, default)).Status);
        Assert.Equal("/v3/video-translations/vt_1", handler.Requests[2].Uri.AbsolutePath);
    }

    [Fact]
    public async Task HeyGen_video_por_modelo_manda_duracao_numerica_arquivos_em_base64_e_consulta_na_rota_propria()
    {
        var handler = new FakeHandler(r => r.Method == HttpMethod.Post
            ? FakeHandler.Json(202, """{"data":{"video_id":"vid_55","status":"pending"}}""")
            : FakeHandler.Json(200, """{"data":{"video_id":"vid_55","status":"cancelled"}}"""));
        var provider = HeyGen(handler);

        var result = await provider.SubmitAsync(Request("heygen", "heygen-video-1", "heygen-video-1", "image-to-video",
            new() { ["mode"] = "image_to_video", ["prompt"] = "a câmera se aproxima", ["duration"] = "8", ["resolution"] = "768p" },
            [Bytes("image", "capa.png", "image/png")]), default);

        Assert.True(result.Accepted);
        Assert.Equal("mv~vid_55", result.ProviderTaskId);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal("heygen-video-1", body.RootElement.GetProperty("model").GetString());
        Assert.Equal(8, body.RootElement.GetProperty("duration").GetInt32());
        Assert.Equal("base64", body.RootElement.GetProperty("image").GetProperty("type").GetString());
        var job = await provider.GetJobAsync(result.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Failed, job.Status);
        Assert.Equal("/v3/models/videos/vid_55", handler.Requests[1].Uri.AbsolutePath);
    }

    [Fact]
    public async Task HeyGen_referencias_sem_imagem_nem_video_sao_recusadas_antes_de_chamar_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(202, """{"data":{"video_id":"vid_1"}}"""));
        var result = await HeyGen(handler).SubmitAsync(Request("heygen", "heygen-video-1", "heygen-video-1", "image-to-video",
            new() { ["mode"] = "reference_to_video", ["prompt"] = "x" }, [Bytes("reference_audio", "voz.mp3", "audio/mpeg")]), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }
    [Fact]
    public async Task HeyGen_lista_os_avatares_da_conta_e_os_publicos_so_os_concluidos()
    {
        var handler = new FakeHandler(r => r.Uri.Query.Contains("ownership=private")
            ? FakeHandler.Json(200, """{"data":[{"id":"look_meu","name":"Meu avatar","avatar_type":"digital_twin","gender":"female","status":"completed"},{"id":"look_novo","name":"Processando","status":"processing"}],"has_more":false}""")
            : FakeHandler.Json(200, """{"data":[{"id":"look_pub","name":"Anna","avatar_type":"studio_avatar","gender":"female"},{"id":"look_meu","name":"Repetido"}],"has_more":false}"""));
        var provider = HeyGen(handler);
        Assert.True(provider.HasOptions("avatar_id"));

        var options = await provider.GetOptionsAsync("avatar_id", default);

        Assert.Equal([("look_meu", "Meu avatar (digital twin, female)", true), ("look_pub", "Anna (studio avatar, female)", false)], options.Select(o => (o.Value, o.Label, o.IsOwn)));
        Assert.All(handler.Requests, r => Assert.Equal("/v3/avatars/looks", r.Uri.AbsolutePath));
        Assert.Equal("hg-SEGREDO-1", handler.Requests[0].Header("X-Api-Key"));
    }

    [Fact]
    public void Magnific_aceita_os_dominios_da_propria_magnific_e_da_freepik_no_download()
    {
        Assert.Contains("*.magnific.com", MagnificProvider.AllowedDownloadHosts);
        Assert.Contains("*.freepik.com", MagnificProvider.AllowedDownloadHosts);
        Assert.DoesNotContain("exemplo.com", MagnificProvider.AllowedDownloadHosts);
    }
}
