// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using MeuEditorDeVideo.CloudAIEngine.Http;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

public class CloudHttpTests
{
    private const string Host = "api.exemplo.test";

    private static CloudHttpClient Client(FakeHandler handler, CloudHttpOptions? options = null) => new(Host, options, handler);

    [Theory]
    [InlineData("https://evil.example/x")]
    [InlineData("//evil.example/x")]
    [InlineData("/a/../b")]
    [InlineData("relativo")]
    [InlineData("/a?b=c")]
    [InlineData("/a\\b")]
    public async Task Caminho_fora_do_padrao_e_recusado_antes_de_qualquer_envio(string path)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        using var client = Client(handler);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => client.SendAsync(HttpMethod.Get, path, null, null, null, null, default));
        Assert.Equal(CloudErrorCodes.InvalidPath, ex.Code);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Destino_e_sempre_o_host_fixo_em_https()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "{}"));
        using var client = Client(handler);
        await client.SendAsync(HttpMethod.Get, "/v1/x", "a=1", null, new Dictionary<string, string> { ["Authorization"] = "Bearer k" }, "k", default);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(Uri.UriSchemeHttps, request.Uri.Scheme);
        Assert.Equal(Host, request.Uri.Host);
        Assert.Equal("/v1/x", request.Uri.AbsolutePath);
    }

    [Theory]
    [InlineData("https://host.com")]
    [InlineData("host")]
    [InlineData("a.com/x")]
    [InlineData("")]
    public void Host_precisa_ser_so_um_nome(string host) => Assert.Throws<ArgumentException>(() => new CloudHttpClient(host));

    [Fact]
    public async Task Redirecionamento_e_recusado()
    {
        var handler = new FakeHandler(_ =>
        {
            var r = new HttpResponseMessage(HttpStatusCode.Found);
            r.Headers.Location = new Uri("https://evil.example/");
            return r;
        });
        using var client = Client(handler);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => client.SendAsync(HttpMethod.Get, "/x", null, null, null, null, default));
        Assert.Equal(CloudErrorCodes.RedirectRefused, ex.Code);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Resposta_maior_que_o_limite_e_recusada()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, new string('x', 5000)));
        using var client = Client(handler, new CloudHttpOptions { MaxResponseBytes = 1000 });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => client.SendAsync(HttpMethod.Get, "/x", null, null, null, null, default));
        Assert.Equal(CloudErrorCodes.ResponseTooLarge, ex.Code);
    }

    [Fact]
    public async Task Timeout_e_ambiguo_e_cancelamento_do_usuario_propaga()
    {
        var handler = new FakeHandler(async (_, ct) =>
        {
            await Task.Delay(Timeout.Infinite, ct);
            return FakeHandler.Json(200, "{}");
        });
        using var client = Client(handler, new CloudHttpOptions { RequestTimeout = TimeSpan.FromMilliseconds(100) });
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => client.SendAsync(HttpMethod.Get, "/x", null, null, null, null, default));
        Assert.Equal(CloudErrorCodes.Timeout, ex.Code);
        Assert.True(ex.Ambiguous);

        // limite longo no segundo cliente: o cancelamento do usuário (50 ms) não pode perder a corrida para o prazo da requisição em máquinas lentas
        using var patient = Client(handler, new CloudHttpOptions { RequestTimeout = TimeSpan.FromSeconds(30) });
        using var cts = new CancellationTokenSource(50);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => patient.SendAsync(HttpMethod.Get, "/x", null, null, null, null, cts.Token));
    }

    [Fact]
    public async Task Queda_de_conexao_e_ambigua_e_nao_vaza_a_chave()
    {
        var handler = new FakeHandler((_, _) => throw new HttpRequestException("falha com Bearer sk-test-SEGREDO1234 no meio"));
        using var client = Client(handler);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => client.SendAsync(HttpMethod.Get, "/x", null, null, null, "sk-test-SEGREDO1234", default));
        Assert.Equal(CloudErrorCodes.Network, ex.Code);
        Assert.True(ex.Ambiguous);
        Assert.DoesNotContain("SEGREDO1234", ex.Message);
    }

    [Fact]
    public async Task Retry_After_em_segundos_e_em_data_com_teto()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(429, "{}", TimeSpan.FromSeconds(7)));
        using var client = Client(handler);
        Assert.Equal(TimeSpan.FromSeconds(7), (await client.SendAsync(HttpMethod.Get, "/x", null, null, null, null, default)).RetryAfter);

        var longWait = new FakeHandler(_ => FakeHandler.Json(429, "{}", TimeSpan.FromDays(3)));
        using var capped = Client(longWait);
        Assert.Equal(TimeSpan.FromHours(1), (await capped.SendAsync(HttpMethod.Get, "/x", null, null, null, null, default)).RetryAfter);

        var dated = new FakeHandler(_ =>
        {
            var r = FakeHandler.Json(503, "{}");
            r.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(DateTimeOffset.UtcNow.AddSeconds(30));
            return r;
        });
        using var withDate = Client(dated);
        var wait = (await withDate.SendAsync(HttpMethod.Get, "/x", null, null, null, null, default)).RetryAfter;
        Assert.InRange(wait!.Value.TotalSeconds, 20, 31);
    }

    [Fact]
    public async Task Download_so_de_host_permitido_e_https()
    {
        using var paths = new TempPaths();
        var handler = new FakeHandler(_ => FakeHandler.Json(200, "x"));
        var allowed = new HashSet<string> { "cdn.ok.test" };
        var dest = Path.Combine(paths.Root, "a.bin");
        foreach (var url in new[] { "https://evil.test/a.png", "http://cdn.ok.test/a.png", "https://cdn.ok.test:8443/a.png" })
        {
            var ex = await Assert.ThrowsAsync<CloudProviderException>(() => CloudHttpClient.DownloadAsync(handler, new Uri(url), allowed, dest, 100, new CloudHttpOptions(), default));
            Assert.Equal(CloudErrorCodes.HostNotAllowed, ex.Code);
        }
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Download_nao_envia_credencial_e_grava_arquivo_inteiro()
    {
        using var paths = new TempPaths();
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2, 3, 4]) });
        var dest = Path.Combine(paths.Root, "ok.bin");
        var size = await CloudHttpClient.DownloadAsync(handler, new Uri("https://cdn.ok.test/a.png"), new HashSet<string> { "cdn.ok.test" }, dest, 100, new CloudHttpOptions(), default);
        Assert.Equal(4, size);
        Assert.Equal([1, 2, 3, 4], await File.ReadAllBytesAsync(dest));
        Assert.Null(handler.Requests[0].Header("Authorization"));
        Assert.False(File.Exists(dest + ".parcial"));
    }

    [Fact]
    public async Task Download_parcial_e_recusado_e_nao_deixa_arquivo()
    {
        using var paths = new TempPaths();
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ShortContent([1, 2, 3, 4, 5], 10) });
        var dest = Path.Combine(paths.Root, "parcial.bin");
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() =>
            CloudHttpClient.DownloadAsync(handler, new Uri("https://cdn.ok.test/a.png"), new HashSet<string> { "cdn.ok.test" }, dest, 100, new CloudHttpOptions(), default));
        Assert.Equal(CloudErrorCodes.PartialDownload, ex.Code);
        Assert.False(File.Exists(dest));
        Assert.False(File.Exists(dest + ".parcial"));
    }

    [Fact]
    public async Task Download_acima_do_limite_e_recusado()
    {
        using var paths = new TempPaths();
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(new byte[500]) });
        var dest = Path.Combine(paths.Root, "grande.bin");
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() =>
            CloudHttpClient.DownloadAsync(handler, new Uri("https://cdn.ok.test/a.png"), new HashSet<string> { "cdn.ok.test" }, dest, 100, new CloudHttpOptions(), default));
        Assert.Equal(CloudErrorCodes.ResponseTooLarge, ex.Code);
        Assert.False(File.Exists(dest));
    }

    [Theory]
    [InlineData(404)]
    [InlineData(500)]
    public async Task Download_com_status_de_erro_falha_com_codigo(int status)
    {
        using var paths = new TempPaths();
        var handler = new FakeHandler(_ => new HttpResponseMessage((HttpStatusCode)status));
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() =>
            CloudHttpClient.DownloadAsync(handler, new Uri("https://cdn.ok.test/a.png"), new HashSet<string> { "cdn.ok.test" }, Path.Combine(paths.Root, "x"), 100, new CloudHttpOptions(), default));
        Assert.Equal(CloudErrorCodes.FromStatus(status), ex.Code);
    }

    [Fact]
    public void Redacao_remove_chaves_tokens_e_segredos_informados()
    {
        var text = "Authorization: Bearer abc.def-123 x-api-key=sk-ant-ABCDEFGH1234 {\"api_key\":\"zzz999\"} segredo-literal-77";
        var redacted = CloudRedaction.Redact(text, "segredo-literal-77");
        Assert.DoesNotContain("abc.def-123", redacted);
        Assert.DoesNotContain("ABCDEFGH1234", redacted);
        Assert.DoesNotContain("zzz999", redacted);
        Assert.DoesNotContain("segredo-literal-77", redacted);
        Assert.Contains(CloudRedaction.Mask, redacted);
    }

    [Fact]
    public void Cabecalhos_sensiveis_viram_mascara_no_log()
    {
        Assert.Equal("authorization: ***", CloudRedaction.HeaderForLog("authorization", "Bearer x"));
        Assert.Equal("X-Api-Key: ***", CloudRedaction.HeaderForLog("X-Api-Key", "abc"));
        Assert.Equal("Accept: application/json", CloudRedaction.HeaderForLog("Accept", "application/json"));
    }

    [Fact]
    public void Snippet_limita_o_tamanho_e_tira_quebras_de_linha()
    {
        var s = CloudRedaction.Snippet(new string('a', 500) + "\nfim", 50);
        Assert.True(s.Length <= 51);
        Assert.DoesNotContain('\n', s);
    }

    [Theory]
    [InlineData(400, "bad-request", false)]
    [InlineData(401, "unauthorized", false)]
    [InlineData(403, "forbidden", false)]
    [InlineData(404, "not-found", false)]
    [InlineData(409, "conflict", true)]
    [InlineData(429, "rate-limited", true)]
    [InlineData(500, "server-error", true)]
    [InlineData(529, "overloaded", true)]
    public void Status_http_vira_codigo_seguro_e_marca_o_que_vale_repetir(int status, string code, bool retryable)
    {
        Assert.Equal(code, CloudErrorCodes.FromStatus(status));
        Assert.Equal(retryable, CloudErrorCodes.IsRetryable(status));
    }
}
