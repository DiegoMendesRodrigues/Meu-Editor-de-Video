// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.IO;

namespace MeuEditorDeVideo.Testing;

/// <summary>
/// Localiza o ffmpeg de <c>deps\ffmpeg\bin</c> (preparado por <c>scripts\fetch-deps.ps1</c>) subindo a partir da pasta
/// dos testes. Compartilhado por MediaTests e IntegrationTests.
/// </summary>
public static class FFmpegLocator
{
    public const string Message = "ffmpeg não encontrado em deps/ffmpeg/bin. Execute: pwsh scripts/fetch-deps.ps1";

    /// <summary>Com <c>MED_REQUIRE_FFMPEG=1</c> (o CI) a falta do ffmpeg reprova os testes em vez de ignorá-los.</summary>
    public static bool Required => Environment.GetEnvironmentVariable("MED_REQUIRE_FFMPEG") is "1" or "true";

    public static string? Find()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "deps", "ffmpeg", "bin", OperatingSystem.IsWindows() ? "ffmpeg.exe" : "ffmpeg");
            if (File.Exists(candidate)) return candidate;
        }
        return null;
    }

    /// <summary>Motivo para ignorar o teste, ou nulo quando ele deve rodar.</summary>
    public static string? SkipReason() => Find() is null && !Required ? Message : null;
}

/// <summary>Teste que depende do ffmpeg de <c>deps\</c>: é ignorado (Skip) quando ele não está disponível.</summary>
public sealed class FFmpegFactAttribute : FactAttribute
{
    public FFmpegFactAttribute() => Skip = FFmpegLocator.SkipReason();
}

/// <summary>Como <see cref="FFmpegFactAttribute"/>, para teorias.</summary>
public sealed class FFmpegTheoryAttribute : TheoryAttribute
{
    public FFmpegTheoryAttribute() => Skip = FFmpegLocator.SkipReason();
}
