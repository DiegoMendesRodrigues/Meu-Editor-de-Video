// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>
/// Ponte para a linha do tempo do editor aberto: a Central de IA insere nela a mídia gerada (com desfazer). O editor se registra
/// aqui ao criar a linha do tempo; sem editor aberto, <see cref="Current"/> é nulo e só a importação para a biblioteca fica disponível.
/// </summary>
public sealed class EditorTimelineAccessor
{
    private WeakReference<TimelineViewModel>? _current;

    /// <summary>Referência fraca: a ponte não pode manter a linha do tempo viva depois que o editor é fechado.</summary>
    public TimelineViewModel? Current
    {
        get => _current is not null && _current.TryGetTarget(out var timeline) ? timeline : null;
        set => _current = value is null ? null : new WeakReference<TimelineViewModel>(value);
    }
}
