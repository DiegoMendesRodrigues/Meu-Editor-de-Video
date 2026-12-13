// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Core.AI;

/// <summary>
/// Qual modelo instalado faz a "Melhoria de imagem": o Swin2SR (2×) e, na falta dele, um dos modelos de ampliação de vídeo
/// (Real-ESRGAN completo, Real-ESRGAN rápido ou APISR, todos 4×), na ordem de fidelidade em fotos.
/// </summary>
public static class ImageEnhancerModels
{
    private static readonly string[] Fallbacks = ["realesrgan-x4plus", "realesr-general-x4v3", "apisr-grl-x4"];

    /// <summary>O modelo a usar, ou null quando nenhum serve (recurso indisponível).</summary>
    public static InstalledModel? Find(IModelRegistry registry)
    {
        if (registry.Find(ModelCapability.ImageEnhancement) is { } swin) return swin;
        var video = registry.Installed.Where(m => m.Manifest.Capability == ModelCapability.VideoUpscaling).ToList();
        foreach (var id in Fallbacks)
            if (video.FirstOrDefault(m => m.Manifest.Id == id) is { } found) return found;
        return video.FirstOrDefault();
    }

    /// <summary>Esse modelo amplia 4× (Real-ESRGAN, APISR) em vez de 2× (Swin2SR).</summary>
    public static bool IsFourTimes(InstalledModel model) => model.Manifest.Capability == ModelCapability.VideoUpscaling;
}
