// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.Domain.Effects;

/// <summary>
/// "Aprimorar voz" e "Embelezar voz" (aba IA Local › Voz): dois conjuntos de efeitos de áudio do catálogo, calibrados por
/// controles de 0 a 100 e acrescentados à pilha do clipe, sem reescrever o arquivo de áudio. Rodam em tempo real e continuam
/// editáveis na aba Efeitos. Cada efeito carrega em <see cref="EffectInstance.Resource"/> a etiqueta do conjunto a que pertence
/// (o campo não é usado por efeitos de áudio), para que os controles reencontrem e atualizem os mesmos efeitos.
/// </summary>
/// <remarks>
/// Aprimorar = redução de ruído + equalizador (corte de graves, presença em 3 kHz, corpo e brilho) + compressor, controlado por
/// <c>clareza</c> e <c>riqueza</c>. Embelezar = equalizador (calor nos graves e brilho) + reverberação curta, controlado por
/// <c>embelezamento</c>. Com o controle em 0 os efeitos ficam neutros.
/// </remarks>
public static class VoiceEnhancement
{
    /// <summary>Etiquetas dos conjuntos (gravadas no projeto; não renomear).</summary>
    public const string EnhanceTag = "voz-ia:aprimorar", BeautyTag = "voz-ia:embelezar";

    public const double DefaultClarity = 60, DefaultRichness = 40, DefaultBeauty = 50;

    private static EffectInstance Make(string type, string tag, params (string Key, double Value)[] values) =>
        values.Aggregate(EffectCatalog.Create(type, tag), (e, v) => EffectCatalog.WithValue(e, v.Key, v.Value));

    private static double Unit(double v) => Math.Clamp(v, 0, 100) / 100;

    /// <summary>Efeitos do "Aprimorar voz" para clareza e riqueza de 0 a 100.</summary>
    public static IReadOnlyList<EffectInstance> Enhance(double clarity, double richness)
    {
        double c = Unit(clarity), r = Unit(richness);
        return
        [
            Make(EffectCatalog.Denoise, EnhanceTag, ("amount", 80 * c), ("sensitivity", 50)),
            Make(EffectCatalog.Equalizer, EnhanceTag,
                ("lowcut", 80 * c),
                ("lowGain", 4 * r), ("lowFreq", 160),
                ("midGain", 5 * c), ("midFreq", 3000), ("midQ", 1),
                ("highGain", 2 * r), ("highFreq", 9000)),
            Make(EffectCatalog.Compressor, EnhanceTag,
                ("threshold", -20), ("ratio", 1 + 2.5 * c), ("attack", 10), ("release", 150), ("makeup", 3 * c)),
        ];
    }

    /// <summary>Efeitos do "Embelezar voz" para o nível de 0 a 100: calor e brilho no equalizador e uma reverberação curta.</summary>
    public static IReadOnlyList<EffectInstance> Beautify(double beauty)
    {
        var b = Unit(beauty);
        return
        [
            Make(EffectCatalog.Equalizer, BeautyTag,
                ("lowGain", 4 * b), ("lowFreq", 120), ("highGain", 3 * b), ("highFreq", 10000)),
            Make(EffectCatalog.Reverb, BeautyTag, ("room", 25 + 25 * b), ("damping", 60), ("mix", 18 * b)),
        ];
    }

    public static bool HasEnhance(Clip clip) => clip.Effects.Any(e => e.Resource == EnhanceTag);

    public static bool HasBeauty(Clip clip) => clip.Effects.Any(e => e.Resource == BeautyTag);

    /// <summary>Aplica o "Aprimorar voz": atualiza os efeitos já etiquetados (mantendo id e se estão ligados) ou os acrescenta ao fim da pilha.</summary>
    public static Clip WithEnhance(Clip clip, double clarity, double richness) => Merge(clip, Enhance(clarity, richness), EnhanceTag);

    /// <summary>Aplica o "Embelezar voz" da mesma forma.</summary>
    public static Clip WithBeauty(Clip clip, double beauty) => Merge(clip, Beautify(beauty), BeautyTag);

    /// <summary>Tira da pilha os efeitos de um conjunto.</summary>
    public static Clip Remove(Clip clip, string tag) => clip with { Effects = clip.Effects.RemoveAll(e => e.Resource == tag) };

    private static Clip Merge(Clip clip, IReadOnlyList<EffectInstance> wanted, string tag)
    {
        var effects = clip.Effects;
        foreach (var effect in wanted)
        {
            var existing = effects.FirstOrDefault(e => e.Resource == tag && e.Type == effect.Type);
            effects = existing is null
                ? effects.Add(effect)
                : effects.Replace(existing, effect with { Id = existing.Id, Enabled = existing.Enabled });
        }
        return clip with { Effects = effects };
    }

    /// <summary>Clareza e riqueza (0 a 100) gravadas nos efeitos do "Aprimorar voz" do clipe, ou null se ele não está aplicado.</summary>
    public static (double Clarity, double Richness)? ReadEnhance(Clip clip)
    {
        var denoise = clip.Effects.FirstOrDefault(e => e.Resource == EnhanceTag && e.Type == EffectCatalog.Denoise);
        var eq = clip.Effects.FirstOrDefault(e => e.Resource == EnhanceTag && e.Type == EffectCatalog.Equalizer);
        if (denoise is null || eq is null) return null;
        return (Math.Clamp(Math.Round(EffectCatalog.Value(denoise, "amount") / 80 * 100), 0, 100),
                Math.Clamp(Math.Round(EffectCatalog.Value(eq, "lowGain") / 4 * 100), 0, 100));
    }

    /// <summary>Nível do "Embelezar voz" (0 a 100) gravado nos efeitos do clipe, ou null se ele não está aplicado.</summary>
    public static double? ReadBeauty(Clip clip) =>
        clip.Effects.FirstOrDefault(e => e.Resource == BeautyTag && e.Type == EffectCatalog.Reverb) is { } reverb
            ? Math.Clamp(Math.Round(EffectCatalog.Value(reverb, "mix") / 18 * 100), 0, 100)
            : null;
}
