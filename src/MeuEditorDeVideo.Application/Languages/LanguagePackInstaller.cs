// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.Languages;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.Application.Languages;

/// <summary>
/// Instala pacotes de idioma do site: baixa o .zip (HTTPS, tamanho e SHA-256 do índice conferidos pelo
/// <see cref="IModelDownloader"/>), confere o conteúdo contra o <c>manifest.json</c> e só então troca a pasta do idioma. O zip
/// só pode ter <c>manifest.json</c>, <c>strings.tsv</c> e arquivos de <c>manual/</c>; nada é executado.
/// </summary>
public sealed class LanguagePackInstaller(IAppPaths paths, ILanguageCatalog catalog, IModelDownloader downloader,
    ILogger<LanguagePackInstaller>? logger = null)
{
    private const long MaxExtractedBytes = 64L << 20;
    private const int MaxEntries = 400;
    private static readonly string[] AllowedExtensions = [".json", ".tsv", ".md", ".jpg", ".jpeg", ".png", ".webp"];

    public string Folder => LanguagePackStore.FolderFor(paths);

    /// <summary>Pacotes publicados no site.</summary>
    public Task<IReadOnlyList<LanguagePackInfo>> ListAvailableAsync(CancellationToken cancellationToken = default) =>
        catalog.FetchAsync(cancellationToken);

    /// <summary>Baixa e instala um pacote; devolve o idioma instalado. <paramref name="progress"/> vai de 0 a 100.</summary>
    public async Task<InstalledLanguage> InstallAsync(LanguagePackInfo pack, IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var work = Path.Combine(paths.LocalData, "downloads-idiomas");
        Directory.CreateDirectory(work);
        var zip = Path.Combine(work, pack.File);
        try
        {
            var bytes = new Progress<long>(b => progress?.Report(pack.Size <= 0 ? 0 : Math.Min(95, 95.0 * b / pack.Size)));
            await downloader.DownloadAsync(LanguageEndpoints.PackUrl(pack.File), zip, pack.Size, pack.Sha256, bytes, cancellationToken);
            progress?.Report(96);
            var installed = Install(zip, pack.Code);
            progress?.Report(100);
            logger?.LogInformation("Idioma {Code} {Version} instalado.", installed.Code, installed.Version);
            return installed;
        }
        finally
        {
            TryDelete(zip);
            TryDelete(zip + ".part");
        }
    }

    /// <summary>Instala um pacote já baixado (também usado nos testes). Valida tudo antes de mexer na pasta do idioma.</summary>
    public InstalledLanguage Install(string zipPath, string expectedCode)
    {
        if (!LanguageEndpoints.IsValidCode(expectedCode)) throw new InvalidDataException("Código de idioma inválido.");
        if (SupportedLanguages.IsBuiltIn(expectedCode))
            throw new InvalidDataException("Este idioma já faz parte do programa e não pode ser substituído por um pacote.");
        Directory.CreateDirectory(Folder);
        var staging = Path.Combine(Folder, ".instalando-" + Guid.NewGuid().ToString("N"));
        try
        {
            Extract(zipPath, staging, expectedCode);
            var target = Path.Combine(Folder, expectedCode);
            var backup = target + ".anterior";
            if (Directory.Exists(backup)) Directory.Delete(backup, recursive: true);
            if (Directory.Exists(target)) Directory.Move(target, backup);
            try
            {
                Directory.Move(staging, target);
            }
            catch
            {
                if (Directory.Exists(backup) && !Directory.Exists(target)) Directory.Move(backup, target);
                throw;
            }
            if (Directory.Exists(backup)) Directory.Delete(backup, recursive: true);
        }
        finally
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);
        }
        LanguagePackStore.Register(Folder);
        return LanguagePackStore.Find(expectedCode) ?? throw new InvalidDataException("O pacote foi extraído, mas o idioma não pôde ser lido.");
    }

    /// <summary>Remove um idioma instalado (o programa volta a oferecer só os idiomas de fábrica e os que restarem).</summary>
    public void Remove(string code)
    {
        if (LanguagePackStore.Find(code) is not { } language) return;
        if (Directory.Exists(language.Folder)) Directory.Delete(language.Folder, recursive: true);
        LanguagePackStore.Register(Folder);
    }

    /// <summary>Extrai e valida o zip em <paramref name="destination"/> (pasta nova). Lança <see cref="InvalidDataException"/> se algo não confere.</summary>
    public static void Extract(string zipPath, string destination, string expectedCode)
    {
        using var archive = ZipFile.OpenRead(zipPath);
        if (archive.Entries.Count is 0 or > MaxEntries) throw new InvalidDataException("O pacote de idioma está vazio ou tem arquivos demais.");

        long total = 0;
        var files = new Dictionary<string, ZipArchiveEntry>(StringComparer.Ordinal);
        foreach (var entry in archive.Entries)
        {
            if (entry.FullName.EndsWith('/')) continue; // pasta
            var name = entry.FullName.Replace('\\', '/');
            if (!IsSafe(name)) throw new InvalidDataException($"O pacote tem um arquivo não permitido: {entry.FullName}");
            total += entry.Length;
            if (total > MaxExtractedBytes) throw new InvalidDataException("O pacote de idioma é grande demais.");
            files[name] = entry;
        }
        if (!files.TryGetValue(LanguagePackStore.ManifestFile, out var manifestEntry) || !files.ContainsKey(LanguagePackStore.StringsFile))
            throw new InvalidDataException("O pacote não tem manifest.json e strings.tsv.");

        Dictionary<string, string> hashes;
        try
        {
            using var doc = JsonDocument.Parse(ReadBytes(manifestEntry));
            var root = doc.RootElement;
            if (root.GetProperty("format").GetInt32() != LanguageEndpoints.Format)
                throw new InvalidDataException("O pacote usa um formato mais novo que este programa entende. Atualize o Meu Editor de Vídeos.");
            if (!string.Equals(root.GetProperty("code").GetString(), expectedCode, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("O código do idioma no pacote não é o esperado.");
            if (string.IsNullOrWhiteSpace(root.GetProperty("name").GetString())) throw new InvalidDataException("O pacote não informa o nome do idioma.");
            hashes = root.GetProperty("files").EnumerateObject().ToDictionary(p => p.Name.Replace('\\', '/'), p => p.Value.GetString() ?? "", StringComparer.Ordinal);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new InvalidDataException("O manifest.json do pacote é inválido.", ex);
        }

        if (!hashes.ContainsKey(LanguagePackStore.StringsFile)) throw new InvalidDataException("O manifest.json não lista strings.tsv.");
        foreach (var (name, entry) in files)
        {
            if (name == LanguagePackStore.ManifestFile) continue;
            if (!hashes.TryGetValue(name, out var expected)) throw new InvalidDataException($"O arquivo {name} não consta no manifest.json.");
            using var stream = entry.Open();
            var actual = Convert.ToHexStringLower(SHA256.HashData(stream));
            if (!string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"O arquivo {name} não confere com o manifest.json (SHA-256 diferente).");
        }
        foreach (var listed in hashes.Keys)
            if (!files.ContainsKey(listed)) throw new InvalidDataException($"O manifest.json lista {listed}, que não está no pacote.");

        Directory.CreateDirectory(destination);
        foreach (var (name, entry) in files)
        {
            var path = Path.GetFullPath(Path.Combine(destination, name));
            if (!path.StartsWith(Path.GetFullPath(destination) + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                throw new InvalidDataException($"Caminho inválido no pacote: {name}");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            entry.ExtractToFile(path, overwrite: true);
        }
    }

    /// <summary>Só <c>manifest.json</c>, <c>strings.tsv</c> e arquivos de texto ou imagem em <c>manual/</c>, sem "..", sem raiz e sem pastas ocultas.</summary>
    private static bool IsSafe(string name)
    {
        if (name.Length == 0 || name.Length > 200 || name.StartsWith('/') || name.Contains(':')) return false;
        var parts = name.Split('/');
        if (parts.Any(p => p.Length == 0 || p == "." || p == ".." || p.StartsWith('.'))) return false;
        if (name is LanguagePackStore.ManifestFile or LanguagePackStore.StringsFile) return true;
        return parts[0] == "manual" && parts.Length >= 2 && AllowedExtensions.Contains(Path.GetExtension(name).ToLowerInvariant());
    }

    private static byte[] ReadBytes(ZipArchiveEntry entry)
    {
        using var stream = entry.Open();
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch (IOException) { /* fica para a próxima limpeza */ }
        catch (UnauthorizedAccessException) { }
    }
}
