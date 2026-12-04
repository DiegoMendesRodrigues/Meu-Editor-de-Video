// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.RegularExpressions;
using MeuEditorDeVideo.Core.Updates;

namespace MeuEditorDeVideo.Core.Languages;

/// <summary>
/// Pacote de idioma publicado no site (uma entrada do <c>languages/index.json</c>): <see cref="Code"/> é o código da cultura
/// (ex.: it-IT), <see cref="Name"/> o nome no próprio idioma, <see cref="AppVersion"/> a versão do programa para a qual o pacote foi feito,
/// <see cref="File"/> o nome do .zip na mesma pasta do índice e <see cref="Coverage"/> a porcentagem dos textos traduzidos.
/// </summary>
public sealed record LanguagePackInfo(string Code, string Name, string EnglishName, string Version, string AppVersion, string File,
    long Size, string Sha256, int Coverage);

/// <summary>Idioma instalado no computador (pasta <see cref="Folder"/> com <c>manifest.json</c>, <c>strings.tsv</c> e o manual).</summary>
public sealed record InstalledLanguage(string Code, string Name, string Version, string Folder);

/// <summary>
/// Lista os pacotes de idioma publicados no site. A implementação fica em <c>MeuEditorDeVideo.ModelDownloads</c>, o único
/// assembly com acesso à rede; falhas viram <see cref="IOException"/> com mensagem em pt-BR.
/// </summary>
public interface ILanguageCatalog
{
    Task<IReadOnlyList<LanguagePackInfo>> FetchAsync(CancellationToken cancellationToken = default);
}

/// <summary>Endereços e regras dos pacotes de idioma.</summary>
public static partial class LanguageEndpoints
{
    /// <summary>Formato do índice e do <c>manifest.json</c> que este programa entende.</summary>
    public const int Format = 1;

    public static string Host => UpdateEndpoints.Host;

    public static Uri IndexUrl => new($"https://{Host}/languages/index.json");

    /// <summary>Endereço do .zip de um pacote (o arquivo fica na mesma pasta do índice).</summary>
    public static Uri PackUrl(string file) => new($"https://{Host}/languages/{file}");

    /// <summary>Código de cultura: "it", "it-IT", "zh-Hans-CN" (só letras, números e hífen, até 20 caracteres).</summary>
    public static bool IsValidCode(string? code) => code is { Length: >= 2 and <= 20 } && CodePattern().IsMatch(code);

    /// <summary>Nome de arquivo .zip simples (sem pastas), como os do índice.</summary>
    public static bool IsValidFile(string? file) => file is { Length: >= 5 and <= 120 } && FilePattern().IsMatch(file);

    [GeneratedRegex("^[A-Za-z]{2,3}(-[A-Za-z0-9]{2,8})*$")]
    private static partial Regex CodePattern();

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9._-]*\.zip$")]
    private static partial Regex FilePattern();
}
