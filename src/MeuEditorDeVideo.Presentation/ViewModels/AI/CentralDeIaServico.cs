// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Presentation.Services;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>Um modelo visto por um provedor de acesso: junta catálogo, endpoint e preço para a interface.</summary>
public sealed record AcessoInfo(
    CloudModel Model, CloudManufacturer? Manufacturer, CloudProvider Provider, CloudModelAccess Access, CloudEndpoint? Endpoint, CloudPriceMetric? Price,
    IReadOnlyList<CloudPriceMetric>? PriceMetrics = null)
{
    /// <summary>Todas as métricas de preço do acesso (resolução, entrada e saída de tokens…): a estimativa escolhe a que vale para o pedido.</summary>
    public IReadOnlyList<CloudPriceMetric> Metrics => PriceMetrics ?? (Price is null ? [] : [Price]);

    /// <summary>
    /// Um acesso pode ser usado quando está habilitado no catálogo, tem endpoint e não foi marcado como indisponível ou descontinuado.
    /// "Em avaliação" (ainda não validado com chave real) também entra: o aplicativo mostra isso ao usuário, e o envio continua
    /// exigindo chave, consentimento a cada operação e as proteções de orçamento e de falha ambígua.
    /// </summary>
    /// <summary>Nome do provedor para mostrar (o sufixo "(API própria)" do catálogo passa pelo tradutor).</summary>
    public string ProviderLabel => CentralDeIaTexto.ProviderLabel(Provider.Name);

    public bool IsUsable => Access.IsEnabled && Access.Availability is CloudAvailability.Available or CloudAvailability.UnderEvaluation && Endpoint is not null;

    /// <summary>Capacidades realmente habilitadas: declaradas num endpoint validado.</summary>
    public IReadOnlyList<string> Capabilities => IsUsable ? DeclaredCapabilities : [];

    /// <summary>
    /// O que o modelo faz segundo o catálogo, validado ou não (disponível ou ainda em avaliação; descontinuado e sem suporte ficam de fora). Serve só para mostrar e filtrar (o usuário vê o que o modelo promete e
    /// que ainda aguarda validação); o envio usa <see cref="Capabilities"/>, que exige endpoint validado.
    /// </summary>
    public IReadOnlyList<string> DeclaredCapabilities => Endpoint is { } e
        ? [.. e.Capabilities.Where(c => c.Availability is CloudAvailability.Available or CloudAvailability.UnderEvaluation).Select(c => c.CapabilityId)]
        : [];

    public string PriceText => Price is null ? Translator.T("Preço desconhecido") : Translator.F("{0} por {1}", CentralDeIaTexto.Money(Price.UnitPrice, Price.Currency), CentralDeIaTexto.Unit(Price.Unit));

    public string AvailabilityText => CentralDeIaTexto.Availability(Access.Availability);
}

/// <summary>Mídia do projeto aberto que pode ir a um campo de arquivo (o caminho fica no aplicativo; só o nome aparece na tela).</summary>
public sealed record ItemDaBiblioteca(string Name, string Path);

/// <summary>Registro de consumo (estimado antes, reportado pelo provedor depois).</summary>
public sealed record UsoRegistro(DateTimeOffset At, string ProviderName, string ModelName, decimal? Estimated, decimal? Reported, string Currency,
    string ProviderId = "", string ResultType = "", string FileName = "")
{
    public decimal? Amount => Reported ?? Estimated;

    public string Kind => Reported is not null ? "Reportado" : "Estimado";

    /// <summary>Data e hora (locais) em que a tarefa foi realizada, no formato do idioma do sistema.</summary>
    public string WhenText => At.ToLocalTime().ToString("g", System.Globalization.CultureInfo.CurrentCulture);

    /// <summary>Lado esquerdo da linha: "modelo - provedor - tipo do resultado - nome do arquivo" (sem as partes que não existem).</summary>
    public string LeftText => string.Join(" - ", new[] { ModelName, ProviderName, ResultType, FileName }.Where(s => !string.IsNullOrWhiteSpace(s)));

    /// <summary>Lado direito da linha: "valor - como o valor foi obtido".</summary>
    public string RightText => Amount is { } a ? $"{CentralDeIaTexto.Money(a, Currency)} - {Translator.T(Kind)}" : Translator.T(Kind);
}

/// <summary>Resultado de uma tentativa de envio à nuvem. Só <see cref="Enviado"/> significa que algo saiu do computador.</summary>
public enum EnvioResultado
{
    Enviado,
    NuvemDesligada,
    ProvedorDesligado,
    SemCofre,
    SemChave,
    SemAdaptador,
    Invalido,
    OrcamentoBloqueado,
    ConsentimentoNegado,
    Offline,
    Falhou,

    /// <summary>O pedido pode ter chegado ao provedor, mas não foi possível confirmar: consultar antes de reenviar.</summary>
    Incerto,
}

public sealed record EnvioResposta(EnvioResultado Resultado, string Mensagem, AiJobRecord? Job = null)
{
    public bool Enviado => Resultado == EnvioResultado.Enviado;
}

/// <summary>
/// Regras da Central de IA entre a interface e os contratos de <c>Core/AI/Cloud</c>: acesso (nuvem desligada, provedor
/// desligado, cofre, chave), validação por esquema, orçamento, consentimento e envio. Nunca lê a chave de API: só pergunta ao
/// cofre se ela existe e a grava ou apaga. Nenhum HTTP aqui: o envio passa pelo adaptador (<see cref="ICloudAiProvider"/>).
/// </summary>
public sealed class CentralDeIaServico
{
    private readonly ICentralDeIaFonte _fonte;
    private readonly ISettingsService _settings;
    private readonly IDialogService _dialogs;
    private readonly ISecretStore? _secrets;
    private readonly ICloudUsageStore _usageStore;
    private readonly CloudBudgetService _budget;
    private readonly AiJobManager _manager;
    private bool _resumed;
    private readonly GeneratedMediaImporter? _importer;
    private readonly EditorTimelineAccessor? _timeline;
    private readonly MeuEditorDeVideo.Application.Projects.IProjectService? _projects;
    private readonly ResultLibrary? _library;
    private readonly MeuEditorDeVideo.Core.Media.IThumbnailProvider? _thumbnails;
    private readonly HashSet<Guid> _autoTried = [];
    private readonly string? _resultsRoot;
    private readonly TimeSpan _pollInterval;
    private bool _polling;

    /// <summary>
    /// Depois deste tempo a tarefa deixa de ser consultada sozinha (o provedor pode ter perdido a tarefa ou ela está presa). Ela continua
    /// no histórico e o botão "Verificar agora" ainda a consulta; o aplicativo não cancela nada por conta própria.
    /// </summary>
    public static readonly TimeSpan AutoPollingLimit = TimeSpan.FromHours(2);

    public CentralDeIaServico(
        ICentralDeIaFonte fonte, ISettingsService settings, IDialogService dialogs, ISecretStore? secrets = null,
        ICloudUsageStore? usage = null, ICloudJobStore? jobs = null, Func<DateTimeOffset>? clock = null,
        GeneratedMediaImporter? importer = null, EditorTimelineAccessor? timeline = null, string? resultsRoot = null, TimeSpan? pollInterval = null,
        MeuEditorDeVideo.Application.Projects.IProjectService? projects = null, ResultLibrary? library = null,
        MeuEditorDeVideo.Core.Media.IThumbnailProvider? thumbnails = null)
    {
        _thumbnails = thumbnails;
        _projects = projects;
        _library = library;
        _pollInterval = pollInterval ?? TimeSpan.FromSeconds(10);
        _importer = importer;
        _timeline = timeline;
        _resultsRoot = resultsRoot;
        _fonte = fonte;
        _settings = settings;
        _dialogs = dialogs;
        _secrets = secrets;
        _usageStore = usage ?? new InMemoryCloudUsageStore();
        _budget = new CloudBudgetService(_usageStore, settings, clock);
        _manager = new AiJobManager(jobs ?? new InMemoryCloudJobStore(), _usageStore, fonte.Providers, _budget, clock);
        Accesses = Build(fonte.Catalog);
        Sync();
    }

    public CloudCatalog Catalog => _fonte.Catalog;

    public bool IsTestData => _fonte.IsTestData;

    public IReadOnlyList<AcessoInfo> Accesses { get; }

    /// <summary>Acessos dos modelos que o usuário não escondeu: é o que as listas de uso (IA remota, Animar) oferecem.</summary>
    public IReadOnlyList<AcessoInfo> VisibleAccesses => [.. Accesses.Where(a => !Cloud.IsModelHidden(a.Model.Id))];

    public bool IsModelHidden(string modelId) => Cloud.IsModelHidden(modelId);

    public Task SetModelHiddenAsync(string modelId, bool hidden) => UpdateAsync(c => c.WithModelHidden(modelId, hidden));

    public ObservableCollection<AiJobRecord> Jobs { get; } = [];

    public ObservableCollection<UsoRegistro> Usage { get; } = [];

    public event EventHandler? Changed;

    public CloudAiSettings Cloud => _settings.Current.CloudAi;

    public bool SecretStoreAvailable => _secrets?.IsAvailable ?? false;

    public bool HasKey(string providerId) =>
        RegionalOf(providerId) is { } regional
            ? _secrets is { IsAvailable: true } && regional.ConfiguredRegions().Count > 0 // provedor regional: uma chave por região, no cofre
            : _secrets is { IsAvailable: true } s && s.Exists(new SecretKey(providerId));

    /// <summary>Há ao menos um provedor com chave de API guardada? Sem isso, as ações, o comparador e o simulador ficam desativados.</summary>
    public bool HasAnyKey => Catalog.Providers.Any(p => HasKey(p.Id));

    public Task DismissInfoNoticeAsync() => UpdateAsync(c => c with { InfoNoticeDismissed = true });

    public bool HasAdapter(string providerId) => _fonte.Providers.Find(providerId) is not null;

    // ------------------------------------------------------------ regiões (provedores que separam recursos por região)

    /// <summary>Adaptador do provedor se ele separa chave, modelos e endpoint por região (Alibaba Model Studio); senão, <c>null</c>.</summary>
    public ICloudRegionalProvider? RegionalOf(string providerId) => _fonte.Providers.Find(providerId) as ICloudRegionalProvider;

    private readonly Dictionary<(string Provider, string Region), ProviderConnectionStatus> _regionStatus = [];
    private readonly Dictionary<(string Provider, string Region), string> _regionError = [];

    /// <summary>Código técnico da última falha de validação da região (para diagnóstico; sem texto do provedor), ou null.</summary>
    public string? RegionErrorOf(string providerId, string regionId) => _regionError.TryGetValue((providerId, regionId), out var c) ? c : null;

    /// <summary>Resultado da última validação da região nesta sessão (<c>null</c> = ainda não validada).</summary>
    public ProviderConnectionStatus? RegionStatusOf(string providerId, string regionId) =>
        _regionStatus.TryGetValue((providerId, regionId), out var s) ? s : null;

    /// <summary>Nomes dos modelos do catálogo que existem na região (acesso por região), sem repetir.</summary>
    public IReadOnlyList<string> ModelsInRegion(string providerId, string regionId) =>
        [.. Accesses.Where(a => a.Provider.Id == providerId && a.Access.Regions.Contains(regionId, StringComparer.Ordinal)).Select(a => a.Model.Name).Distinct()];

    /// <summary>
    /// Guarda região, Workspace ID e chave (cofre do sistema, uma entrada por região), liga o provedor e valida a combinação no próprio
    /// provedor. A chave digitada nunca fica em outro lugar. Devolve o resultado do salvamento e, quando salvou, o da validação.
    /// </summary>
    public async Task<(RegionSaveOutcome Saved, ProviderConnectionStatus? Validation)> SaveRegionAsync(string providerId, string regionId, string workspaceId, string apiKey, CancellationToken ct = default)
    {
        if (RegionalOf(providerId) is not { } regional) return (RegionSaveOutcome.UnknownRegion, null);
        var outcome = regional.SaveRegion(regionId, workspaceId, apiKey);
        if (outcome != RegionSaveOutcome.Saved) return (outcome, null);
        _regionStatus.Remove((providerId, regionId));
        _regionError.Remove((providerId, regionId));
        _connections.Remove(providerId);
        // Informar a chave é pedir para usar o provedor (como nos demais): liga a chave geral e o provedor; cada envio pede consentimento.
        await UpdateAsync(c => (c with { Enabled = true }).WithProvider(providerId, true));
        var status = await ValidateRegionAsync(providerId, regionId, ct);
        return (outcome, status);
    }

    /// <summary>Valida a região no provedor (só a chave desta região vai ao host desta região).</summary>
    public async Task<ProviderConnectionStatus> ValidateRegionAsync(string providerId, string regionId, CancellationToken ct = default)
    {
        var status = ProviderConnectionStatus.Unavailable;
        if (RegionalOf(providerId) is { } regional)
        {
            try
            {
                var connection = await regional.ValidateRegionAsync(regionId, ct);
                status = connection.Status;
                if (connection.ErrorCode is { Length: > 0 } code) _regionError[(providerId, regionId)] = code; else _regionError.Remove((providerId, regionId));
            }
            catch (CloudCallFailedException)
            {
                status = ProviderConnectionStatus.Unavailable;
                _regionError[(providerId, regionId)] = "network";
            }
        }
        _regionStatus[(providerId, regionId)] = status;
        // O provedor fica "conectado" se ao menos uma região aceitou a chave.
        _connections[providerId] = _regionStatus.Where(r => r.Key.Provider == providerId).Any(r => r.Value == ProviderConnectionStatus.Connected) ? ProviderConnectionStatus.Connected : status;
        Raise();
        return status;
    }

    public void RemoveRegion(string providerId, string regionId)
    {
        RegionalOf(providerId)?.RemoveRegion(regionId);
        _regionStatus.Remove((providerId, regionId));
        _connections.Remove(providerId);
        Raise();
    }

    /// <summary>
    /// Ajusta um campo do formulário ao que o usuário configurou: o campo <c>region</c> de um provedor regional só oferece as regiões com
    /// chave e Workspace guardados (e começa na primeira), para não montar um pedido com uma região sem credencial.
    /// </summary>
    public CloudEndpointParameter AdjustParameter(string providerId, CloudEndpointParameter parameter)
    {
        if (parameter.Name != "region" || parameter.Type != CloudParameterType.Choice || RegionalOf(providerId) is not { } regional) return parameter;
        var configured = regional.ConfiguredRegions();
        var allowed = parameter.Choices.Where(c => configured.Contains(c, StringComparer.Ordinal)).ToList();
        return allowed.Count == 0 ? parameter : parameter with { Choices = allowed, Default = allowed[0] };
    }

    // ------------------------------------------------------------ acesso

    public CloudAiAccess Access(string providerId)
    {
        if (!Cloud.Enabled) return CloudAiAccess.CloudDisabled;
        if (!Cloud.EnabledProviders.Contains(providerId, StringComparer.Ordinal)) return CloudAiAccess.ProviderDisabled;
        if (!SecretStoreAvailable) return CloudAiAccess.SecretStoreUnavailable;
        return HasKey(providerId) ? CloudAiAccess.Allowed : CloudAiAccess.NoCredential;
    }

    private readonly Dictionary<string, ProviderBalance?> _balances = new(StringComparer.Ordinal);
    private bool _refreshingBalances;

    /// <summary>
    /// Consulta o saldo da conta nos provedores ligados, com chave e que informam saldo (só leitura, host fixo do adaptador, nada do
    /// projeto). O resultado vale até a próxima consulta; falha vira "saldo não consultado".
    /// </summary>
    public async Task RefreshBalancesAsync(CancellationToken ct = default)
    {
        if (_refreshingBalances) return;
        _refreshingBalances = true;
        try
        {
            foreach (var id in Cloud.EnabledProviders.ToList())
            {
                if (Access(id) != CloudAiAccess.Allowed || _fonte.Providers.Find(id) is not ICloudBalanceProvider provider) continue;
                try
                {
                    _balances[id] = await provider.GetBalanceAsync(ct);
                }
                catch (CloudCallFailedException)
                {
                    _balances[id] = null;
                }
            }
            Raise();
        }
        finally
        {
            _refreshingBalances = false;
        }
    }

    /// <summary>Se o provedor sabe listar as opções do campo (por exemplo, as vozes da HeyGen para o <c>voice_id</c>).</summary>
    public bool HasFieldOptions(string providerId, string parameterName) =>
        _fonte.Providers.Find(providerId) is ICloudFieldOptionsProvider provider && provider.HasOptions(parameterName);

    /// <summary>
    /// Consulta ao provedor as opções de um campo, só quando o usuário pede (só leitura, host fixo do adaptador, nada do projeto).
    /// Devolve a lista ou, quando não deu, a explicação para o usuário.
    /// </summary>
    public async Task<(IReadOnlyList<ProviderFieldOption> Items, string? Problem)> LoadFieldOptionsAsync(string providerId, string parameterName, CancellationToken ct = default)
    {
        if (Access(providerId) != CloudAiAccess.Allowed || _fonte.Providers.Find(providerId) is not ICloudFieldOptionsProvider provider || !provider.HasOptions(parameterName))
            return ([], Translator.T("Não foi possível consultar a lista agora. Confira se a nuvem e o provedor estão ligados e se a chave está cadastrada."));
        try
        {
            var items = await provider.GetOptionsAsync(parameterName, ct);
            return (items, items.Count == 0 ? Translator.T("O provedor não devolveu nenhuma opção.") : null);
        }
        catch (CloudCallFailedException ex)
        {
            return ([], Translator.F("Não foi possível consultar a lista no provedor agora ({0}).", ex.Code) + (string.IsNullOrWhiteSpace(ex.ProviderMessage) ? "" : " " + ex.ProviderMessage));
        }
    }

    /// <summary>Texto "Pronto para o uso com {saldo}" da conta do provedor; explica quando o provedor não informa saldo ou ele não foi consultado.</summary>
    public string ReadyText(string providerId)
    {
        if (_fonte.Providers.Find(providerId) is not ICloudBalanceProvider) return Translator.T("Pronto para o uso (este provedor não informa o saldo)");
        if (!_balances.TryGetValue(providerId, out var balance) || balance is null) return Translator.T("Pronto para o uso (saldo ainda não consultado)");
        return Translator.F("Pronto para o uso com {0}", BalanceText(balance));
    }

    private static string BalanceText(ProviderBalance b) => b.Unit switch
    {
        ProviderBalance.Credits => Translator.F("{0} créditos", CentralDeIaTexto.Quantity(b.Amount)),
        _ => CentralDeIaTexto.Money(b.Amount, b.Unit),
    };

    public static string AccessText(CloudAiAccess access) => access switch
    {
        CloudAiAccess.Allowed => "Pronto para uso.",
        CloudAiAccess.CloudDisabled => "A IA na nuvem está desligada. Ative-a em Configurações de IA.",
        CloudAiAccess.ProviderDisabled => "Este provedor está desligado.",
        CloudAiAccess.SecretStoreUnavailable => "O cofre de credenciais do sistema não está disponível: a nuvem fica indisponível.",
        _ => "Cadastre a chave de API deste provedor.",
    };

    // ------------------------------------------------------------ preferências

    public Task SetCloudEnabledAsync(bool enabled) => UpdateAsync(c => c with { Enabled = enabled });

    public Task SetProviderEnabledAsync(string providerId, bool enabled) => UpdateAsync(c => c.WithProvider(providerId, enabled));

    public async Task UpdateAsync(Func<CloudAiSettings, CloudAiSettings> change)
    {
        var current = _settings.Current;
        await _settings.SaveAsync(current with { CloudAi = change(current.CloudAi) });
        Raise();
    }

    /// <summary>
    /// Início que toda chave de API do provedor tem, quando o provedor documenta um (ElevenLabs: "sk_"); vazio se não houver regra.
    /// Serve para avisar na hora do cadastro, em vez de só falhar no primeiro uso, quando o usuário cola outro dado (como o ID da chave).
    /// </summary>
    public static string KeyPrefix(string providerId) => providerId == "elevenlabs" ? "sk_" : "";

    /// <summary>Grava a chave no cofre. Devolve falso se não houver cofre. A chave não fica guardada em nenhum outro lugar.</summary>
    public bool SaveKey(string providerId, string key)
    {
        if (_secrets is not { IsAvailable: true } store || string.IsNullOrWhiteSpace(key)) return false;
        store.Save(new SecretKey(providerId), key.Trim());
        _connections.Remove(providerId); // chave nova: o teste anterior não vale mais
        Raise();
        return true;
    }

    public void RemoveKey(string providerId)
    {
        if (RegionalOf(providerId) is { } regional)
        {
            foreach (var region in regional.ConfiguredRegions()) regional.RemoveRegion(region);
            foreach (var key in _regionStatus.Keys.Where(k => k.Provider == providerId).ToList()) _regionStatus.Remove(key);
        }
        _secrets?.Delete(new SecretKey(providerId));
        _connections.Remove(providerId);
        Raise();
    }

    private readonly Dictionary<string, ProviderConnectionStatus> _connections = new(StringComparer.Ordinal);

    /// <summary>Resultado do último teste de conexão desta sessão; sem teste, a chave só está guardada (não se sabe se vale).</summary>
    public ProviderConnectionStatus? ConnectionOf(string providerId) => _connections.TryGetValue(providerId, out var s) ? s : null;

    /// <summary>
    /// Testa a chave guardada no próprio provedor (ação do usuário, ao guardar a chave): só a chave vai ao host fixo do adaptador, nenhum
    /// dado do projeto. Não apaga a chave se recusada; mostra o estado para o usuário corrigir.
    /// </summary>
    public async Task<ProviderConnectionStatus> TestConnectionAsync(string providerId, CancellationToken ct = default)
    {
        var status = ProviderConnectionStatus.Unavailable;
        if (_fonte.Providers.Find(providerId) is { } adapter && HasKey(providerId))
        {
            try
            {
                status = (await adapter.ValidateConnectionAsync(ct)).Status;
            }
            catch (CloudCallFailedException)
            {
                status = ProviderConnectionStatus.Unavailable;
            }
        }
        _connections[providerId] = status;
        Raise();
        if (status == ProviderConnectionStatus.Connected) _ = RefreshBalancesAsync(CancellationToken.None);
        return status;
    }

    public void Raise() => Changed?.Invoke(this, EventArgs.Empty);

    // ------------------------------------------------------------ custo

    /// <summary>Estimativa de uma operação a partir dos valores do formulário. Sem preço, os valores ficam nulos (desconhecido).</summary>
    public static CloudCostEstimate EstimateFor(AcessoInfo info, IReadOnlyDictionary<string, string> values) =>
        CloudCostCalculator.EstimateFor(info.Endpoint, info.Metrics, values, DateTimeOffset.Now);

    public static CloudCostEstimate EstimateFor(CloudPriceMetric? price, decimal quantity)
    {
        if (price is null)
            return new CloudCostEstimate(null, null, null, "USD", true, [Translator.T("Preço desconhecido para este acesso.")], DateTimeOffset.Now);
        var expected = price.UnitPrice * quantity;
        return new CloudCostEstimate(expected, expected, Math.Round(expected * 1.2m, 4), price.Currency, true,
            [$"{UnidadeDeCobranca.WithQuantity(quantity, price.Unit)} × {CentralDeIaTexto.Money(price.UnitPrice, price.Currency)}.",
                Translator.T("Estimativa: a cobrança vem do provedor e pode variar até 20%.")], DateTimeOffset.Now);
    }

    /// <summary>
    /// Capacidade registrada no histórico e usada pelo planejador: com vídeo anexado, "vídeo para…"; com imagem, "imagem para…"; sem
    /// arquivo, "texto para…". Um mesmo acesso pode ter várias (texto para vídeo e imagem para vídeo): a primeira da lista não serve.
    /// </summary>
    public static string ChooseCapability(IReadOnlyList<string> capabilities, IReadOnlyList<AiInputAsset> files)
    {
        if (capabilities.Count == 0) return CloudCapabilities.TextGeneration;
        string? pick = null;
        if (files.Any(f => f.MediaType.StartsWith("video/", StringComparison.Ordinal))) pick = capabilities.FirstOrDefault(c => c.StartsWith("video-to-", StringComparison.Ordinal));
        if (pick is null && files.Any(f => f.MediaType.StartsWith("image/", StringComparison.Ordinal))) pick = capabilities.FirstOrDefault(c => c.StartsWith("image-to-", StringComparison.Ordinal));
        pick ??= capabilities.FirstOrDefault(c => c.StartsWith("text-to-", StringComparison.Ordinal));
        return pick ?? capabilities[0];
    }

    public decimal MonthSpent(DateTimeOffset now)
    {
        var start = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, now.Offset);
        return _budget.Spent(start, start.AddMonths(1), Cloud.BudgetCurrency);
    }

    // ------------------------------------------------------------ envio

    /// <summary>
    /// Valida, confere orçamento, pede o consentimento e só então chama o adaptador. Qualquer recusa antes do envio devolve um
    /// resultado sem chamar o provedor.
    /// </summary>
    public async Task<EnvioResposta> SendAsync(AcessoInfo info, IReadOnlyDictionary<string, string> values, string purpose, CancellationToken ct = default,
        AiJobEditContext? editContext = null)
    {
        var access = Access(info.Provider.Id);
        if (access != CloudAiAccess.Allowed)
            return new EnvioResposta(access switch
            {
                CloudAiAccess.CloudDisabled => EnvioResultado.NuvemDesligada,
                CloudAiAccess.ProviderDisabled => EnvioResultado.ProvedorDesligado,
                CloudAiAccess.SecretStoreUnavailable => EnvioResultado.SemCofre,
                _ => EnvioResultado.SemChave,
            }, AccessText(access));

        var adapter = _fonte.Providers.Find(info.Provider.Id);
        if (adapter is null || info.Endpoint is not { } endpoint || !info.IsUsable)
            return new EnvioResposta(EnvioResultado.SemAdaptador, "Este acesso ainda está aguardando validação e não pode ser usado.");

        var errors = CloudEndpointValidator.Validate(endpoint, values);
        if (errors.Count > 0) return new EnvioResposta(EnvioResultado.Invalido, string.Join(Environment.NewLine, errors.Select(e => Translator.T(e))));
        // Provedor regional: a região escolhida precisa ter chave e Workspace (da MESMA região) e o modelo precisa existir nela.
        if (adapter is ICloudRegionalProvider regional)
        {
            var region = values.GetValueOrDefault("region");
            if (string.IsNullOrWhiteSpace(region) || !regional.ConfiguredRegions().Contains(region, StringComparer.Ordinal))
                return new EnvioResposta(EnvioResultado.SemChave, Translator.T("Configure a chave e o Workspace da região escolhida em Provedores antes de enviar."));
            if (info.Access.Regions.Count > 0 && !info.Access.Regions.Contains(region, StringComparer.Ordinal))
                return new EnvioResposta(EnvioResultado.Invalido, Translator.T("Este modelo não está disponível na região escolhida."));
        }
        var (files, fileError) = EntradasDeArquivo.Resolve(endpoint, values, hashContent: true);
        if (fileError is not null) return new EnvioResposta(EnvioResultado.Invalido, fileError);

        var estimate = EstimateFor(info, values);
        var blocked = BudgetText(_budget.Check(estimate));
        if (blocked is not null) return new EnvioResposta(EnvioResultado.OrcamentoBloqueado, blocked);

        var disclosure = BuildDisclosure(info, adapter, values, files, purpose, estimate);
        var decision = _dialogs.AskAiConsent(disclosure);
        if (!decision.Granted)
            return new EnvioResposta(EnvioResultado.ConsentimentoNegado, "Você não autorizou o envio. Nada foi enviado ao provedor.");
        // A autorização vale só para o que foi mostrado: a resposta precisa trazer a impressão digital desse conteúdo, e os arquivos
        // (nome, tipo e tamanho) não podem ter mudado entre o diálogo e o envio.
        if (!string.Equals(decision.DisclosureFingerprint, Fingerprint(disclosure), StringComparison.Ordinal))
            return new EnvioResposta(EnvioResultado.ConsentimentoNegado, "A autorização não vale para este envio. Nada foi enviado ao provedor.");
        var (filesNow, changedError) = EntradasDeArquivo.Resolve(endpoint, values, hashContent: true);
        if (changedError is not null || !files.Select(f => f.Sha256).SequenceEqual(filesNow.Select(f => f.Sha256))
            || !string.Equals(Fingerprint(BuildDisclosure(info, adapter, values, filesNow, purpose, estimate)), decision.DisclosureFingerprint, StringComparison.Ordinal))
            return new EnvioResposta(EnvioResultado.Invalido, "Um dos arquivos mudou depois da sua autorização. Nada foi enviado ao provedor; confira os arquivos e tente de novo.");

        var capability = ChooseCapability(info.Capabilities, files);
        var request = new AiJobRequest
        {
            JobId = Guid.NewGuid(), ProviderId = info.Provider.Id, EndpointId = endpoint.Id, ProviderModelId = info.Access.ProviderModelId,
            // Os caminhos dos arquivos ficam no aplicativo: o pedido leva só os parâmetros de texto e os arquivos já conferidos.
            CapabilityId = capability, Parameters = values.Where(v => endpoint.Parameters.All(p => p.Name != v.Key || p.Type != CloudParameterType.Asset))
                .ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal),
            Inputs = filesNow,
        };
        var (job, budget) = await _manager.SubmitAsync(request, capability, estimate, info.Model.Id, ct, editContext);
        Sync();
        EnsurePolling();
        if (budget.Allowed) _ = RefreshBalancesAsync(CancellationToken.None); // o saldo baixou com o envio
        if (!budget.Allowed) return new EnvioResposta(EnvioResultado.OrcamentoBloqueado, BudgetText(budget) ?? "Orçamento esgotado.");
        return job.Status switch
        {
            AiJobStatus.Submitted => new EnvioResposta(EnvioResultado.Enviado, $"Enviado ao provedor {info.Provider.Name}.", job),
            AiJobStatus.Unknown => new EnvioResposta(EnvioResultado.Incerto,
                "Não foi possível confirmar se o provedor recebeu o pedido. Ele não será reenviado sozinho: confira em Tarefas antes de tentar de novo.", job),
            _ when job.SafeErrorCode == "offline" => new EnvioResposta(EnvioResultado.Offline, "Sem conexão com a internet. Nada foi cobrado; o editor continua funcionando.", job),
            _ => new EnvioResposta(EnvioResultado.Falhou, Translator.T("O provedor não aceitou o pedido.") + CentralDeIaTexto.ReasonSuffix(job), job),
        };
    }

    /// <summary>Abre o seletor de arquivos do sistema com o filtro dos tipos que o campo aceita (imagem, vídeo, áudio).</summary>
    public IReadOnlyList<string> PickAssetFiles(CloudEndpointParameter parameter) =>
        _dialogs.PickFiles($"Escolher {EntradasDeArquivo.Describe(parameter.AssetKinds)}", EntradasDeArquivo.FileFilter(parameter), null);

    /// <summary>
    /// Mídias do projeto aberto (vídeo, áudio, imagem) que o campo aceita, só as que o arquivo original ainda existe no disco. Sem projeto
    /// aberto a lista é vazia. Mídia só dentro do pacote .med não entra: ainda não tem caminho em disco.
    /// </summary>
    public IReadOnlyList<ItemDaBiblioteca> ProjectMediaFor(CloudEndpointParameter parameter)
    {
        var media = (_projects?.Current?.Project ?? _timeline?.Current?.Project)?.Media;
        if (media is null) return [];
        static string? KindOf(MediaKind kind) => kind switch { MediaKind.Video => "video", MediaKind.Audio => "audio", MediaKind.Image => "image", _ => null };
        return [.. media
            .Where(m => KindOf(m.Kind) is { } k && (parameter.AssetKinds.Count == 0 || parameter.AssetKinds.Contains(k)) && IsLocalPath(m.OriginalPath) && EntradasDeArquivo.Accepts(parameter, m.OriginalPath) && File.Exists(m.OriginalPath))
            .Select(m => new ItemDaBiblioteca(m.Name, m.OriginalPath))];
    }

    /// <summary>
    /// Caminho de unidade local. Caminhos de rede (UNC) e de dispositivo vêm do arquivo do projeto, que pode ser de terceiros: consultá-los
    /// faria o Windows autenticar num servidor escolhido por quem criou o projeto.
    /// </summary>
    public static bool IsLocalPath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path)) return false;
        if (path.StartsWith(@"\\", StringComparison.Ordinal) || path.StartsWith("//", StringComparison.Ordinal)) return false;
        return !OperatingSystem.IsWindows() || (path.Length >= 3 && char.IsAsciiLetter(path[0]) && path[1] == ':');
    }

    private string? BudgetText(BudgetDecision d)
    {
        var c = Cloud;
        return d.Block switch
        {
            BudgetBlock.None => null,
            BudgetBlock.PriceUnknown => "O preço deste acesso é desconhecido e o envio está bloqueado nas Configurações de IA.",
            BudgetBlock.CurrencyMismatch => $"A moeda do preço é diferente da moeda do orçamento ({c.BudgetCurrency}); ajuste os limites para comparar.",
            BudgetBlock.PerJobLimit => $"O custo estimado passa do limite por operação ({CentralDeIaTexto.Money(d.Limit ?? 0, c.BudgetCurrency)}).",
            BudgetBlock.DailyLimit => $"Esta operação passaria do limite diário ({CentralDeIaTexto.Money(d.Limit ?? 0, c.BudgetCurrency)}).",
            _ => $"Esta operação passaria do limite mensal ({CentralDeIaTexto.Money(d.Limit ?? 0, c.BudgetCurrency)}).",
        };
    }

    private static AiDataDisclosure BuildDisclosure(AcessoInfo info, ICloudAiProvider adapter, IReadOnlyDictionary<string, string> values,
        IReadOnlyList<AiInputAsset> files, string purpose, CloudCostEstimate estimate)
    {
        // Só o nome do arquivo, o tipo e o tamanho real: é o que o usuário vê e autoriza (e entra na impressão digital do consentimento).
        var inputs = files.Select(f => new AiInputDisclosure($"{f.ParameterName}: {f.FileName}", f.MediaType, f.SizeBytes)).ToList();
        return new AiDataDisclosure
        {
            ProviderId = info.Provider.Id, ProviderName = info.Provider.Name, ModelName = info.Model.Name, DestinationHost = HostOf(adapter, values),
            Inputs = inputs,
            SendsPrompt = values.Keys.Any(k => k is "prompt" or "texto"),
            Purpose = purpose,
            RetentionNotice = "Retenção e uso para treinamento: desconhecidos. Consulte a política de privacidade do provedor.",
            BillingNotice = "A cobrança é feita pelo provedor, na sua conta de API.",
            Estimate = estimate,
            PrivacyUrl = info.Provider.PrivacyUrl,
            TermsUrl = info.Provider.TermsUrl,
        };
    }

    /// <summary>Destino mostrado no consentimento: o host fixo do adaptador ou, em provedor regional, o host da região escolhida.</summary>
    private static string HostOf(ICloudAiProvider adapter, IReadOnlyDictionary<string, string> values) =>
        adapter is ICloudRegionalProvider regional && values.GetValueOrDefault("region") is { Length: > 0 } region && regional.Regions.Any(r => r.Id == region)
            ? regional.HostFor(region)
            : adapter.Host;

    /// <summary>Impressão digital do que foi mostrado: o consentimento vale só para esse conteúdo, modelo e finalidade.</summary>
    public static string Fingerprint(AiDataDisclosure d) => Application.AI.AiDisclosureFingerprint.Compute(d);

    // ------------------------------------------------------------ tarefas

    /// <summary>Retoma o acompanhamento depois de reiniciar o aplicativo (uma vez por sessão).</summary>
    public async Task ResumeAsync(CancellationToken ct = default)
    {
        if (_resumed) return;
        _resumed = true;
        _manager.ReopenStopped(AutoPollingLimit);
        await _manager.ResumeAsync(ct);
        await PurgeOldJobsAsync(ct);
        Sync();
        EnsurePolling();
        await DownloadCompletedAsync(ct);
    }

    /// <summary>Há tarefa em execução no provedor (com id para consultar)? Enquanto houver, o aplicativo atualiza sozinho.</summary>
    public bool HasRunningJobs => _manager.Jobs.Any(j => j.ProviderTaskId is not null && !AiJobManager.IsFinal(j.Status)
        && !(j.Status == AiJobStatus.CancelRequested && j.SafeErrorCode == AiJobManager.TrackingStoppedCode) && !AutoPollingExpired(j));

    /// <summary>A tarefa passou de <see cref="AutoPollingLimit"/>: não é mais consultada sozinha, só por "Verificar agora".</summary>
    public static bool AutoPollingExpired(AiJobRecord job) => !AiJobManager.IsFinal(job.Status) && DateTimeOffset.Now - job.CreatedAt > AutoPollingLimit;

    /// <summary>
    /// Enquanto existirem tarefas em execução, consulta o provedor a cada 10 segundos e atualiza a tela; para sozinho quando todas
    /// terminarem. Deve ser chamado na thread da interface (as continuações voltam a ela).
    /// </summary>
    private void EnsurePolling()
    {
        if (_polling || !HasRunningJobs) return;
        _polling = true;
        _ = PollAsync();
    }

    private async Task PollAsync()
    {
        try
        {
            while (HasRunningJobs)
            {
                await Task.Delay(_pollInterval);
                try
                {
                    await RefreshJobsAsync();
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // uma consulta que falha não derruba o acompanhamento: tenta de novo na próxima rodada
                }
            }
        }
        finally
        {
            _polling = false;
        }
    }

    /// <summary>Consulta no provedor as tarefas ainda abertas e atualiza estado e custo reportado.</summary>
    public async Task RefreshJobsAsync(CancellationToken ct = default)
    {
        // Também as terminadas que ainda deixaram arquivos no provedor: a limpeza é repetida a cada rodada.
        foreach (var job in _manager.Jobs.Where(j => !AiJobManager.IsFinal(j.Status) || j.RemoteFileIds.Count > 0))
            await _manager.RefreshAsync(job.Id, ct);
        await PurgeOldJobsAsync(ct);
        Sync();
        await DownloadCompletedAsync(ct);
    }

    /// <summary>Pede o cancelamento. Sem cancelamento real no provedor, só o acompanhamento é interrompido (e a tela diz isso).</summary>
    public async Task<string> CancelJobAsync(Guid id, CancellationToken ct = default)
    {
        var job = _manager.Jobs.FirstOrDefault(j => j.Id == id);
        if (job is null) return "";
        var supports = Catalog.Endpoints.FirstOrDefault(e => e.Id == job.EndpointId)?.SupportsCancel == true;
        var outcome = await _manager.CancelAsync(id, supports, ct);
        Sync();
        return outcome switch
        {
            CancelOutcome.CancelledAtProvider => "Tarefa cancelada no provedor.",
            CancelOutcome.CancelRefused => "O provedor recusou o cancelamento: a tarefa continua e o vídeo será baixado ao concluir (pode ser cobrada). Clique em Cancelar de novo para parar de esperar.",
            CancelOutcome.TrackingStopped => "Acompanhamento interrompido: o provedor pode concluir e cobrar esta tarefa.",
            _ => "",
        };
    }

    // ------------------------------------------------------------ excluir do histórico

    /// <summary>Exclui uma tarefa terminada do histórico, depois de confirmar. Devolve o texto para mostrar ao usuário.</summary>
    public async Task<string> RemoveJobAsync(Guid id, CancellationToken ct = default)
    {
        if (!_dialogs.Confirm(Translator.T("Excluir tarefa"),
                Translator.T("Excluir esta tarefa do histórico? A mídia já importada continua na biblioteca do projeto, e o registro de consumo é mantido.")))
            return "";
        var outcome = await _manager.RemoveAsync(id, ct);
        Sync();
        return outcome switch
        {
            AiJobManager.RemoveOutcome.Removed => Translator.T("Tarefa excluída do histórico."),
            AiJobManager.RemoveOutcome.RemoteFilesPending => Translator.T("Os arquivos que a tarefa deixou no provedor ainda não foram apagados (sem conexão ou chave recusada). Ela fica no histórico até a limpeza dar certo."),
            _ => "",
        };
    }

    /// <summary>Exclui todas as tarefas terminadas do histórico, depois de confirmar.</summary>
    public async Task<string> RemoveFinishedJobsAsync(CancellationToken ct = default)
    {
        if (!_manager.Jobs.Any(j => AiJobManager.IsFinal(j.Status))) return "";
        if (!_dialogs.Confirm(Translator.T("Limpar concluídas"),
                Translator.T("Remover do histórico todas as tarefas terminadas? A mídia já importada continua na biblioteca do projeto, e o registro de consumo é mantido.")))
            return "";
        var (removed, kept) = await _manager.RemoveFinishedAsync(ct);
        Sync();
        return Translator.F("Tarefas removidas do histórico: {0}. Mantidas até apagar os arquivos no provedor: {1}.", removed, kept);
    }

    /// <summary>Exclui do histórico só as tarefas que falharam, depois de confirmar.</summary>
    public async Task<string> RemoveFailedJobsAsync(CancellationToken ct = default)
    {
        if (!_manager.Jobs.Any(j => j.Status == AiJobStatus.Failed)) return "";
        if (!_dialogs.Confirm(Translator.T("Limpar com falhas"),
                Translator.T("Remover do histórico todas as tarefas que falharam? O registro de consumo é mantido.")))
            return "";
        var (removed, kept) = await _manager.RemoveFinishedAsync(j => j.Status == AiJobStatus.Failed, ct);
        Sync();
        return Translator.F("Tarefas removidas do histórico: {0}. Mantidas até apagar os arquivos no provedor: {1}.", removed, kept);
    }

    // ------------------------------------------------------------ resultado: biblioteca e linha do tempo

    /// <summary>Há uma linha do tempo aberta para receber a mídia gerada?</summary>
    public bool CanInsert => _projects?.Current is not null || _timeline?.Current is not null;

    /// <summary>Pasta onde ficam os arquivos baixados de uma tarefa.</summary>
    private string ResultFolder(AiJobRecord job) => Path.Combine(_resultsRoot!, job.Id.ToString("N"));

    /// <summary>
    /// Baixa o resultado de uma tarefa concluída (só de hosts permitidos pelo adaptador) e valida o arquivo. Se já foi baixado e
    /// continua na pasta de resultados, reaproveita. Grava o nome e o tipo do arquivo na tarefa. Lança as exceções de download e de validação.
    /// </summary>
    private readonly Dictionary<Guid, Task<(string Path, string Folder)>> _downloading = [];

    /// <summary>Um download por tarefa: o automático (ao concluir) e o pedido pelo usuário esperam o mesmo, em vez de baixar duas vezes.</summary>
    private Task<(string Path, string Folder)> EnsureResultFileAsync(AiJobRecord job, CancellationToken ct)
    {
        if (_downloading.TryGetValue(job.Id, out var running)) return running;
        var task = RunDownloadAsync(job, ct);
        _downloading[job.Id] = task;
        return task;
    }

    private async Task<(string Path, string Folder)> RunDownloadAsync(AiJobRecord job, CancellationToken ct)
    {
        try
        {
            return await EnsureResultFileCoreAsync(job, ct);
        }
        finally
        {
            _downloading.Remove(job.Id);
        }
    }

    private async Task<(string Path, string Folder)> EnsureResultFileCoreAsync(AiJobRecord job, CancellationToken ct)
    {
        job = _manager.Jobs.FirstOrDefault(j => j.Id == job.Id) ?? job; // o registro mais novo: o arquivo pode ter sido baixado enquanto este pedido esperava
        var providerName = Catalog.Providers.FirstOrDefault(p => p.Id == job.ProviderId)?.Name ?? job.ProviderId ?? "";
        // 1) já está guardado: na biblioteca (pasta do provedor) ou, nas tarefas antigas, na pasta de resultados
        if (job.ResultFileName is { Length: > 0 } known && Path.GetFileName(known) == known)
        {
            var folders = new List<string>();
            if (_library is not null) folders.Add(_library.ProviderFolder(providerName));
            if (_resultsRoot is not null) folders.Add(ResultFolder(job));
            foreach (var folder in folders)
            {
                var existing = Path.Combine(folder, known);
                if (!File.Exists(existing)) continue;
                GeneratedMediaValidator.ValidateAny(new ProviderResult(existing, null, 0), folder);
                return (existing, folder);
            }
        }
        // 2) baixa para a pasta de resultados e valida; com biblioteca, o arquivo vai para a pasta do provedor
        var temp = ResultFolder(job);
        if (_fonte.Providers.Find(job.ProviderId!) is not { } adapter) throw new InvalidOperationException("Este provedor ainda não pode entregar resultados.");
        Directory.CreateDirectory(temp);
        var result = await adapter.DownloadResultAsync(job.ProviderTaskId!, temp, ct);
        var (full, kind) = GeneratedMediaValidator.ValidateAny(result, temp);
        // Resultado com vários arquivos (ex.: as trilhas da separação de áudio): cada um é validado e guardado como o primeiro.
        var extras = (result.Extras ?? []).Select(e => GeneratedMediaValidator.ValidateAny(e, temp)).ToList();
        if (_library is null)
        {
            _manager.SetResultFile(job.Id, Path.GetFileName(full), kind);
            if (extras.Count > 0) _manager.SetExtraResultFiles(job.Id, [.. extras.Select(e => Path.GetFileName(e.FullPath))]);
            Sync();
            return (full, temp);
        }
        var model = Catalog.Models.FirstOrDefault(m => m.Id == job.ModelId)?.Name ?? job.ModelId;
        var entry = _library.Add(full, kind, DateTimeOffset.Now, job.ProviderId ?? "", providerName, job.ModelId, model, job.Id, job.CapabilityId, job.EndpointId);
        if (extras.Count > 0)
        {
            var names = new List<string>();
            foreach (var (extraPath, extraKind) in extras)
                names.Add(Path.GetFileName(_library.FullPath(_library.Add(extraPath, extraKind, DateTimeOffset.Now, job.ProviderId ?? "", providerName, job.ModelId, model, job.Id, job.CapabilityId, job.EndpointId))));
            _manager.SetExtraResultFiles(job.Id, names);
        }
        try { if (Directory.Exists(temp) && !Directory.EnumerateFileSystemEntries(temp).Any()) Directory.Delete(temp); }
        catch (IOException) { /* pasta vazia sobrando: inofensiva */ }
        var path = _library.FullPath(entry);
        _manager.SetResultFile(job.Id, Path.GetFileName(path), kind);
        Sync();
        return (path, Path.GetDirectoryName(path)!);
    }

    /// <summary>
    /// Baixa para a biblioteca, sozinho, o resultado de cada tarefa que acabou de ser concluída (uma tentativa por tarefa e por
    /// sessão; quem quiser tentar de novo usa o botão da tarefa). Falha de download não derruba nada.
    /// </summary>
    public async Task DownloadCompletedAsync(CancellationToken ct = default)
    {
        if (_library is null || _resultsRoot is null) return;
        foreach (var job in _manager.Jobs.Where(j => j.Status == AiJobStatus.Completed && j.ResultFileName is null && j.ProviderTaskId is not null && j.ProviderId is not null).ToList())
        {
            if (!_autoTried.Add(job.Id)) continue;
            try
            {
                await EnsureResultFileAsync(job, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException && (IsResultError(ex) || ex is NotSupportedException))
            {
                // sem arquivo na biblioteca: o botão da tarefa mostra o motivo ao tentar de novo
            }
        }
    }

    /// <summary>Tarefas terminadas há mais de 48 horas saem do histórico (as que ainda deixaram arquivos no provedor ficam até a limpeza dar certo).</summary>
    public static readonly TimeSpan JobRetention = TimeSpan.FromHours(48);

    public async Task PurgeOldJobsAsync(CancellationToken ct = default)
    {
        var limit = DateTimeOffset.Now - JobRetention;
        if (!_manager.Jobs.Any(j => AiJobManager.IsFinal(j.Status) && j.CreatedAt < limit)) return;
        await _manager.RemoveFinishedAsync(j => j.CreatedAt < limit, ct);
        Sync();
    }

    private static string ExplainResultError(Exception ex) => ex switch
    {
        GeneratedMediaRejectedException => ex.Message,
        CloudCallFailedException { Code: "host-not-allowed" } cc => Translator.F("O endereço do arquivo gerado não está entre os hosts permitidos do provedor ({0}). O download foi bloqueado por segurança.", cc.ProviderMessage ?? ""),
        CloudCallFailedException cc => Translator.T("Não foi possível baixar o resultado agora. Tente de novo mais tarde: os provedores guardam os arquivos só por um tempo.") + $" [{cc.Code}]",
        InvalidOperationException when ex.Message == "Este provedor ainda não pode entregar resultados." => ex.Message,
        _ => "Não foi possível importar o resultado: " + ex.Message,
    };

    private static bool IsResultError(Exception ex) =>
        ex is GeneratedMediaRejectedException or CloudCallFailedException or IOException or UnauthorizedAccessException or InvalidOperationException;

    /// <summary>Resultado de texto não é mídia: não entra na biblioteca do projeto nem na linha do tempo (aparece no visualizador).</summary>
    private const string TextNotMedia = "Este resultado é um texto: veja-o no visualizador (\"Inserir na linha de tarefas\"). Texto não entra na linha do tempo.";

    private AiJobRecord? CompletedJob(Guid jobId) =>
        _manager.Jobs.FirstOrDefault(j => j.Id == jobId) is { Status: AiJobStatus.Completed, ProviderTaskId: not null, ProviderId: not null } job ? job : null;

    /// <summary>
    /// Baixa o resultado de uma tarefa concluída, valida o arquivo e o importa para a biblioteca do projeto com a origem gravada.
    /// Não insere na linha do tempo.
    /// </summary>
    public async Task<string> ImportResultAsync(Guid jobId, CancellationToken ct = default)
    {
        if (CompletedJob(jobId) is not { } job) return "A tarefa ainda não foi concluída.";
        if (_importer is null || _resultsRoot is null) return "A importação não está disponível neste momento.";
        try
        {
            var (path, folder) = await EnsureResultFileAsync(job, ct);
            if (GeneratedMediaValidator.IsText(path)) return TextNotMedia;
            var asset = await _importer.ImportAsync(job, new ProviderResult(path, null, new FileInfo(path).Length), folder, prompt: null, ct);
            _manager.SetResult(job.Id, asset.Id);
            // Outras trilhas do mesmo resultado (separação de áudio): todas entram na biblioteca do projeto.
            var extraCount = await ImportExtraResultsAsync(job.Id, ct);
            Sync();
            return extraCount > 0
                ? $"\"{asset.Name}\" e mais {extraCount} faixa(s) do mesmo resultado foram importadas para a biblioteca (categoria \"{GeneratedMediaImporter.Category}\"). Ainda não estão na linha do tempo."
                : $"\"{asset.Name}\" foi importado para a biblioteca (categoria \"{GeneratedMediaImporter.Category}\"). Ainda não está na linha do tempo.";
        }
        catch (Exception ex) when (IsResultError(ex))
        {
            return ExplainResultError(ex);
        }
    }

    /// <summary>Importa as trilhas extras do resultado que ainda não entraram no projeto; devolve quantas foram importadas agora.</summary>
    private async Task<int> ImportExtraResultsAsync(Guid jobId, CancellationToken ct)
    {
        if (_importer is null) return 0;
        var job = _manager.Jobs.FirstOrDefault(j => j.Id == jobId);
        if (job is null) return 0;
        var providerName = Catalog.Providers.FirstOrDefault(p => p.Id == job.ProviderId)?.Name ?? job.ProviderId ?? "";
        var imported = 0;
        foreach (var name in job.ExtraResultFiles.Skip(job.ExtraResultAssetIds.Count))
        {
            var folders = new List<string>();
            if (_library is not null) folders.Add(_library.ProviderFolder(providerName));
            if (_resultsRoot is not null) folders.Add(ResultFolder(job));
            var folder = folders.FirstOrDefault(f => File.Exists(Path.Combine(f, name)));
            if (folder is null) break;
            var path = Path.Combine(folder, name);
            var asset = await _importer.ImportAsync(job, new ProviderResult(path, null, new FileInfo(path).Length), folder, prompt: null, ct);
            _manager.AddExtraResultAsset(job.Id, asset.Id);
            imported++;
        }
        return imported;
    }

    /// <summary>Importa (se preciso) e insere o resultado na linha do tempo do editor, no cursor, por uma ação que pode ser desfeita.</summary>
    public async Task<string> ImportAndInsertResultAsync(Guid jobId, CancellationToken ct = default)
    {
        var job = _manager.Jobs.FirstOrDefault(j => j.Id == jobId);
        if (job is null) return "A tarefa ainda não foi concluída.";
        if (!CanInsert) return "Abra um projeto no editor para inserir na linha do tempo.";
        if (job.ResultMediaKind == GeneratedMediaValidator.TextKind) return TextNotMedia;
        if (job.ResultAssetId is null)
        {
            var imported = await ImportResultAsync(jobId, ct);
            if (_manager.Jobs.FirstOrDefault(j => j.Id == jobId)?.ResultAssetId is null) return imported;
        }
        return InsertResult(jobId);
    }

    /// <summary>
    /// Baixa o resultado (se preciso) e o coloca na linha de tarefas do visualizador de testes, depois do que já está lá. Não toca
    /// no projeto aberto no editor: serve para o usuário ver e ouvir o que a IA gerou antes de decidir usar.
    /// </summary>
    public async Task<string> AddToTestLineAsync(Guid jobId, VisualizadorDeTestes? viewer, CancellationToken ct = default)
    {
        if (viewer is null) return "O visualizador não está disponível neste momento.";
        if (CompletedJob(jobId) is not { } job) return "A tarefa ainda não foi concluída.";
        if (_resultsRoot is null) return "A importação não está disponível neste momento.";
        try
        {
            var (path, folder) = await EnsureResultFileAsync(job, ct);
            if (GeneratedMediaValidator.IsText(path)) return viewer.ShowText(path);
            return await viewer.AddAsync(job, path, folder, ct);
        }
        catch (Exception ex) when (IsResultError(ex))
        {
            return ExplainResultError(ex);
        }
    }

    // ------------------------------------------------------------ biblioteca de resultados

    public bool HasLibrary => _library is not null;

    /// <summary>Cria a pasta Library e a de cada provedor (na abertura do aplicativo), se ainda não existirem.</summary>
    public void EnsureLibraryFolders() => _library?.EnsureFolders(Catalog.Providers.Select(p => p.Name));

    /// <summary>Resultados da biblioteca no intervalo (inclusive), do provedor e do tipo escolhidos (nulos = todos).</summary>
    public IReadOnlyList<LibraryEntry> LibraryEntries(DateTimeOffset from, DateTimeOffset to, string? providerId, string? kind) =>
        _library is null ? [] : [.. _library.Entries().Where(e => e.At >= from && e.At < to && (providerId is null || e.ProviderId == providerId) && (kind is null || e.Kind == kind))];

    /// <summary>
    /// Miniatura do resultado (primeiro quadro do vídeo ou a própria imagem), com cache em disco. Áudio e arquivo que não abre ficam sem miniatura (nulo).
    /// </summary>
    public async Task<MeuEditorDeVideo.Core.Media.BgraImage?> LibraryThumbnailAsync(LibraryEntry entry, int maxWidth, CancellationToken ct = default)
    {
        if (_library is null || _thumbnails is null || !Enum.TryParse<MediaKind>(entry.Kind, out var kind) || kind == MediaKind.Audio) return null;
        try
        {
            var path = _library.FullPath(entry);
            var info = new FileInfo(path);
            if (!info.Exists) return null;
            var asset = new MediaAsset { Id = entry.Id, Kind = kind, Name = entry.ApiName, OriginalPath = path, FileSize = info.Length, LastWriteUtc = info.LastWriteTimeUtc };
            return await _thumbnails.GetThumbnailAsync(asset, path, MediaTime.Zero, maxWidth, ct);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or MeuEditorDeVideo.Core.Errors.MedException)
        {
            return null;
        }
    }

    /// <summary>Exclui o resultado da biblioteca (o arquivo é apagado do disco), depois de confirmar.</summary>
    public string RemoveLibraryEntry(Guid id)
    {
        if (_library is null) return "";
        if (!_dialogs.Confirm(Translator.T("Excluir da biblioteca"),
                Translator.T("Excluir este resultado da biblioteca? O arquivo será apagado do computador e não poderá ser recuperado.")))
            return "";
        var removed = _library.Remove(id);
        Raise();
        return removed ? Translator.T("Resultado excluído da biblioteca.") : Translator.T("Não foi possível excluir o arquivo da biblioteca.");
    }

    private AiJobRecord JobOf(LibraryEntry e) => new()
    {
        Id = e.JobId, ProviderId = e.ProviderId, EndpointId = e.EndpointId, ModelId = e.ModelId, CapabilityId = e.CapabilityId,
        CreatedAt = e.At, UpdatedAt = e.At, Status = AiJobStatus.Completed,
    };

    /// <summary>Coloca o resultado da biblioteca na linha do visualizador (não toca no projeto do editor).</summary>
    public async Task<string> AddLibraryEntryToViewerAsync(LibraryEntry entry, VisualizadorDeTestes? viewer, CancellationToken ct = default)
    {
        if (viewer is null || _library is null) return "O visualizador não está disponível neste momento.";
        try
        {
            var path = _library.FullPath(entry);
            if (GeneratedMediaValidator.IsText(path)) return viewer.ShowText(path);
            return await viewer.AddAsync(JobOf(entry), path, Path.GetDirectoryName(path)!, ct);
        }
        catch (Exception ex) when (ex is GeneratedMediaRejectedException or IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            return ex is GeneratedMediaRejectedException ? ex.Message : Translator.T("Não foi possível abrir o arquivo da biblioteca: ") + ex.Message;
        }
    }

    /// <summary>Importa o resultado da biblioteca para o projeto aberto (se ainda não estiver) e o insere no fim da sequência.</summary>
    public async Task<string> InsertLibraryEntryAsync(LibraryEntry entry, CancellationToken ct = default)
    {
        if (_projects?.Current is not { } session || _importer is null || _library is null) return "Abra um projeto no editor para inserir na linha do tempo.";
        try
        {
            var path = _library.FullPath(entry);
            if (GeneratedMediaValidator.IsText(path)) return TextNotMedia;
            var folder = Path.GetDirectoryName(path)!;
            var asset = session.Project.Media.FirstOrDefault(m => string.Equals(m.OriginalPath, path, StringComparison.OrdinalIgnoreCase))
                ?? await _importer.ImportAsync(JobOf(entry), new ProviderResult(path, null, new FileInfo(path).Length), folder, prompt: null, ct);
            return PlaceAtEnd(asset.Id);
        }
        catch (Exception ex) when (ex is GeneratedMediaRejectedException or IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            return ex is GeneratedMediaRejectedException ? ex.Message : Translator.T("Não foi possível importar o resultado: ") + ex.Message;
        }
    }

    /// <summary>Fora do editor não há cursor: a mídia entra no fim da sequência, por uma ação que o editor pode desfazer.</summary>
    private string PlaceAtEnd(Guid assetId)
    {
        var session = _projects!.Current!;
        var sequence = session.Project.MainSequence;
        var end = sequence.Tracks.SelectMany(t => t.Clips).Select(c => c.End).DefaultIfEmpty(MediaTime.Zero).Max();
        try
        {
            _projects.Execute(new PlaceGeneratedMediaCommand(sequence.Id, assetId, end, MediaTime.FromSeconds(5)));
            return "Mídia inserida na linha do tempo, no fim da sequência. Use Desfazer no editor para voltar atrás.";
        }
        catch (MeuEditorDeVideo.Domain.Editing.EditRejectedException)
        {
            return "Não foi possível inserir: confira se a trilha não está bloqueada.";
        }
    }

    /// <summary>Insere a mídia já importada na linha do tempo, no cursor, por uma ação que pode ser desfeita.</summary>
    public string InsertResult(Guid jobId)
    {
        var job = _manager.Jobs.FirstOrDefault(j => j.Id == jobId);
        if (job?.ResultAssetId is null || !Guid.TryParse(job.ResultAssetId, out var assetId)) return "Importe o resultado para a biblioteca antes de inserir.";
        if (_projects?.Current is not null) return PlaceAtEnd(assetId);
        if (_timeline?.Current is not { } timeline) return "Abra um projeto no editor para inserir na linha do tempo.";
        return timeline.Execute(new PlaceGeneratedMediaCommand(timeline.SequenceId, assetId, timeline.Playhead, MediaTime.FromSeconds(5)))
            ? "Mídia inserida na linha do tempo. Use Desfazer para voltar atrás."
            : "Não foi possível inserir: confira se a trilha não está bloqueada.";
    }

    /// <summary>
    /// Insere o resultado já importado logo depois do clipe de origem (no fim dele, na primeira trilha livre; o comando cria a trilha
    /// "IA (nuvem)" acima se não houver), por uma ação que o Desfazer reverte. Se o clipe não existe mais no projeto aberto, a mídia
    /// fica só na biblioteca e a mensagem diz isso.
    /// </summary>
    public string InsertAfterSourceClip(Guid jobId)
    {
        var job = _manager.Jobs.FirstOrDefault(j => j.Id == jobId);
        if (job?.ResultAssetId is null || !Guid.TryParse(job.ResultAssetId, out var assetId)) return Translator.T("Importe o resultado para a biblioteca antes de inserir.");
        var editor = _timeline?.Current;
        var (sequence, clip) = FindSourceClip(job);
        if (sequence is null || clip is null)
            return Translator.T("O clipe de origem não está no projeto aberto: o vídeo ficou só na biblioteca do projeto.");
        var command = new PlaceGeneratedMediaCommand(sequence.Id, assetId, clip.End, MediaTime.FromSeconds(5));
        try
        {
            if (_projects?.Current is not null) _projects.Execute(command);
            else if (editor is null || !editor.Execute(command)) return Translator.T("Não foi possível inserir: confira se a trilha não está bloqueada. O vídeo ficou na biblioteca.");
            return Translator.T("O vídeo foi inserido logo depois do clipe original. Use Desfazer para voltar atrás.");
        }
        catch (MeuEditorDeVideo.Domain.Editing.EditRejectedException)
        {
            return Translator.T("Não foi possível inserir: confira se a trilha não está bloqueada. O vídeo ficou na biblioteca.");
        }
    }

    private (Sequence? Sequence, Clip? Clip) FindSourceClip(AiJobRecord job)
    {
        var project = _projects?.Current?.Project ?? _timeline?.Current?.Project;
        var sequence = project?.Sequences.FirstOrDefault();
        var clip = job.EditContext?.ClipId is { } clipId ? sequence?.Tracks.SelectMany(t => t.Clips).FirstOrDefault(c => c.Id == clipId) : null;
        return (sequence, clip);
    }

    /// <summary>O clipe de origem da tarefa está no projeto aberto agora? (Só então o resultado é tratado sozinho; senão espera o usuário.)</summary>
    public bool HasSourceClip(AiJobRecord job) => FindSourceClip(job).Clip is not null;

    /// <summary>Host para onde o pedido iria: o fixo do adaptador ou, em provedor regional, o da região escolhida. Vazio sem adaptador.</summary>
    public string DestinationHost(AcessoInfo info, string? region) =>
        _fonte.Providers.Find(info.Provider.Id) is { } adapter
            ? HostOf(adapter, region is null ? new Dictionary<string, string>() : new Dictionary<string, string> { ["region"] = region })
            : "";

    /// <summary>Atualiza as listas da interface a partir do gerenciador de tarefas e do histórico de consumo.</summary>
    private void Sync()
    {
        Jobs.Clear();
        foreach (var j in _manager.Jobs) Jobs.Add(j);
        Usage.Clear();
        var now = DateTimeOffset.Now;
        foreach (var u in UsageBetween(now.AddMonths(-3), now.AddDays(1))) Usage.Add(u);
        Raise();
    }

    /// <summary>
    /// Consumo registrado no intervalo, cada linha com o modelo, o provedor e, quando a tarefa ainda está no histórico, o tipo e o
    /// nome do arquivo recebido. Tarefas já excluídas ficam sem essas duas partes (o registro de consumo é mantido).
    /// </summary>
    public IReadOnlyList<UsoRegistro> UsageBetween(DateTimeOffset from, DateTimeOffset to)
    {
        var jobs = _manager.Jobs.ToDictionary(j => j.Id);
        var list = new List<UsoRegistro>();
        foreach (var u in _usageStore.Read(from, to))
        {
            var provider = CentralDeIaTexto.ProviderLabel(Catalog.Providers.FirstOrDefault(p => p.Id == u.ProviderId)?.Name ?? u.ProviderId);
            var model = Translator.T(Catalog.Models.FirstOrDefault(m => m.Id == u.ModelId)?.Name ?? u.ModelId);
            var type = "";
            var file = "";
            if (jobs.TryGetValue(u.JobId, out var job))
            {
                type = FileKindName(job.ResultMediaKind);
                file = job.ResultFileName ?? "";
            }
            list.Add(new UsoRegistro(u.At, provider, model, u.Estimated, u.Reported, u.Currency, u.ProviderId, type, file));
        }
        return list;
    }

    /// <summary>Nome do tipo do arquivo gerado, no idioma da interface (vazio quando ainda não foi baixado).</summary>
    public static string FileKindName(string? mediaKind) => mediaKind == GeneratedMediaValidator.TextKind ? Translator.T("Texto") : Enum.TryParse<MediaKind>(mediaKind, out var kind)
        ? kind switch
        {
            MediaKind.Video => Translator.T("Vídeo"),
            MediaKind.Audio => Translator.T("Áudio"),
            MediaKind.AnimatedGif => Translator.T("GIF animado"),
            _ => Translator.T("Imagem"),
        }
        : "";

    // ------------------------------------------------------------ catálogo

    private static IReadOnlyList<AcessoInfo> Build(CloudCatalog catalog)
    {
        var list = new List<AcessoInfo>();
        foreach (var a in catalog.Accesses)
        {
            var model = catalog.Models.FirstOrDefault(m => m.Id == a.ModelId);
            var provider = catalog.Providers.FirstOrDefault(p => p.Id == a.ProviderId);
            if (model is null || provider is null) continue;
            var endpoint = a.EndpointIds.Select(id => catalog.Endpoints.FirstOrDefault(e => e.Id == id)).FirstOrDefault(e => e is not null);
            var metrics = catalog.PricingProfiles.FirstOrDefault(p => p.Id == a.PricingProfileId)?.Metrics ?? [];
            list.Add(new AcessoInfo(model, catalog.Manufacturers.FirstOrDefault(m => m.Id == model.ManufacturerId), provider, a, endpoint,
                CloudCostCalculator.DisplayMetric(metrics), metrics));
        }
        return list;
    }
}

/// <summary>Textos e formatos da Central de IA (pt-BR é a origem da tradução).</summary>
public static class CentralDeIaTexto
{
    /// <summary>Dica em linguagem comum para os códigos de recusa mais comuns (vazio quando não há o que dizer além do motivo do provedor).</summary>
    public static string ErrorHint(string? code) => code switch
    {
        "billing" => Translator.T("Cobrança recusada: confira o plano e os créditos da sua conta no provedor."),
        "unauthorized" => Translator.T("A chave de API foi recusada pelo provedor."),
        "model-not-activated" => Translator.T("Este modelo não está ativado na sua conta do provedor: ative-o na página de ativação de modelos do console do provedor e tente de novo."),
        _ => "",
    };

    /// <summary>Texto para mostrar depois de "o provedor não aceitou": a dica do código e o motivo que o provedor informou (texto simples, curto).</summary>
    public static string ReasonSuffix(AiJobRecord? job)
    {
        if (job is null) return "";
        var parts = new List<string>();
        if (ErrorHint(job.SafeErrorCode) is { Length: > 0 } hint) parts.Add(hint);
        if (!string.IsNullOrWhiteSpace(job.ProviderMessage)) parts.Add(Translator.F("Motivo informado pelo provedor: {0}", job.ProviderMessage));
        return parts.Count == 0 ? "" : Environment.NewLine + string.Join(Environment.NewLine, parts);
    }

    public static string Money(decimal value, string currency)
    {
        var symbol = currency switch { "USD" => "US$", "BRL" => "R$", _ => currency };
        var digits = value is > 0 and < 1 ? "0.####" : "0.00";
        return $"{symbol} {value.ToString(digits, NumberCulture())}";
    }

    public static string Quantity(decimal q) => q.ToString("0.###", NumberCulture());

    /// <summary>Formato dos números no idioma da interface (pt-BR quando o idioma não tem cultura no sistema).</summary>
    private static CultureInfo NumberCulture()
    {
        try { return CultureInfo.GetCultureInfo(Translator.Language); }
        catch (CultureNotFoundException) { return CultureInfo.GetCultureInfo("pt-BR"); }
    }

    private const string OwnApiSuffix = " (API própria)";

    /// <summary>Nome do provedor para mostrar: o catálogo escreve "OpenAI (API própria)" em português, e o sufixo é traduzido.</summary>
    public static string ProviderLabel(string name) =>
        name.EndsWith(OwnApiSuffix, StringComparison.Ordinal) ? name[..^OwnApiSuffix.Length] + " (" + Translator.T("API própria") + ")" : name;

    public static string Unit(string unit) => unit switch
    {
        "second" => Translator.T("segundo"),
        "image" => Translator.T("imagem"),
        "1k-tokens" => Translator.T("mil tokens"),
        "1k-characters" => Translator.T("mil caracteres"),
        "job" => Translator.T("tarefa"),
        _ => Translator.T(unit), // texto livre do catálogo (por exemplo "segundo de vídeo 720p"): as traduções vêm de resources/i18n
    };

    public static string Availability(CloudAvailability a) => a switch
    {
        CloudAvailability.Available => Translator.T("Disponível"),
        CloudAvailability.UnderEvaluation => Translator.T("Aguardando validação"),
        CloudAvailability.Unavailable => Translator.T("Indisponível"),
        CloudAvailability.Discontinued => Translator.T("Descontinuado"),
        CloudAvailability.TemporarilyUnavailable => Translator.T("Indisponível por enquanto"),
        _ => Translator.T("Sem suporte"),
    };

    public static string Capability(string id) => id switch
    {
        CloudCapabilities.TextGeneration => Translator.T("Escrever textos (roteiros, legendas, ideias)"),
        CloudCapabilities.ImageAnalysis => Translator.T("Entender o que há em uma imagem"),
        CloudCapabilities.VideoAnalysis => Translator.T("Entender o que há em um vídeo"),
        CloudCapabilities.TextToImage => Translator.T("Criar uma imagem a partir de uma descrição"),
        CloudCapabilities.ImageToImage => Translator.T("Transformar uma imagem que você já tem"),
        CloudCapabilities.Inpainting => Translator.T("Editar partes de uma imagem"),
        CloudCapabilities.TextToVideo => Translator.T("Criar um vídeo a partir de uma descrição"),
        CloudCapabilities.ImageToVideo => Translator.T("Animar uma imagem (vira um vídeo)"),
        CloudCapabilities.VideoToVideo => Translator.T("Transformar um vídeo que você já tem"),
        CloudCapabilities.SpeechToText => Translator.T("Transcrever uma fala em texto (legendas)"),
        CloudCapabilities.TextToSpeech => Translator.T("Criar uma narração a partir de um texto"),
        CloudCapabilities.MusicGeneration => Translator.T("Criar música"),
        CloudCapabilities.SoundEffects => Translator.T("Criar efeitos sonoros"),
        CloudCapabilities.Upscale => Translator.T("Ampliar e melhorar a nitidez"),
        CloudCapabilities.BackgroundRemoval => Translator.T("Remover o fundo"),
        CloudCapabilities.VoiceConversion => Translator.T("Trocar a voz de uma gravação"),
        CloudCapabilities.AudioIsolation => Translator.T("Isolar a voz e reduzir o ruído"),
        CloudCapabilities.AvatarGeneration => Translator.T("Criar um vídeo com avatar falante"),
        CloudCapabilities.LipSync => Translator.T("Sincronizar os lábios com um áudio"),
        CloudCapabilities.VideoTranslation => Translator.T("Traduzir e dublar um vídeo"),
        CloudCapabilities.PromptGeneration => Translator.T("Criar roteiros e ideias de cena"),
        _ => id,
    };

    /// <summary>Nome da categoria do catálogo em linguagem comum (o catálogo guarda ids em inglês; texto livre passa como está).</summary>
    public static string Category(string id) => id switch
    {
        "image" => Translator.T("Imagens"),
        "video" => Translator.T("Vídeos"),
        "audio" => Translator.T("Voz e áudio"),
        "language" => Translator.T("Textos e roteiros"),
        _ => id,
    };

    public static string JobStatus(AiJobStatus s) => s switch
    {
        AiJobStatus.Draft => Translator.T("Rascunho"),
        AiJobStatus.AwaitingConsent => Translator.T("Aguardando consentimento"),
        AiJobStatus.Queued => Translator.T("Na fila"),
        AiJobStatus.Submitted => Translator.T("Enviada ao provedor"),
        AiJobStatus.Running => Translator.T("Em andamento"),
        AiJobStatus.Downloading => Translator.T("Baixando resultado"),
        AiJobStatus.Completed => Translator.T("Concluída"),
        AiJobStatus.Failed => Translator.T("Falhou"),
        AiJobStatus.CancelRequested => Translator.T("Cancelamento pedido"),
        AiJobStatus.Cancelled => Translator.T("Cancelada"),
        _ => Translator.T("Estado incerto"),
    };

    public static string Connection(ProviderConnectionStatus s) => s switch
    {
        ProviderConnectionStatus.NotConfigured => Translator.T("Não conectado"),
        ProviderConnectionStatus.Validating => Translator.T("Validando"),
        ProviderConnectionStatus.Connected => Translator.T("Conectado"),
        ProviderConnectionStatus.InvalidCredential => Translator.T("Chave inválida"),
        ProviderConnectionStatus.Limited => Translator.T("Limitado"),
        ProviderConnectionStatus.Unavailable => Translator.T("Indisponível"),
        _ => Translator.T("Desligado"),
    };
}
