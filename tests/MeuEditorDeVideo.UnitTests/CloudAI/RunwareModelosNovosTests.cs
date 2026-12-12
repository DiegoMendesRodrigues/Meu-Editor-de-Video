// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>
/// Os modelos da Runware cadastrados na versão 15 do catálogo (FLUX 3.1, Nano Banana 3, HappyWan, LTX, Ideogram 4.6, Topaz Starlight,
/// P-Video Lipsync), com o catálogo-base REAL e HTTP simulado: o corpo que o adaptador monta para cada um e o que nunca chega à rede.
/// </summary>
public sealed class RunwareModelosNovosTests : IDisposable
{
    private const string Key = "rw-novos-SEGREDO-123456";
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

    private static string TaskUuid(RecordedRequest r) => JsonDocument.Parse(r.Body!).RootElement[0].GetProperty("taskUUID").GetString()!;

    private static string TaskType(RecordedRequest r) => JsonDocument.Parse(r.Body!).RootElement[0].GetProperty("taskType").GetString()!;

    private static JsonElement Task0(RecordedRequest r) => JsonDocument.Parse(r.Body!).RootElement[0].Clone();

    /// <summary>Servidor simulado: uploads devolvem um mediaUUID; a tarefa é aceita.</summary>
    private static FakeHandler Handler(Guid media) => new(r => TaskType(r) == "mediaStorage"
        ? FakeHandler.Json(200, $$"""{"data":[{"taskType":"mediaStorage","taskUUID":"{{TaskUuid(r)}}","mediaUUID":"{{media}}","mediaURL":"https://mm.runware.ai/x"}]}""")
        : FakeHandler.Json(200, $$"""{"data":[{"taskType":"{{TaskType(r)}}","taskUUID":"{{TaskUuid(r)}}"}]}"""));

    private RunwareProvider Provider(FakeHandler handler)
    {
        var provider = new RunwareProvider(new FakeSecrets(Key), Catalog(), handler, null, _log);
        _disposables.Add(provider);
        return provider;
    }

    private static AiInputAsset Image(string parameter, string type = "image/png") => new(parameter, "a.png", type, 4, () => new MemoryStream([1, 2, 3, 4]));

    private static AiInputAsset Video(string parameter) => new(parameter, "clipe.mp4", "video/mp4", 5, () => new MemoryStream([1, 2, 3, 4, 5]));

    private static AiInputAsset Audio(string parameter) => new(parameter, "voz.mp3", "audio/mpeg", 3, () => new MemoryStream([1, 2, 3]));

    private async Task<(ProviderSubmitResult Result, FakeHandler Handler)> Send(string accessId, Dictionary<string, string> parameters, params AiInputAsset[] inputs)
    {
        var catalog = Catalog();
        var access = catalog.Current.Accesses.Single(a => a.Id == accessId);
        var handler = Handler(Guid.NewGuid());
        var result = await Provider(handler).SubmitAsync(new AiJobRequest
        {
            JobId = Guid.NewGuid(),
            ProviderId = "runware",
            EndpointId = access.EndpointIds[0],
            ProviderModelId = access.ProviderModelId,
            CapabilityId = "text-to-video",
            Parameters = parameters,
            Inputs = inputs,
        }, default);
        return (result, handler);
    }

    [Fact]
    public void Os_onze_modelos_estao_cadastrados_com_o_identificador_AIR_da_documentacao()
    {
        var accesses = Catalog().Current.Accesses.Where(a => a.ProviderId == "runware").ToDictionary(a => a.ModelId, a => a.ProviderModelId);
        Assert.Equal("bfl:flux@3.1-video", accesses["flux-3-1-video"]);
        Assert.Equal("bfl:flux@3.1-image", accesses["flux-3-1"]);
        Assert.Equal("google:gemini-nano-banana@3", accesses["nano-banana-3"]);
        Assert.Equal("alibaba:happywan@0", accesses["happy-wan"]);
        Assert.Equal("alibaba:happywan@prime", accesses["happy-wan-prime"]);
        Assert.Equal("lightricks:ltx@shot-edit", accesses["ltx-shot-edit"]);
        Assert.Equal("lightricks:ltx@compositing", accesses["ltx-compositing"]);
        Assert.Equal("ideogram:4.6@0", accesses["ideogram-4-6"]);
        Assert.Equal("ideogram:4.6@precise-edit", accesses["ideogram-4-6-precise-edit"]);
        Assert.Equal("topazlabs:starlight@2.7", accesses["topaz-starlight-2-7"]);
        Assert.Equal("prunaai:p-video@2-pro-lipsync", accesses["p-video-2-pro-lipsync"]);
    }

    [Fact]
    public async Task Flux_3_1_imagem_envia_resolution_modo_busca_e_mascara_em_inputs()
    {
        var (result, handler) = await Send("runware-flux-3-1", new()
        {
            ["positivePrompt"] = "um farol", ["resolution"] = "2K", ["outputFormat"] = "PNG", ["settings.mode"] = "fast", ["settings.grounding"] = "off",
        }, Image("referenceImages", "image/jpeg"), Image("inputs.maskImage"));

        Assert.True(result.Accepted, result.SafeErrorCode);
        var task = Task0(Assert.Single(handler.Requests));
        Assert.Equal("imageInference", task.GetProperty("taskType").GetString());
        Assert.Equal("bfl:flux@3.1-image", task.GetProperty("model").GetString());
        Assert.Equal("2K", task.GetProperty("resolution").GetString());
        Assert.Equal("fast", task.GetProperty("settings").GetProperty("mode").GetString());
        Assert.Equal("off", task.GetProperty("settings").GetProperty("grounding").GetString());
        var inputs = task.GetProperty("inputs");
        Assert.StartsWith("data:image/jpeg;base64,", inputs.GetProperty("referenceImages")[0].GetString());
        // A máscara é um valor único em inputs.maskImage (e não um objeto "inputs.maskImage" dentro de inputs).
        Assert.StartsWith("data:image/png;base64,", inputs.GetProperty("maskImage").GetString());
        Assert.False(inputs.TryGetProperty("inputs.maskImage", out _));
    }

    [Fact]
    public async Task Nano_banana_3_aumenta_a_resolucao_so_com_a_tarefa_upscale_e_sem_texto()
    {
        var (result, handler) = await Send("runware-nano-banana-3", new() { ["resolution"] = "4K", ["settings.task"] = "upscale" }, Image("referenceImages"));
        Assert.True(result.Accepted, result.SafeErrorCode);
        var task = Task0(handler.Requests[0]);
        Assert.Equal("upscale", task.GetProperty("settings").GetProperty("task").GetString());
        Assert.False(task.TryGetProperty("positivePrompt", out _));
        Assert.Equal(1, task.GetProperty("inputs").GetProperty("referenceImages").GetArrayLength());
    }

    [Fact]
    public async Task Happy_wan_sobe_o_video_de_origem_e_manda_o_id_em_inputs_video()
    {
        var (result, handler) = await Send("runware-happy-wan", new()
        {
            ["positivePrompt"] = "troque o céu por pôr do sol", ["settings.operation"] = "edit", ["settings.audio"] = "true",
        }, Video("inputs.video"));

        Assert.True(result.Accepted, result.SafeErrorCode);
        Assert.Equal(["mediaStorage", "videoInference"], handler.Requests.Select(TaskType));
        var uploaded = Assert.Single(result.RemoteFileIds!);
        var task = Task0(handler.Requests[^1]);
        Assert.Equal("edit", task.GetProperty("settings").GetProperty("operation").GetString());
        Assert.Equal(uploaded, task.GetProperty("inputs").GetProperty("video").GetString());
    }

    [Fact]
    public async Task Ltx_shot_edit_envia_video_quadros_editados_e_forca_decimal()
    {
        var (result, handler) = await Send("runware-ltx-shot-edit", new() { ["positivePrompt"] = "a camisa agora é azul", ["strength"] = "1.25" },
            Video("inputs.video"), Image("frameImages"), Image("frameImages"));

        Assert.True(result.Accepted, result.SafeErrorCode);
        var task = Task0(handler.Requests[^1]);
        Assert.Equal(1.25m, task.GetProperty("strength").GetDecimal());
        Assert.Equal(2, task.GetProperty("inputs").GetProperty("frameImages").GetArrayLength());
        Assert.Equal(JsonValueKind.String, task.GetProperty("inputs").GetProperty("video").ValueKind);
    }

    [Fact]
    public async Task Ltx_shot_edit_sem_o_video_obrigatorio_nao_chega_a_rede()
    {
        var (result, handler) = await Send("runware-ltx-shot-edit", new() { ["positivePrompt"] = "x" }, Image("frameImages"));
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Ideogram_precise_edit_envia_imagem_mascara_e_qualidade()
    {
        var (result, handler) = await Send("runware-ideogram-4-6-precise-edit", new()
        {
            ["positivePrompt"] = "trocar a cor da camisa para azul", ["settings.quality"] = "very_low", ["settings.editRegion"] = "auto",
        }, Image("seedImage"), Image("inputs.maskImage"));

        Assert.True(result.Accepted, result.SafeErrorCode);
        var task = Task0(handler.Requests[0]);
        Assert.Equal("very_low", task.GetProperty("settings").GetProperty("quality").GetString());
        Assert.StartsWith("data:image/png;base64,", task.GetProperty("inputs").GetProperty("seedImage").GetString());
        Assert.StartsWith("data:image/png;base64,", task.GetProperty("inputs").GetProperty("maskImage").GetString());
    }

    [Fact]
    public async Task Ideogram_recusa_referencia_junto_com_magic_prompt()
    {
        var (result, handler) = await Send("runware-ideogram-4-6", new() { ["positivePrompt"] = "cartaz", ["settings.magicPrompt"] = "on", ["width"] = "1024", ["height"] = "1024" },
            Image("referenceImages"));
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Topaz_starlight_usa_a_operacao_upscale_com_video_largura_altura_fps_e_nitidez()
    {
        var (result, handler) = await Send("runware-topaz-starlight-2-7", new()
        {
            ["width"] = "1920", ["height"] = "1080", ["fps"] = "60", ["settings.sharpness"] = "3.5", ["outputFormat"] = "MP4",
        }, Video("inputs.video"));

        Assert.True(result.Accepted, result.SafeErrorCode);
        Assert.Equal(["mediaStorage", "upscale"], handler.Requests.Select(TaskType));
        var task = Task0(handler.Requests[^1]);
        Assert.Equal("topazlabs:starlight@2.7", task.GetProperty("model").GetString());
        Assert.Equal(1920, task.GetProperty("width").GetInt32());
        Assert.Equal(60m, task.GetProperty("fps").GetDecimal());
        Assert.Equal(3.5m, task.GetProperty("settings").GetProperty("sharpness").GetDecimal());
        Assert.Equal(result.RemoteFileIds![0], task.GetProperty("inputs").GetProperty("video").GetString());
    }

    [Fact]
    public async Task Topaz_starlight_conclui_com_videoURL_e_custo_na_consulta()
    {
        var id = Guid.NewGuid().ToString("D");
        var handler = new FakeHandler(_ => FakeHandler.Json(200,
            $$"""{"data":[{"taskType":"upscale","taskUUID":"{{id}}","status":"success","videoURL":"https://vm.runware.ai/video/os/a/up.mp4","cost":0.4}]}"""));
        var snapshot = await Provider(handler).GetJobAsync(id, default);
        Assert.Equal(AiJobStatus.Completed, snapshot.Status);
        Assert.Equal(0.4m, snapshot.ReportedCost);
    }

    [Fact]
    public async Task P_video_lipsync_manda_o_audio_em_inputs_audio_e_o_filtro_de_seguranca()
    {
        var (result, handler) = await Send("runware-p-video-2-pro-lipsync", new() { ["seed"] = "7", ["settings.safetyFilter"] = "true" },
            Video("inputs.video"), Audio("inputs.audio"));

        Assert.True(result.Accepted, result.SafeErrorCode);
        Assert.Equal(["mediaStorage", "mediaStorage", "videoInference"], handler.Requests.Select(TaskType));
        var task = Task0(handler.Requests[^1]);
        Assert.Equal(7, task.GetProperty("seed").GetInt32());
        Assert.True(task.GetProperty("settings").GetProperty("safetyFilter").GetBoolean());
        var inputs = task.GetProperty("inputs");
        Assert.Equal(JsonValueKind.String, inputs.GetProperty("audio").ValueKind);
        Assert.False(inputs.TryGetProperty("referenceAudios", out _));
    }

    [Fact]
    public async Task Flux_3_1_video_envia_modo_e_videos_de_referencia()
    {
        var (result, handler) = await Send("runware-flux-3-1-video", new() { ["positivePrompt"] = "onda", ["duration"] = "6", ["resolution"] = "1080p", ["settings.mode"] = "quality" },
            Video("referenceVideos"));
        Assert.True(result.Accepted, result.SafeErrorCode);
        var task = Task0(handler.Requests[^1]);
        Assert.Equal("quality", task.GetProperty("settings").GetProperty("mode").GetString());
        Assert.Equal(1, task.GetProperty("inputs").GetProperty("referenceVideos").GetArrayLength());
    }
}
