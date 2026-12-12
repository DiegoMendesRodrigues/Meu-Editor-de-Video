// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

public sealed class ElevenLabsProviderTests : IDisposable
{
    private const string Key = "el-test-SEGREDO-123456";
    private readonly TempPaths _paths = new();
    private readonly ListLogger _log = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private ElevenLabsProvider Provider(FakeHandler handler, string? key = Key, CloudHttpOptions? options = null)
    {
        var provider = new ElevenLabsProvider(new FakeSecrets(key), handler, options, _log);
        _disposables.Add(provider);
        return provider;
    }

    private static readonly byte[] Mp3 = [.. "ID3"u8, 4, 0, 0, 0, 0, 0, 0, 1, 2, 3, 4];
    private static readonly byte[] Wav = [.. "RIFF"u8, 1, 0, 0, 0, .. "WAVE"u8, 1, 2];

    private static HttpResponseMessage Audio(byte[] data) => new(HttpStatusCode.OK) { Content = new ByteArrayContent(data) };

    private static AiJobRequest Speech(Dictionary<string, string>? parameters = null, string model = "eleven_multilingual_v2", string endpoint = "elevenlabs-text-to-speech") => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "elevenlabs",
        EndpointId = endpoint,
        ProviderModelId = model,
        CapabilityId = "text-to-speech",
        Parameters = parameters ?? new Dictionary<string, string> { ["text"] = "Olá, mundo.", ["voice_id"] = "21m00Tcm4TlvDq8ikWAM" },
    };

    private static AiJobRequest Transcribe(Dictionary<string, string>? parameters = null, IReadOnlyList<AiInputAsset>? inputs = null, string model = "scribe_v2") => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "elevenlabs",
        EndpointId = "elevenlabs-speech-to-text",
        ProviderModelId = model,
        CapabilityId = "speech-to-text",
        Parameters = parameters ?? new Dictionary<string, string>(),
        Inputs = inputs ?? [Asset()],
    };

    private static AiInputAsset Asset(string type = "audio/mpeg", long size = 4) =>
        new("audio", "fala do usuário.mp3", type, size, () => new MemoryStream([1, 2, 3, 4]));

    // ---- texto para voz ------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Texto_para_voz_envia_so_ao_host_fixo_com_o_cabecalho_proprio_e_grava_o_audio()
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        var provider = Provider(handler);
        var result = await provider.SubmitAsync(Speech(new Dictionary<string, string>
        { ["text"] = "Olá", ["voice_id"] = "voz123", ["output_format"] = "mp3_44100_64", ["language_code"] = "pt", ["seed"] = "42", ["apply_text_normalization"] = "on" }), default);

        Assert.True(result.Accepted);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.elevenlabs.io", req.Uri.Host);
        Assert.Equal("/v1/text-to-speech/voz123", req.Uri.AbsolutePath);
        Assert.Equal("?output_format=mp3_44100_64", req.Uri.Query);
        Assert.Equal(Key, req.Header("xi-api-key"));
        Assert.Null(req.Header("Authorization"));
        Assert.DoesNotContain("enable_logging", req.Uri.Query);
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("Olá", body.RootElement.GetProperty("text").GetString());
        Assert.Equal("eleven_multilingual_v2", body.RootElement.GetProperty("model_id").GetString());
        Assert.Equal(42, body.RootElement.GetProperty("seed").GetInt64());

        var snapshot = await provider.GetJobAsync(result.ProviderTaskId!, default);
        Assert.Equal(AiJobStatus.Completed, snapshot.Status);
        var file = await provider.DownloadResultAsync(result.ProviderTaskId!, Path.Combine(_paths.Root, "saida"), default);
        Assert.Equal("audio/mpeg", file.DeclaredMediaType);
        Assert.EndsWith(".mp3", file.LocalPath);
        Assert.Equal(Mp3, await File.ReadAllBytesAsync(file.LocalPath));
        Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(file.LocalPath)!, "*.parcial"));
    }

    [Fact]
    public async Task Wav_pedido_e_recebido_e_aceito_com_extensao_wav()
    {
        var provider = Provider(new FakeHandler(_ => Audio(Wav)));
        var result = await provider.SubmitAsync(Speech(new Dictionary<string, string> { ["text"] = "a", ["voice_id"] = "v1", ["output_format"] = "wav_24000" }), default);
        var file = await provider.DownloadResultAsync(result.ProviderTaskId!, _paths.Root, default);
        Assert.Equal("audio/wav", file.DeclaredMediaType);
        Assert.EndsWith(".wav", file.LocalPath);
    }

    [Fact]
    public async Task Nome_do_arquivo_e_seguro_e_nao_depende_de_dados_do_provedor()
    {
        var provider = Provider(new FakeHandler(_ => Audio(Mp3)));
        var result = await provider.SubmitAsync(Speech(), default);
        var file = await provider.DownloadResultAsync(result.ProviderTaskId!, _paths.Root, default);
        Assert.Equal(_paths.Root, Path.GetDirectoryName(file.LocalPath));
        Assert.Matches(@"^elevenlabs-tts-[0-9a-f]{32}\.mp3$", Path.GetFileName(file.LocalPath));
    }

    [Theory]
    [InlineData("""<html>erro</html>""")]
    [InlineData("""{"detail":"ok"}""")]
    [InlineData("MZ-executavel-disfarcado")]
    public async Task Audio_com_tipo_falso_e_recusado_como_ambiguo_pois_ja_foi_cobrado(string fake)
    {
        var provider = Provider(new FakeHandler(_ => Audio(Encoding.UTF8.GetBytes(fake))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Speech(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Audio_de_formato_diferente_do_pedido_e_recusado()
    {
        var provider = Provider(new FakeHandler(_ => Audio(Wav)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Speech(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Audio_grande_demais_e_recusado_como_ambiguo()
    {
        var big = new byte[2048];
        Mp3.CopyTo(big, 0);
        var provider = Provider(new FakeHandler(_ => Audio(big)), options: new CloudHttpOptions { MaxResponseBytes = 1024 });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Speech(), default));
        Assert.Equal("response-too-large", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Theory]
    [InlineData("voice_id", "../../v1/user")]
    [InlineData("voice_id", "a/b")]
    [InlineData("voice_id", "a?b=1")]
    [InlineData("voice_id", "")]
    [InlineData("output_format", "pcm_16000")]
    [InlineData("output_format", "mp3_1_2; x")]
    [InlineData("seed", "4294967296")]
    [InlineData("seed", "-1")]
    [InlineData("apply_text_normalization", "talvez")]
    [InlineData("language_code", "pt BR")]
    [InlineData("enable_logging", "false")]
    [InlineData("source_url", "https://evil.example/a.mp3")]
    public async Task Parametros_invalidos_ou_nao_documentados_nunca_chegam_a_rede(string name, string value)
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        var p = new Dictionary<string, string> { ["text"] = "x", ["voice_id"] = "voz1", [name] = value };
        var result = await Provider(handler).SubmitAsync(Speech(p), default);
        Assert.False(result.Accepted);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Texto_acima_do_limite_do_modelo_e_endpoint_ou_pedido_invalidos_nao_saem()
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        var provider = Provider(handler);
        var tooLong = new Dictionary<string, string> { ["text"] = new string('a', 5001), ["voice_id"] = "v" };
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Speech(tooLong, "eleven_v3"), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Speech(endpoint: "outro"), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Speech(new Dictionary<string, string> { ["voice_id"] = "v" }), default)).SafeErrorCode);
        Assert.Equal("invalid-parameters", (await provider.SubmitAsync(Speech(model: "../x"), default)).SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Sem_chave_nada_e_enviado()
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        var provider = Provider(handler, key: null);
        var result = await provider.SubmitAsync(Speech(), default);
        Assert.False(result.Accepted);
        Assert.Equal("no-credential", result.SafeErrorCode);
        Assert.Empty(handler.Requests);
        Assert.Equal(ProviderConnectionStatus.NotConfigured, (await provider.ValidateConnectionAsync(default)).Status);
    }

    // ---- erros ---------------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(400, "bad-request")]
    [InlineData(401, "unauthorized")]
    [InlineData(402, "billing")]
    [InlineData(403, "forbidden")]
    [InlineData(404, "not-found")]
    [InlineData(422, "validation")]
    public async Task Erros_definitivos_viram_envio_nao_aceito(int status, string code)
    {
        var body = status == 422
            ? """{"detail":[{"loc":["body","text"],"msg":"campo","type":"missing"}]}"""
            : $$$"""{"detail":{"type":"x","code":"insufficient_credits","message":"erro","status":"{{{status}}}","request_id":"r1"}}""";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, body)));
        var result = await provider.SubmitAsync(Speech(), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
    }

    [Fact]
    public async Task Limite_429_traz_retry_after_e_nao_e_ambiguo()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(429, """{"detail":{"type":"rate_limit_error","code":"concurrent_limit_exceeded","message":"muitas"}}""", TimeSpan.FromSeconds(9))));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Speech(), default));
        Assert.Equal("rate-limited", ex.Code);
        Assert.Equal(TimeSpan.FromSeconds(9), ex.RetryAfter);
        Assert.False(ex.Ambiguous);
        Assert.Contains("concurrent_limit_exceeded", ex.Message);
    }

    [Theory]
    [InlineData(500, "server-error")]
    [InlineData(503, "server-error")]
    public async Task Erro_5xx_no_envio_e_ambiguo_e_nao_e_repetido(int status, string code)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"detail":{"type":"internal_error","code":"internal_error","message":"falha"}}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).SubmitAsync(Speech(), default));
        Assert.Equal(code, ex.Code);
        Assert.True(ex.Ambiguous);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Timeout_no_envio_e_ambiguo()
    {
        var handler = new FakeHandler(async (_, ct) =>
        {
            await Task.Delay(Timeout.Infinite, ct);
            return Audio(Mp3);
        });
        var provider = Provider(handler, options: new CloudHttpOptions { RequestTimeout = TimeSpan.FromMilliseconds(100) });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Speech(), default));
        Assert.Equal("timeout", ex.Code);
        Assert.True(ex.Ambiguous);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Queda_de_conexao_no_envio_e_ambigua()
    {
        var provider = Provider(new FakeHandler((_, _) => throw new HttpRequestException("conexão caiu")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Speech(), default));
        Assert.Equal("network-error", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Redirecionamento_para_outro_host_e_recusado_sem_seguir()
    {
        var handler = new FakeHandler(_ =>
        {
            var r = new HttpResponseMessage(HttpStatusCode.Found);
            r.Headers.Location = new Uri("https://evil.example/captura");
            return r;
        });
        var result = await Provider(handler).SubmitAsync(Speech(), default);
        Assert.False(result.Accepted);
        Assert.Equal("redirect-refused", result.SafeErrorCode);
        Assert.Single(handler.Requests);
        Assert.All(handler.Requests, r => Assert.Equal("api.elevenlabs.io", r.Uri.Host));
    }

    [Fact]
    public async Task Resposta_200_vazia_ou_json_no_lugar_do_audio_e_esquema_inesperado()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, "{}")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Speech(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Saldo_e_o_que_resta_de_creditos_e_falha_vira_nulo()
    {
        var ok = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"character_count":1200,"character_limit":10000,"tier":"starter"}""")));
        Assert.Equal(new ProviderBalance(8800, ProviderBalance.Credits), await ok.GetBalanceAsync(default));
        Assert.Null(await Provider(new FakeHandler(_ => FakeHandler.Json(401, """{"detail":"x"}"""))).GetBalanceAsync(default));
        Assert.Null(await Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"tier":"free"}"""))).GetBalanceAsync(default));
    }

    [Fact]
    public async Task A_chave_nunca_aparece_em_logs_nem_em_mensagens()
    {
        var echo = $"{{\"detail\":{{\"type\":\"authentication_error\",\"code\":\"invalid_api_key\",\"message\":\"chave {Key} inválida; xi-api-key: {Key}\"}}}}";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(500, echo)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Speech(), default));
        var unauthorized = Provider(new FakeHandler(_ => FakeHandler.Json(401, echo)));
        var submit = await unauthorized.SubmitAsync(Speech(), default);
        var connection = await unauthorized.ValidateConnectionAsync(default);
        var missing = await Assert.ThrowsAsync<CloudProviderException>(() => provider.GetJobAsync("tts-inexistente", default));

        Assert.False(submit.Accepted);
        Assert.DoesNotContain(Key, ex.Message);
        Assert.DoesNotContain(Key, missing.Message);
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
        Assert.DoesNotContain(_log.Messages, m => m.Contains(Key, StringComparison.Ordinal));
    }

    // ---- voz para texto ------------------------------------------------------------------------------------------------

    private const string SttOk = """{"language_code":"pt","language_probability":0.99,"text":"Olá mundo","transcription_id":"tr_123","words":[{"text":"Olá","type":"word","start":0.0,"end":0.4,"speaker_id":"speaker_0","logprob":-0.1},{"text":" ","type":"spacing","start":0.4,"end":0.5},{"text":"mundo","type":"word","start":0.5,"end":0.9}]}""";

    [Fact]
    public async Task Transcricao_envia_multipart_ao_host_fixo_e_grava_json_normalizado()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SttOk));
        var provider = Provider(handler);
        var result = await provider.SubmitAsync(Transcribe(new Dictionary<string, string> { ["language_code"] = "pt", ["diarize"] = "true", ["timestamps_granularity"] = "word", ["num_speakers"] = "2" }), default);

        Assert.True(result.Accepted);
        Assert.Equal("stt-tr_123", result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.elevenlabs.io", req.Uri.Host);
        Assert.Equal("/v1/speech-to-text", req.Uri.AbsolutePath);
        Assert.Equal(Key, req.Header("xi-api-key"));
        Assert.Contains("name=model_id", req.Body);
        Assert.Contains("scribe_v2", req.Body);
        Assert.Contains("name=file", req.Body);
        Assert.DoesNotContain("webhook", req.Body);
        Assert.DoesNotContain("source_url", req.Body);
        Assert.DoesNotContain("enable_logging", req.Uri.Query);

        var file = await provider.DownloadResultAsync(result.ProviderTaskId!, Path.Combine(_paths.Root, "stt"), default);
        Assert.Equal("application/json", file.DeclaredMediaType);
        using var doc = JsonDocument.Parse(await File.ReadAllTextAsync(file.LocalPath));
        Assert.Equal("Olá mundo", doc.RootElement.GetProperty("text").GetString());
        Assert.Equal("pt", doc.RootElement.GetProperty("language_code").GetString());
        Assert.Equal(3, doc.RootElement.GetProperty("words").GetArrayLength());
        Assert.False(doc.RootElement.GetProperty("words")[0].TryGetProperty("logprob", out _));
    }

    [Theory]
    [InlineData("application/x-msdownload", 4)]
    [InlineData("audio/mpeg", 0)]
    [InlineData("audio/mpeg", 513L * 1024 * 1024)]
    public async Task Upload_recusa_tipo_e_tamanho_fora_do_limite(string type, long size)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SttOk));
        var result = await Provider(handler).SubmitAsync(Transcribe(inputs: [Asset(type, size)]), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("scribe_v1")]
    [InlineData("eleven_v3")]
    public async Task Modelo_de_transcricao_fora_da_lista_e_recusado(string model)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SttOk));
        var result = await Provider(handler).SubmitAsync(Transcribe(model: model), default);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("num_speakers", "33")]
    [InlineData("num_speakers", "0")]
    [InlineData("diarize", "sim")]
    [InlineData("timestamps_granularity", "palavra")]
    [InlineData("webhook", "true")]
    [InlineData("source_url", "https://evil.example/a.mp3")]
    public async Task Transcricao_com_parametros_invalidos_nunca_chega_a_rede(string name, string value)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, SttOk));
        var result = await Provider(handler).SubmitAsync(Transcribe(new Dictionary<string, string> { [name] = value }), default);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("""{"foo":"bar"}""")]
    [InlineData("""{"transcripts":[{"text":"a"}],"transcription_id":"x"}""")]
    [InlineData("""{"message":"ok","request_id":"r","transcription_id":"t"}""")]
    [InlineData("<html>erro</html>")]
    public async Task Transcricao_com_esquema_inesperado_e_ambigua(string body)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, body)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Transcribe(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Resposta_202_de_webhook_nao_pedido_e_ambigua()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(202, """{"message":"aceito","request_id":"r","transcription_id":"t"}""")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Transcribe(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Theory]
    [InlineData(401, "unauthorized")]
    [InlineData(422, "validation")]
    public async Task Transcricao_com_erro_definitivo_nao_e_aceita(int status, string code)
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(status, """{"detail":[{"loc":["body"],"msg":"x","type":"y"}]}""")));
        var result = await provider.SubmitAsync(Transcribe(), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
    }

    // ---- consulta, cancelamento, conexão -------------------------------------------------------------------------------

    [Theory]
    [InlineData("../../x")]
    [InlineData("a b")]
    [InlineData("")]
    public async Task Id_de_tarefa_invalido_e_recusado_antes_de_qualquer_coisa(string id)
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).GetJobAsync(id, default));
        await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync(id, _paths.Root, default));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Download_de_resultado_desconhecido_falha_e_cancelamento_nao_e_confirmado()
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        var provider = Provider(handler);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync("tts-nao-existe", _paths.Root, default));
        Assert.Equal("not-found", ex.Code);
        Assert.False((await provider.CancelAsync("tts-x", default)).Confirmed);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(200, """{"voices":[],"has_more":false}""", ProviderConnectionStatus.Connected)]
    [InlineData(200, """{"foo":1}""", ProviderConnectionStatus.Unavailable)]
    [InlineData(401, """{"detail":{"type":"authentication_error","code":"invalid_api_key","message":"x"}}""", ProviderConnectionStatus.InvalidCredential)]
    [InlineData(402, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(403, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(429, "{}", ProviderConnectionStatus.Limited)]
    [InlineData(500, "{}", ProviderConnectionStatus.Unavailable)]
    public async Task Teste_de_conexao_traduz_o_resultado_sem_expor_a_conta(int status, string body, ProviderConnectionStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, body));
        var connection = await Provider(handler).ValidateConnectionAsync(default);
        Assert.Equal(expected, connection.Status);
        Assert.Null(connection.AccountLabel);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.elevenlabs.io", req.Uri.Host);
        Assert.Equal("/v2/voices", req.Uri.AbsolutePath);
        Assert.Equal(Key, req.Header("xi-api-key"));
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
    }

    [Fact]
    public void Host_e_fixo_e_ids_sao_os_documentados()
    {
        using var provider = new ElevenLabsProvider(new FakeSecrets(Key));
        Assert.Equal("api.elevenlabs.io", provider.Host);
        Assert.Equal("elevenlabs", provider.ProviderId);
    }

    [Theory]
    [InlineData(new byte[] { 0x49, 0x44, 0x33, 4, 0, 0, 0, 0, 0, 0, 1, 2 }, ".mp3")]
    [InlineData(new byte[] { 0xFF, 0xFB, 0x90, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, ".mp3")]
    [InlineData(new byte[] { 0x4D, 0x5A, 0x90, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, null)]
    [InlineData(new byte[] { 0xFF, 0xE1, 0x90, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, null)]
    [InlineData(new byte[] { 1, 2, 3 }, null)]
    public void Assinatura_de_audio_decide_o_tipo_real(byte[] bytes, string? extension)
    {
        Assert.Equal(extension, ElevenLabsProvider.SniffAudio(bytes)?.Extension);
    }

    // ---- vídeo (assíncrono) ----------------------------------------------------------------------------------------------

    private static AiJobRequest VideoRequest(Dictionary<string, string>? parameters = null, IReadOnlyList<AiInputAsset>? inputs = null) => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "elevenlabs",
        EndpointId = "elevenlabs-video-flows",
        ProviderModelId = "bytedance-seedance-v2-mini",
        CapabilityId = "text-to-video",
        Parameters = parameters ?? new Dictionary<string, string> { ["prompt"] = "ondas na praia ao entardecer" },
        Inputs = inputs ?? [],
    };

    [Fact]
    public async Task Video_cria_a_geracao_com_quadro_inicial_embutido_e_devolve_so_o_id()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"gen_123","status":"pending"}"""));
        var frame = new AiInputAsset("start_frame", "quadro.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        var result = await Provider(handler).SubmitAsync(VideoRequest(new Dictionary<string, string>
        { ["prompt"] = "ondas", ["resolution"] = "480p", ["duration_secs"] = "6", ["generate_audio"] = "false", ["aspect_ratio"] = "16:9" }, [frame]), default);

        Assert.True(result.Accepted);
        Assert.Equal("video-gen_123", result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.elevenlabs.io", req.Uri.Host);
        Assert.Equal("/v1/flows/video", req.Uri.AbsolutePath);
        Assert.Equal(Key, req.Header("xi-api-key"));
        using var body = JsonDocument.Parse(req.Body!);
        var root = body.RootElement;
        Assert.Equal("bytedance-seedance-v2-mini", root.GetProperty("model_id").GetString());
        Assert.Equal(6, root.GetProperty("duration_secs").GetInt32());
        Assert.Equal(JsonValueKind.False, root.GetProperty("generate_audio").ValueKind);
        var start = root.GetProperty("start_frame");
        Assert.Equal("inline_base64", start.GetProperty("type").GetString());
        Assert.Equal("image/png", start.GetProperty("mime_type").GetString());
        Assert.Equal(Convert.ToBase64String([1, 2, 3, 4]), start.GetProperty("content_base64").GetString());
        Assert.False(root.TryGetProperty("webhook", out _));
        Assert.False(root.TryGetProperty("images", out _));
    }

    [Theory]
    [InlineData("webhook")]
    [InlineData("images")]
    [InlineData("model_id")]
    public async Task Video_recusa_parametros_fora_da_lista_antes_da_rede(string name)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"x","status":"pending"}"""));
        var result = await Provider(handler).SubmitAsync(VideoRequest(new Dictionary<string, string> { ["prompt"] = "p", [name] = "https://exemplo.test/x" }), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Video_recusa_arquivo_que_nao_e_quadro_e_imagem_de_tipo_ou_tamanho_invalido()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"x","status":"pending"}"""));
        var provider = Provider(handler);
        var wrongName = new AiInputAsset("documents", "a.png", "image/png", 4, () => new MemoryStream([1, 2, 3, 4]));
        var wrongType = new AiInputAsset("start_frame", "a.mp4", "video/mp4", 4, () => new MemoryStream([1, 2, 3, 4]));
        var tooBig = new AiInputAsset("start_frame", "a.png", "image/png", 19L * 1024 * 1024, () => new MemoryStream([1]));
        foreach (var asset in new[] { wrongName, wrongType, tooBig })
        {
            var result = await provider.SubmitAsync(VideoRequest(null, [asset]), default);
            Assert.False(result.Accepted);
        }
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Video_com_resposta_sem_id_e_ambigua_para_nao_haver_reenvio()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, """{"status":"pending"}""")));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(VideoRequest(), default));
        Assert.True(ex.Ambiguous);
    }

    [Theory]
    [InlineData("pending", AiJobStatus.Queued)]
    [InlineData("generating", AiJobStatus.Running)]
    [InlineData("completed", AiJobStatus.Completed)]
    public async Task Video_estados_da_geracao_sao_mapeados(string status, AiJobStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$"""{"id":"gen_1","status":"{{status}}"}"""));
        var snapshot = await Provider(handler).GetJobAsync("video-gen_1", default);
        Assert.Equal(expected, snapshot.Status);
        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, req.Method);
        Assert.Equal("/v1/flows/video/gen_1", req.Uri.AbsolutePath);
    }

    [Fact]
    public async Task Video_que_falhou_traz_so_o_motivo_documentado_e_nao_e_cobrado()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"gen_1","status":"failed","failure_reason":"moderated","error_message":"texto livre do provedor"}"""));
        var snapshot = await Provider(handler).GetJobAsync("video-gen_1", default);
        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Equal(0m, snapshot.ReportedCost);
        Assert.EndsWith("-moderated", snapshot.SafeErrorCode);
        Assert.DoesNotContain("texto livre", snapshot.SafeErrorCode);
    }

    [Fact]
    public async Task Video_download_grava_o_arquivo_sem_enviar_a_chave_e_so_do_host_da_api()
    {
        var handler = new FakeHandler(r => r.Uri.AbsolutePath.StartsWith("/v1/flows/video/", StringComparison.Ordinal)
            ? FakeHandler.Json(200, """{"id":"gen_1","status":"completed","content_mime_type":"video/mp4","content_url":"https://api.elevenlabs.io/assinado/v.mp4?sig=abc"}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([0, 0, 0, 24, 0x66, 0x74, 0x79, 0x70]) });
        var result = await Provider(handler).DownloadResultAsync("video-gen_1", Path.Combine(_paths.Root, "saida"), default);

        Assert.Equal("video/mp4", result.DeclaredMediaType);
        Assert.EndsWith("elevenlabs-video-gen_1.mp4", result.LocalPath);
        Assert.Equal(8, result.SizeBytes);
        var download = handler.Requests.Single(r => !r.Uri.AbsolutePath.StartsWith("/v1/flows/video/", StringComparison.Ordinal));
        Assert.Null(download.Header("xi-api-key"));
    }

    [Theory]
    [InlineData("https://exemplo.test/v.mp4", "video/mp4")]
    [InlineData("http://api.elevenlabs.io/v.mp4", "video/mp4")]
    [InlineData("https://api.elevenlabs.io/v.mp4", "application/x-msdownload")]
    public async Task Video_download_recusa_host_fora_da_lista_http_e_tipo_desconhecido(string url, string mime)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$"""{"id":"gen_1","status":"completed","content_mime_type":"{{mime}}","content_url":"{{url}}"}"""));
        await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync("video-gen_1", _paths.Root, default));
        Assert.DoesNotContain(handler.Requests, r => r.Uri.Host == "exemplo.test");
    }

    [Fact]
    public async Task Video_download_antes_de_concluir_diz_que_nao_esta_pronto()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"gen_1","status":"generating"}"""));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).DownloadResultAsync("video-gen_1", _paths.Root, default));
        Assert.Equal(CloudErrorCodes.NotReady, ex.Code);
    }

    [Fact]
    public async Task Video_cancelamento_nao_e_confirmado_porque_nao_ha_endpoint()
    {
        var result = await Provider(new FakeHandler(_ => FakeHandler.Json(200, "{}"))).CancelAsync("video-gen_1", default);
        Assert.False(result.Confirmed);
    }
    // ---- efeitos sonoros, música, troca de voz e isolamento --------------------------------------------------------------

    private static AiJobRequest Op(string endpoint, string model, string capability, Dictionary<string, string> parameters, IReadOnlyList<AiInputAsset>? inputs = null) => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "elevenlabs",
        EndpointId = endpoint,
        ProviderModelId = model,
        CapabilityId = capability,
        Parameters = parameters,
        Inputs = inputs ?? [],
    };

    [Fact]
    public async Task Efeitos_sonoros_enviam_o_corpo_documentado_e_gravam_o_audio_recebido()
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        var provider = Provider(handler);

        var result = await provider.SubmitAsync(Op("elevenlabs-sound-effects", "eleven_text_to_sound_v2", "sound-effects",
            new() { ["text"] = "passos na neve", ["duration_seconds"] = "4.5", ["prompt_influence"] = "0.6", ["loop"] = "true", ["output_format"] = "mp3_44100_96" }), default);

        Assert.True(result.Accepted);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("/v1/sound-generation", req.Uri.AbsolutePath);
        Assert.Equal("?output_format=mp3_44100_96", req.Uri.Query);
        Assert.Equal(Key, req.Header("xi-api-key"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("eleven_text_to_sound_v2", body.RootElement.GetProperty("model_id").GetString());
        Assert.Equal(4.5m, body.RootElement.GetProperty("duration_seconds").GetDecimal());
        Assert.True(body.RootElement.GetProperty("loop").GetBoolean());

        var file = await provider.DownloadResultAsync(result.ProviderTaskId!, Path.Combine(_paths.Root, "saida-sfx"), default);
        Assert.EndsWith(".mp3", file.LocalPath);
    }

    [Theory]
    [InlineData("duration_seconds", "31")]
    [InlineData("duration_seconds", "0.1")]
    [InlineData("prompt_influence", "1.5")]
    [InlineData("output_format", "pcm_44100")]
    public async Task Efeitos_sonoros_recusam_valor_fora_do_intervalo_sem_chamar_a_rede(string name, string value)
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        var result = await Provider(handler).SubmitAsync(Op("elevenlabs-sound-effects", "eleven_text_to_sound_v2", "sound-effects", new() { ["text"] = "chuva", [name] = value }), default);
        Assert.False(result.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Musica_usa_so_o_prompt_o_formato_automatico_e_nao_aceita_wav()
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        var provider = Provider(handler);

        var ok = await provider.SubmitAsync(Op("elevenlabs-music", "music_v2_5", "music-generation",
            new() { ["prompt"] = "piano calmo ao amanhecer", ["music_length_ms"] = "30000", ["force_instrumental"] = "true" }), default);
        Assert.True(ok.Accepted);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("/v1/music", req.Uri.AbsolutePath);
        Assert.Equal("", req.Uri.Query); // "auto": o provedor escolhe o formato
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("music_v2_5", body.RootElement.GetProperty("model_id").GetString());
        Assert.Equal(30000, body.RootElement.GetProperty("music_length_ms").GetInt64());
        Assert.False(body.RootElement.TryGetProperty("composition_plan", out _));

        var wav = await provider.SubmitAsync(Op("elevenlabs-music", "music_v2", "music-generation", new() { ["prompt"] = "x", ["output_format"] = "wav_48000" }), default);
        Assert.False(wav.Accepted);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Troca_de_voz_envia_o_audio_em_multipart_para_a_rota_voice_changer()
    {
        var handler = new FakeHandler(_ => Audio(Mp3));
        var provider = Provider(handler);

        var result = await provider.SubmitAsync(Op("elevenlabs-voice-changer", "eleven_multilingual_sts_v2", "voice-conversion",
            new() { ["voice_id"] = "voz123", ["remove_background_noise"] = "true", ["seed"] = "7" }, [Asset()]), default);

        Assert.True(result.Accepted);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("/v1/voice-changer/voz123", req.Uri.AbsolutePath);
        Assert.Contains("name=model_id", req.Body);
        Assert.Contains("eleven_multilingual_sts_v2", req.Body);
        Assert.Contains("name=remove_background_noise", req.Body);
        Assert.Contains("name=audio", req.Body);
    }

    [Fact]
    public async Task Isolamento_de_audio_envia_so_o_arquivo_e_recusa_dois_arquivos_ou_modelo_de_outra_rota()
    {
        var handler = new FakeHandler(_ => Audio(Wav));
        var provider = Provider(handler);

        var ok = await provider.SubmitAsync(Op("elevenlabs-audio-isolation", "audio-isolation", "audio-isolation", new(), [Asset()]), default);
        Assert.True(ok.Accepted);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("/v1/audio-isolation", req.Uri.AbsolutePath);
        Assert.Contains("name=audio", req.Body);
        var file = await provider.DownloadResultAsync(ok.ProviderTaskId!, Path.Combine(_paths.Root, "saida-iso"), default);
        Assert.EndsWith(".wav", file.LocalPath);

        var two = await provider.SubmitAsync(Op("elevenlabs-audio-isolation", "audio-isolation", "audio-isolation", new(), [Asset(), Asset()]), default);
        Assert.False(two.Accepted);
        var wrongModel = await provider.SubmitAsync(Op("elevenlabs-music", "music_v1", "music-generation", new() { ["prompt"] = "x" }), default);
        Assert.False(wrongModel.Accepted);
        Assert.Single(handler.Requests);
    }
    [Fact]
    public async Task Lista_as_vozes_da_conta_antes_das_da_biblioteca_seguindo_o_cursor()
    {
        var handler = new FakeHandler(r => r.Uri.Query.Contains("next_page_token=pag2")
            ? FakeHandler.Json(200, """{"voices":[{"voice_id":"vozC","name":"Clone da Ana","category":"cloned","labels":{"accent":"brasileiro"}},{"voice_id":"vozA","name":"Repetida","category":"premade"}],"has_more":false}""")
            : FakeHandler.Json(200, """{"voices":[{"voice_id":"vozA","name":"Adam","category":"premade","labels":{"gender":"male","accent":"american"}},{"voice_id":"../mau","name":"Inválida","category":"premade"}],"has_more":true,"next_page_token":"pag2"}"""));
        var provider = Provider(handler);
        Assert.True(provider.HasOptions("voice_id"));
        Assert.False(provider.HasOptions("text"));

        var options = await provider.GetOptionsAsync("voice_id", default);

        Assert.Equal([("vozC", "Clone da Ana (brasileiro)", true), ("vozA", "Adam (male, american)", false)], options.Select(o => (o.Value, o.Label, o.IsOwn)));
        Assert.All(handler.Requests, r =>
        {
            Assert.Equal("/v2/voices", r.Uri.AbsolutePath);
            Assert.Equal(Key, r.Header("xi-api-key"));
            Assert.Equal(HttpMethod.Get, r.Method);
        });
        Assert.Equal(2, handler.Requests.Count);
    }
}
