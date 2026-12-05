// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using System.Text.Json.Serialization;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Infrastructure.Secrets;

namespace MeuEditorDeVideo.UnitTests.AI;

public class CloudSecurityTests
{
    private const string FakeKey = "sk-TESTE0123456789abcdefXYZ";

    // ---------- redação ----------

    [Theory]
    [InlineData("Authorization: Bearer abc123def456ghi")]
    [InlineData("x-api-key: sk-TESTE0123456789abcdefXYZ")]
    [InlineData("falha em https://api.exemplo.test/v1?key=SEGREDO123&x=1")]
    [InlineData("api_key=SEGREDO123")]
    [InlineData("a chave sk-TESTE0123456789abcdefXYZ vazou")]
    public void Redator_remove_segredos_de_textos(string text)
    {
        var redacted = SecretRedactor.Redact(text);
        Assert.Contains(SecretRedactor.Mask, redacted);
        Assert.DoesNotContain("abc123def456ghi", redacted);
        Assert.DoesNotContain("SEGREDO123", redacted);
        Assert.DoesNotContain("TESTE0123456789", redacted);
    }

    [Fact]
    public void Redator_preserva_texto_sem_segredo_e_mascara_para_exibicao()
    {
        Assert.Equal("Tempo esgotado ao consultar o provedor.", SecretRedactor.Redact("Tempo esgotado ao consultar o provedor."));
        Assert.Equal("••••••••fXYZ", SecretRedactor.MaskForDisplay(FakeKey));
        Assert.Equal("••••", SecretRedactor.MaskForDisplay("abcd"));
        Assert.Equal("", SecretRedactor.MaskForDisplay(null));
    }

    // ---------- cofre do Linux (executor falso) ----------

    private sealed class FakeRunner(bool available) : ISecretToolRunner
    {
        public readonly Dictionary<string, string> Vault = [];
        public readonly List<(IReadOnlyList<string> Args, string? Stdin)> Calls = [];
        public bool IsAvailable => available;

        public SecretToolResult Run(IReadOnlyList<string> arguments, string? standardInput)
        {
            Calls.Add((arguments, standardInput));
            var id = string.Join('|', arguments.Skip(arguments[0] == "store" ? 2 : 1));
            switch (arguments[0])
            {
                case "store": Vault[id] = standardInput!; return new SecretToolResult(0, "");
                case "lookup": return Vault.TryGetValue(id, out var v) ? new SecretToolResult(0, v) : new SecretToolResult(1, "");
                case "clear": Vault.Remove(id); return new SecretToolResult(0, "");
            }
            return new SecretToolResult(2, "");
        }
    }

    [Fact]
    public void Cofre_Linux_guarda_le_e_apaga_sem_colocar_o_segredo_nos_argumentos()
    {
        var runner = new FakeRunner(available: true);
        ISecretStore store = new LinuxSecretServiceStore(runner);
        var key = new SecretKey("kie-ai");

        Assert.False(store.Exists(key));
        store.Save(key, FakeKey);
        Assert.Equal(FakeKey, store.Get(key));
        Assert.True(store.Exists(key));
        Assert.All(runner.Calls, c => Assert.DoesNotContain(c.Args, a => a.Contains("TESTE0123456789")));
        Assert.Contains(runner.Calls, c => c.Stdin == FakeKey);

        store.Delete(key);
        Assert.Null(store.Get(key));
    }

    [Fact]
    public void Cofre_Linux_indisponivel_nao_grava_nada_e_nao_cai_para_texto_puro()
    {
        var runner = new FakeRunner(available: false);
        var store = new LinuxSecretServiceStore(runner);
        Assert.False(store.IsAvailable);
        Assert.Throws<InvalidOperationException>(() => store.Save(new SecretKey("kie-ai"), FakeKey));
        Assert.Throws<InvalidOperationException>(() => store.Get(new SecretKey("kie-ai")));
        Assert.Empty(runner.Calls);
        Assert.Empty(runner.Vault);
    }

    [Fact]
    public void Cofre_ausente_diz_indisponivel()
    {
        var store = new UnavailableSecretStore();
        Assert.False(store.IsAvailable);
        Assert.Throws<InvalidOperationException>(() => store.Save(new SecretKey("x"), FakeKey));
        Assert.Null(store.Get(new SecretKey("x")));
    }

    [Fact]
    public void Cofre_do_Windows_guarda_le_e_apaga_com_alvo_de_teste()
    {
        if (!OperatingSystem.IsWindows()) return;
        var store = new WindowsCredentialSecretStore("MeuEditorDeVideo/TESTE-" + Guid.NewGuid().ToString("N"));
        var key = new SecretKey("prov-teste", "conta-teste");
        try
        {
            Assert.True(store.IsAvailable);
            Assert.False(store.Exists(key));
            store.Save(key, FakeKey);
            Assert.Equal(FakeKey, store.Get(key));
            store.Save(key, FakeKey + "2");
            Assert.Equal(FakeKey + "2", store.Get(key));
        }
        finally
        {
            store.Delete(key);
        }
        Assert.Null(store.Get(key));
        store.Delete(key); // apagar de novo não falha
    }

    // ---------- configurações ----------

    [Fact]
    public void Nuvem_vem_desligada_e_sem_provedores_e_o_json_nao_tem_chaves()
    {
        var defaults = new AppSettings();
        Assert.False(defaults.CloudAi.Enabled);
        Assert.Empty(defaults.CloudAi.EnabledProviders);
        Assert.True(defaults.CloudAi.BlockWhenPriceUnknown);

        var json = JsonSerializer.Serialize(defaults with { CloudAi = defaults.CloudAi.WithProvider("kie-ai", true) },
            new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } });
        Assert.DoesNotContain("apiKey", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("kie-ai", json);
    }

    [Fact]
    public void Provedor_so_vale_com_a_chave_geral_ligada()
    {
        var s = new CloudAiSettings().WithProvider("kie-ai", true);
        Assert.False(s.IsProviderEnabled("kie-ai"));
        Assert.True((s with { Enabled = true }).IsProviderEnabled("kie-ai"));
        Assert.False((s with { Enabled = true }).WithProvider("kie-ai", false).IsProviderEnabled("kie-ai"));
    }

    // ---------- porta de acesso ----------

    private sealed class MemoryStore(bool available = true) : ISecretStore
    {
        public readonly Dictionary<SecretKey, string> Items = [];
        public bool IsAvailable => available;
        public void Save(SecretKey key, string secret) { if (!available) throw new InvalidOperationException(); Items[key] = secret; }
        public string? Get(SecretKey key) => Items.GetValueOrDefault(key);
        public bool Exists(SecretKey key) => Items.ContainsKey(key);
        public void Delete(SecretKey key) => Items.Remove(key);
    }

    [Fact]
    public void Porta_de_acesso_segue_a_ordem_de_bloqueios()
    {
        var store = new MemoryStore();
        var off = new CloudAiSettings();
        var on = new CloudAiSettings { Enabled = true };
        Assert.Equal(CloudAiAccess.CloudDisabled, CloudAiGate.Evaluate(off, "kie-ai", store));
        Assert.Equal(CloudAiAccess.ProviderDisabled, CloudAiGate.Evaluate(on, "kie-ai", store));
        var withProvider = on.WithProvider("kie-ai", true);
        Assert.Equal(CloudAiAccess.NoCredential, CloudAiGate.Evaluate(withProvider, "kie-ai", store));
        store.Save(new SecretKey("kie-ai"), FakeKey);
        Assert.Equal(CloudAiAccess.Allowed, CloudAiGate.Evaluate(withProvider, "kie-ai", store));
        Assert.Equal(CloudAiAccess.SecretStoreUnavailable, CloudAiGate.Evaluate(withProvider, "kie-ai", new MemoryStore(available: false)));
    }

    // ---------- consentimento ----------

    private static AiDataDisclosure Disclosure(long size = 1000) => new()
    {
        ProviderId = "kie-ai",
        ProviderName = "Kie.ai",
        ModelName = "Modelo X",
        DestinationHost = "api.exemplo.test",
        Purpose = "Gerar vídeo",
        SendsPrompt = true,
        Inputs = [new AiInputDisclosure("quadro.png", "image/png", size)],
    };

    private sealed class FakeConsent(Func<AiDataDisclosure, ConsentDecision> answer) : IAiConsentService
    {
        public int Calls;
        public Task<ConsentDecision> RequestAsync(AiDataDisclosure disclosure, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult(answer(disclosure));
        }
    }

    [Fact]
    public async Task Consentimento_concedido_para_o_mesmo_envio_passa()
    {
        var consent = new FakeConsent(d => new ConsentDecision(true, DateTimeOffset.UtcNow, AiDisclosureFingerprint.Compute(d)));
        var decision = await new CloudConsentGuard(consent).RequireAsync(Disclosure());
        Assert.True(decision.Granted);
    }

    [Fact]
    public async Task Consentimento_negado_ou_de_outro_envio_bloqueia()
    {
        var denied = new FakeConsent(d => new ConsentDecision(false, DateTimeOffset.UtcNow, AiDisclosureFingerprint.Compute(d)));
        await Assert.ThrowsAsync<CloudConsentDeniedException>(() => new CloudConsentGuard(denied).RequireAsync(Disclosure()));

        // autorização dada a um arquivo de outro tamanho não vale para este
        var other = new FakeConsent(_ => new ConsentDecision(true, DateTimeOffset.UtcNow, AiDisclosureFingerprint.Compute(Disclosure(size: 5))));
        await Assert.ThrowsAsync<CloudConsentDeniedException>(() => new CloudConsentGuard(other).RequireAsync(Disclosure()));
    }

    [Fact]
    public void Impressao_do_envio_muda_com_arquivo_modelo_ou_finalidade()
    {
        var a = AiDisclosureFingerprint.Compute(Disclosure());
        Assert.Equal(a, AiDisclosureFingerprint.Compute(Disclosure()));
        Assert.NotEqual(a, AiDisclosureFingerprint.Compute(Disclosure(size: 1001)));
        Assert.NotEqual(a, AiDisclosureFingerprint.Compute(Disclosure() with { ModelName = "Outro" }));
        Assert.NotEqual(a, AiDisclosureFingerprint.Compute(Disclosure() with { Purpose = "Analisar" }));
    }

    // ---------- conexão com provedor ----------

    private sealed class FakeSettings : ISettingsService
    {
        public AppSettings Current { get; private set; } = new();
        public event EventHandler<AppSettings>? Changed;
        public Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
        {
            Current = settings;
            Changed?.Invoke(this, settings);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeProvider(ProviderConnectionStatus status, string? message = null, bool throws = false) : ICloudAiProvider
    {
        public string ProviderId => "kie-ai";
        public string Host => "api.exemplo.test";
        public Task<ProviderConnection> ValidateConnectionAsync(CancellationToken ct) =>
            throws ? throw new HttpRequestException(message) : Task.FromResult(new ProviderConnection(ProviderId, status, SafeErrorMessage: message));
        public Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken ct) => throw new NotSupportedException();
        public Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken ct) => throw new NotSupportedException();
        public Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken ct) => throw new NotSupportedException();
        public Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class FakeRegistry(ICloudAiProvider? provider) : ICloudProviderRegistry
    {
        public IReadOnlyList<string> ProviderIds => provider is null ? [] : [provider.ProviderId];
        public ICloudAiProvider? Find(string providerId) => provider?.ProviderId == providerId ? provider : null;
    }

    private static (ProviderConnectionService Service, MemoryStore Store, FakeSettings Settings) Service(ICloudAiProvider? provider, bool vault = true)
    {
        var store = new MemoryStore(vault);
        var settings = new FakeSettings();
        return (new ProviderConnectionService(store, new FakeRegistry(provider), settings), store, settings);
    }

    [Fact]
    public async Task Conexao_valida_guarda_a_chave_no_cofre_e_habilita_o_provedor_sem_gravar_a_chave_nas_configuracoes()
    {
        var (service, store, settings) = Service(new FakeProvider(ProviderConnectionStatus.Connected));
        var result = await service.ConnectAsync("kie-ai", FakeKey);
        Assert.Equal(ProviderConnectionStatus.Connected, result.Status);
        Assert.Equal(FakeKey, store.Get(new SecretKey("kie-ai")));
        Assert.Contains("kie-ai", settings.Current.CloudAi.EnabledProviders);
        Assert.DoesNotContain(FakeKey, JsonSerializer.Serialize(settings.Current));
        Assert.DoesNotContain(FakeKey, JsonSerializer.Serialize(result));
    }

    [Fact]
    public async Task Chave_invalida_e_apagada_e_a_anterior_e_restaurada()
    {
        var (service, store, settings) = Service(new FakeProvider(ProviderConnectionStatus.InvalidCredential, "Chave recusada."));
        var result = await service.ConnectAsync("kie-ai", FakeKey);
        Assert.Equal(ProviderConnectionStatus.InvalidCredential, result.Status);
        Assert.False(store.Exists(new SecretKey("kie-ai")));
        Assert.Empty(settings.Current.CloudAi.EnabledProviders);

        store.Save(new SecretKey("kie-ai"), "chave-antiga-valida-123");
        await service.ConnectAsync("kie-ai", FakeKey);
        Assert.Equal("chave-antiga-valida-123", store.Get(new SecretKey("kie-ai")));
    }

    [Fact]
    public async Task Erro_de_validacao_nao_vaza_a_chave()
    {
        var (service, store, _) = Service(new FakeProvider(ProviderConnectionStatus.Connected, $"falha em https://api.exemplo.test/v1?key={FakeKey}&x=1", throws: true));
        var result = await service.ConnectAsync("kie-ai", FakeKey);
        Assert.Equal(ProviderConnectionStatus.Unavailable, result.Status);
        Assert.DoesNotContain("TESTE0123456789", result.SafeErrorMessage);
        Assert.False(store.Exists(new SecretKey("kie-ai")));
    }

    [Fact]
    public async Task Sem_cofre_ou_sem_adaptador_nada_e_gravado()
    {
        var (noVault, vaultStore, _) = Service(new FakeProvider(ProviderConnectionStatus.Connected), vault: false);
        Assert.Equal(ProviderConnectionStatus.Unavailable, (await noVault.ConnectAsync("kie-ai", FakeKey)).Status);
        Assert.Empty(vaultStore.Items);

        var (noAdapter, store2, _) = Service(provider: null);
        var r = await noAdapter.ConnectAsync("kie-ai", FakeKey);
        Assert.Equal("adapter-missing", r.ErrorCode);
        Assert.Empty(store2.Items);

        var (empty, _, _) = Service(new FakeProvider(ProviderConnectionStatus.Connected));
        Assert.Equal(ProviderConnectionStatus.NotConfigured, (await empty.ConnectAsync("kie-ai", "  ")).Status);
    }

    [Fact]
    public async Task Desconectar_apaga_a_chave_e_desabilita_o_provedor()
    {
        var (service, store, settings) = Service(new FakeProvider(ProviderConnectionStatus.Connected));
        await service.ConnectAsync("kie-ai", FakeKey);
        Assert.True(service.HasCredential("kie-ai"));
        await service.DisconnectAsync("kie-ai");
        Assert.False(service.HasCredential("kie-ai"));
        Assert.False(store.Exists(new SecretKey("kie-ai")));
        Assert.DoesNotContain("kie-ai", settings.Current.CloudAi.EnabledProviders);
    }

    [Fact]
    public async Task Chave_geral_liga_e_desliga()
    {
        var (service, _, settings) = Service(null);
        await service.SetCloudEnabledAsync(true);
        Assert.True(settings.Current.CloudAi.Enabled);
        await service.SetCloudEnabledAsync(false);
        Assert.False(settings.Current.CloudAi.Enabled);
    }
}
