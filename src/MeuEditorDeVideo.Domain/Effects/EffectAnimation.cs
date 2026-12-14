// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Domain.Effects;

/// <summary>
/// Animação por keyframes dos parâmetros numéricos de um efeito visual (<see cref="EffectInstance.Keyframes"/>).
/// Reaproveita o interpolador e as curvas de <see cref="ClipAnimation"/>. Offsets são relativos ao início do clipe:
/// mover o clipe leva a animação junto. Parâmetro sem keyframes usa o valor fixo de <see cref="EffectInstance.Parameters"/>;
/// com keyframes, antes do primeiro e depois do último vale o keyframe mais próximo.
/// </summary>
public static class EffectAnimation
{
    /// <summary>O parâmetro do tipo de efeito pode ser animado (controle deslizante contínuo de efeito visual).</summary>
    public static bool IsAnimatable(string effectType, string key)
    {
        var definition = EffectCatalog.Find(effectType);
        if (definition is null || definition.Category == EffectCategory.Audio) return false;
        return definition.Parameters.FirstOrDefault(p => p.Key == key) is { Animatable: true };
    }

    public static ImmutableList<Keyframe>? KeysOf(EffectInstance effect, string key) =>
        effect.Keyframes.TryGetValue(key, out var list) && list.Count > 0 ? list : null;

    public static bool IsAnimated(EffectInstance effect, string key) => KeysOf(effect, key) is not null;

    public static bool HasKeyframeAt(EffectInstance effect, string key, MediaTime offset) =>
        KeysOf(effect, key)?.Exists(k => k.Offset == offset) == true;

    /// <summary>Valor efetivo do parâmetro no offset (keyframes, senão o valor fixo ou o padrão do catálogo).</summary>
    public static double ValueAt(EffectInstance effect, string key, MediaTime offset) =>
        ClipAnimation.Evaluate(KeysOf(effect, key), offset, EffectCatalog.Value(effect, key));

    /// <summary>
    /// Efeito com os parâmetros animados avaliados no offset (valores fixos em <see cref="EffectInstance.Parameters"/>,
    /// <see cref="EffectInstance.Keyframes"/> vazio). Sem animação devolve a própria instância.
    /// </summary>
    public static EffectInstance ResolveAt(EffectInstance effect, MediaTime offset)
    {
        if (effect.Keyframes.IsEmpty) return effect;
        var parameters = effect.Parameters;
        foreach (var (key, keys) in effect.Keyframes)
            if (keys.Count > 0) parameters = parameters.SetItem(key, ClipAnimation.Evaluate(keys, offset, EffectCatalog.Value(effect, key)));
        return effect with { Parameters = parameters, Keyframes = ImmutableDictionary<string, ImmutableList<Keyframe>>.Empty };
    }

    /// <summary>Cria ou atualiza o keyframe do parâmetro no offset (o valor é limitado à faixa do catálogo).</summary>
    public static EffectInstance SetKeyframe(EffectInstance effect, string key, MediaTime offset, double value, Easing? easing = null)
    {
        var parameter = Require(effect, key);
        value = Math.Clamp(value, parameter.Min, parameter.Max);
        var keys = KeysOf(effect, key) ?? [];
        return effect with { Keyframes = effect.Keyframes.SetItem(key, ClipAnimation.Upsert(keys, offset, value, easing)) };
    }

    /// <summary>
    /// Define o valor no offset: com keyframes cria/atualiza o keyframe ali ("auto-keyframe"); sem, altera o valor fixo.
    /// </summary>
    public static EffectInstance SetValue(EffectInstance effect, string key, MediaTime offset, double value) =>
        IsAnimated(effect, key) ? SetKeyframe(effect, key, offset, value) : EffectCatalog.WithValue(effect, key, value);

    /// <summary>
    /// Remove o keyframe no offset. Se era o último, a animação some e o valor do keyframe vira o valor fixo.
    /// </summary>
    public static EffectInstance RemoveKeyframe(EffectInstance effect, string key, MediaTime offset)
    {
        if (KeysOf(effect, key) is not { } keys) return effect;
        var index = keys.FindIndex(k => k.Offset == offset);
        if (index < 0) return effect;
        var remaining = keys.RemoveAt(index);
        if (remaining.Count > 0) return effect with { Keyframes = effect.Keyframes.SetItem(key, remaining) };
        return effect with
        {
            Parameters = effect.Parameters.SetItem(key, keys[index].Value),
            Keyframes = effect.Keyframes.Remove(key),
        };
    }

    /// <summary>Remove a animação do parâmetro; o valor que ele tinha no offset passa a ser o valor fixo.</summary>
    public static EffectInstance ClearAnimation(EffectInstance effect, string key, MediaTime offset)
    {
        if (!IsAnimated(effect, key)) return effect;
        return effect with
        {
            Parameters = effect.Parameters.SetItem(key, ValueAt(effect, key, offset)),
            Keyframes = effect.Keyframes.Remove(key),
        };
    }

    /// <summary>Keyframe anterior/seguinte do parâmetro em relação ao offset, para navegação.</summary>
    public static MediaTime? Adjacent(EffectInstance effect, string key, MediaTime offset, bool forward)
    {
        if (KeysOf(effect, key) is not { } keys) return null;
        var offsets = keys.Select(k => k.Offset);
        return forward
            ? offsets.Where(o => o > offset).Select(o => (MediaTime?)o).DefaultIfEmpty(null).Min()
            : offsets.Where(o => o < offset).Select(o => (MediaTime?)o).DefaultIfEmpty(null).Max();
    }

    /// <summary>Algum efeito do clipe tem animação (usado para decidir se o quadro varia no tempo).</summary>
    public static bool HasAnimation(Clip clip) => clip.Effects.Exists(e => !e.Keyframes.IsEmpty);

    /// <summary>
    /// Acompanha o conteúdo quando o início do clipe avança <paramref name="delta"/> (aparar o início, metade direita de
    /// uma divisão): os offsets recuam <paramref name="delta"/>; o que ficaria antes do novo início é trocado por um
    /// keyframe no início com o valor daquele instante. Mesmas regras de <c>TimelineOps.TrimStartTo</c> para a animação do clipe.
    /// </summary>
    public static EffectInstance ShiftStart(EffectInstance effect, MediaTime delta)
    {
        if (effect.Keyframes.IsEmpty || delta == MediaTime.Zero) return effect;
        var result = effect.Keyframes;
        foreach (var (key, keys) in effect.Keyframes)
        {
            var shifted = keys.Select(k => k with { Offset = k.Offset - delta }).ToList();
            if (shifted.Exists(k => k.Offset < MediaTime.Zero))
            {
                var valueAtStart = ClipAnimation.Evaluate(keys, delta, EffectCatalog.Value(effect, key));
                var easing = keys.FindLast(k => k.Offset <= delta)?.Easing ?? Easing.EaseInOut;
                shifted = [new Keyframe(MediaTime.Zero, valueAtStart, easing), .. shifted.Where(k => k.Offset > MediaTime.Zero)];
            }
            result = result.SetItem(key, [.. shifted]);
        }
        return effect with { Keyframes = result };
    }

    private static EffectParameter Require(EffectInstance effect, string key)
    {
        if (!IsAnimatable(effect.Type, key)) throw new EditRejectedException("Este parâmetro não pode ser animado.");
        return EffectCatalog.Find(effect.Type)!.Parameters.First(p => p.Key == key);
    }
}
