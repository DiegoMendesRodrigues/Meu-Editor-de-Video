// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>
/// Listas de imagens e vídeo/áudio de referência nos adaptadores, com o catálogo-base REAL (o mesmo que o aplicativo embute):
/// o que cada provedor recebe, em que formato, e o que nunca chega à rede.
/// </summary>
public sealed class ArquivosDeReferenciaTests : IDisposable
{
    private const string Key = "ref-test-SEGREDO-123456";
    private readonly TempPaths _paths = new();
    private readonly ListLogger _log = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private CloudCatalogService Catalog()
    {
        var catalog = new CloudCatalogService(_paths);
        _disposables.Add(catalog);
        return catalog;
    }

    private static AiInputAsset Image(string parameter, string name = "a.png") =>
        new(parameter, name, "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));

    private static AiInputAsset Video(string parameter, string name = "clipe.mp4") =>
        new(parameter, name, "video/mp4", 5, () => new MemoryStream([1, 2, 3, 4, 5]));

    private static AiInputAsset Audio(string parameter, string name = "voz.mp3") =>
        new(parameter, name, "audio/mpeg", 3, () => new MemoryStream([1, 2, 3]));

    private static AiJobRequest Request(string provider, string endpoint, string model, IReadOnlyList<AiInputAsset> inputs,
        Dictionary<string, string>? parameters = null) => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = provider,
        EndpointId = endpoint,
        ProviderModelId = model,
        CapabilityId = "text-to-video",
        Parameters = parameters ?? new Dictionary<string, string> { ["prompt"] = "ondas na praia" },
        Inputs = inputs,
    };

    // ---- Kie.ai ----------------------------------------------------------------------------------------------------------

    private const string KieEndpoint = "kie-ai-create-task-seedance-2-0-mini";
    private const string KieModel = "bytedance/seedance-2-mini";

    [Fact]
    public async Task Kie_envia_imagens_e_video_de_referencia_como_listas_de_url_do_upload()
    {
        var n = 0;
        var handler = new FakeHandler(r => r.Uri.Host == "kieai.redpandaai.co"
            ? FakeHandler.Json(200, $$$"""{"success":true,"code":200,"data":{"downloadUrl":"https://tempfile.redpandaai.co/x/arq{{{++n}}}"}}""")
            : FakeHandler.Json(200, """{"code":200,"data":{"taskId":"task_ref"}}"""));
        using var provider = new KieAiProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);

        var result = await provider.SubmitAsync(Request("kie-ai", KieEndpoint, KieModel,
            [Image("reference_image_urls"), Image("reference_image_urls", "b.png"), Video("reference_video_urls")]), default);

        Assert.True(result.Accepted);
        Assert.Equal(3, handler.Requests.Count(r => r.Uri.Host == "kieai.redpandaai.co"));
        using var body = JsonDocument.Parse(handler.Requests.Single(r => r.Uri.Host == "api.kie.ai").Body!);
        var input = body.RootElement.GetProperty("input");
        Assert.Equal(2, input.GetProperty("reference_image_urls").GetArrayLength());
        Assert.Equal(1, input.GetProperty("reference_video_urls").GetArrayLength());
    }

    [Fact]
    public async Task Kie_recusa_quadro_com_referencia_e_listas_grandes_demais_antes_da_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"code":200,"data":{"taskId":"x"}}"""));
        using var provider = new KieAiProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);

        var frameAndReference = await provider.SubmitAsync(Request("kie-ai", KieEndpoint, KieModel, [Image("first_frame_url"), Image("reference_image_urls")]), default);
        var tooManyImages = await provider.SubmitAsync(Request("kie-ai", KieEndpoint, KieModel, [.. Enumerable.Range(0, 10).Select(i => Image("reference_image_urls", $"{i}.png"))]), default);
        var imageAsVideo = await provider.SubmitAsync(Request("kie-ai", KieEndpoint, KieModel, [Image("reference_video_urls")]), default);

        Assert.False(frameAndReference.Accepted);
        Assert.False(tooManyImages.Accepted);
        Assert.False(imageAsVideo.Accepted);
        Assert.Empty(handler.Requests);
    }

    // ---- WaveSpeedAI -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task WaveSpeed_envia_as_referencias_como_arrays_de_url_do_upload_legado()
    {
        var n = 0;
        var handler = new FakeHandler(r => r.Uri.AbsolutePath.Contains("media/upload/binary", StringComparison.Ordinal)
            ? FakeHandler.Json(200, $$$"""{"code":200,"data":{"download_url":"https://cdn.wavespeed.ai/u/arq{{{++n}}}"}}""")
            : FakeHandler.Json(200, """{"code":200,"data":{"id":"pred_ref"}}"""));
        using var provider = new WaveSpeedProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);

        var result = await provider.SubmitAsync(Request("wavespeed", "wavespeed-create-seedance-2-0-mini-t2v", "bytedance/seedance-2.0-mini/text-to-video",
            [Image("reference_images"), Image("reference_images", "b.png"), Video("reference_videos"), Audio("reference_audios")]), default);

        Assert.True(result.Accepted);
        Assert.All(handler.Requests, r => Assert.Equal("api.wavespeed.ai", r.Uri.Host));
        using var body = JsonDocument.Parse(handler.Requests.Last().Body!);
        Assert.Equal(2, body.RootElement.GetProperty("reference_images").GetArrayLength());
        Assert.Equal(1, body.RootElement.GetProperty("reference_videos").GetArrayLength());
        Assert.Equal(1, body.RootElement.GetProperty("reference_audios").GetArrayLength());
        Assert.StartsWith("https://cdn.wavespeed.ai/", body.RootElement.GetProperty("reference_videos")[0].GetString());
    }

    // ---- Runware ---------------------------------------------------------------------------------------------------------

    private const string RunwareEndpoint = "runware-video-seedance-2-0-mini";
    private const string RunwareModel = "bytedance:seedance@2.0-mini";

    private static string TaskUuid(RecordedRequest r) => JsonDocument.Parse(r.Body!).RootElement[0].GetProperty("taskUUID").GetString()!;

    [Fact]
    public async Task Runware_embute_as_imagens_e_sobe_video_e_audio_ao_armazenamento_antes_da_tarefa()
    {
        var media = Guid.NewGuid();
        var handler = new FakeHandler(r =>
        {
            var task = JsonDocument.Parse(r.Body!).RootElement[0];
            var type = task.GetProperty("taskType").GetString();
            return type == "mediaStorage"
                ? FakeHandler.Json(200, $$"""{"data":[{"taskType":"mediaStorage","taskUUID":"{{TaskUuid(r)}}","mediaUUID":"{{media}}","mediaURL":"https://mm.runware.ai/media-storage/x.mp4"}]}""")
                : FakeHandler.Json(200, $$"""{"data":[{"taskType":"videoInference","taskUUID":"{{TaskUuid(r)}}"}]}""");
        });
        using var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);

        var result = await provider.SubmitAsync(Request("runware", RunwareEndpoint, RunwareModel,
            [Image("referenceImages"), Image("referenceImages", "b.png"), Video("referenceVideos"), Audio("referenceAudios")],
            new Dictionary<string, string> { ["positivePrompt"] = "ondas" }), default);

        Assert.True(result.Accepted);
        Assert.Equal(["mediaStorage", "mediaStorage", "videoInference"],
            handler.Requests.Select(r => JsonDocument.Parse(r.Body!).RootElement[0].GetProperty("taskType").GetString()));
        Assert.All(handler.Requests, r => Assert.Equal("api.runware.ai", r.Uri.Host));
        var inputs = JsonDocument.Parse(handler.Requests[^1].Body!).RootElement[0].GetProperty("inputs");
        Assert.Equal(2, inputs.GetProperty("referenceImages").GetArrayLength());
        Assert.StartsWith("data:image/png;base64,", inputs.GetProperty("referenceImages")[0].GetString());
        Assert.Equal(media.ToString(), inputs.GetProperty("referenceVideos")[0].GetString());
        Assert.Equal(media.ToString(), inputs.GetProperty("referenceAudios")[0].GetString());
    }

    [Fact]
    public async Task Runware_upload_grande_vai_em_fluxo_com_o_mesmo_corpo_em_base64()
    {
        var bytes = new byte[5 * 1024 * 1024 + 7]; // não múltiplo de 3 nem do bloco de leitura
        new Random(42).NextBytes(bytes);
        var media = Guid.NewGuid();
        var handler = RunwareHandler(media, _ => null);
        using var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);
        var big = new AiInputAsset("referenceVideos", "grande.mp4", "video/mp4", bytes.Length, () => new MemoryStream(bytes));

        var result = await provider.SubmitAsync(Request("runware", RunwareEndpoint, RunwareModel, [big],
            new Dictionary<string, string> { ["positivePrompt"] = "ondas" }), default);

        Assert.True(result.Accepted);
        var upload = handler.Requests.First(r => TaskType(r) == "mediaStorage" && Operation(r) == "upload");
        var media64 = JsonDocument.Parse(upload.Body!).RootElement[0].GetProperty("media").GetString()!;
        Assert.StartsWith("data:video/mp4;base64,", media64);
        Assert.Equal(bytes, Convert.FromBase64String(media64["data:video/mp4;base64,".Length..]));
    }

    [Fact]
    public async Task Runware_upload_de_arquivo_com_tamanho_diferente_do_anunciado_falha_sem_criar_a_tarefa()
    {
        var handler = RunwareHandler(Guid.NewGuid(), _ => null);
        using var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);
        var lying = new AiInputAsset("referenceVideos", "mentiroso.mp4", "video/mp4", 10, () => new MemoryStream([1, 2, 3, 4, 5]));

        await Assert.ThrowsAnyAsync<Exception>(() => provider.SubmitAsync(Request("runware", RunwareEndpoint, RunwareModel, [lying],
            new Dictionary<string, string> { ["positivePrompt"] = "ondas" }), default));

        Assert.DoesNotContain(handler.Requests, r => TaskType(r) == "videoInference");
    }

    private static string TaskType(RecordedRequest r) => JsonDocument.Parse(r.Body!).RootElement[0].GetProperty("taskType").GetString()!;

    private static string Operation(RecordedRequest r) => JsonDocument.Parse(r.Body!).RootElement[0].TryGetProperty("operation", out var o) ? o.GetString()! : "";

    private static FakeHandler RunwareHandler(Guid media, Func<RecordedRequest, string?> outcome) => new(r =>
    {
        var task = TaskType(r);
        if (task == "mediaStorage" && Operation(r) == "upload")
            return FakeHandler.Json(200, $$"""{"data":[{"taskType":"mediaStorage","taskUUID":"{{TaskUuid(r)}}","mediaUUID":"{{media}}","mediaURL":"https://mm.runware.ai/x.mp4"}]}""");
        if (task == "mediaStorage") return outcome(r) is { } text ? FakeHandler.Json(200, text) : FakeHandler.Json(200, $$"""{"data":[{"taskType":"mediaStorage","taskUUID":"{{TaskUuid(r)}}"}]}""");
        if (task == "getResponse") return FakeHandler.Json(200, outcome(r)!.Replace("__ID__", TaskUuid(r)));
        return FakeHandler.Json(200, $$"""{"data":[{"taskType":"videoInference","taskUUID":"{{TaskUuid(r)}}"}]}""");
    });

    [Fact]
    public async Task Runware_devolve_os_ids_do_armazenamento_para_ficarem_com_a_tarefa_e_so_apaga_quando_mandado()
    {
        var media = Guid.NewGuid();
        var handler = RunwareHandler(media, r => TaskType(r) == "getResponse" ? """{"data":[{"taskUUID":"__ID__","status":"success","videoURL":"https://vm.runware.ai/v/a.mp4"}]}""" : null);
        using var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);
        var submitted = await provider.SubmitAsync(Request("runware", RunwareEndpoint, RunwareModel, [Video("referenceVideos"), Audio("referenceAudios"), Image("referenceImages")],
            new Dictionary<string, string> { ["positivePrompt"] = "ondas" }), default);

        Assert.Equal([media.ToString(), media.ToString()], submitted.RemoteFileIds); // vídeo e áudio; a imagem foi embutida
        await provider.GetJobAsync(submitted.ProviderTaskId!, default);
        Assert.DoesNotContain(handler.Requests, r => TaskType(r) == "mediaStorage" && Operation(r) == "delete");

        await ((ICloudRemoteFileCleanup)provider).DeleteRemoteFilesAsync(submitted.RemoteFileIds!, default);
        var deletes = handler.Requests.Where(r => TaskType(r) == "mediaStorage" && Operation(r) == "delete").ToList();
        Assert.Equal(2, deletes.Count);
        Assert.All(deletes, d => Assert.Equal(media.ToString(), JsonDocument.Parse(d.Body!).RootElement[0].GetProperty("media").GetString()));
    }

    [Fact]
    public async Task Runware_limpeza_so_aceita_uuid_e_avisa_quando_nao_deu_para_tentar()
    {
        var handler = new FakeHandler(r => FakeHandler.Json(200, $$"""{"data":[{"taskType":"mediaStorage","taskUUID":"{{TaskUuid(r)}}"}]}"""));
        using (var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), handler, null, _log))
        {
            await ((ICloudRemoteFileCleanup)provider).DeleteRemoteFilesAsync(["nao-e-uuid", Guid.NewGuid().ToString()], default);
            Assert.Single(handler.Requests);
        }
        var offline = new FakeHandler(_ => throw new HttpRequestException("sem rede"));
        using var down = new RunwareProvider(new FakeSecrets(Key), Catalog(), offline, null, _log);
        await Assert.ThrowsAsync<CloudProviderException>(() => ((ICloudRemoteFileCleanup)down).DeleteRemoteFilesAsync([Guid.NewGuid().ToString()], default));
    }

    [Fact]
    public async Task Runware_recusa_definitiva_apaga_o_que_subiu_e_resposta_ambigua_mantem()
    {
        var media = Guid.NewGuid();
        var refused = new FakeHandler(r =>
        {
            if (TaskType(r) == "mediaStorage" && Operation(r) == "upload")
                return FakeHandler.Json(200, $$"""{"data":[{"taskType":"mediaStorage","taskUUID":"{{TaskUuid(r)}}","mediaUUID":"{{media}}","mediaURL":"https://mm.runware.ai/x.mp4"}]}""");
            if (TaskType(r) == "mediaStorage") return FakeHandler.Json(200, $$"""{"data":[{"taskType":"mediaStorage","taskUUID":"{{TaskUuid(r)}}"}]}""");
            return FakeHandler.Json(200, $$"""{"data":[],"errors":[{"code":"invalidPrompt","status":"error","message":"x","taskUUID":"{{TaskUuid(r)}}"}]}""");
        });
        using (var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), refused, null, _log))
        {
            var result = await provider.SubmitAsync(Request("runware", RunwareEndpoint, RunwareModel, [Video("referenceVideos")],
                new Dictionary<string, string> { ["positivePrompt"] = "p" }), default);
            Assert.False(result.Accepted);
        }
        Assert.Single(refused.Requests, r => TaskType(r) == "mediaStorage" && Operation(r) == "delete");

        var ambiguous = new FakeHandler(r =>
        {
            if (TaskType(r) == "mediaStorage" && Operation(r) == "upload")
                return FakeHandler.Json(200, $$"""{"data":[{"taskType":"mediaStorage","taskUUID":"{{TaskUuid(r)}}","mediaUUID":"{{media}}","mediaURL":"https://mm.runware.ai/x.mp4"}]}""");
            return FakeHandler.Json(503, "{}");
        });
        using (var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), ambiguous, null, _log))
        {
            var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request("runware", RunwareEndpoint, RunwareModel, [Video("referenceVideos")],
                new Dictionary<string, string> { ["positivePrompt"] = "p" }), default));
            Assert.True(ex.Ambiguous);
        }
        Assert.DoesNotContain(ambiguous.Requests, r => TaskType(r) == "mediaStorage" && Operation(r) == "delete");
    }

    [Fact]
    public async Task Runware_recusa_quadro_com_referencia_e_video_em_campo_de_imagem()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        using var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);
        var both = await provider.SubmitAsync(Request("runware", RunwareEndpoint, RunwareModel, [Image("frameImages"), Image("referenceImages")],
            new Dictionary<string, string> { ["positivePrompt"] = "p" }), default);
        var wrong = await provider.SubmitAsync(Request("runware", RunwareEndpoint, RunwareModel, [Video("referenceImages")],
            new Dictionary<string, string> { ["positivePrompt"] = "p" }), default);
        Assert.False(both.Accepted);
        Assert.False(wrong.Accepted);
        Assert.Empty(handler.Requests);
    }

    // ---- fal.ai ----------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Fal_envia_imagem_inicial_e_lista_de_imagens_intermediarias_como_data_uri()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"request_id":"764cabcf-b745-4b3e-ae38-1200304cf45b","status":"IN_QUEUE"}"""));
        using var provider = new FalAiProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);

        var result = await provider.SubmitAsync(Request("fal-ai", "fal-ai-submit-kling-4-0-i2v", "kling/v4/image-to-video",
            [Image("start_image_url"), Image("middle_image_urls"), Image("middle_image_urls", "c.png")]), default);

        Assert.True(result.Accepted);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("queue.fal.run", req.Uri.Host);
        using var body = JsonDocument.Parse(req.Body!);
        Assert.StartsWith("data:image/png;base64,", body.RootElement.GetProperty("start_image_url").GetString());
        Assert.Equal(2, body.RootElement.GetProperty("middle_image_urls").GetArrayLength());
    }

    [Fact]
    public async Task Fal_recusa_video_de_referencia_e_soma_de_imagens_acima_do_limite()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"request_id":"x"}"""));
        using var provider = new FalAiProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);
        var video = await provider.SubmitAsync(Request("fal-ai", "fal-ai-submit-kling-4-0-i2v", "kling/v4/image-to-video", [Video("start_image_url")]), default);
        var big = Enumerable.Range(0, 4).Select(i => new AiInputAsset("middle_image_urls", $"{i}.png", "image/png", 5L * 1024 * 1024, () => new MemoryStream([1]))).ToList();
        var tooBig = await provider.SubmitAsync(Request("fal-ai", "fal-ai-submit-kling-4-0-i2v", "kling/v4/image-to-video", [Image("start_image_url"), .. big]), default);
        Assert.False(video.Accepted);
        Assert.False(tooBig.Accepted);
        Assert.Empty(handler.Requests);
    }

    // ---- ElevenLabs ------------------------------------------------------------------------------------------------------

    private static AiJobRequest ElevenRequest(IReadOnlyList<AiInputAsset> inputs) =>
        Request("elevenlabs", "elevenlabs-video-flows", "bytedance-seedance-v2-mini", inputs);

    [Fact]
    public async Task ElevenLabs_sobe_as_referencias_como_assets_e_cita_os_ids_no_corpo()
    {
        var n = 0;
        var handler = new FakeHandler(r => r.Uri.AbsolutePath == "/v1/assets"
            ? FakeHandler.Json(200, $$"""{"asset_id":"asset_{{++n}}","name":"x","mime_type":"image/png","created_at_unix":1,"content_url":null}""")
            : FakeHandler.Json(200, """{"id":"gen_ref","status":"pending"}"""));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);

        var result = await provider.SubmitAsync(ElevenRequest([Image("images"), Image("images", "b.png"), Video("videos"), Audio("audios")]), default);

        Assert.True(result.Accepted);
        Assert.Equal("video-gen_ref", result.ProviderTaskId);
        Assert.Equal(["/v1/assets", "/v1/assets", "/v1/assets", "/v1/assets", "/v1/flows/video"], handler.Requests.Select(r => r.Uri.AbsolutePath));
        Assert.All(handler.Requests, r => Assert.Equal(Key, r.Header("xi-api-key")));
        using var body = JsonDocument.Parse(handler.Requests[^1].Body!);
        var images = body.RootElement.GetProperty("images");
        Assert.Equal(2, images.GetArrayLength());
        Assert.Equal("asset", images[0].GetProperty("type").GetString());
        Assert.Equal("asset_1", images[0].GetProperty("asset_id").GetString());
        Assert.Equal(1, body.RootElement.GetProperty("videos").GetArrayLength());
        Assert.Equal(1, body.RootElement.GetProperty("audios").GetArrayLength());
    }

    [Fact]
    public async Task ElevenLabs_recusa_combinacoes_e_excessos_que_a_api_nao_aceita_antes_da_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"asset_id":"a","id":"g"}"""));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);
        var cases = new List<IReadOnlyList<AiInputAsset>>
        {
            new[] { Audio("audios") },                                                                    // áudio sozinho
            new[] { Image("start_frame"), Image("images") },                                             // quadro com referência
            Enumerable.Range(0, 10).Select(i => Image("images", $"{i}.png")).ToArray(),                 // imagens demais
            Enumerable.Range(0, 4).Select(i => Video("videos", $"{i}.mp4")).ToArray(),                  // vídeos demais
        };
        foreach (var inputs in cases)
        {
            var result = await provider.SubmitAsync(ElevenRequest(inputs), default);
            Assert.False(result.Accepted);
        }
        Assert.Empty(handler.Requests);
    }

    private static FakeHandler ElevenAssets(Func<RecordedRequest, HttpResponseMessage> otherwise)
    {
        var n = 0;
        return new FakeHandler(r => r.Uri.AbsolutePath == "/v1/assets" && r.Method == HttpMethod.Post
            ? FakeHandler.Json(200, $$"""{"asset_id":"asset_{{++n}}","name":"x","mime_type":"image/png","created_at_unix":1,"content_url":null}""")
            : otherwise(r));
    }

    [Fact]
    public async Task ElevenLabs_devolve_os_ids_dos_assets_para_ficarem_com_a_tarefa_e_so_apaga_quando_mandado()
    {
        var handler = ElevenAssets(r =>
            r.Method == HttpMethod.Delete ? new HttpResponseMessage(System.Net.HttpStatusCode.NoContent)
            : r.Method == HttpMethod.Get ? FakeHandler.Json(200, """{"id":"gen_ref","status":"completed"}""")
            : FakeHandler.Json(200, """{"id":"gen_ref","status":"pending"}"""));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);
        var submitted = await provider.SubmitAsync(ElevenRequest([Image("images"), Video("videos")]), default);

        Assert.Equal(["asset_1", "asset_2"], submitted.RemoteFileIds);
        await provider.GetJobAsync(submitted.ProviderTaskId!, default); // consultar nunca apaga: quem decide é o gerenciador de tarefas
        Assert.DoesNotContain(handler.Requests, r => r.Method == HttpMethod.Delete);

        await ((ICloudRemoteFileCleanup)provider).DeleteRemoteFilesAsync(submitted.RemoteFileIds!, default);
        Assert.Equal(["/v1/assets/asset_1", "/v1/assets/asset_2"], handler.Requests.Where(r => r.Method == HttpMethod.Delete).Select(r => r.Uri.AbsolutePath));
        Assert.All(handler.Requests.Where(r => r.Method == HttpMethod.Delete), r => Assert.Equal(Key, r.Header("xi-api-key")));
    }

    [Fact]
    public async Task ElevenLabs_limpeza_ignora_ids_invalidos_nao_falha_por_asset_e_avisa_quando_nao_deu_para_tentar()
    {
        var gone = new FakeHandler(r => FakeHandler.Json(404, """{"detail":{"code":"not_found"}}"""));
        using (var provider = new ElevenLabsProvider(new FakeSecrets(Key), gone, null, _log))
        {
            await ((ICloudRemoteFileCleanup)provider).DeleteRemoteFilesAsync(["../../v1/voices", "asset_1"], default); // 404 = já apagado: não é erro
            var delete = Assert.Single(gone.Requests); // o id fora do padrão nem chega à rede
            Assert.Equal("/v1/assets/asset_1", delete.Uri.AbsolutePath);
        }

        var offline = new FakeHandler(_ => throw new HttpRequestException("sem rede"));
        using (var provider = new ElevenLabsProvider(new FakeSecrets(Key), offline, null, _log))
            await Assert.ThrowsAsync<CloudProviderException>(() => ((ICloudRemoteFileCleanup)provider).DeleteRemoteFilesAsync(["asset_1"], default));

        using var noKey = new ElevenLabsProvider(new FakeSecrets(null), gone, null, _log);
        await Assert.ThrowsAsync<CloudProviderException>(() => ((ICloudRemoteFileCleanup)noKey).DeleteRemoteFilesAsync(["asset_1"], default));
    }

    [Fact]
    public async Task ElevenLabs_recusa_definitiva_apaga_o_que_subiu_mas_resposta_ambigua_mantem()
    {
        var refused = ElevenAssets(r => r.Method == HttpMethod.Delete ? new HttpResponseMessage(System.Net.HttpStatusCode.NoContent) : FakeHandler.Json(422, """{"detail":[{"msg":"x"}]}"""));
        using (var provider = new ElevenLabsProvider(new FakeSecrets(Key), refused, null, _log))
        {
            var result = await provider.SubmitAsync(ElevenRequest([Image("images")]), default);
            Assert.False(result.Accepted);
        }
        Assert.Single(refused.Requests, r => r.Method == HttpMethod.Delete);

        var ambiguous = ElevenAssets(r => r.Method == HttpMethod.Delete ? new HttpResponseMessage(System.Net.HttpStatusCode.NoContent) : FakeHandler.Json(503, "{}"));
        using (var provider = new ElevenLabsProvider(new FakeSecrets(Key), ambiguous, null, _log))
        {
            var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(ElevenRequest([Image("images")]), default));
            Assert.True(ex.Ambiguous);
        }
        Assert.DoesNotContain(ambiguous.Requests, r => r.Method == HttpMethod.Delete);
    }

    [Fact]
    public async Task ElevenLabs_upload_sem_asset_id_falha_sem_criar_a_geracao()
    {
        var handler = new FakeHandler(r => r.Uri.AbsolutePath == "/v1/assets" ? FakeHandler.Json(200, """{"name":"x"}""") : FakeHandler.Json(200, """{"id":"g","status":"pending"}"""));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);
        var result = await provider.SubmitAsync(ElevenRequest([Image("images")]), default);
        Assert.False(result.Accepted);
        Assert.DoesNotContain(handler.Requests, r => r.Uri.AbsolutePath == "/v1/flows/video");
    }

    // ---- achados da revisão: arquivos órfãos, DELETE que falha e upload não cobrado ----------------------------------------

    [Fact]
    public async Task ElevenLabs_recusa_402_leva_o_motivo_do_provedor_sem_a_chave()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(402, $$$"""{"detail":{"status":"payment_required","code":"payment_required","message":"Your plan does not include video. Key {{{Key}}} upgrade needed."}}"""));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);

        var result = await provider.SubmitAsync(ElevenRequest([]), default);

        Assert.False(result.Accepted);
        Assert.Equal("billing", result.SafeErrorCode);
        Assert.Contains("Your plan does not include video", result.ProviderMessage);
        Assert.DoesNotContain(Key, result.ProviderMessage);
    }

    [Fact]
    public async Task ElevenLabs_pedido_ambiguo_leva_os_ids_dos_assets_na_excecao_para_o_gerenciador_gravar()
    {
        var handler = ElevenAssets(r => r.Method == HttpMethod.Post ? throw new HttpRequestException("caiu") : new HttpResponseMessage(System.Net.HttpStatusCode.NoContent));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);

        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(ElevenRequest([Image("images"), Video("videos")]), default));

        Assert.True(ex.Ambiguous);
        Assert.Equal(["asset_1", "asset_2"], ex.RemoteFileIds);
        Assert.DoesNotContain(handler.Requests, r => r.Method == HttpMethod.Delete); // a geração pode existir: nada é apagado agora
    }

    [Fact]
    public async Task ElevenLabs_queda_de_rede_no_upload_nao_vira_tarefa_incerta()
    {
        var handler = new FakeHandler(_ => throw new HttpRequestException("caiu"));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);

        // falha simples (não ambígua): o gerenciador marca a tarefa como falha, não como "incerta" que bloquearia o reenvio
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(ElevenRequest([Image("images")]), default));

        Assert.False(ex.Ambiguous);
        Assert.DoesNotContain(handler.Requests, r => r.Uri.AbsolutePath == "/v1/flows/video"); // o pedido cobrado nem foi feito
    }

    [Fact]
    public async Task ElevenLabs_arquivo_que_some_no_meio_apaga_o_que_ja_subiu()
    {
        var handler = ElevenAssets(_ => new HttpResponseMessage(System.Net.HttpStatusCode.NoContent));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);
        var vanishing = new AiInputAsset("videos", "sumiu.mp4", "video/mp4", 4, () => throw new FileNotFoundException("sumiu"));

        var result = await provider.SubmitAsync(ElevenRequest([Image("images"), vanishing]), default);

        Assert.False(result.Accepted);
        Assert.Equal(["/v1/assets/asset_1"], handler.Requests.Where(r => r.Method == HttpMethod.Delete).Select(r => r.Uri.AbsolutePath));
    }

    [Theory]
    [InlineData(429)]
    [InlineData(503)]
    [InlineData(401)]
    public async Task ElevenLabs_limpeza_repassa_a_falha_do_DELETE_para_os_ids_serem_mantidos(int status)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"detail":"x"}"""));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);

        await Assert.ThrowsAsync<CloudProviderException>(() => ((ICloudRemoteFileCleanup)provider).DeleteRemoteFilesAsync(["asset_1"], default));
    }

    [Fact]
    public async Task Runware_limpeza_com_erro_no_corpo_e_HTTP_200_nao_conta_como_apagada()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"errors":[{"code":"internalError","message":"x","taskUUID":"00000000-0000-0000-0000-000000000001"}]}"""));
        using var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);

        await Assert.ThrowsAsync<CloudProviderException>(() => ((ICloudRemoteFileCleanup)provider).DeleteRemoteFilesAsync([Guid.NewGuid().ToString()], default));
    }
}
