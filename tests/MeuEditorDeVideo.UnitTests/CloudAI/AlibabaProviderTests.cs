// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Net;
using System.Text.Json;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>Cofre em memória (grava de verdade, ao contrário do <see cref="FakeSecrets"/>), para testar o que cada região guarda.</summary>
internal sealed class MemorySecretStore : ISecretStore
{
    public Dictionary<SecretKey, string> Values { get; } = [];
    public bool IsAvailable { get; set; } = true;
    public void Save(SecretKey key, string secret) => Values[key] = secret;
    public string? Get(SecretKey key) => Values.GetValueOrDefault(key);
    public bool Exists(SecretKey key) => Values.ContainsKey(key);
    public void Delete(SecretKey key) => Values.Remove(key);
}

/// <summary>Adaptador do Alibaba Model Studio e seu gerenciador de regiões, com o catálogo-base real e HTTP simulado.</summary>
public sealed class AlibabaProviderTests : IDisposable
{
    private const string Key = "sk-ALIBABA-SEGREDO-123456";
    private const string TaskUuid = "86ecf553-d340-4e21-af6e-a0c6a421c010";
    private readonly TempPaths _paths = new();
    private readonly List<IDisposable> _disposables = [];
    private readonly ICloudCatalogService _catalog;

    public AlibabaProviderTests() => _catalog = new CloudCatalogService(_paths);

    public void Dispose()
    {
        foreach (var d in _disposables) d.Dispose();
        _paths.Dispose();
    }

    private AlibabaProvider Create(FakeHandler handler, MemorySecretStore? secrets = null)
    {
        var p = new AlibabaProvider(secrets ?? new MemorySecretStore(), _catalog, handler);
        _disposables.Add(p);
        return p;
    }

    private static AiJobRequest Request(string endpoint, string model, Dictionary<string, string> parameters, IReadOnlyList<AiInputAsset>? inputs = null) => new()
    {
        JobId = Guid.NewGuid(), ProviderId = "alibaba", EndpointId = endpoint, ProviderModelId = model,
        CapabilityId = "text-to-video", Parameters = parameters, Inputs = inputs ?? [],
    };

    private static FakeHandler Ok(string body = """{"output":{"task_status":"UNKNOWN"},"request_id":"r"}""") => new(_ => FakeHandler.Json(200, body));

    // ---- gerenciador de regiões ----------------------------------------------------------------------------------------

    [Fact]
    public void Tabela_de_regioes_e_fixa_e_cobre_as_seis_regioes_documentadas()
    {
        var p = Create(Ok());
        Assert.Equal(["sg", "us", "fra", "tyo", "hk", "bj"], p.Regions.Select(r => r.Id));
        Assert.Equal(["ap-southeast-1", "us-east-1", "eu-central-1", "ap-northeast-1", "cn-hongkong", "cn-beijing"], p.Regions.Select(r => r.ProviderCode));
        Assert.All(p.Regions, r => Assert.StartsWith("{WorkspaceId}." + r.ProviderCode + ".maas.aliyuncs.com", r.HostPattern, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("meu-workspace", true)]
    [InlineData("llm-abc123", true)]
    [InlineData("", false)]
    [InlineData("a.b", false)]
    [InlineData("evil.com/x", false)]
    [InlineData("-comeca-com-hifen", false)]
    [InlineData("com espaco", false)]
    public void Workspace_id_so_aceita_letras_digitos_e_hifen_pois_vira_parte_do_host(string workspace, bool expected) =>
        Assert.Equal(expected, Create(Ok()).IsValidWorkspaceId(workspace));

    [Fact]
    public void Salvar_regiao_guarda_chave_e_workspace_no_cofre_uma_entrada_por_regiao_e_monta_o_host()
    {
        var secrets = new MemorySecretStore();
        var p = Create(Ok(), secrets);

        Assert.Equal(RegionSaveOutcome.Saved, p.SaveRegion("sg", "ws-sg", Key));
        Assert.Equal(RegionSaveOutcome.Saved, p.SaveRegion("bj", "ws-bj", "sk-OUTRA-CHAVE-654321"));

        Assert.Equal(Key, secrets.Values[new SecretKey("alibaba", "region-sg")]);
        Assert.Equal("ws-bj", secrets.Values[new SecretKey("alibaba", "workspace-bj")]);
        Assert.Equal(["sg", "bj"], p.ConfiguredRegions());
        Assert.Equal("ws-sg.ap-southeast-1.maas.aliyuncs.com", p.HostFor("sg"));
        Assert.Equal("ws-bj.cn-beijing.maas.aliyuncs.com", p.HostFor("bj"));
        Assert.Equal("{WorkspaceId}.us-east-1.maas.aliyuncs.com", p.HostFor("us"));
    }

    [Fact]
    public void Combinacoes_invalidas_sao_recusadas_sem_gravar_nada()
    {
        var secrets = new MemorySecretStore();
        var p = Create(Ok(), secrets);
        Assert.Equal(RegionSaveOutcome.UnknownRegion, p.SaveRegion("marte", "ws", Key));
        Assert.Equal(RegionSaveOutcome.InvalidWorkspaceId, p.SaveRegion("sg", "ws.evil.com", Key));
        Assert.Equal(RegionSaveOutcome.EmptyKey, p.SaveRegion("sg", "ws", "  "));
        Assert.Empty(secrets.Values);

        Assert.Equal(RegionSaveOutcome.Saved, p.SaveRegion("sg", "ws", Key));
        // a mesma chave em outra região: chaves de regiões diferentes são independentes
        Assert.Equal(RegionSaveOutcome.KeyBelongsToAnotherRegion, p.SaveRegion("us", "ws2", Key));
        Assert.Equal(["sg"], p.ConfiguredRegions());

        secrets.IsAvailable = false;
        Assert.Equal(RegionSaveOutcome.SecretStoreUnavailable, p.SaveRegion("fra", "ws3", "sk-OUTRA-1234567"));
    }

    [Fact]
    public void Remover_regiao_apaga_chave_e_workspace_so_dela()
    {
        var secrets = new MemorySecretStore();
        var p = Create(Ok(), secrets);
        p.SaveRegion("sg", "ws", Key);
        p.SaveRegion("bj", "ws-b", "sk-OUTRA-CHAVE-654321");
        p.RemoveRegion("sg");
        Assert.Equal(["bj"], p.ConfiguredRegions());
        Assert.Null(p.WorkspaceIdOf("sg"));
    }

    [Fact]
    public async Task Valida_a_regiao_no_host_dela_com_a_chave_dela_e_aceita_tarefa_desconhecida()
    {
        var handler = Ok();
        var secrets = new MemorySecretStore();
        var p = Create(handler, secrets);
        p.SaveRegion("sg", "ws-sg", Key);

        var result = await p.ValidateRegionAsync("sg", default);

        Assert.Equal(ProviderConnectionStatus.Connected, result.Status);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("ws-sg.ap-southeast-1.maas.aliyuncs.com", req.Uri.Host);
        Assert.StartsWith("/api/v1/tasks/", req.Uri.AbsolutePath, StringComparison.Ordinal);
        Assert.Equal("Bearer " + Key, req.Header("Authorization"));
        Assert.Equal(ProviderConnectionStatus.Connected, (await p.ValidateConnectionAsync(default)).Status);
    }

    [Theory]
    [InlineData(401, ProviderConnectionStatus.InvalidCredential)]
    [InlineData(403, ProviderConnectionStatus.Limited)]
    [InlineData(429, ProviderConnectionStatus.Limited)]
    [InlineData(500, ProviderConnectionStatus.Unavailable)]
    public async Task Regiao_com_chave_ou_workspace_de_outra_regiao_aparece_como_credencial_invalida_e_erros_sao_mapeados(int status, ProviderConnectionStatus expected)
    {
        var p = Create(new FakeHandler(_ => FakeHandler.Json(status, $$$"""{"code":"InvalidApiKey","message":"Invalid API-key provided. {{{Key}}}"}""")));
        p.SaveRegion("us", "ws-us", Key);
        var result = await p.ValidateRegionAsync("us", default);
        Assert.Equal(expected, result.Status);
        Assert.DoesNotContain(Key, result.SafeErrorMessage ?? "", StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sem_credencial_na_regiao_nada_e_enviado()
    {
        var handler = Ok();
        var p = Create(handler);
        Assert.Equal(ProviderConnectionStatus.NotConfigured, (await p.ValidateConnectionAsync(default)).Status);
        Assert.Equal(ProviderConnectionStatus.NotConfigured, (await p.ValidateRegionAsync("sg", default)).Status);
        Assert.Empty(handler.Requests);
    }

    // ---- envio ---------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Wan_3_0_vai_ao_host_da_regiao_escolhida_com_corpo_e_cabecalhos_exatos_e_o_id_leva_a_regiao()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"output":{"task_status":"PENDING","task_id":"{{{TaskUuid}}}"},"request_id":"r"}"""));
        var p = Create(handler);
        p.SaveRegion("sg", "ws-sg", Key);
        p.SaveRegion("bj", "ws-bj", "sk-OUTRA-CHAVE-654321");

        var result = await p.SubmitAsync(Request("alibaba-create-wan-3-0", "wan3.0-video", new()
        {
            ["region"] = "bj", ["prompt"] = "Uma praia ao amanhecer", ["resolution"] = "720P", ["ratio"] = "16:9", ["duration"] = "5", ["audio"] = "true",
        }), default);

        Assert.True(result.Accepted);
        Assert.Equal("bj." + TaskUuid, result.ProviderTaskId);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("ws-bj.cn-beijing.maas.aliyuncs.com", req.Uri.Host); // chave, Workspace e host da MESMA região
        Assert.Equal("/api/v1/services/aigc/video-generation/video-synthesis", req.Uri.AbsolutePath);
        Assert.Equal("Bearer sk-OUTRA-CHAVE-654321", req.Header("Authorization"));
        Assert.Equal("enable", req.Header("X-DashScope-Async"));
        using var body = JsonDocument.Parse(req.Body!);
        Assert.Equal("wan3.0-video", body.RootElement.GetProperty("model").GetString());
        Assert.Equal("Uma praia ao amanhecer", body.RootElement.GetProperty("input").GetProperty("prompt").GetString());
        var parameters = body.RootElement.GetProperty("parameters");
        Assert.Equal("720P", parameters.GetProperty("resolution").GetString());
        Assert.Equal(5, parameters.GetProperty("duration").GetInt32());
        Assert.True(parameters.GetProperty("audio").GetBoolean());
        Assert.False(parameters.TryGetProperty("region", out _)); // a região só escolhe o destino
    }

    [Fact]
    public async Task Imagem_vai_em_base64_nos_quadros_do_wan_3_0()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"output":{"task_status":"PENDING","task_id":"{{{TaskUuid}}}"}}"""));
        var p = Create(handler);
        p.SaveRegion("sg", "ws", Key);
        var png = new byte[] { 137, 80, 78, 71, 1, 2, 3 };
        var asset = new AiInputAsset("first_frame", "foto.png", "image/png", png.Length, () => new MemoryStream(png));

        var result = await p.SubmitAsync(Request("alibaba-create-wan-3-0", "wan3.0-video", new() { ["region"] = "sg", ["prompt"] = "Anime a foto" }, [asset]), default);

        Assert.True(result.Accepted);
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        var media = body.RootElement.GetProperty("input").GetProperty("media")[0];
        Assert.Equal("first_frame", media.GetProperty("type").GetString());
        Assert.Equal("data:image/png;base64," + Convert.ToBase64String(png), media.GetProperty("url").GetString());
    }

    [Fact]
    public async Task Modelo_que_nao_existe_na_regiao_e_recusado_sem_chamar_a_rede()
    {
        var handler = Ok();
        var p = Create(handler);
        p.SaveRegion("us", "ws-us", Key);
        // O Wan 2.7 só existe em Singapura e Pequim no catálogo.
        var result = await p.SubmitAsync(Request("alibaba-create-wan-2-7-t2v", "wan2.7-t2v", new() { ["region"] = "us", ["prompt"] = "x" }), default);
        Assert.False(result.Accepted);
        Assert.Equal("invalid-parameters", result.SafeErrorCode);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Regiao_sem_credencial_ou_sem_regiao_ambigua_e_recusada_sem_chamar_a_rede()
    {
        var handler = Ok();
        var p = Create(handler);
        p.SaveRegion("sg", "ws", Key);
        p.SaveRegion("bj", "ws-b", "sk-OUTRA-CHAVE-654321");

        var noCredential = await p.SubmitAsync(Request("alibaba-create-wan-3-0", "wan3.0-video", new() { ["region"] = "fra", ["prompt"] = "x" }), default);
        Assert.False(noCredential.Accepted);
        Assert.Equal("no-credential", noCredential.SafeErrorCode);

        // duas regiões configuradas e nenhuma escolhida: não adivinha
        var ambiguous = await p.SubmitAsync(Request("alibaba-create-wan-3-0", "wan3.0-video", new() { ["prompt"] = "x" }), default);
        Assert.False(ambiguous.Accepted);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Com_uma_unica_regiao_configurada_ela_e_usada_quando_o_pedido_nao_traz_regiao()
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"output":{"task_status":"PENDING","task_id":"{{{TaskUuid}}}"}}"""));
        var p = Create(handler);
        p.SaveRegion("fra", "ws-fra", Key);
        var result = await p.SubmitAsync(Request("alibaba-create-wan-3-0", "wan3.0-video", new() { ["prompt"] = "x" }), default);
        Assert.Equal("fra." + TaskUuid, result.ProviderTaskId);
        Assert.Equal("ws-fra.eu-central-1.maas.aliyuncs.com", handler.Requests[0].Uri.Host);
    }

    [Fact]
    public async Task Erro_401_e_recusa_definitiva_e_429_sobe_com_espera_sem_expor_a_chave()
    {
        var p401 = Create(new FakeHandler(_ => FakeHandler.Json(401, $$$"""{"code":"InvalidApiKey","message":"bad key {{{Key}}}"}""")));
        p401.SaveRegion("sg", "ws", Key);
        var denied = await p401.SubmitAsync(Request("alibaba-create-wan-3-0", "wan3.0-video", new() { ["region"] = "sg", ["prompt"] = "x" }), default);
        Assert.False(denied.Accepted);
        Assert.Equal("unauthorized", denied.SafeErrorCode);
        Assert.DoesNotContain(Key, denied.ProviderMessage ?? "", StringComparison.Ordinal);

        var p429 = Create(new FakeHandler(_ => FakeHandler.Json(429, """{"code":"Throttling","message":"slow"}""", TimeSpan.FromSeconds(7))));
        p429.SaveRegion("sg", "ws", Key);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => p429.SubmitAsync(Request("alibaba-create-wan-3-0", "wan3.0-video", new() { ["region"] = "sg", ["prompt"] = "x" }), default));
        Assert.Equal("rate-limited", ex.Code);
        Assert.Equal(TimeSpan.FromSeconds(7), ex.RetryAfter);
        Assert.False(ex.Ambiguous);
    }

    [Fact]
    public async Task Falha_do_servidor_no_envio_e_ambigua_e_nao_vira_recusa()
    {
        var p = Create(new FakeHandler(_ => FakeHandler.Json(503, "{}")));
        p.SaveRegion("sg", "ws", Key);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => p.SubmitAsync(Request("alibaba-create-wan-3-0", "wan3.0-video", new() { ["region"] = "sg", ["prompt"] = "x" }), default));
        Assert.True(ex.Ambiguous);
    }

    // ---- consulta, cancelamento e download -----------------------------------------------------------------------------

    [Theory]
    [InlineData("PENDING", AiJobStatus.Queued)]
    [InlineData("RUNNING", AiJobStatus.Running)]
    [InlineData("SUCCEEDED", AiJobStatus.Completed)]
    [InlineData("CANCELED", AiJobStatus.Cancelled)]
    [InlineData("UNKNOWN", AiJobStatus.Failed)]
    public async Task Consulta_vai_ao_host_da_regiao_do_id_e_mapeia_os_estados(string status, AiJobStatus expected)
    {
        var handler = new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"output":{"task_id":"{{{TaskUuid}}}","task_status":"{{{status}}}"}}"""));
        var p = Create(handler);
        p.SaveRegion("us", "ws-us", Key);

        var snapshot = await p.GetJobAsync("us." + TaskUuid, default);

        Assert.Equal(expected, snapshot.Status);
        var req = Assert.Single(handler.Requests);
        Assert.Equal("ws-us.us-east-1.maas.aliyuncs.com", req.Uri.Host);
        Assert.Equal("/api/v1/tasks/" + TaskUuid, req.Uri.AbsolutePath);
    }

    [Fact]
    public async Task Tarefa_que_falhou_traz_codigo_seguro_e_id_com_regiao_invalida_e_recusado()
    {
        var p = Create(new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"output":{"task_id":"{{{TaskUuid}}}","task_status":"FAILED","code":"DataInspectionFailed","message":"texto com {{{Key}}}"}}""")));
        p.SaveRegion("sg", "ws", Key);
        var snapshot = await p.GetJobAsync("sg." + TaskUuid, default);
        Assert.Equal(AiJobStatus.Failed, snapshot.Status);
        Assert.Equal("generation-failed-DataInspectionFailed", snapshot.SafeErrorCode);

        await Assert.ThrowsAsync<CloudProviderException>(() => p.GetJobAsync(TaskUuid, default));
        await Assert.ThrowsAsync<CloudProviderException>(() => p.GetJobAsync("marte." + TaskUuid, default));
    }

    [Fact]
    public async Task Cancelamento_de_tarefa_na_fila_e_confirmado_pela_rota_cancel()
    {
        var handler = Ok("""{"request_id":"r"}""");
        var p = Create(handler);
        p.SaveRegion("sg", "ws", Key);
        Assert.True((await p.CancelAsync("sg." + TaskUuid, default)).Confirmed);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.EndsWith("/api/v1/tasks/" + TaskUuid + "/cancel", request.Uri.AbsolutePath);
    }

    [Fact]
    public async Task Cancelamento_recusado_pelo_provedor_nao_e_confirmado()
    {
        var p = Create(new FakeHandler(_ => FakeHandler.Json(400, """{"code":"InvalidParameter","message":"task status is not PENDING"}""")));
        p.SaveRegion("sg", "ws", Key);
        Assert.False((await p.CancelAsync("sg." + TaskUuid, default)).Confirmed);
    }

    [Fact]
    public async Task Download_so_de_subdominio_aliyuncs_em_https_e_sem_a_chave()
    {
        var video = new byte[] { 0, 0, 0, 24, 102, 116, 121, 112 };
        var handler = new FakeHandler(r => r.Uri.Host.EndsWith("maas.aliyuncs.com", StringComparison.Ordinal)
            ? FakeHandler.Json(200, $$$"""{"output":{"task_id":"{{{TaskUuid}}}","task_status":"SUCCEEDED","video_url":"https://dashscope-result-sgp.oss-ap-southeast-1.aliyuncs.com/a/b.mp4?Signature=abc"}}""")
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(video) });
        var p = Create(handler);
        p.SaveRegion("sg", "ws", Key);

        var result = await p.DownloadResultAsync("sg." + TaskUuid, Path.Combine(_paths.Root, "saida"), default);

        Assert.Equal("video/mp4", result.DeclaredMediaType);
        Assert.Equal(video.Length, result.SizeBytes);
        Assert.Equal(video, await File.ReadAllBytesAsync(result.LocalPath));
        Assert.Null(handler.Requests[1].Header("Authorization")); // a chave só vai ao host da região
    }

    [Fact]
    public async Task Download_de_host_fora_da_lista_e_recusado()
    {
        var p = Create(new FakeHandler(_ => FakeHandler.Json(200, $$$"""{"output":{"task_id":"{{{TaskUuid}}}","task_status":"SUCCEEDED","video_url":"https://evil.example.com/b.mp4"}}""")));
        p.SaveRegion("sg", "ws", Key);
        var ex = await Assert.ThrowsAsync<CloudProviderException>(() => p.DownloadResultAsync("sg." + TaskUuid, _paths.Root, default));
        Assert.Equal("host-not-allowed", ex.Code);
    }

    [Theory]
    [InlineData("x.aliyuncs.com", true)]
    [InlineData("dashscope-result-bj.oss-cn-beijing.aliyuncs.com", true)]
    [InlineData("aliyuncs.com", false)]
    [InlineData("evilaliyuncs.com", false)]
    [InlineData("aliyuncs.com.evil.com", false)]
    public void Hosts_de_resultado_permitidos(string host, bool expected) =>
        Assert.Equal(expected, CloudHttpClient.HostAllowed(AlibabaProvider.AllowedDownloadHosts, host));

    // ---- catálogo ------------------------------------------------------------------------------------------------------

    [Fact]
    public void Catalogo_do_alibaba_declara_regioes_por_acesso_e_o_campo_region_so_com_regioes_do_acesso()
    {
        var catalog = _catalog.Current;
        Assert.Empty(CloudCatalogValidator.Validate(catalog, DateTimeOffset.UtcNow));
        var regionIds = AlibabaProvider.RegionTable.Select(r => r.Id).ToHashSet();
        var accesses = catalog.Accesses.Where(a => a.ProviderId == "alibaba").ToList();
        Assert.Contains(accesses, a => a.ProviderModelId == "wan3.0-video" && a.Regions.Count == 6);
        Assert.Contains(accesses, a => a.ProviderModelId == "wan2.6-t2v");
        Assert.Contains(accesses, a => a.ProviderModelId == "wan3.0-video-prime");
        foreach (var a in accesses)
        {
            Assert.NotEmpty(a.Regions);
            Assert.All(a.Regions, r => Assert.Contains(r, regionIds));
            var endpoint = catalog.Endpoints.Single(e => e.Id == Assert.Single(a.EndpointIds));
            var region = Assert.Single(endpoint.Parameters, p => p.Name == "region");
            Assert.True(region.Required);
            Assert.Equal(a.Regions.OrderBy(x => x), region.Choices.OrderBy(x => x));
            Assert.All(endpoint.Parameters, p => Assert.False(string.IsNullOrWhiteSpace(p.Help), $"{endpoint.Id}/{p.Name} sem ajuda"));
            Assert.Equal("/api/v1/services/aigc/video-generation/video-synthesis", endpoint.Path);
            Assert.True(endpoint.SupportsCancel);
        }
    }
}
