// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Application.AI;

/// <summary>Estimativa de custo a partir de UMA métrica de preço (unidade real do provedor). Preço desconhecido = valores nulos.</summary>
public static class CloudCostCalculator
{
    /// <summary>Margem de variação aplicada ao máximo: a cobrança vem do provedor e pode diferir da estimativa.</summary>
    public const decimal MaxFactor = 1.2m;

    public static CloudCostEstimate Estimate(CloudPriceMetric? price, decimal quantity, DateTimeOffset now)
    {
        if (price is null)
            return new CloudCostEstimate(null, null, null, "USD", true, ["unknown-price"], now);
        var expected = price.UnitPrice * quantity;
        return new CloudCostEstimate(expected, expected, Math.Round(expected * MaxFactor, 4), price.Currency, true,
            [string.Create(CultureInfo.InvariantCulture, $"quantity={quantity};unit={price.Unit};unit-price={price.UnitPrice}")], now);
    }

    /// <summary>Quantidade cobrada de uma operação, conforme a unidade de cobrança do endpoint e os valores do formulário.</summary>
    public static decimal QuantityOf(string? unit, IReadOnlyDictionary<string, string> values)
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
}

/// <summary>Motivo de um bloqueio de orçamento.</summary>
public enum BudgetBlock
{
    None,
    PriceUnknown,
    CurrencyMismatch,
    PerJobLimit,
    DailyLimit,
    MonthlyLimit,
}

public sealed record BudgetDecision(BudgetBlock Block, decimal? Limit = null, decimal? Spent = null)
{
    public bool Allowed => Block == BudgetBlock.None;
}

/// <summary>
/// Orçamento por operação, dia e mês. Soma o consumo já registrado e as <b>reservas</b> de operações em andamento, para que
/// envios simultâneos não estourem o limite. Nunca mistura moedas: limite numa moeda e estimativa em outra bloqueia.
/// </summary>
public sealed class CloudBudgetService(ICloudUsageStore usage, ISettingsService settings, Func<DateTimeOffset>? clock = null)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<Guid, decimal> _reserved = [];
    private readonly Func<DateTimeOffset> _clock = clock ?? (() => DateTimeOffset.Now);

    /// <summary>Confere e, se permitido, reserva o valor esperado para <paramref name="jobId"/> (atomicamente).</summary>
    public BudgetDecision TryReserve(Guid jobId, CloudCostEstimate estimate)
    {
        lock (_gate)
        {
            var decision = Evaluate(estimate);
            if (decision.Allowed && estimate.Expected is { } amount) _reserved[jobId] = amount;
            return decision;
        }
    }

    /// <summary>Só confere, sem reservar (simulador e pré-visualização do custo).</summary>
    public BudgetDecision Check(CloudCostEstimate estimate)
    {
        lock (_gate) return Evaluate(estimate);
    }

    /// <summary>Libera a reserva (a tarefa terminou, falhou ou foi recusada). O consumo real fica no histórico.</summary>
    public void Release(Guid jobId)
    {
        lock (_gate) _reserved.Remove(jobId);
    }

    public decimal Spent(DateTimeOffset from, DateTimeOffset to, string currency)
    {
        lock (_gate)
            return usage.Read(from, to).Where(u => u.Currency == currency).Sum(u => u.Amount ?? 0m);
    }

    private BudgetDecision Evaluate(CloudCostEstimate estimate)
    {
        var c = settings.Current.CloudAi;
        if (estimate.Expected is not { } expected)
            return c.BlockWhenPriceUnknown ? new BudgetDecision(BudgetBlock.PriceUnknown) : new BudgetDecision(BudgetBlock.None);

        var anyLimit = c.PerJobLimit is not null || c.DailyLimit is not null || c.MonthlyLimit is not null;
        if (!anyLimit) return new BudgetDecision(BudgetBlock.None);
        if (!string.Equals(estimate.Currency, c.BudgetCurrency, StringComparison.OrdinalIgnoreCase))
            return new BudgetDecision(BudgetBlock.CurrencyMismatch);

        if (c.PerJobLimit is { } perJob && (estimate.Maximum ?? expected) > perJob)
            return new BudgetDecision(BudgetBlock.PerJobLimit, perJob);

        var now = _clock();
        var reserved = _reserved.Values.Sum();
        if (c.DailyLimit is { } daily)
        {
            var start = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, now.Offset);
            var spent = usage.Read(start, start.AddDays(1)).Where(u => u.Currency == c.BudgetCurrency).Sum(u => u.Amount ?? 0m);
            if (spent + reserved + expected > daily) return new BudgetDecision(BudgetBlock.DailyLimit, daily, spent + reserved);
        }
        if (c.MonthlyLimit is { } monthly)
        {
            var start = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, now.Offset);
            var spent = usage.Read(start, start.AddMonths(1)).Where(u => u.Currency == c.BudgetCurrency).Sum(u => u.Amount ?? 0m);
            if (spent + reserved + expected > monthly) return new BudgetDecision(BudgetBlock.MonthlyLimit, monthly, spent + reserved);
        }
        return new BudgetDecision(BudgetBlock.None);
    }
}

/// <summary>Armazenamento em memória (testes e quando não há pasta de dados).</summary>
public sealed class InMemoryCloudUsageStore : ICloudUsageStore
{
    private readonly List<CloudUsageEntry> _entries = [];

    public void Append(CloudUsageEntry entry)
    {
        lock (_entries) _entries.Add(entry);
    }

    public IReadOnlyList<CloudUsageEntry> Read(DateTimeOffset from, DateTimeOffset to)
    {
        lock (_entries) return CloudUsageMerge.Merge(_entries.Where(e => e.At >= from && e.At < to));
    }
}

public sealed class InMemoryCloudJobStore : ICloudJobStore
{
    private IReadOnlyList<AiJobRecord> _jobs = [];

    public IReadOnlyList<AiJobRecord> Load() => _jobs;

    public void Save(IReadOnlyList<AiJobRecord> jobs) => _jobs = [.. jobs];
}
