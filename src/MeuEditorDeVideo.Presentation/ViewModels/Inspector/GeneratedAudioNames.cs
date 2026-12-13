// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Presentation.ViewModels.Inspector;

/// <summary>
/// Reconhece pelo nome os áudios que a IA local já gerou (isolamento de voz e redução de ruído, <c>VoiceEnhancementService</c>:
/// "nome - voz", "nome - ambiente", "nome - sem ruído"). Os sufixos são nomes de arquivo, não texto da interface: não se traduzem.
/// </summary>
internal static class GeneratedAudioNames
{
    private static readonly string[] Suffixes = [" - voz", " - ambiente", " - sem ruído"];

    public static bool IsGenerated(string? mediaName) =>
        mediaName is not null && Suffixes.Any(s => mediaName.Contains(s, StringComparison.OrdinalIgnoreCase));
}
