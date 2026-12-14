// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Domain.Model;

/// <summary>
/// Ponto do rosto ao qual um elemento (texto, imagem, forma, figurinha) pode ser ancorado. Os nomes são gravados no
/// projeto: só se acrescenta ao final. "Esquerdo" e "direito" são os lados da TELA (como o usuário vê o vídeo).
/// </summary>
public enum FaceAnchorPoint
{
    EyesCenter,
    LeftEye,
    RightEye,
    Nose,
    Mouth,
    Forehead,
    Chin,
    LeftCheek,
    RightCheek,
}

/// <summary>
/// Rosto medido num quadro de origem. As posições são normalizadas pela imagem (0…1, y para baixo), uma dupla (x, y) por
/// <see cref="FaceAnchorPoint"/> na ordem do enum. Sem rosto no quadro: <see cref="Found"/> falso e sem pontos.
/// </summary>
public sealed record FaceSample(MediaTime SourceTime, bool Found, double Size, double RollDegrees, ImmutableList<double> Points)
{
    /// <summary>Quadro sem rosto.</summary>
    public static FaceSample Missing(MediaTime sourceTime) => new(sourceTime, false, 0, 0, []);
}

/// <summary>
/// Rosto principal por quadro de origem de um clipe de vídeo (Face Mesh, tudo local). Fica no clipe de vídeo e serve a
/// qualquer quantidade de elementos ancorados a ele: o rosto é detectado uma vez.
/// </summary>
public sealed record FaceTrack
{
    /// <summary>Amostras em ordem de tempo de origem.</summary>
    public ImmutableList<FaceSample> Samples { get; init; } = [];
}

/// <summary>
/// Ancora um elemento a um ponto do rosto de outro clipe (camada inferior). Posição: o centro do elemento fica no ponto,
/// mais <see cref="OffsetX"/>/<see cref="OffsetY"/> (e a posição própria do clipe). Escala e giro são relativos ao
/// instante de referência, em que o rosto tinha o tamanho e a inclinação "de projeto" do elemento.
/// </summary>
public sealed record FaceLink
{
    public required Guid ClipId { get; init; }

    public FaceAnchorPoint Point { get; init; }

    /// <summary>Deslocamento na horizontal do rosto, em pixels do projeto no tamanho de referência do rosto.</summary>
    public double OffsetX { get; init; }

    /// <summary>Deslocamento na vertical do rosto (positivo = para baixo), em pixels do projeto no tamanho de referência.</summary>
    public double OffsetY { get; init; }

    /// <summary>O elemento cresce e encolhe com o rosto.</summary>
    public bool FollowScale { get; init; } = true;

    /// <summary>O elemento gira com a inclinação da cabeça.</summary>
    public bool FollowRotation { get; init; } = true;

    /// <summary>Suavização do movimento, de 0 (segue cada quadro) a 1 (bem suave).</summary>
    public double Smoothing { get; init; } = 0.5;

    /// <summary>Instante da timeline em que o vínculo foi criado: o tamanho e a inclinação do rosto nele são a referência.</summary>
    public MediaTime ReferenceTime { get; init; }
}
