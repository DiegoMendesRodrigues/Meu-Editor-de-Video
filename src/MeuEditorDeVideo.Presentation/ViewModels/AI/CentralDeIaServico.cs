// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.Services;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>Um modelo visto por um provedor de acesso: junta catálogo, endpoint e preço para a interface.</summary>
public sealed record AcessoInfo(
    CloudModel Model, CloudManufacturer? Manufacturer, CloudProvider Provider, CloudModelAccess Access, CloudEndpoint? Endpoint, CloudPriceMetric? Price)
{
    /// <summary>Só se usa um acesso disponível, habilitado e com endpoint validado (capacidade pertence ao endpoint).</summary>
    public bool IsUsable => Access.IsEnabled && Access.Availability == CloudAvailability.Available && Endpoint is { ValidatedAt: not null };

    /// <summary>Capacidades realmente habilitadas: declaradas como disponíveis num endpoint validado.</summary>
    public IReadOnlyList<string> Capabilities => Endpoint is { ValidatedAt: not null } e
        ? [.. e.Capabilities.Where(c => c.Availability == CloudAvailability.Available).Select(c => c.CapabilityId)]
        : [];

    public string PriceText => Price is null ? "Preço desconhecido" : $"{CentralDeIaTexto.Money(Price.UnitPrice, Price.Currency)} por {CentralDeIaTexto.Unit(Price.Unit)}";

    public string AvailabilityText => CentralDeIaTexto.Availability(Access.Availability);
}

/// <summary>Registro de consumo (estimado antes, reportado pelo provedor depois).</summary>
public sealed record UsoRegistro(DateTimeOffset At, string ProviderName, string ModelName, decimal? Estimated, decimal? Reported, string Currency)
{
    public decimal? Amount => Reported ?? Estimated;

    public string Kind => Reported is not null ? "Reportado" : "Estimado";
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

    public CentralDeIaServico(ICentralDeIaFonte fonte, ISettingsService settings, IDialogService dialogs, ISecretStore? secrets = null)
    {
        _fonte = fonte;
        _settings = settings;
        _dialogs = dialogs;
        _secrets = secrets;
        Accesses = Build(fonte.Catalog);
    }

    public CloudCatalog Catalog => _fonte.Catalog;

    public bool IsTestData => _fonte.IsTestData;

    public IReadOnlyList<AcessoInfo> Accesses { get; }

    public ObservableCollection<AiJobRecord> Jobs { get; } = [];

    public ObservableCollection<UsoRegistro> Usage { get; } = [];

    public event EventHandler? Changed;

    public CloudAiSettings Cloud => _settings.Current.CloudAi;

    public bool SecretStoreAvailable => _secrets?.IsAvailable ?? false;

    public bool HasKey(string providerId) => _secrets is { IsAvailable: true } s && s.Exists(new SecretKey(providerId));

    public bool HasAdapter(string providerId) => _fonte.Providers.Find(providerId) is not null;

    // ------------------------------------------------------------ acesso

    public CloudAiAccess Access(string providerId)
    {
        if (!Cloud.Enabled) return CloudAiAccess.CloudDisabled;
        if (!Cloud.EnabledProviders.Contains(providerId, StringComparer.Ordinal)) return CloudAiAccess.ProviderDisabled;
        if (!SecretStoreAvailable) return CloudAiAccess.SecretStoreUnavailable;
        return HasKey(providerId) ? CloudAiAccess.Allowed : CloudAiAccess.NoCredential;
    }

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

    /// <summary>Grava a chave no cofre. Devolve falso se não houver cofre. A chave não fica guardada em nenhum outro lugar.</summary>
    public bool SaveKey(string providerId, string key)
    {
        if (_secrets is not { IsAvailable: true } store || string.IsNullOrWhiteSpace(key)) return false;
        store.Save(new SecretKey(providerId), key.Trim());
        Raise();
        return true;
    }

    public void RemoveKey(string providerId)
    {
        _secrets?.Delete(new SecretKey(providerId));
        Raise();
    }

    public void Raise() => Changed?.Invoke(this, EventArgs.Empty);

    // ------------------------------------------------------------ custo

    /// <summary>Estimativa de uma operação a partir dos valores do formulário. Sem preço, os valores ficam nulos (desconhecido).</summary>
    public static CloudCostEstimate EstimateFor(AcessoInfo info, IReadOnlyDictionary<string, string> values) =>
        EstimateFor(info.Price, QuantityOf(info.Endpoint?.BillingUnit, values));

    public static CloudCostEstimate EstimateFor(CloudPriceMetric? price, decimal quantity)
    {
        if (price is null)
            return new CloudCostEstimate(null, null, null, "USD", true, ["Preço desconhecido para este acesso."], DateTimeOffset.Now);
        var expected = price.UnitPrice * quantity;
        return new CloudCostEstimate(expected, expected, Math.Round(expected * 1.2m, 4), price.Currency, true,
            [$"{CentralDeIaTexto.Quantity(quantity)} {CentralDeIaTexto.Unit(price.Unit)} × {CentralDeIaTexto.Money(price.UnitPrice, price.Currency)}.",
                "Estimativa: a cobrança vem do provedor e pode variar até 20%."], DateTimeOffset.Now);
    }

    private static decimal QuantityOf(string? unit, IReadOnlyDictionary<string, string> values)
    {
        decimal Number(string name, decimal fallback) =>
            values.TryGetValue(name, out var raw) && decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var n) ? n : fallback;
        int Length(string name) => values.TryGetValue(name, out var raw) ? raw.Length : 0;
        return unit switch
        {
            "second" => Number("duracao", 1),
            "image" => Number("quantidade", 1),
            "1k-tokens" => Math.Max(0.001m, Length("prompt") / 4m / 1000m),
            "1k-characters" => Math.Max(0.001m, Length("texto") / 1000m),
            _ => 1,
        };
    }

    public decimal MonthSpent(DateTimeOffset now) =>
        Usage.Where(u => u.At.Year == now.Year && u.At.Month == now.Month && u.Amount is not null).Sum(u => u.Amount!.Value);

    // ------------------------------------------------------------ envio

    /// <summary>
    /// Valida, confere orçamento, pede o consentimento e só então chama o adaptador. Qualquer recusa antes do envio devolve um
    /// resultado sem chamar o provedor.
    /// </summary>
    public async Task<EnvioResposta> SendAsync(AcessoInfo info, IReadOnlyDictionary<string, string> values, string purpose, CancellationToken ct = default)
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
        if (errors.Count > 0) return new EnvioResposta(EnvioResultado.Invalido, string.Join(Environment.NewLine, errors));

        var estimate = EstimateFor(info, values);
        var budget = CheckBudget(estimate);
        if (budget is not null) return new EnvioResposta(EnvioResultado.OrcamentoBloqueado, budget);

        var disclosure = BuildDisclosure(info, adapter, values, purpose, estimate);
        var decision = _dialogs.AskAiConsent(disclosure);
        if (!decision.Granted)
            return new EnvioResposta(EnvioResultado.ConsentimentoNegado, "Você não autorizou o envio. Nada foi enviado ao provedor.");

        var job = new AiJobRecord
        {
            Id = Guid.NewGuid(), ProviderId = info.Provider.Id, EndpointId = endpoint.Id, ModelId = info.Model.Id,
            CapabilityId = info.Capabilities.FirstOrDefault() ?? CloudCapabilities.TextGeneration, Status = AiJobStatus.Queued,
            CreatedAt = DateTimeOffset.Now, UpdatedAt = DateTimeOffset.Now, EstimatedCost = estimate.Expected, Currency = estimate.Currency,
        };
        var request = new AiJobRequest
        {
            JobId = job.Id, ProviderId = info.Provider.Id, EndpointId = endpoint.Id, ProviderModelId = info.Access.ProviderModelId,
            CapabilityId = job.CapabilityId, Parameters = values,
        };
        ProviderSubmitResult result;
        try
        {
            result = await adapter.SubmitAsync(request, ct);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or TimeoutException)
        {
            // A mensagem da exceção não vai para a tela nem para o registro: só um código seguro.
            result = new ProviderSubmitResult(false, null, "falha");
        }

        if (!result.Accepted)
        {
            Jobs.Insert(0, job with { Status = AiJobStatus.Failed, SafeErrorCode = result.SafeErrorCode });
            Raise();
            return result.SafeErrorCode == "offline"
                ? new EnvioResposta(EnvioResultado.Offline, "Sem conexão com a internet. Nada foi cobrado; o editor continua funcionando.", Jobs[0])
                : new EnvioResposta(EnvioResultado.Falhou, "O provedor não aceitou o pedido.", Jobs[0]);
        }

        job = job with { Status = AiJobStatus.Submitted, ProviderTaskId = result.ProviderTaskId };
        Jobs.Insert(0, job);
        Usage.Insert(0, new UsoRegistro(DateTimeOffset.Now, info.Provider.Name, info.Model.Name, estimate.Expected, null, estimate.Currency));
        Raise();
        return new EnvioResposta(EnvioResultado.Enviado, $"Enviado ao provedor {info.Provider.Name}.", job);
    }

    private string? CheckBudget(CloudCostEstimate estimate)
    {
        var c = Cloud;
        if (estimate.Expected is null)
            return c.BlockWhenPriceUnknown ? "O preço deste acesso é desconhecido e o envio está bloqueado nas Configurações de IA." : null;
        if (c.PerJobLimit is { } perJob && estimate.Maximum > perJob)
            return $"O custo estimado ({CentralDeIaTexto.Money(estimate.Maximum!.Value, estimate.Currency)}) passa do limite por operação ({CentralDeIaTexto.Money(perJob, c.BudgetCurrency)}).";
        if (c.MonthlyLimit is { } monthly && MonthSpent(DateTimeOffset.Now) + estimate.Expected > monthly)
            return $"Esta operação passaria do limite mensal ({CentralDeIaTexto.Money(monthly, c.BudgetCurrency)}).";
        return null;
    }

    private static AiDataDisclosure BuildDisclosure(AcessoInfo info, ICloudAiProvider adapter, IReadOnlyDictionary<string, string> values, string purpose, CloudCostEstimate estimate)
    {
        var inputs = info.Endpoint!.Parameters
            .Where(p => p.Type == CloudParameterType.Asset && values.TryGetValue(p.Name, out var v) && !string.IsNullOrWhiteSpace(v))
            .Select(p => new AiInputDisclosure($"{p.Name}: {values[p.Name]}", p.AssetKinds.FirstOrDefault() ?? "arquivo", 0))
            .ToList();
        return new AiDataDisclosure
        {
            ProviderId = info.Provider.Id, ProviderName = info.Provider.Name, ModelName = info.Model.Name, DestinationHost = adapter.Host,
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

    /// <summary>Impressão digital do que foi mostrado: o consentimento vale só para esse conteúdo, modelo e finalidade.</summary>
    public static string Fingerprint(AiDataDisclosure d)
    {
        var text = string.Join('|', d.ProviderId, d.ModelName, d.DestinationHost, d.Purpose, d.SendsPrompt,
            string.Join(';', d.Inputs.Select(i => $"{i.Description}/{i.MediaType}/{i.SizeBytes}")));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)))[..16];
    }

    // ------------------------------------------------------------ tarefas

    /// <summary>Consulta no provedor as tarefas ainda abertas e atualiza estado e custo reportado.</summary>
    public async Task RefreshJobsAsync(CancellationToken ct = default)
    {
        for (var i = 0; i < Jobs.Count; i++)
        {
            var job = Jobs[i];
            if (job.Status is AiJobStatus.Completed or AiJobStatus.Failed or AiJobStatus.Cancelled || job.ProviderTaskId is null || job.ProviderId is null) continue;
            if (_fonte.Providers.Find(job.ProviderId) is not { } adapter) continue;
            var snapshot = await adapter.GetJobAsync(job.ProviderTaskId, ct);
            Jobs[i] = job with { Status = snapshot.Status, ActualCost = snapshot.ReportedCost ?? job.ActualCost, UpdatedAt = DateTimeOffset.Now, SafeErrorCode = snapshot.SafeErrorCode };
            if (snapshot.Status == AiJobStatus.Completed && snapshot.ReportedCost is { } cost)
            {
                var provider = Catalog.Providers.FirstOrDefault(p => p.Id == job.ProviderId)?.Name ?? job.ProviderId;
                var model = Catalog.Models.FirstOrDefault(m => m.Id == job.ModelId)?.Name ?? job.ModelId;
                Usage.Insert(0, new UsoRegistro(DateTimeOffset.Now, provider, model, job.EstimatedCost, cost, job.Currency));
            }
        }
        Raise();
    }

    /// <summary>Pede o cancelamento. Sem cancelamento real no provedor, só o acompanhamento é interrompido (e a tela diz isso).</summary>
    public async Task<string> CancelJobAsync(Guid id, CancellationToken ct = default)
    {
        var index = Jobs.ToList().FindIndex(j => j.Id == id);
        if (index < 0) return "";
        var job = Jobs[index];
        var adapter = job.ProviderId is null ? null : _fonte.Providers.Find(job.ProviderId);
        var supports = Catalog.Endpoints.FirstOrDefault(e => e.Id == job.EndpointId)?.SupportsCancel == true;
        if (adapter is null || job.ProviderTaskId is null) return "";
        if (supports && (await adapter.CancelAsync(job.ProviderTaskId, ct)).Confirmed)
        {
            Jobs[index] = job with { Status = AiJobStatus.Cancelled, UpdatedAt = DateTimeOffset.Now };
            Raise();
            return "Tarefa cancelada no provedor.";
        }
        Jobs[index] = job with { Status = AiJobStatus.Cancelled, UpdatedAt = DateTimeOffset.Now };
        Raise();
        return "Acompanhamento interrompido: o provedor pode concluir e cobrar esta tarefa.";
    }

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
            var price = catalog.PricingProfiles.FirstOrDefault(p => p.Id == a.PricingProfileId)?.Metrics.FirstOrDefault();
            list.Add(new AcessoInfo(model, catalog.Manufacturers.FirstOrDefault(m => m.Id == model.ManufacturerId), provider, a, endpoint, price));
        }
        return list;
    }
}

/// <summary>Textos e formatos da Central de IA (pt-BR é a origem da tradução).</summary>
public static class CentralDeIaTexto
{
    public static string Money(decimal value, string currency)
    {
        var symbol = currency == "USD" ? "US$" : currency;
        var digits = value is > 0 and < 1 ? "0.####" : "0.00";
        return $"{symbol} {value.ToString(digits, CultureInfo.GetCultureInfo("pt-BR"))}";
    }

    public static string Quantity(decimal q) => q.ToString("0.###", CultureInfo.GetCultureInfo("pt-BR"));

    public static string Unit(string unit) => unit switch
    {
        "second" => "segundo",
        "image" => "imagem",
        "1k-tokens" => "mil tokens",
        "1k-characters" => "mil caracteres",
        "job" => "tarefa",
        _ => unit,
    };

    public static string Availability(CloudAvailability a) => a switch
    {
        CloudAvailability.Available => "Disponível",
        CloudAvailability.UnderEvaluation => "Aguardando validação",
        CloudAvailability.Unavailable => "Indisponível",
        CloudAvailability.Discontinued => "Descontinuado",
        CloudAvailability.TemporarilyUnavailable => "Indisponível por enquanto",
        _ => "Sem suporte",
    };

    public static string Capability(string id) => id switch
    {
        CloudCapabilities.TextGeneration => "Geração de texto",
        CloudCapabilities.ImageAnalysis => "Análise de imagem",
        CloudCapabilities.VideoAnalysis => "Análise de vídeo",
        CloudCapabilities.TextToImage => "Texto para imagem",
        CloudCapabilities.ImageToImage => "Imagem para imagem",
        CloudCapabilities.Inpainting => "Edição de imagem (inpainting)",
        CloudCapabilities.TextToVideo => "Texto para vídeo",
        CloudCapabilities.ImageToVideo => "Imagem para vídeo",
        CloudCapabilities.VideoToVideo => "Vídeo para vídeo",
        CloudCapabilities.SpeechToText => "Voz para texto",
        CloudCapabilities.TextToSpeech => "Texto para voz (TTS)",
        CloudCapabilities.MusicGeneration => "Geração de música",
        CloudCapabilities.PromptGeneration => "Geração de roteiros",
        _ => id,
    };

    public static string JobStatus(AiJobStatus s) => s switch
    {
        AiJobStatus.Draft => "Rascunho",
        AiJobStatus.AwaitingConsent => "Aguardando consentimento",
        AiJobStatus.Queued => "Na fila",
        AiJobStatus.Submitted => "Enviada ao provedor",
        AiJobStatus.Running => "Em andamento",
        AiJobStatus.Downloading => "Baixando resultado",
        AiJobStatus.Completed => "Concluída",
        AiJobStatus.Failed => "Falhou",
        AiJobStatus.CancelRequested => "Cancelamento pedido",
        AiJobStatus.Cancelled => "Cancelada",
        _ => "Estado incerto",
    };

    public static string Connection(ProviderConnectionStatus s) => s switch
    {
        ProviderConnectionStatus.NotConfigured => "Não conectado",
        ProviderConnectionStatus.Validating => "Validando",
        ProviderConnectionStatus.Connected => "Conectado",
        ProviderConnectionStatus.InvalidCredential => "Chave inválida",
        ProviderConnectionStatus.Limited => "Limitado",
        ProviderConnectionStatus.Unavailable => "Indisponível",
        _ => "Desligado",
    };
}
