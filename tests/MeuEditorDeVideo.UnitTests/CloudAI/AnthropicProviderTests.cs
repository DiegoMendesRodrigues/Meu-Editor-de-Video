// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

public sealed class AnthropicProviderTests : IDisposable
{
    private const string Key = "sk-ant-test-SEGREDO-987654";
    private readonly TempPaths _paths = new();
    private readonly ListLogger _log = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private AnthropicProvider Provider(FakeHandler handler, string? key = Key, CloudHttpOptions? options = null)
    {
        var provider = new AnthropicProvider(new FakeSecrets(key), handler, options, _log);
        _disposables.Add(provider);
        return provider;
    }

    private static AiJobRequest Request(Dictionary<string, string>? parameters = null) => new()
    {
        JobId = Guid.NewGuid(),
        ProviderId = "anthropic",
        EndpointId = "anthropic-messages",
        ProviderModelId = "claude-haiku-5-5",
        CapabilityId = "text-generation",
        Parameters = parameters ?? new Dictionary<string, string> { ["prompt"] = "Resuma o roteiro em uma frase." },
    };

    private const string Message = """
        {"id":"msg_01Abc","type":"message","role":"assistant","model":"claude-haiku-5-5",
         "content":[{"type":"text","text":"Um "},{"type":"thinking","thinking":"x"},{"type":"text","text":"resumo."}],
         "stop_reason":"end_turn","usage":{"input_tokens":10,"output_tokens":5}}
        """;

    [Fact]
    public async Task Envio_monta_a_mensagem_com_os_cabecalhos_da_documentacao()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Message));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string>
        { ["prompt"] = "olá", ["system"] = "Seja breve.", ["max_tokens"] = "256" }), default);

        Assert.True(result.Accepted);
        Assert.Equal("msg_01Abc", result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("api.anthropic.com", req.Uri.Host);
        Assert.Equal("/v1/messages", req.Uri.AbsolutePath);
        Assert.Equal("Bearer " + Key, req.Header("Authorization"));
        Assert.Equal(AnthropicProvider.ApiVersion, req.Header("anthropic-version"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("claude-haiku-5-5", body.RootElement.GetProperty("model").GetString());
        Assert.Equal(256, body.RootElement.GetProperty("max_tokens").GetInt32());
        Assert.Equal("Seja breve.", body.RootElement.GetProperty("system").GetString());
        Assert.Equal("olá", body.RootElement.GetProperty("messages")[0].GetProperty("content").GetString());
    }

    [Fact]
    public async Task Resultado_concatena_os_blocos_de_texto_e_vira_arquivo()
    {
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(200, Message)));
        var submit = await provider.SubmitAsync(Request(), default);
        Assert.Equal(AiJobStatus.Completed, (await provider.GetJobAsync(submit.ProviderTaskId!, default)).Status);

        var result = await provider.DownloadResultAsync(submit.ProviderTaskId!, Path.Combine(_paths.Root, "saida"), default);
        Assert.Equal("Um resumo.", await File.ReadAllTextAsync(result.LocalPath));
        Assert.StartsWith("text/plain", result.DeclaredMediaType);
        await Assert.ThrowsAsync<CloudProviderException>(() => provider.DownloadResultAsync(submit.ProviderTaskId!, _paths.Root, default));
    }

    [Theory]
    [InlineData(400, "invalid_request_error", "bad-request")]
    [InlineData(401, "authentication_error", "unauthorized")]
    [InlineData(402, "billing_error", "billing")]
    [InlineData(403, "permission_error", "forbidden")]
    [InlineData(404, "not_found_error", "not-found")]
    [InlineData(413, "request_too_large", "request-too-large")]
    public async Task Erros_definitivos_da_api_viram_envio_nao_aceito(int status, string type, string code)
    {
        var body = $$"""{"type":"error","error":{"type":"{{type}}","message":"detalhe"},"request_id":"req_1"}""";
        var result = await Provider(new FakeHandler(_ => FakeHandler.Json(status, body))).SubmitAsync(Request(), default);
        Assert.False(result.Accepted);
        Assert.Equal(code, result.SafeErrorCode);
    }

    [Theory]
    [InlineData(409, "conflict", false)]
    [InlineData(429, "rate-limited", false)]
    [InlineData(500, "server-error", true)]
    [InlineData(529, "overloaded", true)]
    [InlineData(504, "timeout", true)]
    public async Task Erros_que_pedem_espera_sobem_como_excecao(int status, string code, bool ambiguous)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, """{"type":"error","error":{"type":"x","message":"y"}}""", TimeSpan.FromSeconds(3)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(handler).SubmitAsync(Request(), default));
        Assert.Equal(code, ex.Code);
        Assert.Equal(ambiguous, ex.Ambiguous);
        Assert.Equal(TimeSpan.FromSeconds(3), ex.RetryAfter);
    }

    [Fact]
    public async Task Timeout_apos_o_envio_e_ambiguo()
    {
        var handler = new FakeHandler(async (_, ct) =>
        {
            await Task.Delay(Timeout.Infinite, ct);
            return FakeHandler.Json(200, Message);
        });
        var provider = Provider(handler, options: new CloudHttpOptions { RequestTimeout = TimeSpan.FromMilliseconds(100) });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        Assert.Equal("timeout", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Theory]
    [InlineData("""{"type":"message","content":"texto solto"}""")]
    [InlineData("""{"type":"message","id":"m","content":[]}""")]
    [InlineData("""{"type":"outra-coisa","content":[{"type":"text","text":"a"}]}""")]
    [InlineData("não é json")]
    public async Task Esquema_inesperado_e_ambiguo(string body)
    {
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => Provider(new FakeHandler(_ => FakeHandler.Json(200, body))).SubmitAsync(Request(), default));
        Assert.Equal("unexpected-schema", ex.Code);
        Assert.True(ex.Ambiguous);
    }

    [Fact]
    public async Task Recusa_do_modelo_vira_falha_sem_texto()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, """{"id":"msg_r","type":"message","content":[],"stop_reason":"refusal"}"""));
        var provider = Provider(handler);
        var submit = await provider.SubmitAsync(Request(), default);
        Assert.True(submit.Accepted);
        var snapshot = await provider.GetJobAsync("msg_r", default);
        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Equal("refused-by-model", snapshot.SafeErrorCode);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("99999")]
    [InlineData("abc")]
    public async Task Parametros_invalidos_nao_chegam_a_rede(string maxTokens)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Message));
        var result = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string> { ["prompt"] = "x", ["max_tokens"] = maxTokens }), default);
        Assert.False(result.Accepted);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
        var noPrompt = await Provider(handler).SubmitAsync(Request(new Dictionary<string, string> { ["max_tokens"] = "10" }), default);
        Assert.Equal("invalid-parameters", noPrompt.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Cancelamento_nao_e_confirmado_e_sem_chave_nada_e_enviado()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, Message));
        Assert.False((await Provider(handler).CancelAsync("msg_1", default)).Confirmed);
        var result = await Provider(handler, key: null).SubmitAsync(Request(), default);
        Assert.Equal("no-credential", result.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(200, """{"data":[{"id":"claude-haiku-5-5"}],"has_more":false}""", ProviderConnectionStatus.Connected)]
    [InlineData(200, """{"foo":1}""", ProviderConnectionStatus.Unavailable)]
    [InlineData(401, """{"type":"error","error":{"type":"authentication_error","message":"x"}}""", ProviderConnectionStatus.InvalidCredential)]
    [InlineData(403, """{"type":"error","error":{"type":"permission_error","message":"x"}}""", ProviderConnectionStatus.Limited)]
    [InlineData(429, """{"type":"error","error":{"type":"rate_limit_error","message":"x"}}""", ProviderConnectionStatus.Limited)]
    [InlineData(529, """{"type":"error","error":{"type":"overloaded_error","message":"x"}}""", ProviderConnectionStatus.Unavailable)]
    public async Task Teste_de_conexao_usa_a_lista_de_modelos(int status, string body, ProviderConnectionStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(status, body));
        var connection = await Provider(handler).ValidateConnectionAsync(default);
        Assert.Equal(expected, connection.Status);
        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("/v1/models", handler.Requests[0].Uri.AbsolutePath);
    }

    [Fact]
    public async Task A_chave_ecoada_pela_api_nunca_aparece_em_logs_nem_mensagens()
    {
        var echo = $$$"""{"type":"error","error":{"type":"authentication_error","message":"invalid x-api-key {{{Key}}} Bearer {{{Key}}}"}}""";
        var provider = Provider(new FakeHandler(_ => FakeHandler.Json(500, echo)));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => provider.SubmitAsync(Request(), default));
        var connection = await provider.ValidateConnectionAsync(default);

        Assert.DoesNotContain(Key, ex.Message);
        Assert.DoesNotContain(Key, connection.SafeErrorMessage ?? "");
        Assert.DoesNotContain(_log.Messages, m => m.Contains(Key, StringComparison.Ordinal));
    }
}
