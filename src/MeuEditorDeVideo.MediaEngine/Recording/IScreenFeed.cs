// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.MediaEngine.Recording;

/// <summary>
/// Fonte de quadros da tela capturada pelo próprio programa (em vez de o ffmpeg capturar): os quadros seguem para o
/// ffmpeg por um canal local, o que permite aplicar o zoom e o cursor ampliado antes de codificar.
/// </summary>
public interface IScreenFeed : IDisposable
{
    /// <summary>Começa a capturar e a enviar quadros (depois de o ffmpeg ser iniciado).</summary>
    void Start();

    /// <summary>Para de capturar e fecha o canal (o ffmpeg vê o fim da entrada de vídeo).</summary>
    void Stop();

    bool IsZoomOn { get; }

    /// <summary>Liga ou desliga o zoom; devolve o novo estado.</summary>
    bool ToggleZoom();
}
