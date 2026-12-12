// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Core.Languages;
using MeuEditorDeVideo.Core.Updates;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.CloudAIEngine.Catalog;

/// <summary>De onde veio o catálogo em uso.</summary>
public enum CloudCatalogOrigin
{
    Embedded,
    LocalCache,
    Remote,
}

public enum CloudCatalogUpdateStatus
{
    Updated,
    UpToDate,

    /// <summary>Baixado mas recusado (hash, esquema, versão anterior, vencido). O catálogo em uso não muda.</summary>
    Rejected,

    /// <summary>Sem rede ou sem resposta do site. O catálogo em uso não muda.</summary>
    Unavailable,
}

/// <summary>Resultado de uma atualização do catálogo. <see cref="Warnings"/> = alertas de sanidade (por exemplo, variação grande de preço).</summary>
public sealed record CloudCatalogUpdateResult(CloudCatalogUpdateStatus Status, long? Version, IReadOnlyList<string> Warnings, string? Message);

/// <summary>Catálogo da IA na nuvem em uso. A assinatura não expõe tipos de rede.</summary>
public interface ICloudCatalogService
{
    /// <summary>Catálogo válido em uso (nunca nulo: o catálogo-base embutido é o piso).</summary>
    CloudCatalog Current { get; }

    CloudCatalogOrigin Origin { get; }

    /// <summary>Consulta o site (só a pedido do usuário ou na rotina de atualização) e troca o catálogo se houver versão nova e válida.</summary>
    Task<CloudCatalogUpdateResult> UpdateAsync(CancellationToken cancellationToken = default);
}

/// <summary>Serialização do catálogo: camelCase, enums em texto, sem comentários nem vírgulas sobrando.</summary>
public static class CloudCatalogJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
        ReadCommentHandling = JsonCommentHandling.Disallow,
        AllowTrailingCommas = false,
        MaxDepth = 32,
        WriteIndented = true,
    };

    /// <summary>Lê o catálogo; qualquer problema vira <see cref="InvalidDataException"/> (nada é executado, só lido como dados).</summary>
    public static CloudCatalog Parse(ReadOnlySpan<byte> json)
    {
        try
        {
            return JsonSerializer.Deserialize<CloudCatalog>(json, Options) ?? throw new InvalidDataException("Catálogo vazio.");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Catálogo da nuvem com formato inválido.", ex);
        }
    }

    public static byte[] ToBytes(CloudCatalog catalog) => JsonSerializer.SerializeToUtf8Bytes(catalog, Options);
}

/// <summary>
/// Mantém o catálogo da IA na nuvem. Piso: o catálogo-base embutido (funciona offline). Acima dele, o cache local
/// <c>nuvem/catalogo.json</c> (catálogo atual e o último válido anterior) e a atualização remota opcional: o
/// <c>index.json</c> dos pacotes de idioma traz o item <c>cloudCatalog</c> (versão, arquivo, tamanho, SHA-256); o hash é conferido,
/// o esquema validado e versão anterior ou vencida é recusada. O campo <c>assinatura</c> é reservado e ainda não é verificado.
/// O conteúdo é só dado: o destino das chamadas é fixo nos adaptadores.
/// </summary>
internal sealed partial class CloudCatalogService : ICloudCatalogService, IDisposable
{
    private const string ResourceName = "MeuEditorDeVideo.CloudAIEngine.Catalog.catalogo-base.json";
    /// <summary>Teto do catálogo baixado (o embutido serializado já passava de 1 MiB com os modelos da versão 15).</summary>
    private const long MaxCatalogBytes = 4L * 1024 * 1024;
    private const long MaxIndexBytes = 256 * 1024;

    private readonly string _cacheFile;
    private readonly Func<DateTimeOffset> _clock;
    private readonly ILogger? _logger;
    private readonly CloudHttpClient _http;
    private readonly object _gate = new();
    private readonly SemaphoreSlim _updateLock = new(1, 1);
    private CloudCatalog _current;
    private CloudCatalogOrigin _origin;

    public CloudCatalogService(IAppPaths paths, HttpMessageHandler? handler = null, Func<DateTimeOffset>? clock = null, ILogger? logger = null)
    {
        _cacheFile = Path.Combine(paths.LocalData, "nuvem", "catalogo.json");
        _clock = clock ?? (() => DateTimeOffset.UtcNow);
        _logger = logger;
        _http = new CloudHttpClient(UpdateEndpoints.Host, new CloudHttpOptions { MaxResponseBytes = MaxCatalogBytes, RequestTimeout = TimeSpan.FromSeconds(30) }, handler, logger);
        (_current, _origin) = Load();
    }

    public CloudCatalog Current { get { lock (_gate) return _current; } }

    public CloudCatalogOrigin Origin { get { lock (_gate) return _origin; } }

    /// <summary>Catálogo-base embutido no assembly (validado; um erro aqui é defeito do build, e os testes o pegam).</summary>
    public static CloudCatalog LoadEmbedded()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("Catálogo-base da nuvem ausente do aplicativo.");
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return CloudCatalogJson.Parse(buffer.ToArray());
    }

    private (CloudCatalog, CloudCatalogOrigin) Load()
    {
        var best = LoadEmbedded();
        var origin = CloudCatalogOrigin.Embedded;
        var now = _clock();
        var baseErrors = CloudCatalogValidator.Validate(best, now);
        if (baseErrors.Count > 0) throw new InvalidOperationException("Catálogo-base da nuvem inválido: " + string.Join(" ", baseErrors));

        foreach (var candidate in ReadCache())
        {
            try
            {
                var errors = CloudCatalogValidator.Validate(candidate, now);
                if (errors.Count > 0)
                {
                    _logger?.LogWarning("Catálogo local da nuvem ignorado: {Errors}", string.Join(" ", errors));
                    continue;
                }
                if (candidate.Version > best.Version) (best, origin) = (candidate, CloudCatalogOrigin.LocalCache);
            }
            catch (Exception ex) when (ex is InvalidDataException or ArgumentException)
            {
                _logger?.LogWarning("Catálogo local da nuvem ignorado: {Message}", ex.Message);
            }
        }
        return (best, origin);
    }

    /// <summary>Catálogo atual e último válido do cache; arquivo ausente ou ilegível = vazio (o base continua valendo).</summary>
    private List<CloudCatalog> ReadCache()
    {
        var list = new List<CloudCatalog>();
        try
        {
            if (!File.Exists(_cacheFile) || new FileInfo(_cacheFile).Length > 2 * MaxCatalogBytes + 4096) return list;
            using var doc = JsonDocument.Parse(File.ReadAllBytes(_cacheFile));
            foreach (var name in new[] { "current", "lastValid" })
            {
                if (!doc.RootElement.TryGetProperty(name, out var element) || element.ValueKind != JsonValueKind.Object) continue;
                try { list.Add(CloudCatalogJson.Parse(JsonSerializer.SerializeToUtf8Bytes(element))); }
                catch (InvalidDataException) { /* esse candidato é descartado */ }
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            _logger?.LogWarning("Cache do catálogo da nuvem ilegível: {Message}", ex.Message);
        }
        return list;
    }

    public async Task<CloudCatalogUpdateResult> UpdateAsync(CancellationToken cancellationToken = default)
    {
        await _updateLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await UpdateCoreAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (CloudProviderException ex)
        {
            _logger?.LogInformation("Atualização do catálogo da nuvem indisponível: {Code}", ex.Code);
            return new CloudCatalogUpdateResult(CloudCatalogUpdateStatus.Unavailable, null, [], $"Não foi possível consultar o site ({ex.Code}). O catálogo atual continua em uso.");
        }
        finally
        {
            _updateLock.Release();
        }
    }

    private async Task<CloudCatalogUpdateResult> UpdateCoreAsync(CancellationToken ct)
    {
        var current = Current;
        var indexResponse = await _http.SendAsync(HttpMethod.Get, LanguageEndpoints.IndexUrl.AbsolutePath, null, null, null, null, ct).ConfigureAwait(false);
        if (indexResponse.Status == 404) return new CloudCatalogUpdateResult(CloudCatalogUpdateStatus.UpToDate, current.Version, [], "O site ainda não publicou catálogo da nuvem.");
        if (indexResponse.Status != 200) return Unavailable($"O site respondeu {indexResponse.Status}.");
        if (indexResponse.Body.Length > MaxIndexBytes) return Rejected("A lista do site é grande demais.");

        long version;
        string file, sha;
        long size;
        try
        {
            using var doc = JsonDocument.Parse(indexResponse.Body);
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("cloudCatalog", out var item))
                return new CloudCatalogUpdateResult(CloudCatalogUpdateStatus.UpToDate, current.Version, [], "O site ainda não publicou catálogo da nuvem.");
            if (item.ValueKind != JsonValueKind.Object) return Rejected("Item cloudCatalog inválido.");
            version = item.TryGetProperty("version", out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt64(out var vv) ? vv : 0;
            size = item.TryGetProperty("size", out var s) && s.ValueKind == JsonValueKind.Number && s.TryGetInt64(out var ss) ? ss : 0;
            file = item.TryGetProperty("file", out var f) && f.ValueKind == JsonValueKind.String ? f.GetString() ?? "" : "";
            sha = item.TryGetProperty("sha256", out var h) && h.ValueKind == JsonValueKind.String ? (h.GetString() ?? "").ToLowerInvariant() : "";
        }
        catch (JsonException)
        {
            return Rejected("A lista do site não é um JSON válido.");
        }
        if (version < 1 || size is <= 0 or > MaxCatalogBytes || !CatalogFile().IsMatch(file) || sha.Length != 64 || !sha.All(char.IsAsciiHexDigit))
            return Rejected("O item cloudCatalog do site está fora do padrão.");
        if (version < current.Version) return Rejected($"Versão {version} é anterior à que já está em uso ({current.Version}).");
        if (version == current.Version) return new CloudCatalogUpdateResult(CloudCatalogUpdateStatus.UpToDate, current.Version, [], null);

        var fileResponse = await _http.SendAsync(HttpMethod.Get, "/languages/" + file, null, null, null, null, ct).ConfigureAwait(false);
        if (fileResponse.Status != 200) return Unavailable($"O site respondeu {fileResponse.Status} ao baixar o catálogo.");
        if (fileResponse.Body.Length != size) return Rejected("O tamanho do catálogo baixado difere do informado pelo site.");
        if (!Convert.ToHexString(SHA256.HashData(fileResponse.Body)).Equals(sha, StringComparison.OrdinalIgnoreCase))
            return Rejected("O hash do catálogo baixado não confere com o do site.");

        CloudCatalog candidate;
        try { candidate = CloudCatalogJson.Parse(fileResponse.Body); }
        catch (InvalidDataException ex) { return Rejected(ex.Message); }
        var errors = CloudCatalogValidator.Validate(candidate, _clock());
        if (errors.Count > 0) return Rejected(string.Join(" ", errors.Take(5)));
        if (candidate.Version != version) return Rejected("A versão do catálogo difere da informada pelo site.");

        var warnings = SanityWarnings(current, candidate);
        SaveCache(candidate, current);
        lock (_gate) (_current, _origin) = (candidate, CloudCatalogOrigin.Remote);
        _logger?.LogInformation("Catálogo da nuvem atualizado para a versão {Version} ({Warnings} alertas).", candidate.Version, warnings.Count);
        return new CloudCatalogUpdateResult(CloudCatalogUpdateStatus.Updated, candidate.Version, warnings, null);

        CloudCatalogUpdateResult Rejected(string message)
        {
            _logger?.LogWarning("Catálogo remoto da nuvem recusado: {Message}", message);
            return new CloudCatalogUpdateResult(CloudCatalogUpdateStatus.Rejected, null, [], message);
        }
        CloudCatalogUpdateResult Unavailable(string message) => new(CloudCatalogUpdateStatus.Unavailable, null, [], message);
    }

    /// <summary>Preço que mais que dobra ou cai a menos da metade, ou provedor que sumiu, vira alerta (não bloqueia).</summary>
    internal static List<string> SanityWarnings(CloudCatalog old, CloudCatalog fresh)
    {
        var warnings = new List<string>();
        var oldPrices = old.PricingProfiles.SelectMany(p => p.Metrics.Select(m => (Key: $"{p.Id}/{m.MetricId}", m.UnitPrice, m.Currency)))
            .ToDictionary(x => x.Key, x => x, StringComparer.Ordinal);
        foreach (var p in fresh.PricingProfiles)
            foreach (var m in p.Metrics)
            {
                if (!oldPrices.TryGetValue($"{p.Id}/{m.MetricId}", out var before) || before.UnitPrice <= 0) continue;
                var ratio = m.UnitPrice / before.UnitPrice;
                if (before.Currency != m.Currency || ratio > 2m || ratio < 0.5m)
                    warnings.Add(string.Create(CultureInfo.InvariantCulture, $"Preço '{p.Id}/{m.MetricId}' mudou de {before.UnitPrice} {before.Currency} para {m.UnitPrice} {m.Currency}."));
            }
        foreach (var provider in old.Providers)
            if (fresh.Providers.All(x => x.Id != provider.Id)) warnings.Add($"O provedor '{provider.Id}' saiu do catálogo.");
        return warnings;
    }

    /// <summary>Grava o novo catálogo e guarda o anterior como "último válido" (gravação atômica).</summary>
    private void SaveCache(CloudCatalog fresh, CloudCatalog previous)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_cacheFile)!);
            var temp = _cacheFile + ".tmp";
            var payload = new Dictionary<string, CloudCatalog> { ["current"] = fresh, ["lastValid"] = previous };
            File.WriteAllBytes(temp, JsonSerializer.SerializeToUtf8Bytes(payload, CloudCatalogJson.Options));
            File.Move(temp, _cacheFile, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger?.LogWarning("Não foi possível gravar o cache do catálogo da nuvem: {Message}", ex.Message);
        }
    }

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9._-]{0,100}\.json$")]
    private static partial Regex CatalogFile();

    public void Dispose()
    {
        _http.Dispose();
        _updateLock.Dispose();
    }
}
