// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Domain.Editing;

/// <summary>
/// Cria ou atualiza o keyframe de um parâmetro de efeito no instante <paramref name="Offset"/> (relativo ao início do clipe).
/// Com <paramref name="OnlyIfAnimated"/>, num parâmetro ainda sem animação altera o valor fixo (arrastar o controle).
/// Arrastes consecutivos do mesmo parâmetro no mesmo instante viram uma única entrada no histórico.
/// </summary>
public sealed record SetEffectKeyframeCommand(Guid SequenceId, Guid ClipId, Guid EffectId, string Key, MediaTime Offset, double Value,
    bool OnlyIfAnimated = false, Easing? Easing = null) : IEditCommand
{
    public string Description => OnlyIfAnimated ? "Ajustar parâmetro do efeito" : "Keyframe de efeito";

    public string? MergeKey => $"effect-key:{ClipId}:{EffectId}:{Key}:{Offset.Ticks}";

    public Project Apply(Project project) => EffectAnimationCommandHelper.Run(project, SequenceId, ClipId, Description, MergeKey, EffectId,
        e => OnlyIfAnimated ? EffectAnimation.SetValue(e, Key, Offset, Value) : EffectAnimation.SetKeyframe(e, Key, Offset, Value, Easing));
}

/// <summary>Remove o keyframe de um parâmetro de efeito no instante dado (o último removido deixa o valor como valor fixo).</summary>
public sealed record RemoveEffectKeyframeCommand(Guid SequenceId, Guid ClipId, Guid EffectId, string Key, MediaTime Offset) : IEditCommand
{
    public string Description => "Remover keyframe de efeito";

    public Project Apply(Project project) => EffectAnimationCommandHelper.Run(project, SequenceId, ClipId, Description, null, EffectId,
        e => EffectAnimation.RemoveKeyframe(e, Key, Offset));
}

/// <summary>Remove toda a animação de um parâmetro de efeito; o valor no instante dado vira o valor fixo.</summary>
public sealed record ClearEffectAnimationCommand(Guid SequenceId, Guid ClipId, Guid EffectId, string Key, MediaTime Offset) : IEditCommand
{
    public string Description => "Remover animação de efeito";

    public Project Apply(Project project) => EffectAnimationCommandHelper.Run(project, SequenceId, ClipId, Description, null, EffectId,
        e => EffectAnimation.ClearAnimation(e, Key, Offset));
}

internal static class EffectAnimationCommandHelper
{
    public static Project Run(Project project, Guid sequenceId, Guid clipId, string description, string? mergeKey, Guid effectId,
        Func<EffectInstance, EffectInstance> change) =>
        new UpdateClipCommand(sequenceId, clipId, c =>
        {
            var index = c.Effects.FindIndex(e => e.Id == effectId);
            if (index < 0) throw new EditRejectedException("O efeito não existe mais neste clipe.");
            return c with { Effects = c.Effects.SetItem(index, change(c.Effects[index])) };
        }, description, mergeKey).Apply(project);
}
