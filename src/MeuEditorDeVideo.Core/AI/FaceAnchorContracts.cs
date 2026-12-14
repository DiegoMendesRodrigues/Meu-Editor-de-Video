// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.Core.AI;

/// <summary>
/// Mede o rosto principal de um clipe de vídeo, quadro a quadro, para ancorar elementos a pontos do rosto (Face Mesh). Tudo local:
/// nada do vídeo sai do computador. O resultado é gravado no clipe (<see cref="Clip.FaceTrack"/>) e serve a vários elementos.
/// </summary>
public interface IFaceAnchorService
{
    /// <summary>O modelo de pontos do rosto está instalado.</summary>
    bool IsAvailable { get; }

    /// <summary>Analisa o trecho de origem usado pelo clipe. Sem modelo, lança <see cref="InvalidOperationException"/>.</summary>
    Task<FaceTrack> AnalyzeAsync(Project project, Clip clip, IReadOnlyDictionary<Guid, string> paths,
        IProgress<double>? progress = null, CancellationToken cancellationToken = default);
}
