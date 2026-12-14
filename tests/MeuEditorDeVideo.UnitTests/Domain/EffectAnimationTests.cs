// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;
using MeuEditorDeVideo.RenderingEngine;
using MeuEditorDeVideo.TimelineEngine;

namespace MeuEditorDeVideo.UnitTests.Domain;

/// <summary>Keyframes de parâmetros de efeito: interpolação, comandos, dividir/aparar/velocidade e preview = exportação.</summary>
public sealed class EffectAnimationTests
{
    private const string Brightness = "brightness";

    private static MediaTime S(double seconds) => MediaTime.FromSecondsApprox(seconds);

    private static EffectInstance Fx(params Keyframe[] keys)
    {
        var e = EffectCatalog.Create(EffectCatalog.ColorAdjust);
        return keys.Length == 0 ? e : e with { Keyframes = e.Keyframes.SetItem(Brightness, [.. keys]) };
    }

    // ---------------------------------------------------------------- interpolação

    [Fact]
    public void Sem_keyframes_vale_o_valor_fixo_ou_o_padrao()
    {
        var e = EffectCatalog.WithValue(Fx(), Brightness, 30);
        Assert.Equal(30, EffectAnimation.ValueAt(e, Brightness, S(2)));
        Assert.Equal(0, EffectAnimation.ValueAt(Fx(), Brightness, S(2)));
        Assert.Same(e, EffectAnimation.ResolveAt(e, S(2)));
    }

    [Fact]
    public void Antes_do_primeiro_e_depois_do_ultimo_mantem_o_keyframe_mais_proximo()
    {
        var e = Fx(new Keyframe(S(1), 10, Easing.Linear), new Keyframe(S(3), 50, Easing.Linear));
        Assert.Equal(10, EffectAnimation.ValueAt(e, Brightness, S(0)));
        Assert.Equal(50, EffectAnimation.ValueAt(e, Brightness, S(9)));
    }

    [Fact]
    public void Entre_keyframes_interpola_linear_e_com_curva()
    {
        var linear = Fx(new Keyframe(S(0), 0, Easing.Linear), new Keyframe(S(2), 100, Easing.Linear));
        Assert.Equal(25, EffectAnimation.ValueAt(linear, Brightness, S(0.5)), 6);

        var ease = Fx(new Keyframe(S(0), 0, Easing.EaseIn), new Keyframe(S(2), 100, Easing.Linear));
        Assert.True(EffectAnimation.ValueAt(ease, Brightness, S(0.5)) < 25); // EaseIn começa devagar

        var hold = Fx(new Keyframe(S(0), 0, Easing.Hold), new Keyframe(S(2), 100, Easing.Linear));
        Assert.Equal(0, EffectAnimation.ValueAt(hold, Brightness, S(1.9)));
        Assert.Equal(100, EffectAnimation.ValueAt(hold, Brightness, S(2)));
    }

    [Fact]
    public void Um_keyframe_so_vale_em_qualquer_instante()
    {
        var e = Fx(new Keyframe(S(1), 42, Easing.Linear));
        Assert.Equal(42, EffectAnimation.ValueAt(e, Brightness, S(0)));
        Assert.Equal(42, EffectAnimation.ValueAt(e, Brightness, S(5)));
    }

    [Fact]
    public void ResolveAt_grava_os_valores_e_zera_os_keyframes()
    {
        var e = Fx(new Keyframe(S(0), 0, Easing.Linear), new Keyframe(S(2), 100, Easing.Linear));
        var resolved = EffectAnimation.ResolveAt(e, S(1));
        Assert.Equal(50, EffectCatalog.Value(resolved, Brightness), 6);
        Assert.True(resolved.Keyframes.IsEmpty);
    }

    [Fact]
    public void So_sliders_continuos_de_efeitos_visuais_sao_animaveis()
    {
        Assert.True(EffectAnimation.IsAnimatable(EffectCatalog.ColorAdjust, Brightness));
        Assert.False(EffectAnimation.IsAnimatable(EffectCatalog.ColorAdjust, "inexistente"));
        Assert.False(EffectAnimation.IsAnimatable(EffectCatalog.Equalizer, "lowGain")); // áudio
        foreach (var d in EffectCatalog.All)
            foreach (var p in d.Parameters.Where(p => p.Kind != ParameterKind.Slider))
                Assert.False(p.Animatable, $"{d.Type}.{p.Key}");
        Assert.All(VideoEffects.Definitions.SelectMany(d => d.Parameters).Where(p => p.Key == "seed"), p => Assert.False(p.Animatable));
        Assert.Throws<EditRejectedException>(() => EffectAnimation.SetKeyframe(EffectCatalog.Create(EffectCatalog.Blur), "inexistente", S(0), 1));
    }

    [Fact]
    public void Keyframe_e_limitado_a_faixa_do_catalogo()
    {
        var e = EffectAnimation.SetKeyframe(Fx(), Brightness, S(1), 500);
        Assert.Equal(100, e.Keyframes[Brightness][0].Value);
    }

    // ---------------------------------------------------------------- comandos

    private static (Project Project, Clip Clip, EffectInstance Effect, Guid SequenceId) Scenario(Func<Clip, Clip>? change = null)
    {
        var asset = new MediaAsset { Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "v.mp4", OriginalPath = @"C:\m\v.mp4", Duration = MediaTime.FromSeconds(30), Width = 64, Height = 36, FrameRate = FrameRate.Fps30 };
        var effect = EffectCatalog.Create(EffectCatalog.ColorAdjust);
        var clip = new Clip { Id = Guid.NewGuid(), MediaAssetId = asset.Id, Start = S(5), Duration = S(10), Effects = [effect] };
        if (change is not null) clip = change(clip);
        var project = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now) with { Media = [asset] };
        var seq = project.MainSequence;
        project = project.WithSequence(seq with { Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { Clips = [clip] }) });
        return (project, clip, effect, project.MainSequence.Id);
    }

    private static EffectInstance EffectOf(Project p, Guid clipId, Guid effectId) =>
        p.MainSequence.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Effects.Single(e => e.Id == effectId);

    [Fact]
    public void Comandos_adicionam_atualizam_removem_e_desfazem()
    {
        var (project, clip, effect, seq) = Scenario();
        var history = new EditHistory(project);

        history.Execute(new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(1), 20));
        history.Execute(new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(3), 60));
        history.Execute(new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(1), 25)); // atualiza o do instante 1
        var keys = EffectOf(history.Current, clip.Id, effect.Id).Keyframes[Brightness];
        Assert.Equal([25, 60], keys.Select(k => k.Value));
        Assert.Equal([S(1), S(3)], keys.Select(k => k.Offset));

        history.Execute(new RemoveEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(1)));
        Assert.Single(EffectOf(history.Current, clip.Id, effect.Id).Keyframes[Brightness]);

        // Removendo o último, o valor dele vira o valor fixo.
        history.Execute(new RemoveEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(3)));
        var plain = EffectOf(history.Current, clip.Id, effect.Id);
        Assert.True(plain.Keyframes.IsEmpty);
        Assert.Equal(60, EffectCatalog.Value(plain, Brightness));

        history.Undo();
        Assert.Single(EffectOf(history.Current, clip.Id, effect.Id).Keyframes[Brightness]);
        while (history.CanUndo) history.Undo();
        Assert.Equal(EffectOf(project, clip.Id, effect.Id), EffectOf(history.Current, clip.Id, effect.Id));
        history.Redo();
        Assert.Single(EffectOf(history.Current, clip.Id, effect.Id).Keyframes[Brightness]);
    }

    [Fact]
    public void Arrastar_o_controle_no_mesmo_instante_vira_uma_unica_entrada_no_historico()
    {
        var (project, clip, effect, seq) = Scenario();
        var history = new EditHistory(project);
        history.Execute(new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(1), 10));
        var before = history.AppliedCount;
        for (var v = 11; v < 30; v++)
            history.Execute(new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(1), v, OnlyIfAnimated: true));
        Assert.Equal(before, history.AppliedCount);
        Assert.Equal(29, EffectOf(history.Current, clip.Id, effect.Id).Keyframes[Brightness][0].Value);

        // Em outro instante o mesmo arraste não se mescla com o anterior.
        history.Execute(new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(2), 5, OnlyIfAnimated: true));
        Assert.Equal(before + 1, history.AppliedCount);
    }

    [Fact]
    public void OnlyIfAnimated_sem_animacao_altera_o_valor_fixo()
    {
        var (project, clip, effect, seq) = Scenario();
        var after = new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(1), 40, OnlyIfAnimated: true).Apply(project);
        var changed = EffectOf(after, clip.Id, effect.Id);
        Assert.True(changed.Keyframes.IsEmpty);
        Assert.Equal(40, EffectCatalog.Value(changed, Brightness));
    }

    [Fact]
    public void Remover_a_animacao_deixa_o_valor_do_instante_como_valor_fixo()
    {
        var (project, clip, effect, seq) = Scenario();
        project = new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(0), 0, Easing: Easing.Linear).Apply(project);
        project = new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, Brightness, S(2), 100, Easing: Easing.Linear).Apply(project);
        var cleared = EffectOf(new ClearEffectAnimationCommand(seq, clip.Id, effect.Id, Brightness, S(1)).Apply(project), clip.Id, effect.Id);
        Assert.True(cleared.Keyframes.IsEmpty);
        Assert.Equal(50, EffectCatalog.Value(cleared, Brightness), 6);
    }

    [Fact]
    public void Comando_recusa_efeito_ausente_e_parametro_nao_animavel()
    {
        var (project, clip, effect, seq) = Scenario();
        Assert.Throws<EditRejectedException>(() => new SetEffectKeyframeCommand(seq, clip.Id, Guid.NewGuid(), Brightness, S(1), 1).Apply(project));
        Assert.Throws<EditRejectedException>(() => new SetEffectKeyframeCommand(seq, clip.Id, effect.Id, "nao.existe", S(1), 1).Apply(project));
    }

    // ---------------------------------------------------------------- dividir, aparar, velocidade, mover

    private static (Project Project, Guid ClipId, Guid EffectId, Guid SeqId) Animated() =>
        Scenario(c => c with
        {
            SourceIn = S(3), // sobra de mídia antes do início, para poder estender o clipe
            Effects = [c.Effects[0] with { Keyframes = c.Effects[0].Keyframes.SetItem(Brightness, [new Keyframe(S(0), 0, Easing.Linear), new Keyframe(S(10), 100, Easing.Linear)]) }],
        }) is var (p, clip, fx, seq) ? (p, clip.Id, clip.Effects[0].Id, seq) : default;

    [Fact]
    public void Dividir_o_clipe_deixa_cada_metade_com_a_animacao_certa()
    {
        var (project, clipId, effectId, seq) = Animated();
        var after = new SplitClipsCommand(seq, S(9)).Apply(project); // 4 s dentro do clipe (que começa em 5 s)
        var clips = after.MainSequence.Tracks[0].Clips.OrderBy(c => c.Start).ToList();
        Assert.Equal(2, clips.Count);
        var left = clips[0].Effects[0];
        var right = clips[1].Effects[0];

        // Esquerda: igual à original (os offsets não mudam).
        Assert.Equal(40, EffectAnimation.ValueAt(left, Brightness, S(4)), 4);
        Assert.Equal(10, EffectAnimation.ValueAt(left, Brightness, S(1)), 4);

        // Direita: os tempos são deslocados 4 s e a metade começa com o valor do corte.
        Assert.Equal(S(0), right.Keyframes[Brightness][0].Offset);
        Assert.Equal(40, right.Keyframes[Brightness][0].Value, 4);
        Assert.Equal(S(6), right.Keyframes[Brightness][^1].Offset);
        Assert.Equal(70, EffectAnimation.ValueAt(right, Brightness, S(3)), 4); // 7 s do original
    }

    [Fact]
    public void Aparar_o_inicio_desloca_a_animacao_e_aparar_o_fim_a_preserva()
    {
        var (project, clipId, effectId, seq) = Animated();
        var trimmedStart = new TrimClipCommand(seq, clipId, ClipEdge.Start, S(7)).Apply(project); // corta 2 s do início
        var e = EffectOf(trimmedStart, clipId, effectId);
        Assert.Equal(20, e.Keyframes[Brightness][0].Value, 4);
        Assert.Equal(S(0), e.Keyframes[Brightness][0].Offset);
        Assert.Equal(S(8), e.Keyframes[Brightness][^1].Offset);

        var trimmedEnd = new TrimClipCommand(seq, clipId, ClipEdge.End, S(10)).Apply(project);
        Assert.Equal(EffectOf(project, clipId, effectId).Keyframes, EffectOf(trimmedEnd, clipId, effectId).Keyframes);

        // Estender o início recua o clipe: a animação ganha o mesmo atraso e o primeiro keyframe segura o valor antes dele.
        var extended = new TrimClipCommand(seq, clipId, ClipEdge.Start, S(4)).Apply(project);
        Assert.Equal(S(1), EffectOf(extended, clipId, effectId).Keyframes[Brightness][0].Offset);
        Assert.Equal(0, EffectAnimation.ValueAt(EffectOf(extended, clipId, effectId), Brightness, S(0)));
    }

    [Fact]
    public void Mudar_a_velocidade_nao_reescala_os_keyframes_como_a_animacao_do_clipe()
    {
        var (project, clipId, effectId, seq) = Animated();
        var faster = new SetClipSpeedCommand(seq, clipId, new Rational(2, 1)).Apply(project);
        var clip = faster.MainSequence.Tracks[0].Clips.Single();
        Assert.Equal(S(5), clip.Duration); // a duração na timeline cai pela metade
        Assert.Equal(EffectOf(project, clipId, effectId).Keyframes, EffectOf(faster, clipId, effectId).Keyframes);
    }

    [Fact]
    public void Mover_o_clipe_leva_a_animacao_junto()
    {
        var (project, clipId, effectId, _) = Animated();
        var seq = project.MainSequence;
        var moved = project.WithSequence(seq with
        {
            Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { Clips = [seq.Tracks[0].Clips[0] with { Start = S(20) }] }),
        });
        var at5 = TimelineEvaluator.Evaluate(project, project.MainSequence, S(10)).Layers.Single().Effects.Single();
        var at20 = TimelineEvaluator.Evaluate(moved, moved.MainSequence, S(25)).Layers.Single().Effects.Single();
        Assert.Equal(EffectCatalog.Value(at5, Brightness), EffectCatalog.Value(at20, Brightness));
        Assert.Equal(50, EffectCatalog.Value(at5, Brightness), 4);
    }

    // ---------------------------------------------------------------- avaliação, preview = exportação

    [Fact]
    public void Avaliador_entrega_valores_fixos_no_instante_e_efeito_neutro_na_base_ativa_pela_animacao()
    {
        var (project, clipId, _, _) = Animated();
        var graph = TimelineEvaluator.Evaluate(project, project.MainSequence, S(10));
        var layer = Assert.Single(graph.Layers);
        var effect = Assert.Single(layer.Effects);
        Assert.True(effect.Keyframes.IsEmpty);
        Assert.Equal(50, EffectCatalog.Value(effect, Brightness), 4);

        // No primeiro quadro o valor é 0 (neutro): o efeito é pulado.
        Assert.Empty(TimelineEvaluator.Evaluate(project, project.MainSequence, S(5)).Layers.Single().Effects);
    }

    private sealed class SolidSource : IVideoFrameSource
    {
        public BgraImage? GetFrame(MediaAsset asset, string path, MediaTime sourceTime, int maxWidth, int maxHeight)
        {
            var px = new byte[64 * 36 * 4];
            for (var i = 0; i < px.Length; i += 4) { px[i] = 90; px[i + 1] = 110; px[i + 2] = 130; px[i + 3] = 255; }
            return new BgraImage(64, 36, px);
        }

        public void Trim(IReadOnlySet<Guid> inUse) { }
        public void Dispose() { }
    }

    private static BgraImage Render(Project project, MediaTime t)
    {
        var asset = project.Media[0];
        using var source = new SolidSource();
        return new FrameRenderer(new CpuCompositor()).Render(source, project, project.MainSequence,
            new Dictionary<Guid, string> { [asset.Id] = asset.OriginalPath }, t, 64, 36);
    }

    [Fact]
    public void Preview_e_exportacao_dao_o_mesmo_quadro_e_igualam_o_valor_fixo_do_instante()
    {
        var (project, clipId, effectId, seq) = Animated();
        var t = S(10); // 5 s dentro do clipe → brilho 50
        var animated = Render(project, t);

        // Segunda renderização independente (como a exportação): idêntica.
        Assert.Equal(animated.Pixels, Render(project, t).Pixels);

        // Equivale a um clipe sem animação com o valor avaliado.
        var fixedProject = new UpdateClipCommand(seq, clipId, c => c with
        {
            Effects = [EffectCatalog.WithValue(c.Effects[0] with { Keyframes = c.Effects[0].Keyframes.Clear() }, Brightness, 50)],
        }, "fixo").Apply(project);
        Assert.Equal(Render(fixedProject, t).Pixels, animated.Pixels);

        // E o quadro varia no tempo.
        Assert.NotEqual(Render(project, S(8)).Pixels, Render(project, S(13)).Pixels);
    }

    // ---------------------------------------------------------------- inspetor

    private sealed class SpyEditor : IClipEditor
    {
        public List<string> Calls { get; } = [];
        public void UpdateClip(Func<Clip, Clip> change, string description, string? mergeKey = null) { }
        public MediaTime Offset(Clip clip) => MediaTime.Zero;
        public void UpdateEffect(Guid effectId, Func<EffectInstance, EffectInstance> change, string description, string? mergeKey) => Calls.Add("update");
        public void RemoveEffect(Guid effectId) { }
        public void MoveEffect(Guid effectId, int direction) { }
        public void ChooseLut(EffectItemViewModel item) { }
        public void SetEffectKeyframe(Guid effectId, string key, double value, bool onlyIfAnimated) => Calls.Add($"set:{key}:{value}:{onlyIfAnimated}");
        public void RemoveEffectKeyframe(Guid effectId, string key) => Calls.Add($"remove:{key}");
        public void ClearEffectAnimation(Guid effectId, string key) => Calls.Add($"clear:{key}");
        public void GoToEffectKeyframe(Guid effectId, string key, bool forward) => Calls.Add($"go:{key}:{forward}");
    }

    [Fact]
    public void Controle_do_inspetor_cria_keyframe_no_cursor_e_depois_edita_o_keyframe()
    {
        var editor = new SpyEditor();
        var item = new EffectItemViewModel(editor, Fx());
        var slider = item.Parameters.OfType<SliderParameterViewModel>().Single(p => p.Parameter.Key == Brightness);
        Assert.True(slider.CanAnimate);
        Assert.False(slider.IsAnimated);

        slider.Value = 12; // sem animação: valor fixo, caminho de sempre
        Assert.Equal(["update"], editor.Calls);
        editor.Calls.Clear();

        slider.ToggleKeyCommand.Execute(null);
        Assert.Equal([$"set:{Brightness}:12:False"], editor.Calls);
        editor.Calls.Clear();

        var animated = Fx(new Keyframe(S(1), 10, Easing.Linear), new Keyframe(S(3), 30, Easing.Linear));
        item.Load(animated, S(2));
        Assert.True(slider.IsAnimated);
        Assert.False(slider.HasKeyHere);
        Assert.Equal(20, slider.Value, 4);

        slider.Value = 25; // animado: cria/atualiza o keyframe no cursor
        Assert.Equal([$"set:{Brightness}:25:True"], editor.Calls);

        item.Load(animated, S(1));
        Assert.True(slider.HasKeyHere);
        editor.Calls.Clear();
        slider.ToggleKeyCommand.Execute(null);
        slider.NextKeyCommand.Execute(null);
        slider.ClearKeysCommand.Execute(null);
        Assert.Equal([$"remove:{Brightness}", $"go:{Brightness}:True", $"clear:{Brightness}"], editor.Calls);
    }

    [Fact]
    public void Efeito_de_audio_e_parametros_discretos_nao_mostram_o_botao_de_keyframe()
    {
        var audio = new EffectItemViewModel(new SpyEditor(), EffectCatalog.Create(EffectCatalog.Equalizer));
        Assert.All(audio.Parameters.OfType<SliderParameterViewModel>(), p => Assert.False(p.CanAnimate));
    }
}
