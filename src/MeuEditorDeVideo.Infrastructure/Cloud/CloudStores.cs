// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using System.Text.Json.Serialization;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.Infrastructure.Cloud;

internal static class CloudJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };
}

/// <summary>
/// Histórico de consumo: um arquivo JSON Lines por mês (<c>nuvem/consumo-AAAA-MM.jsonl</c>), só com anexos. Não guarda chave,
/// prompt nem conteúdo. Linhas ilegíveis são ignoradas (um arquivo cortado por queda de energia não derruba o histórico).
/// </summary>
public sealed class JsonlCloudUsageStore(IAppPaths paths, ILogger<JsonlCloudUsageStore>? logger = null) : ICloudUsageStore
{
    private readonly Lock _gate = new();

    private string Folder => Path.Combine(paths.LocalData, "nuvem");

    private string FileFor(DateTimeOffset at) => Path.Combine(Folder, $"consumo-{at.Year:0000}-{at.Month:00}.jsonl");

    public void Append(CloudUsageEntry entry)
    {
        lock (_gate)
        {
            Directory.CreateDirectory(Folder);
            File.AppendAllText(FileFor(entry.At), JsonSerializer.Serialize(entry, CloudJson.Options) + "\n");
        }
    }

    public IReadOnlyList<CloudUsageEntry> Read(DateTimeOffset from, DateTimeOffset to)
    {
        lock (_gate)
        {
            var list = new List<CloudUsageEntry>();
            for (var month = new DateTimeOffset(from.Year, from.Month, 1, 0, 0, 0, from.Offset); month < to; month = month.AddMonths(1))
            {
                var file = FileFor(month);
                if (!File.Exists(file)) continue;
                foreach (var line in File.ReadLines(file))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    try
                    {
                        if (JsonSerializer.Deserialize<CloudUsageEntry>(line, CloudJson.Options) is { } e && e.At >= from && e.At < to) list.Add(e);
                    }
                    catch (JsonException ex)
                    {
                        logger?.LogWarning("Linha de consumo ignorada: {Message}", ex.Message);
                    }
                }
            }
            return CloudUsageMerge.Merge(list);
        }
    }
}

/// <summary>Tarefas remotas em <c>nuvem/jobs.json</c>, com gravação atômica (temporário + substituição) e cópia <c>.bak</c>.</summary>
public sealed class JsonCloudJobStore(IAppPaths paths, ILogger<JsonCloudJobStore>? logger = null) : ICloudJobStore
{
    private readonly Lock _gate = new();

    private string FilePath => Path.Combine(paths.LocalData, "nuvem", "jobs.json");

    public IReadOnlyList<AiJobRecord> Load()
    {
        lock (_gate)
        {
            foreach (var candidate in new[] { FilePath, FilePath + ".bak" })
            {
                try
                {
                    if (!File.Exists(candidate)) continue;
                    return JsonSerializer.Deserialize<List<AiJobRecord>>(File.ReadAllText(candidate), CloudJson.Options) ?? [];
                }
                catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
                {
                    logger?.LogWarning("Arquivo de tarefas da nuvem ilegível: {Message}", ex.Message);
                }
            }
            return [];
        }
    }

    public void Save(IReadOnlyList<AiJobRecord> jobs)
    {
        lock (_gate)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                var tmp = FilePath + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(jobs, CloudJson.Options));
                if (File.Exists(FilePath)) File.Replace(tmp, FilePath, FilePath + ".bak", ignoreMetadataErrors: true);
                else File.Move(tmp, FilePath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger?.LogWarning("Não foi possível gravar as tarefas da nuvem: {Message}", ex.Message);
            }
        }
    }
}
