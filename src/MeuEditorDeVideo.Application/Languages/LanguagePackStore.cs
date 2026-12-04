// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.Languages;

namespace MeuEditorDeVideo.Application.Languages;

/// <summary>
/// Idiomas instalados por "Instalar um novo idioma" (Configurações › Geral). Cada um fica numa pasta própria, em
/// <c>idiomas\&lt;código&gt;</c> dos dados do usuário, com <c>manifest.json</c>, <c>strings.tsv</c> (id⇥tradução, o mesmo formato dos
/// idiomas de fábrica) e <c>manual\MANUAL_DO_USUARIO.md</c>. O estado é estático porque a tradução e o manual são lidos em
/// pontos sem injeção de dependência; <see cref="Register"/> é chamado ao abrir o programa e depois de cada instalação ou remoção.
/// </summary>
public static class LanguagePackStore
{
    public const string ManifestFile = "manifest.json";
    public const string StringsFile = "strings.tsv";
    public const string ManualFile = "MANUAL_DO_USUARIO.md";

    private static IReadOnlyList<InstalledLanguage> _installed = [];

    /// <summary>Pasta dos idiomas instalados.</summary>
    public static string FolderFor(IAppPaths paths) => Path.Combine(paths.LocalData, "idiomas");

    public static IReadOnlyList<InstalledLanguage> Installed => _installed;

    public static InstalledLanguage? Find(string? code) =>
        code is null ? null : _installed.FirstOrDefault(l => l.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

    /// <summary>Arquivo das traduções da interface de um idioma instalado, ou null (idiomas de fábrica e desconhecidos).</summary>
    public static string? StringsPath(string? code) => Find(code) is { } l ? Path.Combine(l.Folder, StringsFile) : null;

    /// <summary>Manual de um idioma instalado (imagens em imagens/…, relativas à pasta do programa), ou null se o pacote não trouxe um.</summary>
    public static string? ManualPath(string? code)
    {
        if (Find(code) is not { } l) return null;
        var path = Path.Combine(l.Folder, "manual", ManualFile);
        return File.Exists(path) ? path : null;
    }

    /// <summary>Lê as pastas de <paramref name="folder"/>, guarda os idiomas válidos e os entrega a <see cref="SupportedLanguages"/>.</summary>
    public static IReadOnlyList<InstalledLanguage> Register(string folder)
    {
        _installed = Discover(folder);
        SupportedLanguages.SetInstalled(_installed.Select(l => (l.Code, l.Name)));
        return _installed;
    }

    /// <summary>Idiomas válidos de uma pasta (manifesto legível, código igual ao da pasta e <c>strings.tsv</c> presente).</summary>
    public static IReadOnlyList<InstalledLanguage> Discover(string folder)
    {
        var list = new List<InstalledLanguage>();
        if (!Directory.Exists(folder)) return list;
        foreach (var dir in Directory.EnumerateDirectories(folder).OrderBy(d => d, StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                var manifest = Path.Combine(dir, ManifestFile);
                if (!File.Exists(manifest) || !File.Exists(Path.Combine(dir, StringsFile))) continue;
                using var doc = JsonDocument.Parse(File.ReadAllText(manifest));
                var root = doc.RootElement;
                var code = root.GetProperty("code").GetString();
                var name = root.GetProperty("name").GetString();
                if (!LanguageEndpoints.IsValidCode(code) || string.IsNullOrWhiteSpace(name)) continue;
                if (!string.Equals(code, Path.GetFileName(dir), StringComparison.OrdinalIgnoreCase)) continue;
                var version = root.TryGetProperty("version", out var v) ? v.GetString() ?? "" : "";
                list.Add(new InstalledLanguage(code!, name.Trim(), version, dir));
            }
            catch (Exception ex) when (ex is JsonException or IOException or KeyNotFoundException or InvalidOperationException or UnauthorizedAccessException)
            {
                // Pasta danificada: ignorada (o idioma some da lista; reinstalar restaura).
            }
        }
        return list;
    }
}
