// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace MeuEditorDeVideo.Application.AI;

/// <summary>Resultado guardado na biblioteca. O caminho é sempre relativo à pasta <c>Library</c>.</summary>
public sealed record LibraryEntry(
    Guid Id, DateTimeOffset At, string ProviderId, string ProviderName, string ModelId, string ModelName, string Kind, string ApiName,
    string RelativePath, Guid JobId, string CapabilityId, string? EndpointId);

/// <summary>
/// Biblioteca de resultados das IAs remotas: a pasta <c>Library</c> dentro da pasta de projetos configurada (o nome é sempre este, em
/// qualquer idioma e sistema), com uma subpasta por provedor. É compartilhada por todos os projetos. Cada arquivo se chama
/// "dd-MM-yyyy HH-mm-ss modelo tipo nome-enviado-pela-API" e um índice (<c>library.json</c>) guarda de onde veio. Só o conteúdo que o usuário
/// gerou e o provedor devolveu entra aqui; nada daqui é enviado a lugar nenhum.
/// </summary>
public sealed class ResultLibrary(Func<string> projectsDirectory)
{
    public const string FolderName = "Library";
    private const string IndexName = "library.json";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly object _gate = new();

    public string Root => Path.Combine(projectsDirectory(), FolderName);

    /// <summary>Nome da pasta do provedor: só letras, números e espaços (sem pontos nem outros caracteres especiais).</summary>
    public static string ProviderFolderName(string providerName)
    {
        var sb = new StringBuilder();
        foreach (var c in providerName.Normalize(NormalizationForm.FormC))
            sb.Append(c == '.' ? ' ' : char.IsLetterOrDigit(c) || c == ' ' ? c : ' ');
        var name = string.Join(' ', sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return name.Length == 0 ? "Provedor" : name;
    }

    /// <summary>"data hora modelo tipo nome": barras e dois-pontos da data viram hífens; caracteres inválidos em nomes de arquivo saem do resto.</summary>
    public static string FileName(DateTimeOffset at, string modelName, string kind, string apiName)
    {
        var stamp = at.ToLocalTime().ToString("dd-MM-yyyy HH-mm-ss", CultureInfo.InvariantCulture); // a data sem barras nem dois-pontos (inválidos em nomes de arquivo)
        var raw = $"{stamp} {Clean(modelName)} {Clean(kind)} {Clean(apiName)}";
        return raw.Length > 180 ? Path.GetFileNameWithoutExtension(raw)[..Math.Max(1, 180 - Path.GetExtension(raw).Length)] + Path.GetExtension(raw) : raw;
    }

    private static string Clean(string text)
    {
        // as regras do Windows valem em qualquer sistema (no Linux Path.GetInvalidFileNameChars só recusa a barra e o NUL), para o nome servir também se a pasta for levada ao Windows
        var cleaned = new string([.. text.Select(c => c < ' ' || @"\/:*?""<>|".Contains(c) || Path.GetInvalidFileNameChars().Contains(c) ? ' ' : c)]);
        return string.Join(' ', cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Trim();
    }

    public string ProviderFolder(string providerName) => Path.Combine(Root, ProviderFolderName(providerName));

    /// <summary>Cria a pasta <c>Library</c> e a de cada provedor, se não existirem.</summary>
    public void EnsureFolders(IEnumerable<string> providerNames)
    {
        Directory.CreateDirectory(Root);
        foreach (var name in providerNames) Directory.CreateDirectory(ProviderFolder(name));
    }

    public string FullPath(LibraryEntry entry)
    {
        var full = Path.GetFullPath(Path.Combine(Root, entry.RelativePath));
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Root)) + Path.DirectorySeparatorChar;
        if (!full.StartsWith(root, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
            throw new InvalidOperationException();
        return full;
    }

    /// <summary>Move o arquivo baixado para a pasta do provedor, com o nome da biblioteca, e o registra no índice.</summary>
    public LibraryEntry Add(string downloadedFile, string kind, DateTimeOffset at, string providerId, string providerName, string modelId, string modelName,
        Guid jobId, string capabilityId, string? endpointId)
    {
        var folder = ProviderFolder(providerName);
        Directory.CreateDirectory(folder);
        var apiName = Path.GetFileName(downloadedFile);
        var name = FileName(at, modelName, kind, apiName);
        var target = Path.Combine(folder, name);
        for (var n = 2; File.Exists(target); n++)
            target = Path.Combine(folder, Path.GetFileNameWithoutExtension(name) + $" ({n})" + Path.GetExtension(name));
        File.Move(downloadedFile, target);
        var entry = new LibraryEntry(Guid.NewGuid(), at, providerId, providerName, modelId, modelName, kind, apiName,
            Path.GetRelativePath(Root, target), jobId, capabilityId, endpointId);
        lock (_gate)
        {
            var list = ReadIndex();
            list.Add(entry);
            WriteIndex(list);
        }
        return entry;
    }

    /// <summary>Entradas cujo arquivo ainda existe, da mais recente para a mais antiga.</summary>
    public IReadOnlyList<LibraryEntry> Entries()
    {
        lock (_gate)
            return [.. ReadIndex().Where(e => SafeExists(e)).OrderByDescending(e => e.At)];
    }

    public LibraryEntry? FindByJob(Guid jobId) => Entries().FirstOrDefault(e => e.JobId == jobId);

    /// <summary>Apaga o arquivo e a entrada. Devolve falso se a entrada não existe.</summary>
    public bool Remove(Guid id)
    {
        lock (_gate)
        {
            var list = ReadIndex();
            var entry = list.FirstOrDefault(e => e.Id == id);
            if (entry is null) return false;
            try
            {
                var path = FullPath(entry);
                if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                return false;
            }
            list.Remove(entry);
            WriteIndex(list);
            return true;
        }
    }

    private bool SafeExists(LibraryEntry entry)
    {
        try { return File.Exists(FullPath(entry)); }
        catch (InvalidOperationException) { return false; }
    }

    private List<LibraryEntry> ReadIndex()
    {
        var path = Path.Combine(Root, IndexName);
        if (!File.Exists(path)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<LibraryEntry>>(File.ReadAllText(path), Json) ?? [];
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            return [];
        }
    }

    private void WriteIndex(List<LibraryEntry> list)
    {
        Directory.CreateDirectory(Root);
        var path = Path.Combine(Root, IndexName);
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(list, Json));
        File.Move(temp, path, overwrite: true);
    }
}
