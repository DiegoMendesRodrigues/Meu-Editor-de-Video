// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.MediaEngine.Native;

namespace MeuEditorDeVideo.MediaEngine;

/// <summary>Localiza o executável do FFmpeg que acompanha o aplicativo.</summary>
public sealed class FfmpegCli : IFfmpegCli
{
    public string? Path => FFmpegRuntime.CliPath();
}
