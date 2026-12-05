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
    public async Task Runware_apaga_video_e_audio_do_armazenamento_quando_a_geracao_termina_e_so_entao()
    {
        var media = Guid.NewGuid();
        var state = """{"data":[{"taskUUID":"__ID__","status":"processing"}]}""";
        var handler = RunwareHandler(media, r => TaskType(r) == "getResponse" ? state : null);
        using var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);
        var submitted = await provider.SubmitAsync(Request("runware", RunwareEndpoint, RunwareModel, [Video("referenceVideos"), Audio("referenceAudios"), Image("referenceImages")],
            new Dictionary<string, string> { ["positivePrompt"] = "ondas" }), default);

        await provider.GetJobAsync(submitted.ProviderTaskId!, default); // ainda processando
        Assert.DoesNotContain(handler.Requests, r => TaskType(r) == "mediaStorage" && Operation(r) == "delete");

        state = """{"data":[{"taskUUID":"__ID__","status":"success","videoURL":"https://vm.runware.ai/v/a.mp4"}]}""";
        await provider.GetJobAsync(submitted.ProviderTaskId!, default);
        var deletes = handler.Requests.Where(r => TaskType(r) == "mediaStorage" && Operation(r) == "delete").ToList();
        Assert.Equal(2, deletes.Count); // vídeo e áudio; a imagem foi embutida e não está no armazenamento
        Assert.All(deletes, d => Assert.Equal(media.ToString(), JsonDocument.Parse(d.Body!).RootElement[0].GetProperty("media").GetString()));

        await provider.GetJobAsync(submitted.ProviderTaskId!, default); // repetida: não apaga de novo
        Assert.Equal(2, handler.Requests.Count(r => TaskType(r) == "mediaStorage" && Operation(r) == "delete"));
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
    public async Task ElevenLabs_apaga_os_assets_de_referencia_quando_a_geracao_termina()
    {
        var status = "generating";
        var handler = ElevenAssets(r =>
            r.Method == HttpMethod.Delete ? new HttpResponseMessage(System.Net.HttpStatusCode.NoContent)
            : r.Method == HttpMethod.Get ? FakeHandler.Json(200, $$"""{"id":"gen_ref","status":"{{status}}"}""")
            : FakeHandler.Json(200, """{"id":"gen_ref","status":"pending"}"""));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);
        var submitted = await provider.SubmitAsync(ElevenRequest([Image("images"), Video("videos")]), default);

        await provider.GetJobAsync(submitted.ProviderTaskId!, default); // ainda gerando: os assets ficam
        Assert.DoesNotContain(handler.Requests, r => r.Method == HttpMethod.Delete);

        status = "completed";
        await provider.GetJobAsync(submitted.ProviderTaskId!, default);
        var deletes = handler.Requests.Where(r => r.Method == HttpMethod.Delete).Select(r => r.Uri.AbsolutePath).ToList();
        Assert.Equal(["/v1/assets/asset_1", "/v1/assets/asset_2"], deletes);

        await provider.GetJobAsync(submitted.ProviderTaskId!, default); // consulta repetida: não apaga de novo
        Assert.Equal(2, handler.Requests.Count(r => r.Method == HttpMethod.Delete));
    }

    [Fact]
    public async Task ElevenLabs_geracao_que_falhou_tambem_apaga_os_assets_e_falha_na_limpeza_nao_vira_erro()
    {
        var handler = ElevenAssets(r =>
            r.Method == HttpMethod.Delete ? FakeHandler.Json(500, "{}")
            : r.Method == HttpMethod.Get ? FakeHandler.Json(200, """{"id":"gen_ref","status":"failed","failure_reason":"model_error"}""")
            : FakeHandler.Json(200, """{"id":"gen_ref","status":"pending"}"""));
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key), handler, null, _log);
        var submitted = await provider.SubmitAsync(ElevenRequest([Image("images")]), default);

        var snapshot = await provider.GetJobAsync(submitted.ProviderTaskId!, default);

        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Single(handler.Requests, r => r.Method == HttpMethod.Delete);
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
}
