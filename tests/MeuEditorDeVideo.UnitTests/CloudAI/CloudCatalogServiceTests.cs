// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Security.Cryptography;
using System.Text;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Core.Updates;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

public sealed class CloudCatalogServiceTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 12, 0, 0, TimeSpan.Zero);
    private readonly TempPaths _paths = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private CloudCatalogService Service(FakeHandler? handler = null)
    {
        var s = new CloudCatalogService(_paths, handler, () => Now);
        _disposables.Add(s);
        return s;
    }

    private string CacheFile => Path.Combine(_paths.LocalData, "nuvem", "catalogo.json");

    private static CloudCatalog Embedded => CloudCatalogService.LoadEmbedded();

    private static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    /// <summary>Site falso: index.json com o item cloudCatalog e o arquivo do catálogo.</summary>
    private static FakeHandler Site(byte[] file, long? version = null, string? sha = null, long? size = null, string name = "catalogo-ia.json", Func<RecordedRequest, HttpResponseMessage?>? custom = null)
    {
        var catalog = CloudCatalogJson.Parse(file);
        var index = $$$"""{"format":1,"packs":[],"cloudCatalog":{"version":{{{version ?? catalog.Version}}},"file":"{{{name}}}","size":{{{size ?? file.Length}}},"sha256":"{{{sha ?? Sha(file)}}}"}}""";
        return new FakeHandler(r =>
        {
            if (custom?.Invoke(r) is { } c) return c;
            if (r.Uri.AbsolutePath == "/languages/index.json") return FakeHandler.Json(200, index);
            if (r.Uri.AbsolutePath == "/languages/" + name) return new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new ByteArrayContent(file) };
            return new HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
        });
    }

    private static byte[] Bytes(CloudCatalog c) => CloudCatalogJson.ToBytes(c);

    private static CloudCatalog Next(long version, Func<CloudCatalog, CloudCatalog>? change = null)
    {
        var c = Embedded with { Version = version, UpdatedAt = Now };
        return change is null ? c : change(c);
    }

    // ---- catálogo-base --------------------------------------------------------------------------------------------------

    [Fact]
    public void Catalogo_base_embutido_e_valido_e_nao_habilita_nada_sem_validacao_real()
    {
        var catalog = Embedded;
        Assert.Empty(CloudCatalogValidator.Validate(catalog, Now));
        Assert.Null(catalog.Assinatura);
        Assert.All(catalog.Endpoints, e =>
        {
            Assert.Null(e.ValidatedAt); // sem chave de teste real nesta fase: nenhuma capacidade disponível
            Assert.All(e.Capabilities, c => Assert.NotEqual(CloudAvailability.Available, c.Availability));
            Assert.True(CloudCatalogValidator.IsRelativePath(e.Path));
        });
        Assert.All(catalog.Accesses, a => Assert.NotEqual(CloudAvailability.Available, a.Availability));
        Assert.Contains(catalog.Providers, p => p.Id == "kie-ai");
        Assert.Contains(catalog.Providers, p => p.Id == "anthropic");
    }

    [Fact]
    public void Catalogo_base_nao_traz_url_de_execucao_so_dados()
    {
        var text = Encoding.UTF8.GetString(Bytes(Embedded));
        Assert.DoesNotContain("api.kie.ai", text);
        Assert.DoesNotContain("api.anthropic.com", text);
        Assert.DoesNotContain("redpandaai", text);
    }

    [Fact]
    public void Sem_cache_o_catalogo_em_uso_e_o_embutido()
    {
        var service = Service();
        Assert.Equal(CloudCatalogOrigin.Embedded, service.Origin);
        Assert.Equal(Embedded.Version, service.Current.Version);
    }

    // ---- atualização remota ---------------------------------------------------------------------------------------------

    [Fact]
    public async Task Atualizacao_valida_troca_o_catalogo_grava_o_cache_e_sobrevive_a_reinicio()
    {
        var file = Bytes(Next(Embedded.Version + 7));
        var handler = Site(file);
        var service = Service(handler);
        var result = await service.UpdateAsync();

        Assert.Equal(CloudCatalogUpdateStatus.Updated, result.Status);
        Assert.Equal(Embedded.Version + 7, service.Current.Version);
        Assert.Equal(CloudCatalogOrigin.Remote, service.Origin);
        Assert.True(File.Exists(CacheFile));
        Assert.All(handler.Requests, r =>
        {
            Assert.Equal(UpdateEndpoints.Host, r.Uri.Host);
            Assert.Equal(Uri.UriSchemeHttps, r.Uri.Scheme);
        });

        var restarted = Service();
        Assert.Equal(Embedded.Version + 7, restarted.Current.Version);
        Assert.Equal(CloudCatalogOrigin.LocalCache, restarted.Origin);
    }

    [Fact]
    public async Task Cache_guarda_o_ultimo_valido_anterior()
    {
        var service = Service(Site(Bytes(Next(Embedded.Version + 10))));
        await service.UpdateAsync();
        var second = Service(Site(Bytes(Next(Embedded.Version + 11))));
        await second.UpdateAsync();
        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(CacheFile));
        Assert.Equal(Embedded.Version + 11, doc.RootElement.GetProperty("current").GetProperty("version").GetInt64());
        Assert.Equal(Embedded.Version + 10, doc.RootElement.GetProperty("lastValid").GetProperty("version").GetInt64());
    }

    [Fact]
    public async Task Hash_diferente_e_recusado_e_o_catalogo_atual_continua()
    {
        var service = Service(Site(Bytes(Next(Embedded.Version + 7)), sha: new string('a', 64)));
        var result = await service.UpdateAsync();
        Assert.Equal(CloudCatalogUpdateStatus.Rejected, result.Status);
        Assert.Equal(Embedded.Version, service.Current.Version);
        Assert.False(File.Exists(CacheFile));
    }

    [Fact]
    public async Task Tamanho_diferente_do_informado_e_recusado()
    {
        var file = Bytes(Next(Embedded.Version + 7));
        var result = await Service(Site(file, size: file.Length + 1)).UpdateAsync();
        Assert.Equal(CloudCatalogUpdateStatus.Rejected, result.Status);
    }

    [Fact]
    public async Task Versao_anterior_e_recusada_e_a_mesma_versao_e_so_atual()
    {
        var service = Service(Site(Bytes(Next(Embedded.Version + 10))));
        Assert.Equal(CloudCatalogUpdateStatus.Updated, (await service.UpdateAsync()).Status);

        var older = new CloudCatalogService(_paths, Site(Bytes(Next(Embedded.Version + 8))), () => Now);
        _disposables.Add(older);
        var rejected = await older.UpdateAsync();
        Assert.Equal(CloudCatalogUpdateStatus.Rejected, rejected.Status);
        Assert.Equal(Embedded.Version + 10, older.Current.Version);

        var same = new CloudCatalogService(_paths, Site(Bytes(Next(Embedded.Version + 10))), () => Now);
        _disposables.Add(same);
        Assert.Equal(CloudCatalogUpdateStatus.UpToDate, (await same.UpdateAsync()).Status);
    }

    [Fact]
    public async Task Versao_do_arquivo_diferente_da_do_indice_e_recusada()
    {
        var result = await Service(Site(Bytes(Next(Embedded.Version + 9)), version: Embedded.Version + 8)).UpdateAsync();
        Assert.Equal(CloudCatalogUpdateStatus.Rejected, result.Status);
    }

    [Fact]
    public async Task Catalogo_vencido_e_recusado()
    {
        var expired = Next(Embedded.Version + 7, c => c with { ValidUntil = Now.AddDays(-1) });
        var service = Service(Site(Bytes(expired)));
        var result = await service.UpdateAsync();
        Assert.Equal(CloudCatalogUpdateStatus.Rejected, result.Status);
        Assert.Contains("vencido", result.Message);
    }

    [Fact]
    public async Task Catalogo_que_tenta_mudar_o_destino_e_recusado()
    {
        var hostile = Next(Embedded.Version + 7, c => c with
        {
            Endpoints = [.. c.Endpoints.Select(e => e.Id == "anthropic-messages" ? e with { Path = "https://evil.example/v1/messages" } : e)],
        });
        var service = Service(Site(Bytes(hostile)));
        var result = await service.UpdateAsync();
        Assert.Equal(CloudCatalogUpdateStatus.Rejected, result.Status);
        Assert.Equal(Embedded.Version, service.Current.Version);
    }

    [Fact]
    public async Task Json_malformado_ou_com_enum_desconhecido_e_recusado_sem_executar_nada()
    {
        var next = Embedded.Version + 20;
        foreach (var json in new[] { "{ nao e json", $$"""{"schemaVersion":1,"version":{{next}},"updatedAt":"2026-12-06T00:00:00Z","providers":[{"id":"x"}]}""" })
        {
            var file = Encoding.UTF8.GetBytes(json);
            var index = $$$"""{"cloudCatalog":{"version":{{{next}}},"file":"c.json","size":{{{file.Length}}},"sha256":"{{{Sha(file)}}}"}}""";
            var handler = new FakeHandler(r => r.Uri.AbsolutePath.EndsWith("index.json", StringComparison.Ordinal)
                ? FakeHandler.Json(200, index) : new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new ByteArrayContent(file) });
            var result = await Service(handler).UpdateAsync();
            Assert.Equal(CloudCatalogUpdateStatus.Rejected, result.Status);
        }
    }

    [Fact]
    public async Task Campo_assinatura_e_reservado_e_ainda_nao_verificado()
    {
        var service = Service(Site(Bytes(Next(Embedded.Version + 7, c => c with { Assinatura = "qualquer-coisa" }))));
        Assert.Equal(CloudCatalogUpdateStatus.Updated, (await service.UpdateAsync()).Status);
        Assert.Equal("qualquer-coisa", service.Current.Assinatura);
    }

    [Fact]
    public async Task Variacao_grande_de_preco_gera_alerta_mas_nao_bloqueia()
    {
        var pricey = Next(Embedded.Version + 7, c => c with
        {
            PricingProfiles = [.. c.PricingProfiles.Select(p => p.Id == "kie-ai-credits" ? p with { Metrics = [.. p.Metrics.Select(m => m with { UnitPrice = m.UnitPrice * 10 })] } : p)],
        });
        var result = await Service(Site(Bytes(pricey))).UpdateAsync();
        Assert.Equal(CloudCatalogUpdateStatus.Updated, result.Status);
        Assert.Contains(result.Warnings, w => w.Contains("kie-ai-credits/credit", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Site_sem_item_de_catalogo_ou_sem_indice_nao_muda_nada()
    {
        var empty = new FakeHandler(_ => FakeHandler.Json(200, """{"format":1,"packs":[]}"""));
        Assert.Equal(CloudCatalogUpdateStatus.UpToDate, (await Service(empty).UpdateAsync()).Status);
        var notFound = new FakeHandler(_ => new HttpResponseMessage(System.Net.HttpStatusCode.NotFound));
        Assert.Equal(CloudCatalogUpdateStatus.UpToDate, (await Service(notFound).UpdateAsync()).Status);
    }

    [Fact]
    public async Task Item_do_indice_fora_do_padrao_e_recusado_sem_baixar_o_arquivo()
    {
        foreach (var item in new[]
        {
            """{"version":0,"file":"c.json","size":10,"sha256":"%H"}""",
            """{"version":9,"file":"../c.json","size":10,"sha256":"%H"}""",
            """{"version":9,"file":"https://evil.example/c.json","size":10,"sha256":"%H"}""",
            """{"version":9,"file":"c.json","size":10,"sha256":"curto"}""",
            """{"version":9,"file":"c.json","size":99999999,"sha256":"%H"}""",
        })
        {
            var json = "{\"cloudCatalog\":" + item.Replace("%H", new string('b', 64)) + "}";
            var handler = new FakeHandler(_ => FakeHandler.Json(200, json));
            var result = await Service(handler).UpdateAsync();
            Assert.Equal(CloudCatalogUpdateStatus.Rejected, result.Status);
            Assert.Single(handler.Requests);
        }
    }

    [Fact]
    public async Task Sem_rede_o_catalogo_atual_continua_e_nada_quebra()
    {
        var handler = new FakeHandler((_, _) => throw new HttpRequestException("sem rede"));
        var service = Service(handler);
        var result = await service.UpdateAsync();
        Assert.Equal(CloudCatalogUpdateStatus.Unavailable, result.Status);
        Assert.Equal(Embedded.Version, service.Current.Version);
    }

    [Fact]
    public async Task Site_com_erro_5xx_e_indisponivel_e_cancelamento_propaga()
    {
        var down = new FakeHandler(_ => new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable));
        Assert.Equal(CloudCatalogUpdateStatus.Unavailable, (await Service(down).UpdateAsync()).Status);
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Service(down).UpdateAsync(cts.Token));
    }

    // ---- cache local ----------------------------------------------------------------------------------------------------

    [Fact]
    public void Cache_corrompido_ou_invalido_cai_no_catalogo_base()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(CacheFile)!);
        File.WriteAllText(CacheFile, "{{{ lixo");
        Assert.Equal(CloudCatalogOrigin.Embedded, Service().Origin);

        var expired = Next(50, c => c with { ValidUntil = Now.AddDays(-1) });
        File.WriteAllBytes(CacheFile, Encoding.UTF8.GetBytes("{\"current\":" + Encoding.UTF8.GetString(Bytes(expired)) + "}"));
        var service = Service();
        Assert.Equal(CloudCatalogOrigin.Embedded, service.Origin);
        Assert.Equal(Embedded.Version, service.Current.Version);
    }

    [Fact]
    public void Cache_mais_antigo_que_o_base_nao_vence()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(CacheFile)!);
        var old = Embedded with { Version = 0 };
        File.WriteAllBytes(CacheFile, Encoding.UTF8.GetBytes("{\"current\":" + Encoding.UTF8.GetString(Bytes(old)) + "}"));
        Assert.Equal(CloudCatalogOrigin.Embedded, Service().Origin);
    }

    [Fact]
    public void Cache_vencido_mas_com_ultimo_valido_usa_o_ultimo_valido()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(CacheFile)!);
        var expired = Next(Embedded.Version + 20, c => c with { ValidUntil = Now.AddDays(-1) });
        var good = Next(Embedded.Version + 10);
        File.WriteAllBytes(CacheFile, Encoding.UTF8.GetBytes(
            "{\"current\":" + Encoding.UTF8.GetString(Bytes(expired)) + ",\"lastValid\":" + Encoding.UTF8.GetString(Bytes(good)) + "}"));
        var service = Service();
        Assert.Equal(Embedded.Version + 10, service.Current.Version);
        Assert.Equal(CloudCatalogOrigin.LocalCache, service.Origin);
    }
}
