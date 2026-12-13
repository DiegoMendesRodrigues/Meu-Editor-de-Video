// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.Domain.Effects;

/// <summary>
/// Cenário pronto de voz: só escolhe os valores iniciais de Clareza, Riqueza e Embelezamento (0 a 100). Os efeitos continuam
/// em tempo real e editáveis. Com <see cref="BalanceMusic"/>, a música que toca junto é abaixada sob a fala.
/// </summary>
public sealed record VoiceScenario(string Id, string Name, string Description, double Clarity, double Richness, double Beauty, bool BalanceMusic = false)
{
    /// <summary>Texto lido por leitores de tela e usado como rótulo.</summary>
    public override string ToString() => Name;
}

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

    /// <summary>Cenários de voz (ids gravados nos atalhos e testes; não renomear).</summary>
    public static IReadOnlyList<VoiceScenario> Scenarios { get; } =
    [
        new("vlog", "Vlog externo", "Vento, trânsito e ambiente aberto: mais redução de ruído, corte de graves forte e presença alta.", 85, 35, 0),
        new("entrevista", "Entrevista em grupo", "Vozes mais parelhas: compressão e presença médias, sem reverberação.", 70, 20, 0),
        new("locucao", "Locução em ambiente interno", "Voz cheia e quente, com uma reverberação curta.", 40, 70, 60),
        new("musica", "Voz com música de fundo", "Realça a voz e abaixa a música que toca junto sempre que há fala.", 65, 45, 0, BalanceMusic: true),
    ];

    private static EffectInstance Make(string type, string tag, params (string Key, double Value)[] values) =>
        values.Aggregate(EffectCatalog.Create(type, tag), (e, v) => EffectCatalog.WithValue(e, v.Key, v.Value));

    private static double Unit(double v) => Math.Clamp(v, 0, 100) / 100;

    /// <summary>
    /// Efeitos do "Aprimorar voz" para clareza e riqueza de 0 a 100. Com <paramref name="denoise"/> falso (o áudio já passou pela
    /// redução de ruído por IA), a redução de ruído clássica fica de fora para não processar duas vezes.
    /// </summary>
    public static IReadOnlyList<EffectInstance> Enhance(double clarity, double richness, bool denoise = true)
    {
        double c = Unit(clarity), r = Unit(richness);
        List<EffectInstance> effects =
        [
            Make(EffectCatalog.Equalizer, EnhanceTag,
                ("lowcut", 80 * c),
                ("lowGain", 4 * r), ("lowFreq", 160),
                ("midGain", 5 * c), ("midFreq", 3000), ("midQ", 1),
                ("highGain", 2 * r), ("highFreq", 9000)),
            Make(EffectCatalog.Compressor, EnhanceTag,
                ("threshold", -20), ("ratio", 1 + 2.5 * c), ("attack", 10), ("release", 150), ("makeup", 3 * c)),
        ];
        if (denoise) effects.Insert(0, Make(EffectCatalog.Denoise, EnhanceTag, ("amount", 80 * c), ("sensitivity", 50)));
        return effects;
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
    /// <param name="denoise">Inclui a redução de ruído clássica; nulo mantém como o conjunto já está na pilha (ou inclui, se ainda não está).</param>
    public static Clip WithEnhance(Clip clip, double clarity, double richness, bool? denoise = null) =>
        Merge(clip, Enhance(clarity, richness, denoise ?? (!HasEnhance(clip) || clip.Effects.Any(e => e.Resource == EnhanceTag && e.Type == EffectCatalog.Denoise))),
            EnhanceTag);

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
        var eq = clip.Effects.FirstOrDefault(e => e.Resource == EnhanceTag && e.Type == EffectCatalog.Equalizer);
        if (eq is null) return null;
        return (Math.Clamp(Math.Round(EffectCatalog.Value(eq, "lowcut") / 80 * 100), 0, 100),
                Math.Clamp(Math.Round(EffectCatalog.Value(eq, "lowGain") / 4 * 100), 0, 100));
    }

    /// <summary>Nível do "Embelezar voz" (0 a 100) gravado nos efeitos do clipe, ou null se ele não está aplicado.</summary>
    public static double? ReadBeauty(Clip clip) =>
        clip.Effects.FirstOrDefault(e => e.Resource == BeautyTag && e.Type == EffectCatalog.Reverb) is { } reverb
            ? Math.Clamp(Math.Round(EffectCatalog.Value(reverb, "mix") / 18 * 100), 0, 100)
            : null;

    /// <summary>
    /// Valores do cenário calibrados pelo áudio do clipe. Sem fala clara na medição, devolve os valores-base. Regras (todas
    /// limitadas a 0…100): ruído alto pede mais clareza (SNR de 18 dB é neutro); o rumor de baixa frequência pede corte de graves
    /// (mais no vlog); voz fina pede mais riqueza e voz abafada, menos; na entrevista, volumes muito diferentes pedem mais
    /// compressão; uma sala que já ecoa reduz o embelezamento e uma sala seca aumenta.
    /// </summary>
    public static VoiceSettings Calibrate(VoiceScenario scenario, VoiceProfile? profile)
    {
        if (profile is not { HasSpeech: true }) return new VoiceSettings(scenario.Clarity, scenario.Richness, scenario.Beauty);
        var clarity = scenario.Clarity
            + Math.Clamp((18 - profile.SnrDb) * 2, -25, 20)
            + profile.RumbleShare * (scenario.Id == "vlog" ? 40 : 20);
        if (scenario.Id == "entrevista") clarity += Math.Clamp((profile.DynamicRangeDb - 10) * 2, -10, 20);
        var richness = scenario.Richness + Math.Clamp((profile.ToneDb + 10) * 2.5, -20, 20);
        var beauty = scenario.Beauty > 0 ? scenario.Beauty * Math.Clamp(1.3 - 1.2 * profile.Reverberance, 0.2, 1.3) : 0;
        static double Pct(double v) => Math.Clamp(Math.Round(v), 0, 100);
        return new VoiceSettings(Pct(clarity), Pct(richness), Pct(beauty));
    }
}
