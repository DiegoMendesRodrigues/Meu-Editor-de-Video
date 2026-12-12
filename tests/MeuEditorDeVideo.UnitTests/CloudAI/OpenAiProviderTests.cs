// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

public sealed class OpenAiProviderTests : IDisposable
{
    private const string Key = "sk-proj-test-SEGREDO-987654";
    private readonly TempPaths _paths = new();
    private readonly ListLogger _log = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private OpenAiProvider Provider(FakeHandler handler, string? key = Key, CloudHttpOptions? options = null)
    {
        var provider = new OpenAiProvider(new FakeSecrets(key), handler, options, _log);
        _disposables.Add(provider);
        return provider;
    }

    private static AiJobRequest Text(Dictionary<string, string>? parameters = null) => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "openai",
        EndpointId = "openai-responses",
        ProviderModelId = "gpt-6-luna",
        CapabilityId = "text-generation",
        Parameters = parameters ?? new Dictionary<string, string> { ["prompt"] = "Resuma o roteiro em uma frase." },
    };

    private static AiJobRequest Image(Dictionary<string, string>? parameters = null) => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "openai",
        EndpointId = "openai-images-generations",
        ProviderModelId = "gpt-image-2",
        CapabilityId = "text-to-image",
        Parameters = parameters ?? new Dictionary<string, string> { ["prompt"] = "Uma praia ao amanhecer." },
    };

    private const string Response = """
        {"id":"resp_abc123","object":"response","status":"completed","model":"gpt-6-luna",
         "output":[{"type":"reasoning","summary":[]},
                   {"type":"message","role":"assistant","status":"completed","content":[{"type":"output_text","text":"Um ","annotations":[]},{"type":"output_text","text":"resumo.","annotations":[]}]}],
         "usage":{"input_tokens":10,"output_tokens":5,"total_tokens":15}}
        """;

    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4];

    private static string ImageResponse(byte[]? bytes = null, string format = "png") =>
        $$$"""{"created":1,"output_format":"{{{format}}}","data":[{"b64_json":"{{{Convert.ToBase64String(bytes ?? PngBytes)}}}"}],"usage":{"input_tokens":5,"output_tokens":100,"total_tokens":105}}""";

    [Fact]
    public async Task Texto_monta_a_requisicao_da_documentacao_sem_pedir_retencao()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Response));
        var request = Text(new Dictionary<string, string> { ["prompt"] = "olá", ["system"] = "Seja breve.", ["max_output_tokens"] = "256" });
        var result = await Provider(handler).SubmitAsync(request, default);

        Assert.True(result.Accepted);
        Assert.Equal("resp_abc123", result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("api.openai.com", req.Uri.Host);
        Assert.Equal("/v1/responses", req.Uri.AbsolutePath);
        Assert.Equal("Bearer " + Key, req.Header("Authorization"));
        Assert.Equal(request.JobId.ToString("N"), req.Header("X-Client-Request-Id"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("gpt-6-luna", body.RootElement.GetProperty("model").GetString());
        Assert.Equal("olá", body.RootElement.GetProperty("input").GetString());
        Assert.Equal("Seja breve.", body.RootElement.GetProperty("instructions").GetString());
        Assert.Equal(256, body.RootElement.GetProperty("max_output_tokens").GetInt32());
        Assert.False(body.RootElement.GetProperty("store").GetBoolean());
    }

    [Fact]
    public async Task Texto_concatena_os_blocos_e_vira_arquivo()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, Response)));
        var submit = await provider.SubmitAsync(Text(), default);
        Assert.Equal(AiJobStatus.Completed, (await provider.GetJobAsync(submit.ProviderTaskId!, default)).Status);

        var result = await provider.DownloadResultAsync(submit.ProviderTaskId!, Path.Combine(_paths.Root, "saida"), default);
        Assert.Equal("Um resumo.", await File.ReadAllTextAsync(result.LocalPath));
        Assert.StartsWith("text/plain", result.DeclaredMediaType);
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync(submit.ProviderTaskId!, _paths.Root, default));
    }

    [Fact]
    public async Task Imagem_usa_a_rota_de_geracao_e_grava_o_arquivo_a_partir_do_base64()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, ImageResponse()));
        var provider = Provider(handler);
        var submit = await provider.SubmitAsync(Image(new Dictionary<string, string>
        { ["prompt"] = "gato", ["size"] = "1536x1024", ["quality"] = "low", ["output_format"] = "png" }), default);

        Assert.True(submit.Accepted);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.openai.com", req.Uri.Host);
        Assert.Equal("/v1/images/generations", req.Uri.AbsolutePath);
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("gpt-image-2", body.RootElement.GetProperty("model").GetString());
        Assert.Equal(1, body.RootElement.GetProperty("n").GetInt32());
        Assert.Equal("1536x1024", body.RootElement.GetProperty("size").GetString());
        Assert.Equal("low", body.RootElement.GetProperty("quality").GetString());
        Assert.False(body.RootElement.TryGetProperty("response_format", out _));

        Assert.Equal(AiJobStatus.Completed, (await provider.GetJobAsync(submit.ProviderTaskId!, default)).Status);
        var result = await provider.DownloadResultAsync(submit.ProviderTaskId!, Path.Combine(_paths.Root, "img"), default);
        Assert.Equal("image/png", result.DeclaredMediaType);
        Assert.EndsWith(".png", result.LocalPath);
        Assert.Equal(PngBytes, await File.ReadAllBytesAsync(result.LocalPath));
        Assert.Single(handler.Requests); // nenhum download extra: a imagem veio no corpo
    }

    [Theory]
    [InlineData(400, "invalid_request_error", "bad-request")]
    [InlineData(401, "invalid_api_key", "unauthorized")]
    [InlineData(403, "unsupported_country_region_territory", "forbidden")]
    [InlineData(404, "model_not_found", "not-found")]
    [InlineData(413, "x", "request-too-large")]
    [InlineData(422, "x", "validation")]
    public async Task Erros_definitivos_da_api_viram_envio_nao_aceito(int status, string errorCode, string code)
    {
        var body = $$$"""{"error":{"message":"detalhe","type":"invalid_request_error","param":null,"code":"{{{errorCode}}}"}}""";
        foreach (var request in new[] { Text(), Image() })
        {
            var result = await Provider(new FakeHandler(_ => FakeHandler.Json(status, body))).SubmitAsync(request, default);
            Assert.False(result.Accepted);
            Assert.Equal(code, result.SafeErrorCode);
        }
    }

    [Theory]
    [InlineData("insufficient_quota")]
    [InlineData("credit_balance_exhausted")]
    [InlineData("project_spend_limit_exceeded")]
    public async Task Erro_429_de_credito_ou_limite_de_gasto_e_cobranca_e_nao_espera(string errorCode)
    {
        var body = $$$"""{"error":{"message":"sem saldo","type":"insufficient_quota","code":"{{{errorCode}}}"}}""";
        var result = await Provider(new FakeHandler(_ => FakeHandler.Json(429, body, TimeSpan.FromSeconds(3)))).SubmitAsync(Text(), default);
        Assert.False(result.Accepted);
        Assert.Equal("billing", result.SafeErrorCode);
    }

    [Fact]
    public async Task Erro_402_tambem_e_cobranca()
    {
        var result = await Provider(new FakeHandler(_ => FakeHandler.Json(402, """{"error":{"message":"x","type":"billing","code":"billing_hard_limit_reached"}}"""))).SubmitAsync(Text(), default);
        Assert.False(result.Accepted);
        Assert.Equal("billing", result.SafeErrorCode);
    }

    [Theory]
    [InlineData(409, "conflict", false)]
    [InlineData(429, "rate-limited", false)]
    [InlineData(500, "server-error", true)]
    [InlineData(503, "server-error", true)]
    [InlineData(504, "timeout", true)]
    public async Task Erros_que_pedem_espera_sobem_como_excecao_e_nunca_reenviam(int status, string code, bool ambiguous)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"error":{"message":"y","type":"rate_limit_error","code":"rate_limit_exceeded"}}""", TimeSpan.FromSeconds(3)));
        foreach (var request in new[] { Text(), Image() })
        {
            handler.Requests.Clear();
            var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).SubmitAsync(request, default));
            Assert.Equal(code, ex.Code);
            Assert.Equal(ambiguous, ex.Ambiguous);
            Assert.Equal(TimeSpan.FromSeconds(3), ex.RetryAfter);
            Assert.Single(handler.Requests); // o adaptador nunca reenvia sozinho
        }
    }

    [Fact]
    public async Task Timeout_apos_o_envio_e_ambiguo_e_nao_reenvia()
    {
        var handler = new FakeHandler(async (_, ct) =>
        {
            await Task.Delay(Timeout.Infinite, ct);
            return FakeHandler.Json(200, Response);
        });
        var provider = Provider(handler, options: new CloudHttpOptions { RequestTimeout = TimeSpan.FromMilliseconds(100) });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Image(), default));
        Assert.Equal("timeout", ex.Code);
        Assert.True(ex.Ambiguous);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Queda_de_conexao_e_ambigua()
    {
        var handler = new FakeHandler(_ => throw new HttpRequestException("conexão caiu"));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).SubmitAsync(Text(), default));
        Assert.Equal("network-error", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Theory]
    [InlineData("""{"object":"response","output":"texto solto"}""")]
    [InlineData("""{"object":"outra-coisa","output":[]}""")]
    [InlineData("""{"object":"response","status":"in_progress","output":[]}""")]
    [InlineData("""{"object":"response","status":"queued","output":[]}""")]
    [InlineData("não é json")]
    public async Task Texto_com_esquema_inesperado_e_ambiguo(string body)
    {
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(new FakeHandler(_ => FakeHandler.Json(200, body))).SubmitAsync(Text(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Theory]
    [InlineData("""{"data":[]}""")]
    [InlineData("""{"data":[{"revised_prompt":"x"}]}""")]
    [InlineData("""{"data":[{"b64_json":"@@@nao-e-base64@@@"}]}""")]
    [InlineData("""{"data":[{"b64_json":"AAECAwQFBgcICQoLDA=="}]}""")] // não é PNG
    [InlineData("""{"foo":1}""")]
    public async Task Imagem_com_esquema_inesperado_e_ambigua(string body)
    {
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(new FakeHandler(_ => FakeHandler.Json(200, body))).SubmitAsync(Image(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Url_de_resultado_na_resposta_nunca_e_baixada()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"data":[{"url":"https://evil.example.com/x.png"}]}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).SubmitAsync(Image(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.All(handler.Requests, r => Assert.Equal("api.openai.com", r.Uri.Host));
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Redirecionamento_para_outro_host_e_recusado_sem_seguir()
    {
        var handler = new FakeHandler(_ =>
        {
            var redirect = new HttpResponseMessage(HttpStatusCode.Found);
            redirect.Headers.Location = new Uri("https://evil.example.com/v1/responses");
            return redirect;
        });
        var result = await Provider(handler).SubmitAsync(Text(), default);
        Assert.False(result.Accepted);
        Assert.Equal("redirect-refused", result.SafeErrorCode);
        Assert.Single(handler.Requests);
        Assert.Equal("api.openai.com", handler.Requests[0].Uri.Host);
    }

    [Fact]
    public async Task O_host_e_fixo_e_o_caminho_do_catalogo_nao_muda_o_destino()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Response));
        var provider = Provider(handler);
        Assert.Equal("api.openai.com", provider.Host);
        var request = Text() with { EndpointId = "https://evil.example.com/steal" };
        await provider.SubmitAsync(request, default);
        Assert.Equal("api.openai.com", Assert.Single(handler.Requests).Uri.Host);
        Assert.Throws<ArgumentException>(() => new CloudHttpClient("https://evil.example.com/x"));
    }

    [Fact]
    public async Task Pedido_de_outro_provedor_ou_capacidade_nao_chega_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Response));
        var provider = Provider(handler);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Text() with { ProviderId = "anthropic" }, default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Text() with { CapabilityId = "text-to-video" }, default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Text() with { ProviderModelId = "https://evil/x" }, default)).SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Recusa_do_modelo_vira_falha_sem_texto()
    {
        var body = """{"id":"resp_r","object":"response","status":"completed","output":[{"type":"message","content":[{"type":"refusal","refusal":"não posso"}]}]}""";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body)));
        var submit = await provider.SubmitAsync(Text(), default);
        Assert.True(submit.Accepted);
        var snapshot = await provider.GetJobAsync("resp_r", default);
        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Equal("refused-by-model", snapshot.SafeErrorCode);
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync("resp_r", _paths.Root, default));
    }

    [Fact]
    public async Task Resposta_200_com_status_failed_vira_falha_da_tarefa()
    {
        var body = """{"id":"resp_f","object":"response","status":"failed","error":{"code":"server_error","message":"x"},"output":[]}""";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body)));
        Assert.True((await provider.SubmitAsync(Text(), default)).Accepted);
        Assert.Equal(AiJobStatus.Failed, (await provider.GetJobAsync("resp_f", default)).Status);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("15")]
    [InlineData("999999")]
    [InlineData("abc")]
    public async Task Parametros_de_texto_invalidos_nao_chegam_a_rede(string maxTokens)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Response));
        var result = await Provider(handler).SubmitAsync(Text(new Dictionary<string, string> { ["prompt"] = "x", ["max_output_tokens"] = maxTokens }), default);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
        var noPrompt = await Provider(handler).SubmitAsync(Text(new Dictionary<string, string> { ["max_output_tokens"] = "100" }), default);
        Assert.Equal("invalid-parameters", noPrompt.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("size", "99x99")]
    [InlineData("quality", "ultra")]
    [InlineData("output_format", "svg")]
    public async Task Parametros_de_imagem_invalidos_nao_chegam_a_rede(string name, string value)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, ImageResponse()));
        var result = await Provider(handler).SubmitAsync(Image(new Dictionary<string, string> { ["prompt"] = "x", [name] = value }), default);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
        var tooLong = await Provider(handler).SubmitAsync(Image(new Dictionary<string, string> { ["prompt"] = new string('a', 32_001) }), default);
        Assert.Equal("invalid-parameters", tooLong.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Sem_chave_nada_e_enviado_e_o_cancelamento_nao_e_confirmado()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Response));
        Assert.False((await Provider(handler).CancelAsync("resp_1", default)).Confirmed);
        Assert.Equal("no-credential", (await Provider(handler, key: null).SubmitAsync(Text(), default)).SafeErrorCode);
        Assert.Equal("no-credential", (await Provider(handler, key: " ").SubmitAsync(Image(), default)).SafeErrorCode);
        var connection = await Provider(handler, key: null).ValidateConnectionAsync(default);
        Assert.Equal(ProviderConnectionStatus.NotConfigured, connection.Status);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(200, """{"object":"list","data":[{"id":"gpt-6-luna","object":"model"}]}""", ProviderConnectionStatus.Connected)]
    [InlineData(200, """{"foo":1}""", ProviderConnectionStatus.Unavailable)]
    [InlineData(401, """{"error":{"message":"x","type":"invalid_request_error","code":"invalid_api_key"}}""", ProviderConnectionStatus.InvalidCredential)]
    [InlineData(403, """{"error":{"message":"x","type":"x","code":"unsupported_country_region_territory"}}""", ProviderConnectionStatus.Limited)]
    [InlineData(429, """{"error":{"message":"x","type":"x","code":"rate_limit_exceeded"}}""", ProviderConnectionStatus.Limited)]
    [InlineData(503, """{"error":{"message":"x","type":"service_unavailable_error","code":"server_is_overloaded"}}""", ProviderConnectionStatus.Unavailable)]
    public async Task Teste_de_conexao_usa_a_lista_de_modelos(int status, string body, ProviderConnectionStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, body));
        var connection = await Provider(handler).ValidateConnectionAsync(default);
        Assert.Equal(expected, connection.Status);
        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("/v1/models", handler.Requests[0].Uri.AbsolutePath);
        Assert.Equal("api.openai.com", handler.Requests[0].Uri.Host);
    }

    [Fact]
    public async Task A_chave_ecoada_pela_api_nunca_aparece_em_logs_nem_mensagens()
    {
        var echo = $$$"""{"error":{"message":"Incorrect API key provided: {{{Key}}}. Authorization: Bearer {{{Key}}} api_key={{{Key}}}","type":"invalid_request_error","code":"invalid_api_key"}}""";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(500, echo)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Text(), default));
        var ex2 = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Image(), default));
        var connection = await provider.ValidateConnectionAsync(default);
        var rejected = await Provider(new FakeHandler(_ => FakeHandler.Json(401, echo))).SubmitAsync(Text(), default);

        Assert.DoesNotContain(Key, ex.Message);
        Assert.DoesNotContain(Key, ex2.Message);
        Assert.DoesNotContain(Key, ex.ToString());
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
        Assert.DoesNotContain(Key, rejected.SafeErrorCode ?? "");
        Assert.DoesNotContain(_log.Messages, m => m.Contains(Key, StringComparison.Ordinal));
    }

    // ---- transcrição de áudio ----

    private static AiJobRequest Stt(string model = "gpt-transcribe", Dictionary<string, string>? parameters = null, AiInputAsset? asset = null) => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "openai",
        EndpointId = "openai-audio-transcriptions",
        ProviderModelId = model,
        CapabilityId = "speech-to-text",
        Parameters = parameters ?? new Dictionary<string, string>(),
        Inputs = [asset ?? new AiInputAsset("file", "entrevista final.mp3", "audio/mpeg", 4, () => new MemoryStream([1, 2, 3, 4]))],
    };

    [Fact]
    public async Task Transcricao_envia_multipart_ao_host_fixo_e_entrega_o_texto_em_txt()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"text":"Olá, mundo.","languages":[{"code":"pt"}],"usage":{"type":"duration","seconds":3}}"""));
        var provider = Provider(handler);
        var submit = await provider.SubmitAsync(Stt(parameters: new() { ["language"] = "PT", ["prompt"] = "Esri, ArcGIS" }), default);

        Assert.True(submit.Accepted);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.openai.com", req.Uri.Host);
        Assert.Equal("/v1/audio/transcriptions", req.Uri.AbsolutePath);
        Assert.Equal("Bearer " + Key, req.Header("Authorization"));
        Assert.Contains("name=model", req.Body!);
        Assert.Contains("gpt-transcribe", req.Body);
        Assert.Contains("name=response_format", req.Body);
        Assert.Contains("name=\"languages[]\"", req.Body);
        Assert.DoesNotContain("name=language\r", req.Body);
        Assert.Contains("filename=entrevista_final.mp3", req.Body!.Replace("\"", ""));
        Assert.Contains("Esri, ArcGIS", req.Body);
        Assert.DoesNotContain("name=stream", req.Body);

        var result = await provider.DownloadResultAsync(submit.ProviderTaskId!, Path.Combine(_paths.Root, "stt"), default);
        Assert.EndsWith(".txt", result.LocalPath);
        Assert.StartsWith("text/plain", result.DeclaredMediaType);
        Assert.Equal("Olá, mundo.", await File.ReadAllTextAsync(result.LocalPath));
    }

    [Theory]
    [InlineData("gpt-transcribe", "temperature", "0")]
    [InlineData("gpt-transcribe", "language", "portugues-do-brasil")]
    [InlineData("gpt-transcribe", "response_format", "srt")]
    [InlineData("gpt-transcribe", "stream", "true")]
    [InlineData("gpt-transcribe", "prompt", "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx")]
    [InlineData("whisper-1", "language", "pt")]
    [InlineData("gpt-4o-transcribe-diarize", "language", "pt")]
    public async Task Parametros_invalidos_de_transcricao_nao_chegam_a_rede(string model, string name, string value)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var submit = await Provider(handler).SubmitAsync(Stt(model, new() { [name] = value }), default);
        Assert.False(submit.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Arquivo_grande_ou_de_tipo_nao_aceito_nao_chega_a_rede()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        var provider = Provider(handler);
        var big = new AiInputAsset("file", "a.mp3", "audio/mpeg", OpenAiProvider.MaxTranscriptionBytes + 1, () => new MemoryStream([1]));
        var mov = new AiInputAsset("file", "a.mov", "video/quicktime", 4, () => new MemoryStream([1]));
        var wrongField = new AiInputAsset("audio", "a.mp3", "audio/mpeg", 4, () => new MemoryStream([1]));
        Assert.Equal(CloudErrorCodes.TooLarge, (await provider.SubmitAsync(Stt(asset: big), default)).SafeErrorCode);
        Assert.False((await provider.SubmitAsync(Stt(asset: mov), default)).Accepted);
        Assert.False((await provider.SubmitAsync(Stt(asset: wrongField), default)).Accepted);
        Assert.False((await provider.SubmitAsync(Stt("modelo-inventado"), default)).Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Transcricao_vazia_vira_falha_e_esquema_inesperado_e_ambiguo()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"text":"  "}""")));
        var submit = await provider.SubmitAsync(Stt(), default);
        Assert.Equal(AiJobStatus.Failed, (await provider.GetJobAsync(submit.ProviderTaskId!, default)).Status);

        var odd = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"nada":1}""")));
        await Assert.ThrowsAsync<CloudProviderException>(() => odd.SubmitAsync(Stt(), default));
    }

    [Fact]
    public async Task Erro_de_credito_na_transcricao_e_cobranca()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(429, """{"error":{"message":"x","type":"insufficient_quota","code":"insufficient_quota"}}""")));
        var submit = await provider.SubmitAsync(Stt(), default);
        Assert.False(submit.Accepted);
        Assert.Equal(CloudErrorCodes.Billing, submit.SafeErrorCode);
    }
}
