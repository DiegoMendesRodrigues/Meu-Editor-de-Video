// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>BytePlus ModelArk: imagem Seedream (6 modelos) e áudio Seed-Audio 1.5, com o catálogo-base real e HTTP simulado (sem rede nem chave real).</summary>
public sealed class BytePlusImagemEAudioTests : IDisposable
{
    private const string Key = "bp-SEGREDO-1234567890";
    private const string ApiHost = "ark.ap-southeast.bytepluses.com";
    private const string ImageUrl = "https://ark-content-generation-ap-southeast.tos-ap-southeast.bytepluses.com/x/img.png?sig=1";
    private const string AudioModel = "dola-seed-audio-1-5-261128";
    private const string Pro = "dola-seedream-5-0-pro-260628";
    private const string S55 = "dola-seedream-5-5-261028";
    private readonly TempPaths _paths = new();
    private readonly List<IDisposable> _disposables = [];
    private readonly ICloudCatalogService _catalog;

    public BytePlusImagemEAudioTests() => _catalog = new CloudCatalogService(_paths);

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private BytePlusProvider Provider(FakeHandler h, string? key = Key)
    {
        var p = new BytePlusProvider(new FakeSecrets(key), _catalog, h);
        _disposables.Add(p);
        return p;
    }

    private static AiJobRequest Req(string endpoint, string model, string capability, Dictionary<string, string> parameters, IReadOnlyList<AiInputAsset>? inputs = null) => new()
    {
        JobId = Guid.NewGuid(), ProviderId = "byteplus", EndpointId = endpoint, ProviderModelId = model, CapabilityId = capability,
        Parameters = parameters, Inputs = inputs ?? [],
    };

    private static AiInputAsset Png(string parameter, bool alpha = false)
    {
        // assinatura PNG + IHDR mínimo; o byte 25 é o tipo de cor (6 = RGBA, 2 = RGB)
        var bytes = new byte[40];
        new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }.CopyTo(bytes, 0);
        bytes[25] = (byte)(alpha ? 6 : 2);
        return new AiInputAsset(parameter, parameter + ".png", "image/png", bytes.Length, () => new MemoryStream(bytes));
    }

    private static byte[] Wav(double seconds)
    {
        const int rate = 8000;
        var data = (int)(seconds * rate);
        var b = new byte[44 + data];
        "RIFF"u8.CopyTo(b);
        BitConverter.GetBytes(36 + data).CopyTo(b, 4);
        "WAVEfmt "u8.CopyTo(b.AsSpan(8));
        BitConverter.GetBytes(16).CopyTo(b, 16);
        BitConverter.GetBytes((short)1).CopyTo(b, 20);
        BitConverter.GetBytes((short)1).CopyTo(b, 22);
        BitConverter.GetBytes(rate).CopyTo(b, 24);
        BitConverter.GetBytes(rate).CopyTo(b, 28); // byteRate (8 bits mono)
        BitConverter.GetBytes((short)1).CopyTo(b, 32);
        BitConverter.GetBytes((short)8).CopyTo(b, 34);
        "data"u8.CopyTo(b.AsSpan(36));
        BitConverter.GetBytes(data).CopyTo(b, 40);
        return b;
    }

    private static AiInputAsset WavAsset(string parameter, double seconds)
    {
        var bytes = Wav(seconds);
        return new AiInputAsset(parameter, parameter + ".wav", "audio/wav", bytes.Length, () => new MemoryStream(bytes));
    }

    private static AiInputAsset Huge(string parameter, string mediaType, long size) =>
        new(parameter, "grande", mediaType, size, () => throw new InvalidOperationException("não deveria ler"));

    private static string ImgOk(string url = ImageUrl) =>
        $$$"""{"created":1,"model":"m","data":[{"url":"{{{url}}}","size":"2048x2048"}],"usage":{"generated_images":1,"output_tokens":16384,"total_tokens":16384}}""";

    private static Dictionary<string, string> P(string prompt = "x") => new() { ["prompt"] = prompt };

    // ---- catálogo ------------------------------------------------------------------------------------------------------

    [Fact]
    public void Catalogo_traz_os_seis_modelos_de_imagem_e_o_audio_com_acesso_byteplus_e_valida()
    {
        var catalog = _catalog.Current;
        Assert.Empty(CloudCatalogValidator.Validate(catalog, DateTimeOffset.UtcNow));
        var expected = new Dictionary<string, string>
        {
            ["seedream-5-5"] = S55, ["seedream-5-0-pro"] = Pro, ["seedream-5-0-flash"] = "dola-seedream-5-0-flash-260915",
            ["seedream-5-0-lite"] = "seedream-5-0-260128", ["seedream-4-5"] = "seedream-4-5-251128", ["seedream-4-0"] = "seedream-4-0-250828",
            ["seed-audio-1-5"] = AudioModel,
        };
        foreach (var (model, providerModel) in expected)
        {
            Assert.Single(catalog.Models, m => m.Id == model); // reutiliza o modelo existente, sem duplicar
            var access = Assert.Single(catalog.Accesses, a => a.ModelId == model && a.ProviderId == "byteplus");
            Assert.Equal(providerModel, access.ProviderModelId);
            Assert.NotNull(access.PricingProfileId);
            foreach (var id in access.EndpointIds)
                Assert.All(catalog.Endpoints.Single(e => e.Id == id).Parameters, p => Assert.False(string.IsNullOrWhiteSpace(p.Help), $"{id}/{p.Name}"));
        }
        Assert.Equal(["byteplus-audio-generate", "byteplus-audio-reference", "byteplus-audio-separate"],
            catalog.Accesses.Single(a => a.Id == "byteplus-seed-audio-1-5").EndpointIds.Order());
        Assert.Equal(["/api/v3/contents/generations", "/api/v3/images/generations"],
            catalog.Endpoints.Where(e => e.ProviderId == "byteplus" && e.Execution == CloudExecutionPolicy.Synchronous).Select(e => e.Path).Distinct().Order());
    }

    // ---- imagem: corpo -------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("seedream-5-5", S55, "1.5K", "png", "auto", false)]
    [InlineData("seedream-5-0-pro", Pro, "1K", "jpeg", "opaque", false)]
    [InlineData("seedream-5-0-flash", "dola-seedream-5-0-flash-260915", "2K", "png", "opaque", false)]
    [InlineData("seedream-5-0-lite", "seedream-5-0-260128", "3K", "jpeg", null, true)]
    [InlineData("seedream-4-5", "seedream-4-5-251128", "4K", null, null, true)]
    [InlineData("seedream-4-0", "seedream-4-0-250828", "1K", null, null, true)]
    public async Task Imagem_monta_o_corpo_de_cada_modelo(string model, string apiModel, string size, string? format, string? background, bool sequential)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, ImgOk()));
        var parameters = new Dictionary<string, string> { ["prompt"] = "Uma praia", ["size"] = size };
        if (format is not null) parameters["output_format"] = format;
        if (background is not null) parameters["background"] = background;
        var result = await Provider(handler).SubmitAsync(Req($"byteplus-image-{model}", apiModel, "image-to-image", parameters, [Png("reference_images"), Png("reference_images")]), default);

        Assert.True(result.Accepted);
        Assert.StartsWith("img_", result.ProviderTaskId, StringComparison.Ordinal);
        var req = Assert.Single(handler.Requests);
        Assert.Equal(ApiHost, req.Uri.Host);
        Assert.Equal("/api/v3/images/generations", req.Uri.AbsolutePath);
        Assert.Equal("Bearer " + Key, req.Header("Authorization"));
        using var body = JsonDocument.Parse(req.Body!);
        var root = body.RootElement;
        Assert.Equal(apiModel, root.GetProperty("model").GetString());
        Assert.Equal(size, root.GetProperty("size").GetString());
        Assert.Equal("url", root.GetProperty("response_format").GetString());
        Assert.False(root.GetProperty("watermark").GetBoolean());
        Assert.Equal(format is not null, root.TryGetProperty("output_format", out _));
        Assert.Equal(background is not null, root.TryGetProperty("background", out _));
        Assert.Equal(sequential, root.TryGetProperty("sequential_image_generation", out var seq) && seq.GetString() == "disabled");
        var images = root.GetProperty("image");
        Assert.Equal(2, images.GetArrayLength());
        Assert.StartsWith("data:image/png;base64,", images[0].GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Imagem_com_uma_referencia_envia_texto_simples_e_sem_referencia_nao_envia_image()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, ImgOk()));
        var p = Provider(handler);
        await p.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "image-to-image", P(), [Png("reference_images")]), default);
        await p.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", new() { ["prompt"] = "x", ["watermark"] = "true" }), default);
        using var one = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal(JsonValueKind.String, one.RootElement.GetProperty("image").ValueKind);
        using var none = JsonDocument.Parse(handler.Requests[1].Body!);
        Assert.False(none.RootElement.TryGetProperty("image", out _));
        Assert.True(none.RootElement.GetProperty("watermark").GetBoolean());
    }

    [Theory]
    [InlineData("seedream-5-5", S55, "1000x500")] // 500.000 px: abaixo do mínimo (921.600)
    [InlineData("seedream-5-5", S55, "4000x4000")] // 16 mi px: acima de 8.294.400
    [InlineData("seedream-5-0-pro", Pro, "3000x2000")] // 6 mi px: acima de 4.624.220
    [InlineData("seedream-5-0-lite", "seedream-5-0-260128", "1024x1024")] // abaixo de 3.686.400
    [InlineData("seedream-4-0", "seedream-4-0-250828", "900x1000")]
    [InlineData("seedream-5-5", S55, "1000x20000")] // razão fora de 1/16..16
    [InlineData("seedream-5-5", S55, "2048")]
    public async Task Imagem_recusa_tamanho_exato_fora_da_faixa_sem_chamar_a_rede(string model, string apiModel, string exact)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, ImgOk()));
        var result = await Provider(handler).SubmitAsync(Req($"byteplus-image-{model}", apiModel, "text-to-image", new() { ["prompt"] = "x", ["exact_size"] = exact }), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Imagem_aceita_tamanho_exato_valido_no_lugar_do_nivel()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, ImgOk()));
        var result = await Provider(handler).SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", new() { ["prompt"] = "x", ["size"] = "1K", ["exact_size"] = "2560x1440" }), default);
        Assert.True(result.Accepted);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal("2560x1440", body.RootElement.GetProperty("size").GetString());
    }

    [Fact]
    public async Task Imagem_valida_fundo_transparente_formato_e_referencias()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, ImgOk()));
        var p = Provider(handler);
        // 5.5: transparente com JPEG falha; com PNG (padrão) vai
        Assert.False((await p.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", new() { ["prompt"] = "x", ["background"] = "transparent", ["output_format"] = "jpeg" }), default)).Accepted);
        Assert.True((await p.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", new() { ["prompt"] = "x", ["background"] = "transparent" }), default)).Accepted);
        // 5.0-pro: só com UMA referência PNG com alfa e formato PNG
        Dictionary<string, string> Transparent() => new() { ["prompt"] = "x", ["background"] = "transparent", ["output_format"] = "png" };
        Assert.False((await p.SubmitAsync(Req("byteplus-image-seedream-5-0-pro", Pro, "text-to-image", Transparent()), default)).Accepted);
        Assert.False((await p.SubmitAsync(Req("byteplus-image-seedream-5-0-pro", Pro, "image-to-image", Transparent(), [Png("reference_images", false)]), default)).Accepted);
        Assert.False((await p.SubmitAsync(Req("byteplus-image-seedream-5-0-pro", Pro, "image-to-image", Transparent(), [Png("reference_images", true), Png("reference_images", true)]), default)).Accepted);
        Assert.True((await p.SubmitAsync(Req("byteplus-image-seedream-5-0-pro", Pro, "image-to-image", Transparent(), [Png("reference_images", true)]), default)).Accepted);
        // 4.5 não tem formato nem fundo
        Assert.False((await p.SubmitAsync(Req("byteplus-image-seedream-4-5", "seedream-4-5-251128", "text-to-image", new() { ["prompt"] = "x", ["output_format"] = "png" }), default)).Accepted);
        // 11 referências no 5.5 (máximo 10) e arquivo de 31 MB (nem é lido)
        var eleven = Enumerable.Range(0, 11).Select(_ => Png("reference_images")).ToList();
        Assert.False((await p.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "image-to-image", P(), eleven), default)).Accepted);
        Assert.False((await p.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "image-to-image", P(), [Huge("reference_images", "image/png", 31L * 1024 * 1024)]), default)).Accepted);
        Assert.Equal(2, handler.Requests.Count); // só o 5.5 transparente em PNG e o 5.0-pro válido chegaram à rede
    }

    // ---- imagem: resposta, erros, download -----------------------------------------------------------------------------

    [Fact]
    public async Task Imagem_le_a_url_e_baixa_so_de_subdominio_bytepluses_sem_a_chave()
    {
        var png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 1, 2, 3, 4, 5, 6 };
        var handler = new FakeHandler(r => r.Uri.Host == ApiHost ? FakeHandler.Json(200, ImgOk()) : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(png) });
        var provider = Provider(handler);
        var submit = await provider.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", P()), default);
        var snapshot = await provider.GetJobAsync(submit.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Completed, snapshot.Status);
        var result = await provider.DownloadResultAsync(submit.ProviderTaskId!, Path.Combine(_paths.Root, "saida"), default);
        Assert.Equal("image/png", result.DeclaredMediaType);
        Assert.Equal(png, await File.ReadAllBytesAsync(result.LocalPath));
        Assert.Null(handler.Requests[1].Header("Authorization"));
        Assert.Equal(2, handler.Requests.Count);

        var bad = Provider(new FakeHandler(_ => FakeHandler.Json(200, ImgOk("https://evil.example.com/a.png"))));
        var s2 = await bad.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", P()), default);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => bad.DownloadResultAsync(s2.ProviderTaskId!, _paths.Root, default));
        Assert.Equal("host-not-allowed", ex.Code);
        var http = Provider(new FakeHandler(_ => FakeHandler.Json(200, ImgOk("http://ark.tos.bytepluses.com/a.png"))));
        var s3 = await http.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", P()), default);
        await Assert.ThrowsAsync<CloudProviderException>(() => http.DownloadResultAsync(s3.ProviderTaskId!, _paths.Root, default));
    }

    [Fact]
    public async Task Imagem_resposta_sem_url_ou_com_erro_de_moderacao_dentro_do_200()
    {
        var noUrl = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"data":[{"size":"1x1"}]}""")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => noUrl.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", P()), default));
        Assert.Equal("unexpected-schema", ex.Code);

        var moderated = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"data":[{"error":{"code":"OutputImageSensitiveContentDetected","message":"m"}}]}""")));
        var sub = await moderated.SubmitAsync(Req("byteplus-image-seedream-4-0", "seedream-4-0-250828", "text-to-image", P()), default);
        var snap = await moderated.GetJobAsync(sub.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Failed, snap.Status);
        Assert.Equal("refused-by-model", snap.SafeErrorCode);
    }

    [Theory]
    [InlineData(401, "unauthorized", "AuthenticationError")]
    [InlineData(400, "refused-by-model", "InputTextSensitiveContentDetected")]
    [InlineData(400, "bad-request", "InvalidParameter")]
    public async Task Imagem_erros_definitivos_viram_recusa_sem_expor_a_chave(int status, string code, string apiCode)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, $$$"""{"error":{"code":"{{{apiCode}}}","message":"falha {{{Key}}}"}}"""));
        var result = await Provider(handler).SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", P()), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
        Assert.DoesNotContain(Key, result.ProviderMessage ?? "", StringComparison.Ordinal);
    }

    [Fact]
    public async Task Imagem_429_sobe_com_retry_after_e_5xx_e_ambiguo()
    {
        var limited = Provider(new FakeHandler(_ => FakeHandler.Json(429, "{}", TimeSpan.FromSeconds(7))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => limited.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", P()), default));
        Assert.Equal("rate-limited", ex.Code);
        Assert.Equal(TimeSpan.FromSeconds(7), ex.RetryAfter);
        var down = Provider(new FakeHandler(_ => FakeHandler.Json(503, "{}")));
        var amb = await Assert.ThrowsAsync<CloudProviderException>(() => down.SubmitAsync(Req("byteplus-image-seedream-5-5", S55, "text-to-image", P()), default));
        Assert.True(amb.Ambiguous);
    }

    // ---- imagem: estimativa de preço -----------------------------------------------------------------------------------

    private CloudCostEstimate Estimate(string model, Dictionary<string, string> values)
    {
        var catalog = _catalog.Current;
        var access = catalog.Accesses.Single(a => a.ModelId == model && a.ProviderId == "byteplus");
        var endpoint = catalog.Endpoints.Single(e => e.Id == access.EndpointIds[0]);
        var metrics = catalog.PricingProfiles.Single(p => p.Id == access.PricingProfileId).Metrics;
        return CloudCostCalculator.EstimateFor(endpoint, metrics, values, DateTimeOffset.UtcNow);
    }

    [Theory]
    [InlineData("seedream-5-5", "1K", "0.020")]
    [InlineData("seedream-5-5", "2K", "0.035")]
    [InlineData("seedream-5-5", "2048x2048", "0.079")] // tamanho exato: faixa mais cara
    [InlineData("seedream-5-0-pro", "1K", "0.045")]
    [InlineData("seedream-5-0-pro", "2K", "0.09")]
    [InlineData("seedream-5-0-flash", "2K", "0.018")]
    [InlineData("seedream-5-0-lite", "3K", "0.035")]
    [InlineData("seedream-4-5", "4K", "0.04")]
    [InlineData("seedream-4-0", "1K", "0.03")]
    public void Estimativa_de_imagem_segue_a_faixa_de_pixels(string model, string size, string price)
    {
        var values = new Dictionary<string, string> { ["prompt"] = "x" };
        if (size.Contains('x')) values["exact_size"] = size; else values["size"] = size;
        Assert.Equal(decimal.Parse(price, System.Globalization.CultureInfo.InvariantCulture), Estimate(model, values).Expected);
    }

    [Fact]
    public void Estimativa_de_imagem_soma_as_imagens_de_entrada()
    {
        var refs = string.Join('\n', "a.png", "b.png", "c.png");
        Assert.Equal(0.035m + 3 * 0.008m, Estimate("seedream-5-5", new() { ["size"] = "2K", ["reference_images"] = refs }).Expected);
        Assert.Equal(0.09m + 2 * 0.003m, Estimate("seedream-5-0-pro", new() { ["size"] = "2K", ["reference_images"] = refs }).Expected); // a primeira é grátis
        Assert.Equal(0.018m, Estimate("seedream-5-0-flash", new() { ["reference_images"] = refs }).Expected);
    }

    // ---- áudio ---------------------------------------------------------------------------------------------------------

    private const string AudioOk = """{"id":"cg-1","model":"m","output_format":"wav","content":{"audios":[{"url":"https://ark-content-generation-ap-southeast.tos-ap-southeast.bytepluses.com/a/1.wav?s=1"}]},"usage":{"duration_ms":30000,"final_duration_ms":30000}}""";

    [Fact]
    public async Task Audio_texto_para_audio_monta_corpo_com_audio_config_e_custo_do_usage()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, AudioOk));
        var provider = Provider(handler);
        var result = await provider.SubmitAsync(Req("byteplus-audio-generate", AudioModel, "text-to-speech",
            new() { ["prompt"] = "Olá, mundo", ["output_format"] = "mp3", ["sample_rate"] = "24000", ["speech_rate"] = "10", ["loudness_rate"] = "-5", ["pitch_rate"] = "2", ["duracao_estimada"] = "30" }), default);
        Assert.True(result.Accepted);
        Assert.StartsWith("aud_", result.ProviderTaskId, StringComparison.Ordinal);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("/api/v3/contents/generations", req.Uri.AbsolutePath);
        using var body = JsonDocument.Parse(req.Body!);
        var root = body.RootElement;
        Assert.Equal(AudioModel, root.GetProperty("model").GetString());
        Assert.Equal("mp3", root.GetProperty("output_format").GetString());
        Assert.False(root.GetProperty("watermark").GetBoolean());
        Assert.Equal("Olá, mundo", root.GetProperty("content")[0].GetProperty("text").GetString());
        Assert.Equal(1, root.GetProperty("content").GetArrayLength());
        var config = root.GetProperty("audio_config");
        Assert.Equal(24000, config.GetProperty("sample_rate").GetInt32());
        Assert.Equal(10, config.GetProperty("speech_rate").GetInt32());
        Assert.Equal(-5, config.GetProperty("loudness_rate").GetInt32());
        Assert.Equal(2, config.GetProperty("pitch_rate").GetInt32());
        Assert.False(root.TryGetProperty("duracao_estimada", out _));
        // 30 s = 0,5 minuto a US$ 0,15
        var snapshot = await provider.GetJobAsync(result.ProviderTaskId!, default);
        Assert.Equal(0.075m, snapshot.ReportedCost);
    }

    [Theory]
    [InlineData("sample_rate", "44100", "ogg_opus")] // ogg_opus só aceita 48000
    [InlineData("speech_rate", "101", "wav")]
    [InlineData("speech_rate", "-51", "wav")]
    [InlineData("pitch_rate", "13", "wav")]
    [InlineData("loudness_rate", "200", "wav")]
    [InlineData("output_format", "pcm", "wav")]
    public async Task Audio_recusa_valores_fora_das_faixas_sem_chamar_a_rede(string name, string value, string format)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, AudioOk));
        var parameters = new Dictionary<string, string> { ["prompt"] = "x", ["output_format"] = format, [name] = value };
        var result = await Provider(handler).SubmitAsync(Req("byteplus-audio-generate", AudioModel, "text-to-speech", parameters), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Audio_referencia_envia_audios_base64_e_ids_de_voz_com_papel_reference_audio()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, AudioOk));
        var result = await Provider(handler).SubmitAsync(Req("byteplus-audio-reference", AudioModel, "text-to-speech",
            new() { ["prompt"] = "Fale assim", ["speaker_ids"] = "speaker://voz_1, voz2" }, [WavAsset("reference_audios", 5), WavAsset("reference_audios", 6)]), default);
        Assert.True(result.Accepted);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        var content = body.RootElement.GetProperty("content");
        Assert.Equal(5, content.GetArrayLength());
        Assert.Equal("text", content[0].GetProperty("type").GetString());
        Assert.StartsWith("data:audio/wav;base64,", content[1].GetProperty("audio_url").GetProperty("url").GetString(), StringComparison.Ordinal);
        Assert.Equal("reference_audio", content[2].GetProperty("role").GetString());
        Assert.Equal("speaker://voz_1", content[3].GetProperty("audio_url").GetProperty("url").GetString());
        Assert.Equal("speaker://voz2", content[4].GetProperty("audio_url").GetProperty("url").GetString());
    }

    [Fact]
    public async Task Audio_referencia_com_imagem_usa_reference_image_e_recusa_imagem_com_audio()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, AudioOk));
        var p = Provider(handler);
        var ok = await p.SubmitAsync(Req("byteplus-audio-reference", AudioModel, "sound-effects", P(), [Png("reference_image")]), default);
        Assert.True(ok.Accepted);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal("reference_image", body.RootElement.GetProperty("content")[1].GetProperty("role").GetString());
        var both = await p.SubmitAsync(Req("byteplus-audio-reference", AudioModel, "sound-effects", P(), [Png("reference_image"), WavAsset("reference_audios", 5)]), default);
        Assert.False(both.Accepted);
        var imageAndSpeaker = await p.SubmitAsync(Req("byteplus-audio-reference", AudioModel, "sound-effects", new() { ["prompt"] = "x", ["speaker_ids"] = "abc" }, [Png("reference_image")]), default);
        Assert.False(imageAndSpeaker.Accepted);
        var none = await p.SubmitAsync(Req("byteplus-audio-reference", AudioModel, "sound-effects", P()), default);
        Assert.False(none.Accepted);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Audio_referencia_recusa_limites_antes_de_enviar()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, AudioOk));
        var p = Provider(handler);
        Task<ProviderSubmitResult> Send(Dictionary<string, string> parameters, params AiInputAsset[] inputs) =>
            p.SubmitAsync(Req("byteplus-audio-reference", AudioModel, "text-to-speech", parameters, inputs), default);
        // curto demais (1 s) e longo demais (31 s)
        Assert.False((await Send(P(), WavAsset("reference_audios", 1))).Accepted);
        Assert.False((await Send(P(), WavAsset("reference_audios", 31))).Accepted);
        // 6 áudios + 1 id de voz (7 referências) e 7 áudios no campo (máximo 6)
        Assert.False((await Send(new() { ["prompt"] = "x", ["speaker_ids"] = "abc" }, [.. Enumerable.Range(0, 6).Select(_ => WavAsset("reference_audios", 5))])).Accepted);
        Assert.False((await Send(P(), [.. Enumerable.Range(0, 7).Select(_ => WavAsset("reference_audios", 5))])).Accepted);
        // 16 MB (nem é lido) e id de voz perigoso
        Assert.False((await Send(P(), Huge("reference_audios", "audio/wav", 16L * 1024 * 1024))).Accepted);
        Assert.False((await Send(new() { ["prompt"] = "x", ["speaker_ids"] = "../x" })).Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Audio_referencia_aceita_6_audios_de_30_segundos_no_limite_de_180()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, AudioOk));
        var p = Provider(handler);
        // 6 x 30 s = 180 s é o máximo alcançável com WAV (cada áudio até 30 s); acima disso só com MP3, conferido pelo provedor
        var six = await p.SubmitAsync(Req("byteplus-audio-reference", AudioModel, "text-to-speech", P(), [.. Enumerable.Range(0, 6).Select(_ => WavAsset("reference_audios", 30))]), default);
        Assert.True(six.Accepted);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Audio_separacao_envia_separate_audio_recusa_ajustes_e_limites()
    {
        var two = """{"output_format":"wav","content":{"audios":[{"url":"https://a.tos.bytepluses.com/1.wav","type":"speaker"},{"url":"https://a.tos.bytepluses.com/2.wav","type":"bgm"}]},"usage":{"duration_ms":120000}}""";
        var handler = new FakeHandler(r => r.Uri.Host == ApiHost ? FakeHandler.Json(200, two) : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(Wav(2)) });
        var provider = Provider(handler);
        var ok = await provider.SubmitAsync(Req("byteplus-audio-separate", AudioModel, "audio-isolation", P("voz e música"), [WavAsset("source_audio", 20)]), default);
        Assert.True(ok.Accepted);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.False(body.RootElement.TryGetProperty("audio_config", out _));
        Assert.Equal("separate_audio", body.RootElement.GetProperty("content")[1].GetProperty("role").GetString());

        // custo: 120 s de trilhas a US$ 0,05 por minuto
        Assert.Equal(0.10m, (await provider.GetJobAsync(ok.ProviderTaskId!, default)).ReportedCost);
        // as duas trilhas são baixadas: a primeira é o resultado, a segunda fica ao lado
        var dir = Path.Combine(_paths.Root, "trilhas");
        var result = await provider.DownloadResultAsync(ok.ProviderTaskId!, dir, default);
        Assert.Equal("audio/wav", result.DeclaredMediaType);
        Assert.Equal(2, Directory.GetFiles(dir).Length);
        var extra = Assert.Single(result.Extras!); // a segunda trilha vai em Extras, para o aplicativo importar todas
        Assert.True(File.Exists(extra.LocalPath));
        Assert.Null(handler.Requests[1].Header("Authorization"));

        // ajustes de voz não existem na separação; 1 s; arquivo de 91 MB; sem áudio; dois áudios
        var before = handler.Requests.Count;
        Task<ProviderSubmitResult> Send(Dictionary<string, string> parameters, params AiInputAsset[] inputs) =>
            provider.SubmitAsync(Req("byteplus-audio-separate", AudioModel, "audio-isolation", parameters, inputs), default);
        Assert.False((await Send(new() { ["prompt"] = "x", ["speech_rate"] = "1" }, WavAsset("source_audio", 20))).Accepted);
        Assert.False((await Send(new() { ["prompt"] = "x", ["sample_rate"] = "48000" }, WavAsset("source_audio", 20))).Accepted);
        Assert.False((await Send(P(), WavAsset("source_audio", 1))).Accepted);
        Assert.False((await Send(P(), Huge("source_audio", "audio/wav", 91L * 1024 * 1024))).Accepted);
        Assert.False((await Send(P())).Accepted);
        Assert.False((await Send(P(), WavAsset("source_audio", 20), WavAsset("source_audio", 20))).Accepted);
        Assert.Equal(before, handler.Requests.Count);
    }

    [Fact]
    public async Task Audio_erros_moderacao_e_download_de_host_nao_permitido()
    {
        var moderated = Provider(new FakeHandler(_ => FakeHandler.Json(400, """{"error":{"code":"InputTextSensitiveContentDetected","message":"x"}}""")));
        var r = await moderated.SubmitAsync(Req("byteplus-audio-generate", AudioModel, "text-to-speech", P()), default);
        Assert.Equal("refused-by-model", r.SafeErrorCode);
        var unauthorized = Provider(new FakeHandler(_ => FakeHandler.Json(401, $$$"""{"error":{"code":"AuthenticationError","message":"{{{Key}}}"}}""")));
        var u = await unauthorized.SubmitAsync(Req("byteplus-audio-generate", AudioModel, "text-to-speech", P()), default);
        Assert.Equal("unauthorized", u.SafeErrorCode);
        Assert.DoesNotContain(Key, u.ProviderMessage ?? "", StringComparison.Ordinal);
        var down = Provider(new FakeHandler(_ => FakeHandler.Json(502, "{}")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => down.SubmitAsync(Req("byteplus-audio-generate", AudioModel, "text-to-speech", P()), default));
        Assert.True(ex.Ambiguous);

        var evil = Provider(new FakeHandler(_ => FakeHandler.Json(200, AudioOk.Replace("ark-content-generation-ap-southeast.tos-ap-southeast.bytepluses.com", "evil.example.com", StringComparison.Ordinal))));
        var s = await evil.SubmitAsync(Req("byteplus-audio-generate", AudioModel, "text-to-speech", P()), default);
        var blocked = await Assert.ThrowsAsync<CloudProviderException>(() => evil.DownloadResultAsync(s.ProviderTaskId!, _paths.Root, default));
        Assert.Equal("host-not-allowed", blocked.Code);
    }

    [Fact]
    public void Estimativa_de_audio_usa_a_duracao_informada_e_considera_6_trilhas_na_separacao()
    {
        // texto para áudio: 120 s = 2 min a US$ 0,15
        Assert.Equal(0.30m, Estimate("seed-audio-1-5", new() { ["prompt"] = "x", ["duracao_estimada"] = "120" }).Expected);
        var catalog = _catalog.Current;
        var metrics = catalog.PricingProfiles.Single(p => p.Id == "byteplus-seed-audio-1-5").Metrics;
        var separate = catalog.Endpoints.Single(e => e.Id == "byteplus-audio-separate");
        // 60 s x 6 trilhas = 6 min a US$ 0,05
        Assert.Equal(0.30m, CloudCostCalculator.EstimateFor(separate, metrics, new Dictionary<string, string> { ["duracao_estimada"] = "60" }, DateTimeOffset.UtcNow).Expected);
        Assert.Equal(0.15m, Estimate("seed-audio-1-5", P()).Expected); // padrão: 60 s
    }

    [Fact]
    public void Wav_calcula_a_duracao_pelo_cabecalho()
    {
        Assert.Equal(5.0, BytePlusProvider.WavSeconds(Wav(5)));
        Assert.Null(BytePlusProvider.WavSeconds([1, 2, 3]));
    }
}
