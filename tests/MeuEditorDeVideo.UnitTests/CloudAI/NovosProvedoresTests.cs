// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>Adaptadores do Magnific, da Higgsfield e da HeyGen, com o catálogo-base real e HTTP simulado (nenhuma rede, nenhuma chave real).</summary>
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
    private HiggsfieldProvider Higgsfield(FakeHandler h, string? key = "hfid-123:hfsecret-456") => Own(new HiggsfieldProvider(new FakeSecrets(key), _catalog, h));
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
    public void Catalogo_traz_os_tres_provedores_validos_sem_endpoint_validado_nem_preco_inventado()
    {
        foreach (var id in new[] { "magnific", "higgsfield", "heygen" })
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

    // ---- Higgsfield ----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Higgsfield_envia_ao_caminho_do_modelo_com_chave_id_segredo_idempotencia_e_batch_numerico()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"status":"queued","request_id":"{{{Uuid}}}","status_url":"https://api.higgsfield.ai/requests/{{{Uuid}}}/status"}"""));
        var result = await Higgsfield(handler).SubmitAsync(Request("higgsfield", "higgsfield-soul-2-text-to-image", "higgsfield-ai/soul/v2/standard", "text-to-image",
            new() { ["prompt"] = "farol", ["batch_size"] = "4", ["enhance_prompt"] = "true", ["seed"] = "7" }), default);

        Assert.True(result.Accepted);
        Assert.Equal(Uuid, result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.higgsfield.ai", req.Uri.Host);
        Assert.Equal("/higgsfield-ai/soul/v2/standard", req.Uri.AbsolutePath);
        Assert.Equal("", req.Uri.Query); // sem hf_webhook
        Assert.Equal("Key hfid-123:hfsecret-456", req.Header("Authorization"));
        Assert.Equal("11111111222233334444555555555555", req.Header("Idempotency-Key"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal(4, body.RootElement.GetProperty("batch_size").GetInt32());
        Assert.True(body.RootElement.GetProperty("enhance_prompt").GetBoolean());
        Assert.Equal(7, body.RootElement.GetProperty("seed").GetInt32());
    }

    [Fact]
    public async Task Higgsfield_chave_sem_o_formato_id_segredo_e_recusada_antes_de_sair()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var result = await Higgsfield(handler, "so-um-token").SubmitAsync(Request("higgsfield", "higgsfield-soul-2-text-to-image", "higgsfield-ai/soul/v2/standard",
            "text-to-image", new() { ["prompt"] = "farol" }), default);
        Assert.False(result.Accepted);
        Assert.Equal(CloudErrorCodes.Unauthorized, result.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("queued", AiJobStatus.Queued)]
    [InlineData("in_progress", AiJobStatus.Running)]
    [InlineData("completed", AiJobStatus.Completed)]
    [InlineData("canceled", AiJobStatus.Cancelled)]
    [InlineData("failed", AiJobStatus.Failed)]
    [InlineData("nsfw", AiJobStatus.Failed)]
    public async Task Higgsfield_mapeia_os_estados_da_consulta(string status, AiJobStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"status":"{{{status}}}","request_id":"{{{Uuid}}}"}"""));
        var snapshot = await Higgsfield(handler).GetJobAsync(Uuid, default);
        Assert.Equal(expected, snapshot.Status);
        Assert.Equal("/requests/" + Uuid + "/status", handler.Requests[0].Uri.AbsolutePath);
        if (status == "nsfw") Assert.Equal(CloudErrorCodes.Refused, snapshot.SafeErrorCode);
    }

    [Theory]
    [InlineData(202, true)]
    [InlineData(400, false)]
    public async Task Higgsfield_cancelamento_so_vale_com_202(int status, bool confirmed)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, "{}"));
        var result = await Higgsfield(handler).CancelAsync(Uuid, default);
        Assert.Equal(confirmed, result.Confirmed);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/requests/" + Uuid + "/cancel", handler.Requests[0].Uri.AbsolutePath);
    }

    [Fact]
    public async Task Higgsfield_403_e_saldo_insuficiente_e_o_download_fica_recusado_ate_conhecer_o_host_de_resultado()
    {
        var billing = new FakeHandler(_ => FakeHandler.Json(403, """{"detail":"insufficient balance"}"""));
        var rejected = await Higgsfield(billing).SubmitAsync(Request("higgsfield", "higgsfield-soul-2-text-to-image", "higgsfield-ai/soul/v2/standard",
            "text-to-image", new() { ["prompt"] = "farol" }), default);
        Assert.Equal(CloudErrorCodes.Billing, rejected.SafeErrorCode);

        // A documentação não informa o host das URLs de resultado: a lista permitida está vazia (falha segura).
        var done = new FakeHandler(_ => FakeHandler.Json(200, """{"status":"completed","images":[{"url":"https://cdn.exemplo.invalid/a.png"}]}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Higgsfield(done).DownloadResultAsync(Uuid, _paths.Root, default));
        Assert.Equal(CloudErrorCodes.HostNotAllowed, ex.Code);
    }

    [Fact]
    public async Task Higgsfield_recusa_arquivo_de_entrada_e_validacao_de_conexao_usa_leitura_autenticada()
    {
        var asset = new AiInputAsset("image", "a.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        var none = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var result = await Higgsfield(none).SubmitAsync(Request("higgsfield", "higgsfield-soul-2-text-to-image", "higgsfield-ai/soul/v2/standard", "text-to-image",
            new() { ["prompt"] = "farol" }, [asset]), default);
        Assert.False(result.Accepted);
        Assert.Empty(none.Requests);

        var ok = new FakeHandler(_ => FakeHandler.Json(200, "[]"));
        var conn = await Higgsfield(ok).ValidateConnectionAsync(default);
        Assert.Equal(ProviderConnectionStatus.Connected, conn.Status);
        Assert.Equal("/v1/text2image/soul-styles/v2", ok.Requests[0].Uri.AbsolutePath);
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
}
