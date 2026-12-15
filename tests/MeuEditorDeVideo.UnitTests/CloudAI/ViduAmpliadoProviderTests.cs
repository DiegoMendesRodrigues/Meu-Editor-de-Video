// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>Vidu ampliada: vídeo Q4/Q3/Q2/Q1/2.0, imagem (viduq2, viduq1) e áudio (audio1.0), com o catálogo-base real e HTTP simulado (nenhuma rede, nenhuma chave real).</summary>
public sealed class ViduAmpliadoProviderTests : IDisposable
{
    private const string Key = "vd-SEGREDO-1234567890";
    private readonly TempPaths _paths = new();
    private readonly List<IDisposable> _disposables = [];
    private readonly ICloudCatalogService _catalog;

    public ViduAmpliadoProviderTests() => _catalog = new CloudCatalogService(_paths);

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private ViduProvider Vidu(FakeHandler h)
    {
        var p = new ViduProvider(new FakeSecrets(Key), _catalog, h);
        _disposables.Add(p);
        return p;
    }

    private static FakeHandler Created() => new(_ => FakeHandler.Json(200, """{"task_id":"abc123","state":"created","credits":10}"""));

    private static AiJobRequest Req(string endpoint, string model, string capability, Dictionary<string, string> parameters, params AiInputAsset[] inputs) => new()
    {
        JobId = Guid.NewGuid(), ProviderId = "vidu", EndpointId = endpoint, ProviderModelId = model, CapabilityId = capability,
        Parameters = parameters, Inputs = inputs,
    };

    private static AiInputAsset Png(string parameter, byte tag = 1, int size = 8)
    {
        var bytes = new byte[size];
        bytes[0] = 137; bytes[1] = 80; bytes[2] = 78; bytes[3] = 71; bytes[4] = tag;
        return new AiInputAsset(parameter, parameter + ".png", "image/png", bytes.Length, () => new MemoryStream(bytes));
    }

    private static JsonDocument BodyOf(FakeHandler h) => JsonDocument.Parse(h.Requests[^1].Body!);

    // ---- catálogo ------------------------------------------------------------------------------------------------------

    [Fact]
    public void Catalogo_traz_os_modelos_novos_da_vidu_com_endpoints_validos_e_precos()
    {
        var catalog = _catalog.Current;
        Assert.Empty(CloudCatalogValidator.Validate(catalog, DateTimeOffset.UtcNow));
        var accesses = catalog.Accesses.Where(a => a.ProviderId == "vidu").ToList();
        foreach (var model in new[] { "viduq4-preview", "viduq3", "viduq3-turbo", "viduq3-mix", "viduq2", "viduq2-pro", "viduq2-turbo", "viduq2-pro-fast",
                     "viduq1", "viduq1-classic", "vidu2.0", "audio1.0" })
            Assert.Contains(accesses, a => a.ProviderModelId == model);
        Assert.Equal(accesses.Select(a => a.Id).Distinct().Count(), accesses.Count);
        Assert.All(accesses, a =>
        {
            Assert.Equal("vidu", catalog.Models.First(m => m.Id == a.ModelId).ManufacturerId);
            Assert.Equal(CloudAccessType.OfficialApi, a.AccessType);
            // O pro-fast de início e fim (Q3) já vinha sem preço: a tabela oficial só lista o pro-fast em imagem para vídeo.
            if (a.Id != "vidu-q3-pro-fast-se") Assert.True(a.PricingProfileId is not null, a.Id + " sem perfil de preço");
        });
        // Imagem e áudio têm capacidade própria (o aplicativo lista por capacidade).
        CloudEndpoint Ep(string id) => catalog.Endpoints.First(e => e.Id == id);
        Assert.Contains(Ep("vidu-create-image-q2-t2i").Capabilities, c => c.CapabilityId == CloudCapabilities.TextToImage);
        Assert.Contains(Ep("vidu-create-image-q1-ref").Capabilities, c => c.CapabilityId == CloudCapabilities.ImageToImage);
        Assert.Contains(Ep("vidu-create-audio-t2a").Capabilities, c => c.CapabilityId == CloudCapabilities.SoundEffects);
        Assert.Contains(Ep("vidu-create-audio-timing").Capabilities, c => c.CapabilityId == CloudCapabilities.SoundEffects);
        string[] antigos = ["vidu-create-q3-pro-t2v", "vidu-create-q3-turbo-t2v", "vidu-create-q3-pro-i2v", "vidu-create-q3-turbo-i2v", "vidu-create-q3-pro-se",
            "vidu-create-q3-turbo-se", "vidu-create-q3-pro-fast-i2v", "vidu-create-q3-pro-fast-se"];
        // Nenhum host, só caminhos relativos; documentação só em HTTPS.
        Assert.All(catalog.Endpoints.Where(e => e.ProviderId == "vidu"), e =>
        {
            Assert.StartsWith("/ent/v2/", e.Path, StringComparison.Ordinal);
            Assert.StartsWith("https://platform.vidu.com/docs/", e.DocumentationUrl!.AbsoluteUri, StringComparison.Ordinal);
            Assert.DoesNotContain(e.Parameters, p => p.Name == "callback_url");
            if (!antigos.Contains(e.Id)) Assert.DoesNotContain(e.Parameters, p => p.Name == "off_peak"); // só o preço normal nas famílias novas
        });
        // O catálogo antigo do Q3 continua intacto.
        Assert.Contains(accesses, a => a.Id == "vidu-q3-pro-t2v");
    }

    // ---- corpos das requisições por modelo/tarefa -------------------------------------------------------------------------

    [Fact]
    public async Task Q4_preview_imagem_para_video_envia_resolucao_4K_e_duracao_de_3_a_16()
    {
        var h = Created();
        var ok = await Vidu(h).SubmitAsync(Req("vidu-create-q4-i2v", "viduq4-preview", "image-to-video",
            new() { ["prompt"] = "Ondas", ["duration"] = "16", ["resolution"] = "4K", ["audio"] = "true" }, Png("image")), default);
        Assert.True(ok.Accepted);
        using var body = BodyOf(h);
        Assert.Equal("/ent/v2/img2video", h.Requests[0].Uri.AbsolutePath);
        Assert.Equal("viduq4-preview", body.RootElement.GetProperty("model").GetString());
        Assert.Equal("4K", body.RootElement.GetProperty("resolution").GetString());
        Assert.Equal(1, body.RootElement.GetProperty("images").GetArrayLength());
        var low = await Vidu(h).SubmitAsync(Req("vidu-create-q4-i2v", "viduq4-preview", "image-to-video", new() { ["duration"] = "2" }, Png("image")), default);
        Assert.False(low.Accepted);
        Assert.Single(h.Requests);
    }

    [Theory]
    [InlineData("vidu-create-q3-ref", "viduq3", 16)]
    [InlineData("vidu-create-q3-turbo-ref", "viduq3-turbo", 16)]
    [InlineData("vidu-create-q3-mix-ref", "viduq3-mix", 15)]
    public async Task Q3_por_referencia_envia_as_imagens_em_images_na_ordem_e_respeita_a_duracao(string endpoint, string model, int max)
    {
        var h = Created();
        var parameters = new Dictionary<string, string> { ["prompt"] = "Eles se abraçam", ["duration"] = "8", ["aspect_ratio"] = "auto", ["resolution"] = "1080p" };
        var result = await Vidu(h).SubmitAsync(Req(endpoint, model, "omni-reference", parameters, Png("images", 1), Png("images", 2), Png("images", 3)), default);
        Assert.True(result.Accepted);
        Assert.Equal("/ent/v2/reference2video", h.Requests[0].Uri.AbsolutePath);
        using var body = BodyOf(h);
        Assert.Equal(model, body.RootElement.GetProperty("model").GetString());
        Assert.Equal(3, body.RootElement.GetProperty("images").GetArrayLength());
        Assert.Equal("auto", body.RootElement.GetProperty("aspect_ratio").GetString());
        Assert.False(body.RootElement.TryGetProperty("subjects", out _));

        parameters["duration"] = (max + 1).ToString(CultureInfo.InvariantCulture);
        Assert.False((await Vidu(h).SubmitAsync(Req(endpoint, model, "omni-reference", parameters, Png("images")), default)).Accepted);
        parameters["duration"] = "5";
        var eight = Enumerable.Range(0, 8).Select(i => Png("images", (byte)i)).ToArray();
        Assert.False((await Vidu(h).SubmitAsync(Req(endpoint, model, "omni-reference", parameters, eight), default)).Accepted);
        Assert.Single(h.Requests); // as duas recusas saíram antes da rede
    }

    [Fact]
    public async Task Q3_mix_so_aceita_720p_e_1080p_e_q2_comum_so_tres_imagens()
    {
        var h = Created();
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-q3-mix-ref", "viduq3-mix", "omni-reference", new() { ["prompt"] = "x", ["resolution"] = "540p" }, Png("images")), default)).Accepted);
        var four = Enumerable.Range(0, 4).Select(i => Png("images", (byte)i)).ToArray();
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-q2-ref", "viduq2", "omni-reference", new() { ["prompt"] = "x" }, four), default)).Accepted);
        Assert.True((await Vidu(h).SubmitAsync(Req("vidu-create-q2-pro-ref", "viduq2-pro", "omni-reference", new() { ["prompt"] = "x" }, four), default)).Accepted);
        Assert.Single(h.Requests);
    }

    [Theory]
    [InlineData("vidu-create-q2-t2v", "viduq2", "text2video", "text-to-video")]
    [InlineData("vidu-create-q1-t2v", "viduq1", "text2video", "text-to-video")]
    public async Task Texto_para_video_q2_e_q1_usam_text2video(string endpoint, string model, string path, string capability)
    {
        var h = Created();
        var parameters = new Dictionary<string, string> { ["prompt"] = "Um cavalo", ["aspect_ratio"] = "9:16" };
        Assert.True((await Vidu(h).SubmitAsync(Req(endpoint, model, capability, parameters), default)).Accepted);
        using var body = BodyOf(h);
        Assert.Equal("/ent/v2/" + path, h.Requests[0].Uri.AbsolutePath);
        Assert.Equal(model, body.RootElement.GetProperty("model").GetString());
        Assert.Equal("9:16", body.RootElement.GetProperty("aspect_ratio").GetString());
    }

    [Theory]
    [InlineData("vidu-create-q2-pro-i2v", "viduq2-pro", "img2video", "1080p")]
    [InlineData("vidu-create-q2-turbo-i2v", "viduq2-turbo", "img2video", "540p")]
    [InlineData("vidu-create-q2-pro-fast-i2v", "viduq2-pro-fast", "img2video", "720p")]
    [InlineData("vidu-create-q1-classic-i2v", "viduq1-classic", "img2video", "1080p")]
    public async Task Imagem_para_video_q2_e_q1_enviam_a_imagem_e_a_resolucao(string endpoint, string model, string path, string resolution)
    {
        var h = Created();
        var parameters = new Dictionary<string, string> { ["prompt"] = "Ela sorri", ["resolution"] = resolution, ["audio"] = "false" };
        if (model == "viduq1-classic") parameters["movement_amplitude"] = "small";
        Assert.True((await Vidu(h).SubmitAsync(Req(endpoint, model, "image-to-video", parameters, Png("image")), default)).Accepted);
        using var body = BodyOf(h);
        Assert.Equal("/ent/v2/" + path, h.Requests[0].Uri.AbsolutePath);
        Assert.Equal(resolution, body.RootElement.GetProperty("resolution").GetString());
        Assert.False(body.RootElement.GetProperty("audio").GetBoolean());
        Assert.StartsWith("data:image/png;base64,", body.RootElement.GetProperty("images")[0].GetString(), StringComparison.Ordinal);
        // Pro Fast não tem 540p.
        if (model == "viduq2-pro-fast")
            Assert.False((await Vidu(h).SubmitAsync(Req(endpoint, model, "image-to-video", new() { ["resolution"] = "540p" }, Png("image")), default)).Accepted);
    }

    [Fact]
    public async Task Inicio_e_fim_do_q2_e_do_q1_enviam_as_duas_imagens_e_q1_tem_so_5_segundos()
    {
        var h = Created();
        Assert.True((await Vidu(h).SubmitAsync(Req("vidu-create-q2-pro-se", "viduq2-pro", "keyframes", new() { ["duration"] = "10" }, Png("end_image", 2), Png("start_image", 1)), default)).Accepted);
        using (var body = BodyOf(h)) Assert.Equal(2, body.RootElement.GetProperty("images").GetArrayLength());
        Assert.True((await Vidu(h).SubmitAsync(Req("vidu-create-q1-classic-se", "viduq1-classic", "keyframes", new(), Png("start_image"), Png("end_image")), default)).Accepted);
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-q1-se", "viduq1", "keyframes", new() { ["duration"] = "8" }, Png("start_image"), Png("end_image")), default)).Accepted);
        Assert.Equal(2, h.Requests.Count);
    }

    [Fact]
    public async Task Vidu_2_0_aceita_4_s_em_qualquer_resolucao_e_8_s_so_em_720p()
    {
        var h = Created();
        Assert.True((await Vidu(h).SubmitAsync(Req("vidu-create-v2-i2v", "vidu2.0", "image-to-video", new() { ["duration"] = "4", ["resolution"] = "1080p" }, Png("image")), default)).Accepted);
        using (var body = BodyOf(h)) Assert.Equal("vidu2.0", body.RootElement.GetProperty("model").GetString());
        Assert.True((await Vidu(h).SubmitAsync(Req("vidu-create-v2-i2v", "vidu2.0", "image-to-video", new() { ["duration"] = "8", ["resolution"] = "720p" }, Png("image")), default)).Accepted);
        var denied = await Vidu(h).SubmitAsync(Req("vidu-create-v2-i2v", "vidu2.0", "image-to-video", new() { ["duration"] = "8", ["resolution"] = "1080p" }, Png("image")), default);
        Assert.False(denied.Accepted);
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-v2-se", "vidu2.0", "keyframes", new() { ["duration"] = "8" }, Png("start_image"), Png("end_image")), default)).Accepted); // 8 s com a resolução padrão (360p)
        Assert.Equal(2, h.Requests.Count);
    }

    [Fact]
    public async Task Imagem_viduq2_texto_vai_sem_images_e_referencia_envia_de_1_a_7()
    {
        var h = Created();
        var parameters = new Dictionary<string, string> { ["prompt"] = "Um farol", ["aspect_ratio"] = "21:9", ["resolution"] = "4K", ["seed"] = "5" };
        Assert.True((await Vidu(h).SubmitAsync(Req("vidu-create-image-q2-t2i", "viduq2", "text-to-image", parameters), default)).Accepted);
        using (var body = BodyOf(h))
        {
            Assert.Equal("/ent/v2/reference2image", h.Requests[0].Uri.AbsolutePath);
            Assert.False(body.RootElement.TryGetProperty("images", out _));
            Assert.Equal("4K", body.RootElement.GetProperty("resolution").GetString());
            Assert.Equal(5, body.RootElement.GetProperty("seed").GetInt32());
        }
        // Referência sem nenhuma imagem é recusada antes de enviar (o viduq1 exige 1 a 7).
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-image-q1-ref", "viduq1", "image-to-image", new() { ["prompt"] = "x" }), default)).Accepted);
        var seven = Enumerable.Range(0, 7).Select(i => Png("images", (byte)i)).ToArray();
        Assert.True((await Vidu(h).SubmitAsync(Req("vidu-create-image-q1-ref", "viduq1", "image-to-image", new() { ["prompt"] = "x", ["aspect_ratio"] = "4:3" }, seven), default)).Accepted);
        using (var body = BodyOf(h)) Assert.Equal(7, body.RootElement.GetProperty("images").GetArrayLength());
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-image-q1-ref", "viduq1", "image-to-image", new() { ["prompt"] = "x", ["aspect_ratio"] = "21:9" }, Png("images")), default)).Accepted);
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-image-q2-ref", "viduq2", "image-to-image", new() { ["prompt"] = new string('x', 2001) }, Png("images")), default)).Accepted);
        Assert.Equal(2, h.Requests.Count);
    }

    [Fact]
    public async Task Audio_texto_para_audio_envia_duracao_numerica_e_recusa_fora_de_2_a_10()
    {
        var h = Created();
        Assert.True((await Vidu(h).SubmitAsync(Req("vidu-create-audio-t2a", "audio1.0", "sound-effects", new() { ["prompt"] = "Chuva fina", ["duration"] = "6.5" }), default)).Accepted);
        using (var body = BodyOf(h))
        {
            Assert.Equal("/ent/v2/text2audio", h.Requests[0].Uri.AbsolutePath);
            Assert.Equal("audio1.0", body.RootElement.GetProperty("model").GetString());
            Assert.Equal(6.5m, body.RootElement.GetProperty("duration").GetDecimal());
        }
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-audio-t2a", "audio1.0", "sound-effects", new() { ["prompt"] = "x", ["duration"] = "11" }), default)).Accepted);
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-audio-t2a", "audio1.0", "sound-effects", new() { ["prompt"] = new string('x', 1501) }), default)).Accepted);
        Assert.Single(h.Requests);
    }

    [Fact]
    public async Task Audio_com_tempo_envia_a_lista_de_efeitos_e_confere_os_tempos_antes_de_enviar()
    {
        var h = Created();
        const string events = """[{"from":0,"to":3,"prompt":"Pássaros"},{"from":2.5,"to":6,"prompt":"Trem ao longe"}]""";
        Assert.True((await Vidu(h).SubmitAsync(Req("vidu-create-audio-timing", "audio1.0", "sound-effects", new() { ["timing_prompts"] = events, ["duration"] = "8" }), default)).Accepted);
        using (var body = BodyOf(h))
        {
            Assert.Equal("/ent/v2/timing2audio", h.Requests[0].Uri.AbsolutePath);
            var list = body.RootElement.GetProperty("timing_prompts");
            Assert.Equal(2, list.GetArrayLength());
            Assert.Equal(2.5m, list[1].GetProperty("from").GetDecimal());
            Assert.Equal("Pássaros", list[0].GetProperty("prompt").GetString());
        }
        foreach (var bad in new[] { "não é json", """[{"from":0,"to":9,"prompt":"x"}]""", """[{"from":3,"to":3,"prompt":"x"}]""", """[{"from":0,"to":1}]""", "[]", "{}" })
            Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-audio-timing", "audio1.0", "sound-effects", new() { ["timing_prompts"] = bad, ["duration"] = "8" }), default)).Accepted);
        Assert.Single(h.Requests);
    }

    // ---- limites, erros e segurança ---------------------------------------------------------------------------------------

    [Fact]
    public async Task Imagens_que_passam_de_20_MB_no_corpo_ou_de_tipo_invalido_sao_recusadas_sem_rede()
    {
        var h = Created();
        var big = Enumerable.Range(0, 3).Select(i => Png("images", (byte)i, 9 * 1024 * 1024)).ToArray();
        var result = await Vidu(h).SubmitAsync(Req("vidu-create-q3-ref", "viduq3", "omni-reference", new() { ["prompt"] = "x" }, big), default);
        Assert.False(result.Accepted);
        Assert.Equal("request-too-large", result.SafeErrorCode);
        var gif = new AiInputAsset("images", "a.gif", "image/gif", 4, () => new MemoryStream([1, 2, 3, 4]));
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-q3-ref", "viduq3", "omni-reference", new() { ["prompt"] = "x" }, gif), default)).Accepted);
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-q3-ref", "viduq3", "omni-reference", new() { ["prompt"] = "x" }, Png("images", 1, 11 * 1024 * 1024)), default)).Accepted);
        Assert.Empty(h.Requests);
    }

    [Fact]
    public async Task Modelo_fora_do_padrao_e_endpoint_de_outro_servico_sao_recusados()
    {
        var h = Created();
        Assert.False((await Vidu(h).SubmitAsync(Req("vidu-create-audio-t2a", "../audio1.0", "sound-effects", new() { ["prompt"] = "x" }), default)).Accepted);
        Assert.False((await Vidu(h).SubmitAsync(Req("endpoint-inexistente", "audio1.0", "sound-effects", new() { ["prompt"] = "x" }), default)).Accepted);
        Assert.Empty(h.Requests);
    }

    [Fact]
    public void Primeiro_e_ultimo_quadro_exigem_outro_arquivo_e_nao_servem_ao_cartao_animar()
    {
        var catalog = _catalog.Current;
        var se = catalog.Endpoints.Single(e => e.Id == "vidu-create-q2-pro-se");
        var i2v = catalog.Endpoints.Single(e => e.Id == "vidu-create-q2-pro-i2v");
        Assert.True(MeuEditorDeVideo.Presentation.ViewModels.AI.AnimarImagemViewModel.NeedsOtherFile(se, "start_image"));
        Assert.False(MeuEditorDeVideo.Presentation.ViewModels.AI.AnimarImagemViewModel.NeedsOtherFile(i2v, "image"));
    }

    [Fact]
    public async Task Recusa_local_do_vidu_2_0_explica_o_motivo_ao_usuario()
    {
        var h = Created();
        var result = await Vidu(h).SubmitAsync(Req("vidu-create-v2-i2v", "vidu2.0", "image-to-video", new() { ["duration"] = "8", ["resolution"] = "1080p" }, Png("image")), default);
        Assert.False(result.Accepted);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
        Assert.Contains("8 segundos só em 720p", result.ProviderMessage ?? "", StringComparison.Ordinal);
        Assert.Empty(h.Requests);
    }

    [Fact]
    public async Task Recusa_4xx_sem_mensagem_mostra_o_reason_do_corpo()
    {
        var h = new FakeHandler(_ => FakeHandler.Json(400, """{"code":400,"reason":"BadRequest"}"""));
        var result = await Vidu(h).SubmitAsync(Req("vidu-create-q2-t2v", "viduq2", "text-to-video", new() { ["prompt"] = "x" }), default);
        Assert.False(result.Accepted);
        Assert.Contains("BadRequest", result.ProviderMessage ?? "", StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("AuditSubmitIllegal", "refused-by-model")]
    [InlineData("TaskPromptPolicyViolation", "refused-by-model")]
    [InlineData("CreationPolicyViolation", "refused-by-model")]
    [InlineData("CreditInsufficient", "billing")]
    public async Task Moderacao_e_saldo_no_envio_viram_codigos_seguros_sem_vazar_a_chave(string reason, string code)
    {
        var h = new FakeHandler(_ => FakeHandler.Json(400, $$"""{"code":400,"reason":"{{reason}}","message":"detalhe com {{Key}} e conteúdo do usuário"}"""));
        var result = await Vidu(h).SubmitAsync(Req("vidu-create-q2-t2v", "viduq2", "text-to-video", new() { ["prompt"] = "x" }), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
        Assert.DoesNotContain(Key, result.ProviderMessage ?? "", StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(401, "unauthorized")]
    [InlineData(402, "billing")]
    public async Task Erros_de_conta_nas_novas_familias_viram_recusa(int status, string code)
    {
        var h = new FakeHandler(_ => FakeHandler.Json(status, """{"code":1,"reason":"Outro","message":"x"}"""));
        foreach (var (endpoint, model, cap) in new[] { ("vidu-create-image-q2-t2i", "viduq2", "text-to-image"), ("vidu-create-audio-t2a", "audio1.0", "sound-effects") })
        {
            var result = await Vidu(h).SubmitAsync(Req(endpoint, model, cap, new() { ["prompt"] = "x" }), default);
            Assert.False(result.Accepted);
            Assert.Equal(code, result.SafeErrorCode);
        }
    }

    [Theory]
    [InlineData(429, "rate-limited")]
    [InlineData(503, "server-error")]
    public async Task Limite_de_taxa_e_erro_do_servidor_viram_excecao_para_tentar_de_novo(int status, string code)
    {
        var h = new FakeHandler(_ => FakeHandler.Json(status, "{}"));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Vidu(h).SubmitAsync(Req("vidu-create-q3-ref", "viduq3", "omni-reference", new() { ["prompt"] = "x" }, Png("images")), default));
        Assert.Equal(code, ex.Code);
    }

    // ---- resultado: imagem e áudio ----------------------------------------------------------------------------------------

    [Fact]
    public async Task Baixa_imagem_e_audio_deduzindo_o_tipo_pelos_primeiros_bytes_quando_a_url_nao_tem_extensao()
    {
        var png = new byte[] { 137, 80, 78, 71, 13, 10, 26, 10, 0, 0, 0, 0 };
        var wav = "RIFF"u8.ToArray().Concat(new byte[] { 0, 0, 0, 0 }).Concat("WAVEfmt "u8.ToArray()).ToArray();
        foreach (var (url, bytes, mediaType, extension) in new[]
                 {
                     ("https://files.vidu.com/a/imagem", png, "image/png", ".png"),
                     ("https://files.vidu.com/a/som", wav, "audio/wav", ".wav"),
                     ("https://files.vidu.com/a/som.mp3", new byte[] { 0xFF, 0xFB, 1, 2 }, "audio/mpeg", ".mp3"),
                 })
        {
            var h = new FakeHandler(r => r.Uri.Host == "api.vidu.com"
                ? FakeHandler.Json(200, $$"""{"id":"9","state":"success","creations":[{"id":"c","url":"{{url}}"}]}""")
                : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) });
            var result = await Vidu(h).DownloadResultAsync("9", Path.Combine(_paths.Root, "saida-" + extension.TrimStart('.')), default);
            Assert.Equal(mediaType, result.DeclaredMediaType);
            Assert.EndsWith(extension, result.LocalPath, StringComparison.Ordinal);
            Assert.Equal(bytes, await File.ReadAllBytesAsync(result.LocalPath));
            Assert.Null(h.Requests[1].Header("Authorization"));
        }
    }

    // ---- preço -------------------------------------------------------------------------------------------------------------

    private CloudCostEstimate Cost(string accessId, Dictionary<string, string> values)
    {
        var catalog = _catalog.Current;
        var access = catalog.Accesses.First(a => a.Id == accessId);
        var endpoint = catalog.Endpoints.First(e => e.Id == access.EndpointIds[0]);
        var metrics = catalog.PricingProfiles.First(p => p.Id == access.PricingProfileId).Metrics;
        return CloudCostCalculator.EstimateFor(endpoint, metrics, values, DateTimeOffset.UtcNow);
    }

    [Theory]
    [InlineData("vidu-q4-i2v", "2K", "5", null, 0.8)]        // 32 créditos/s x 5 s
    [InlineData("vidu-q4-i2v", "540p", "10", null, 0.45)]    // 9 x 10
    [InlineData("vidu-q3-turbo-ref", "720p", "8", null, 0.4)] // 10 x 8
    [InlineData("vidu-q3-mix-ref", "1080p", "3", null, 0.435)] // 29 x 3
    [InlineData("vidu-q2-turbo-i2v", "720p", "5", "false", 0.24)] // 8 no 1º s + 4 x 10
    [InlineData("vidu-q2-turbo-i2v", "720p", "5", "true", 0.315)] // + 15 do áudio direto
    [InlineData("vidu-q2-pro-i2v", "1080p", "1", "false", 0.275)] // só o 1º segundo (55)
    [InlineData("vidu-q2-pro-i2v", "540p", "10", "false", 0.29)]  // 13 + 9 x 5 (equivalente ao 8 + 10 + 8 x 5 da documentação)
    [InlineData("vidu-q2-t2v", "540p", "10", null, 0.14)]     // 10 + 9 x 2
    [InlineData("vidu-q2-pro-fast-se", "1080p", "6", null, 0.18)] // 16 + 5 x 4
    [InlineData("vidu-q2-pro-ref", "720p", "10", "true", 0.45)] // 30 + 9 x 5 + 15
    [InlineData("vidu-q1", "1080p", "5", null, 0.4)]          // 80 créditos por vídeo de 5 s
    public void Preco_de_video_por_segundo_resolucao_primeiro_segundo_e_audio(string profileAccess, string resolution, string seconds, string? audio, double usd)
    {
        var access = _catalog.Current.Accesses.First(a => a.PricingProfileId == profileAccess);
        var values = new Dictionary<string, string> { ["resolution"] = resolution, ["duration"] = seconds };
        if (audio is not null) values["audio"] = audio;
        var estimate = Cost(access.Id, values);
        Assert.Equal((decimal)usd, estimate.Expected!.Value, 4);
        Assert.True(estimate.Maximum > estimate.Expected);
    }

    [Theory]
    [InlineData("4", "360p", 0.1)]
    [InlineData("4", "720p", 0.2)]
    [InlineData("8", "720p", 0.5)]
    [InlineData("3", "1080p", 0.5)]
    public void Preco_do_vidu_2_0_usa_a_faixa_de_duracao(string seconds, string resolution, double usd) =>
        Assert.Equal((decimal)usd, Cost("vidu-v2-i2v", new() { ["duration"] = seconds, ["resolution"] = resolution }).Expected!.Value, 4);

    [Theory]
    [InlineData("vidu-audio-t2a", "3", 0.05)]
    [InlineData("vidu-audio-t2a", "5", 0.05)]
    [InlineData("vidu-audio-t2a", "7", 0.1)]
    [InlineData("vidu-audio-timing", "10", 0.1)]
    public void Preco_do_audio_usa_as_faixas_de_5_e_10_segundos(string access, string seconds, double usd) =>
        Assert.Equal((decimal)usd, Cost(access, new() { ["duration"] = seconds }).Expected!.Value, 4);

    [Theory]
    [InlineData("vidu-image-q2-t2i", "1080p", 0.03)]
    [InlineData("vidu-image-q2-t2i", "4K", 0.05)]
    [InlineData("vidu-image-q2-ref", "2K", 0.08)]   // na dúvida entre 1-3 e 4-7 imagens, a faixa mais cara
    [InlineData("vidu-image-q1-ref", "1080p", 0.1)]
    public void Preco_de_imagem_por_resolucao(string access, string resolution, double usd) =>
        Assert.Equal((decimal)usd, Cost(access, new() { ["resolution"] = resolution }).Expected!.Value, 4);
}
