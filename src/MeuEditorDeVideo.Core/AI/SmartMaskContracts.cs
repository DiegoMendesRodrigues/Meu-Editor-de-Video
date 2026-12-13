// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.Core.AI;

/// <summary>Ponto do pincel inteligente na imagem (0…1): positivo marca o objeto, negativo marca o que fica de fora.</summary>
public sealed record SmartPrompt(double X, double Y, bool Positive);

/// <summary>Contorno do objeto escolhido, normalizado na imagem (0…1), já simplificado para uma máscara livre editável.</summary>
/// <param name="Score">Confiança do modelo na máscara (0…1).</param>
/// <param name="AreaFraction">Parte da imagem que o objeto ocupa (0…1).</param>
public sealed record SmartMaskOutline(IReadOnlyList<MaskPoint> Points, double Score, double AreaFraction);

/// <summary>
/// Um quadro já preparado pelo modelo. Preparar custa de ~0,1 s (placa de vídeo) a ~1 s (CPU) e acontece uma vez; cada
/// pincelada depois só roda o decodificador (~30 ms), então o contorno acompanha o mouse.
/// </summary>
public interface ISmartMaskSession : IDisposable
{
    /// <summary>Contorno do objeto indicado pelos pontos, ou null se o modelo não achou nada.</summary>
    SmartMaskOutline? Segment(IReadOnlyList<SmartPrompt> prompts);
}

/// <summary>
/// Seleção inteligente de objetos (SAM 2.1 Tiny): do pincel à máscara. Local, sem rede; exige o modelo instalado
/// (<see cref="ModelCapability.InteractiveSegmentation"/>).
/// </summary>
public interface IInteractiveSegmentationService : ISmartMaskTracker
{
    /// <summary>O modelo está instalado e pode ser usado.</summary>
    bool IsAvailable { get; }

    /// <summary>O modelo roda na placa de vídeo (a estimativa de tempo do acompanhamento depende disso).</summary>
    bool UsesGpu { get; }

    /// <summary>Prepara o quadro para receber pinceladas. A sessão deve ser descartada ao terminar.</summary>
    Task<ISmartMaskSession> OpenAsync(BgraImage frame, CancellationToken cancellationToken = default);
}

/// <summary>Pedido de acompanhamento de um objeto em vários quadros, a partir de um quadro semente com o contorno já aceito.</summary>
/// <param name="SeedOutline">Contorno do objeto no quadro semente (normalizado na imagem, até ~120 pontos).</param>
/// <param name="SeedIndex">Índice (na lista de quadros do chamador) do quadro semente.</param>
/// <param name="Indices">Quadros a processar, na ordem do acompanhamento (do semente para a frente ou para trás); sem o semente.</param>
/// <param name="GetFrame">Quadro de um índice (sem efeitos), ou null se não puder ser lido. Chamado só na thread do acompanhamento.</param>
public sealed record SmartTrackRequest(IReadOnlyList<MaskPoint> SeedOutline, int SeedIndex, IReadOnlyList<int> Indices, Func<int, BgraImage?> GetFrame);

/// <summary>Resultado de um quadro: o contorno do objeto ou, se o modelo não o achou (saiu de cena, oculto), <see cref="Visible"/> falso.</summary>
public sealed record SmartTrackedFrame(int Index, IReadOnlyList<MaskPoint>? Outline, bool Visible, double Score);

/// <summary>Acompanhamento do objeto pelo SAM 2 com banco de memória: uma mesma máscara que segue o objeto no vídeo.</summary>
public interface ISmartMaskTracker
{
    /// <summary>
    /// Acompanha o objeto do quadro semente pelos quadros pedidos. Devolve um resultado por índice de <see cref="SmartTrackRequest.Indices"/>
    /// (na mesma ordem), mas para antes se o plano mudar de cena (corte): a lista fica então mais curta e os índices que sobram não foram
    /// processados. Pesado: um codificador por quadro; rode em segundo plano e cancele pelo token.
    /// </summary>
    Task<IReadOnlyList<SmartTrackedFrame>> TrackAsync(SmartTrackRequest request, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
}
