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

    /// <summary>
    /// Estimativa de uma operação a partir de TODAS as métricas do acesso e dos valores do formulário. A métrica certa depende do
    /// que foi pedido (resolução, com ou sem áudio) e a quantidade, da unidade de cobrança real do provedor (segundos do vídeo, número
    /// de imagens, tokens estimados pelo texto, caracteres). Sem informação suficiente (créditos de um agregador, imagens cobradas por
    /// token, horas de áudio) o resultado é <b>desconhecido</b>, nunca um número inventado. Na dúvida entre métricas, usa a mais cara,
    /// para o limite do orçamento nunca subestimar.
    /// </summary>
    public static CloudCostEstimate EstimateFor(CloudEndpoint? endpoint, IReadOnlyList<CloudPriceMetric> metrics, IReadOnlyDictionary<string, string> values, DateTimeOffset now)
    {
        var priced = metrics.Where(m => !IsAdditive(m)).ToList();
        if (priced.Count == 0) return Estimate(null, 0, now);
        var billing = Normalize(endpoint?.BillingUnit);

        // Unidades do catálogo de teste (uma só métrica por acesso).
        if (billing is "1k-tokens" or "1k-characters") return Estimate(priced[0], QuantityOf(endpoint?.BillingUnit, values), now);

        if (billing.Contains("second", StringComparison.Ordinal) || billing.Contains("segundo", StringComparison.Ordinal))
        {
            var seconds = Seconds(endpoint, values);
            // Tabela por faixa de duração (Vidu: áudio até 5 s ou até 10 s; Vidu 2.0 até 4 s ou até 8 s): preço fechado da menor faixa que cobre a duração.
            var tiered = priced.Where(m => TierLimit(m) is not null).ToList();
            if (tiered.Count > 0)
            {
                var pool = ByRequest(tiered, values);
                var tier = pool.Where(m => TierLimit(m) >= seconds).OrderBy(TierLimit).ThenByDescending(m => m.UnitPrice).FirstOrDefault()
                    ?? pool.OrderByDescending(TierLimit).First();
                return Estimate(tier, 1, now);
            }
            var metric = Pick(priced, values);
            // Preço do 1º segundo diferente do dos seguintes (Vidu Q2): métrica adicional "<id>-first" com o preço TOTAL do 1º segundo.
            var first = metrics.FirstOrDefault(m => m.MetricId == metric.MetricId + "-first");
            // Áudio direto ligado soma um valor fixo por tarefa (métrica adicional "extra-audio").
            var extra = values.GetValueOrDefault("audio") == "true" ? metrics.FirstOrDefault(m => m.MetricId == "extra-audio") : null;
            if (first is not null || extra is not null)
            {
                var total = first is null ? metric.UnitPrice * seconds : first.UnitPrice + Math.Max(0m, seconds - 1m) * metric.UnitPrice;
                total += extra?.UnitPrice ?? 0m;
                return Estimate(metric with { UnitPrice = total }, 1, now);
            }
            return Estimate(metric, metric.MetricId.EndsWith("-5s", StringComparison.Ordinal) ? seconds / 5m : seconds, now);
        }
        if (billing.StartsWith("image", StringComparison.Ordinal))
        {
            var count = Math.Max(1, Number(values, "num_images", "quantidade", "quantity", "n") ?? 1);
            return WithInputImages(Estimate(Pick(priced, values), count, now), metrics, values);
        }
        if (billing.Contains("minut", StringComparison.Ordinal))
        {
            // Áudio cobrado pelo minuto de SAÍDA, que só se conhece depois: a duração vem do campo "duracao_estimada" (segundos; padrão
            // 60). A separação de trilhas cobra a soma das trilhas (até 6), então a estimativa conservadora multiplica por 6.
            var separation = billing.Contains("trilha", StringComparison.Ordinal) || billing.Contains("track", StringComparison.Ordinal);
            var candidates = priced.Where(m => Has(m, "separa") == separation).ToList();
            var metric = (candidates.Count > 0 ? candidates : priced).MaxBy(m => m.UnitPrice)!;
            var seconds = Math.Max(1m, Number(values, "duracao_estimada") ?? 60m);
            return Estimate(metric, seconds / 60m * (separation ? 6m : 1m), now);
        }
        if (billing.StartsWith("token", StringComparison.Ordinal))
        {
            // Texto: entrada pelo tamanho do pedido (cerca de 4 caracteres por token) e saída pelo limite pedido (ou 1.024 tokens).
            var input = priced.FirstOrDefault(m => Has(m, "input") && !Has(m, "cached") && !Has(m, "image"));
            var output = priced.FirstOrDefault(m => Has(m, "output") && !Has(m, "image"));
            if (input is null || output is null || !string.Equals(input.Currency, output.Currency, StringComparison.Ordinal)) return Estimate(null, 0, now);
            var characters = (values.GetValueOrDefault("prompt")?.Length ?? 0) + (values.GetValueOrDefault("system")?.Length ?? 0);
            var inputTokens = Math.Max(1m, characters / 4m);
            var outputTokens = Number(values, "max_tokens", "max_output_tokens") ?? 1024m;
            var expected = (inputTokens * input.UnitPrice + outputTokens * output.UnitPrice) / 1_000_000m;
            return new CloudCostEstimate(expected, expected, Math.Round(expected * MaxFactor, 4), input.Currency, true,
                [string.Create(CultureInfo.InvariantCulture, $"input-tokens={inputTokens};output-tokens={outputTokens}")], now);
        }
        if (billing.StartsWith("character", StringComparison.Ordinal))
        {
            var metric = priced.FirstOrDefault(m => Normalize(m.MetricId + " " + m.Unit).Contains("caracter", StringComparison.Ordinal) || Has(m, "characters"));
            return metric is null ? Estimate(null, 0, now) : Estimate(metric, Math.Max(0.001m, (values.GetValueOrDefault("text")?.Length ?? values.GetValueOrDefault("texto")?.Length ?? 0) / 1000m), now);
        }
        return Estimate(null, 0, now);
    }

    /// <summary>
    /// Soma ao custo de saída o das imagens de entrada, quando o acesso tem métricas "adicional" com "input-image" no id (e
    /// "after-first" quando a primeira imagem é grátis). Cada caminho do campo <c>reference_images</c> é uma imagem.
    /// </summary>
    private static CloudCostEstimate WithInputImages(CloudCostEstimate estimate, IReadOnlyList<CloudPriceMetric> metrics, IReadOnlyDictionary<string, string> values)
    {
        if (estimate.Expected is not { } expected || estimate.Maximum is not { } maximum) return estimate;
        var images = values.GetValueOrDefault("reference_images")?.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length ?? 0;
        var extra = 0m;
        foreach (var m in metrics.Where(m => IsAdditive(m) && Has(m, "input-image") && string.Equals(m.Currency, estimate.Currency, StringComparison.Ordinal)))
            extra += m.UnitPrice * (Has(m, "after-first") ? Math.Max(0, images - 1) : images);
        return extra == 0 ? estimate : estimate with
        {
            Expected = expected + extra, Minimum = (estimate.Minimum ?? expected) + extra, Maximum = Math.Round(maximum + extra * MaxFactor, 4),
            Assumptions = [.. estimate.Assumptions, string.Create(CultureInfo.InvariantCulture, $"input-images={images};input-extra={extra}")],
        };
    }

    /// <summary>Métrica mostrada na lista do catálogo ("a partir de"): a mais barata das métricas básicas (sem adicionais nem entrada em cache).</summary>
    public static CloudPriceMetric? DisplayMetric(IReadOnlyList<CloudPriceMetric> metrics) =>
        metrics.Where(m => !IsAdditive(m) && !Has(m, "cached")).OrderBy(m => m.UnitPrice).FirstOrDefault() ?? metrics.FirstOrDefault();

    /// <summary>Escolhe a métrica pelo que foi pedido (resolução, tamanho, qualidade, áudio); na dúvida, a mais cara.</summary>
    private static CloudPriceMetric Pick(IReadOnlyList<CloudPriceMetric> priced, IReadOnlyDictionary<string, string> values)
    {
        var pool = ByRequest(priced, values);

        // Preço com e sem áudio: o padrão dos modelos é gerar com áudio.
        var withoutAudio = new[] { "generate_audio", "audio", "settings.audio" }.Any(n => values.GetValueOrDefault(n) == "false");
        if (pool.Any(m => AudioVariant(m) == true) && pool.Any(m => AudioVariant(m) == false))
            pool = [.. pool.Where(m => AudioVariant(m) is null || AudioVariant(m) == !withoutAudio)];
        return pool.MaxBy(m => m.UnitPrice)!;
    }

    /// <summary>Restringe às métricas da resolução/tamanho/qualidade pedidos; sem correspondência, devolve todas.</summary>
    private static IReadOnlyList<CloudPriceMetric> ByRequest(IReadOnlyList<CloudPriceMetric> priced, IReadOnlyDictionary<string, string> values)
    {
        var wanted = new[] { "resolution", "resolucao", "size", "quality" }
            .Select(n => values.GetValueOrDefault(n)).Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => Normalize(v)).ToList();
        var byRequest = priced.Where(m => wanted.Any(w => Normalize(m.MetricId + " " + m.Unit).Contains(w, StringComparison.Ordinal))).ToList();
        return byRequest.Count > 0 ? byRequest : priced;
    }

    /// <summary>Limite de duração, em segundos, de uma métrica de faixa (id terminado em <c>-ate-Ns</c>); <c>null</c> para as demais.</summary>
    private static int? TierLimit(CloudPriceMetric m)
    {
        var id = m.MetricId;
        var at = id.LastIndexOf("-ate-", StringComparison.Ordinal);
        return at >= 0 && id.EndsWith('s') && int.TryParse(id.AsSpan(at + 5, id.Length - at - 6), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : null;
    }

    /// <summary><c>true</c> = preço com áudio, <c>false</c> = sem áudio, <c>null</c> = a métrica não distingue.</summary>
    private static bool? AudioVariant(CloudPriceMetric m)
    {
        var text = Normalize(m.MetricId + " " + m.Unit);
        if (text.Contains("audio-on", StringComparison.Ordinal) || text.Contains("com audio", StringComparison.Ordinal)) return true;
        if (text.Contains("audio-off", StringComparison.Ordinal) || text.Contains("sem audio", StringComparison.Ordinal)) return false;
        return null;
    }

    private static bool IsAdditive(CloudPriceMetric m) => Normalize(m.Unit).StartsWith("adicional", StringComparison.Ordinal) || Has(m, "hdr");

    private static bool Has(CloudPriceMetric m, string word) => Normalize(m.MetricId + " " + m.Unit).Contains(word, StringComparison.Ordinal);

    /// <summary>Segundos do vídeo pedido; duração "auto" ou ausente usa o padrão numérico ou, na dúvida, o maior valor aceito.</summary>
    private static decimal Seconds(CloudEndpoint? endpoint, IReadOnlyDictionary<string, string> values)
    {
        string[] names = ["duracao", "duration", "duration_secs", "seconds"];
        var given = Number(values, names);
        if (given is > 0) return given.Value;
        var parameter = endpoint?.Parameters.FirstOrDefault(p => names.Contains(p.Name));
        // Valor não positivo (a Kie.ai usa -1 para o modelo escolher) é "automático": estima pelo maior valor aceito, não pelo padrão.
        var automatic = given is <= 0;
        if (!automatic && decimal.TryParse(parameter?.Default, NumberStyles.Number, CultureInfo.InvariantCulture, out var standard) && standard > 0) return standard;
        if (automatic && parameter?.Max is > 0 and var max) return max;
        var choices = parameter?.Choices.Select(c => decimal.TryParse(c, NumberStyles.Number, CultureInfo.InvariantCulture, out var n) ? n : 0m).Where(n => n > 0).ToList();
        if (choices is { Count: > 0 }) return choices.Max();
        return parameter?.Max ?? 5m;
    }

    private static decimal? Number(IReadOnlyDictionary<string, string> values, params string[] names)
    {
        foreach (var name in names)
            if (values.TryGetValue(name, out var raw) && decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var n)) return n;
        return null;
    }

    /// <summary>Minúsculas e sem acentos, para comparar unidades e ids escritos em português ou inglês.</summary>
    private static string Normalize(string? text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        var decomposed = text.Normalize(System.Text.NormalizationForm.FormD);
        var builder = new System.Text.StringBuilder(decomposed.Length);
        foreach (var c in decomposed)
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) builder.Append(char.ToLowerInvariant(c));
        return builder.ToString();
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
