// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.Core.AI;

/// <summary>
/// Trabalho de remoção de objeto: o trecho <paramref name="StartSeconds"/>…+<paramref name="DurationSeconds"/> do arquivo, com a
/// área do objeto (polígono normalizado na imagem) preenchida em cada quadro.
/// </summary>
/// <param name="MaskAt">Contorno do objeto no instante (segundos desde o início do trecho), ou nulo quando não há objeto naquele quadro.</param>
public sealed record InpaintJob(string InputPath, string OutputPath, int Width, int Height, double Fps, double StartSeconds, double DurationSeconds,
    Func<double, IReadOnlyList<MaskPoint>?> MaskAt);

/// <summary>Remoção de objeto do vídeo por IA (MI-GAN ou LaMa): gera um novo arquivo, quadro a quadro, com o áudio original.</summary>
public interface IVideoInpaintService
{
    /// <summary>O modelo de preenchimento está instalado e o FFmpeg está disponível.</summary>
    bool IsAvailable { get; }

    /// <summary>Segundos por quadro neste computador (o modelo roda na CPU), para a estimativa antes de começar.</summary>
    double EstimatedSecondsPerFrame { get; }

    Task InpaintAsync(InpaintJob job, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
}
