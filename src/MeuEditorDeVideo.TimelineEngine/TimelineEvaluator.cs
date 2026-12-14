// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.TimelineEngine;

/// <summary>Máscara de transição avaliada em coordenadas do quadro de saída (cortinas e formas geométricas).</summary>
public readonly record struct TransitionMask(TransitionKind Kind, double Progress);

/// <summary>
/// Texto a desenhar numa camada (RF132–RF139): conteúdo completo (define o tamanho do bloco), quantos caracteres
/// aparecem (máquina de escrever) e, nos créditos, o progresso da rolagem (0 = abaixo do quadro, 1 = acima).
/// </summary>
public sealed record TextLayer(string Text, int VisibleCharacters, TextFormat Format, double? Roll = null);

/// <summary>Fonte fosca de uma camada no instante: a camada da trilha-fonte (nula quando não há clipe dela agora, o que equivale a uma máscara vazia), o modo e a inversão.</summary>
public sealed record LayerMatte(VisualLayer? Source, TrackMatteMode Mode, bool Invert);

/// <summary>Camada visual de um quadro: mídia (ou texto), instante de origem, transformação, opacidade e efeitos ativos.</summary>
public sealed record VisualLayer(
    Guid ClipId,
    Guid TrackId,
    MediaAsset? Asset,
    MediaTime SourceTime,
    Transform Transform,
    double Opacity,
    IReadOnlyList<EffectInstance> Effects)
{
    public BlendMode BlendMode { get; init; }

    /// <summary>Câmera lenta suavizada: segundo quadro de origem misturado com peso <see cref="BlendWeight"/>.</summary>
    public MediaTime? BlendSourceTime { get; init; }

    public double BlendWeight { get; init; }

    public TransitionMask? Mask { get; init; }

    /// <summary>Track Matte: a camada só aparece onde a fonte fosca cobre (ou onde não cobre, se invertido).</summary>
    public LayerMatte? Matte { get; init; }

    /// <summary>Camada de texto gerado (sem mídia).</summary>
    public TextLayer? Text { get; init; }

    /// <summary>Elemento gráfico vetorial gerado (sem mídia, RF152).</summary>
    public ShapeStyle? Shape { get; init; }

    /// <summary>Máscaras com a forma já resolvida no instante (animação e rastreamento aplicados).</summary>
    public IReadOnlyList<Mask> Masks { get; init; } = [];

    /// <summary>Desfoque de movimento: transformações em instantes anteriores (mais antiga primeiro), desenhadas sob a camada.</summary>
    public IReadOnlyList<Transform> MotionTrail { get; init; } = [];

    /// <summary>O quadro intermediário da câmera lenta é interpolado por fluxo óptico (não só misturado).</summary>
    public bool OpticalFlow { get; init; }

    /// <summary>Camada de ajuste: os efeitos valem para o quadro composto até aqui (as camadas abaixo).</summary>
    public bool IsAdjustment { get; init; }

    /// <summary>Clipe composto: sequência renderizada no instante <see cref="VisualLayer.SourceTime"/>.</summary>
    public Guid? NestedSequenceId { get; init; }
}

/// <summary>
/// Grafo de composição de um instante: camadas de baixo para cima (a primeira é desenhada primeiro).
/// É a entrada comum da pré-visualização (F4) e da exportação (F5).
/// </summary>
public sealed record CompositionGraph(MediaTime Time, int Width, int Height, IReadOnlyList<VisualLayer> Layers)
{
    public bool IsEmpty => Layers.Count == 0;
}

/// <summary>Trecho de áudio que soa em parte de uma janela de tempo da timeline.</summary>
public sealed record AudioSegment(
    Guid ClipId,
    MediaAsset Asset,
    MediaTime TimelineStart,
    MediaTime TimelineEnd,
    MediaTime SourceStart,
    Rational Speed,
    double Volume)
{
    /// <summary>Clipe completo (efeitos, keyframes de volume, rampas, preservação de tom).</summary>
    public Clip Clip { get; init; } = null!;

    /// <summary>Trilha (volume e panorâmica do mixer).</summary>
    public Track Track { get; init; } = null!;

    /// <summary>
    /// Só nos compostos com velocidade, curva ou inversão: a "mídia" deste trecho é o áudio mixado da sequência aninhada
    /// (<see cref="Asset"/> é um marcador sintético cujo Id é o do clipe composto); o mixer o trata como fonte de amostras.
    /// </summary>
    public NestedAudio? Nested { get; init; }
}

/// <summary>Sequência aninhada cujo áudio mixado serve de fonte de um clipe composto (impressão digital = referência do projeto).</summary>
public sealed record NestedAudio(Project Project, Sequence Sequence);

/// <summary>
/// Traduz a sequência em "o que aparece/soa em cada instante" (§6.5, §7.2).
/// Regra de empilhamento: trilhas mais acima na lista ficam na frente (como exibidas na linha do tempo).
/// </summary>
public static class TimelineEvaluator
{
    /// <summary>Instante dentro da mídia de origem correspondente ao tempo <paramref name="t"/> da timeline.</summary>
    public static MediaTime SourceTimeAt(Clip clip, MediaTime t) =>
        clip.SourceTimeAt(t);

    /// <summary>
    /// Ordem de composição das trilhas, de baixo para cima: mídias (vídeo, imagem, efeito), depois textos e por fim
    /// legendas — textos e legendas ficam sempre na frente do vídeo. Dentro de cada grupo vale a ordem da linha do tempo.
    /// </summary>
    public static IEnumerable<Track> CompositionOrder(Sequence sequence)
    {
        static int Group(TrackKind k) => k switch { TrackKind.Subtitle => 2, TrackKind.Text => 1, _ => 0 };
        return Enumerable.Range(0, sequence.Tracks.Count).Reverse()
            .Select(i => sequence.Tracks[i])
            .Where(t => t.IsVisual)
            .OrderBy(t => Group(t.Kind)); // OrderBy é estável: preserva a ordem de baixo para cima em cada grupo
    }

    /// <param name="includeSubtitles">Falso na exportação sem legendas "queimadas" (as legendas vão para um arquivo).</param>
    public static CompositionGraph Evaluate(Project project, Sequence sequence, MediaTime t, bool includeSubtitles = true)
    {
        var width = project.Settings.Width;
        var height = project.Settings.Height;
        var layers = new List<VisualLayer>();
        var matteSources = MatteSourceTracks(sequence, t);
        foreach (var track in CompositionOrder(sequence))
        {
            if (track.IsHidden || (!includeSubtitles && track.Kind == TrackKind.Subtitle)) continue;
            // A trilha usada como fonte fosca só aparece através da máscara.
            if (matteSources.Contains(track.Id)) continue;

            if (ActiveTransition(track, t) is { } active)
            {
                var (transition, from, to, progress) = active;
                AddTransitionLayers(project, sequence, track, transition.Kind, from, to, progress, t, width, height, layers);
                continue;
            }

            if (ClipAt(track, t) is { } clip && Layer(project, track, clip, t, sequence) is { } layer)
                layers.Add(WithMatte(project, sequence, clip, layer, t));
        }
        return new CompositionGraph(t, width, height, layers);
    }

    /// <summary>Trilhas que servem de fonte fosca a algum clipe ativo no instante (e que existem e são visuais).</summary>
    private static HashSet<Guid> MatteSourceTracks(Sequence sequence, MediaTime t)
    {
        var result = new HashSet<Guid>();
        foreach (var track in sequence.Tracks)
        {
            if (track.IsHidden || ClipAt(track, t) is not { Matte: { } matte, Enabled: true }) continue;
            if (matte.SourceTrackId != track.Id && sequence.Tracks.Find(x => x.Id == matte.SourceTrackId) is { IsVisual: true }) result.Add(matte.SourceTrackId);
        }
        return result;
    }

    /// <summary>Anexa a fonte fosca (a camada da trilha-fonte, sem a máscara dela própria) à camada do clipe que a usa.</summary>
    private static VisualLayer WithMatte(Project project, Sequence sequence, Clip clip, VisualLayer layer, MediaTime t)
    {
        if (clip.Matte is not { } matte || sequence.Tracks.Find(x => x.Id == matte.SourceTrackId) is not { IsVisual: true } source || source.Id == layer.TrackId)
            return layer;
        var sourceLayer = ClipAt(source, t) is { } sourceClip ? Layer(project, source, sourceClip, t, sequence) : null;
        return layer with { Matte = new LayerMatte(sourceLayer, matte.Mode, matte.Invert) };
    }

    /// <summary>Transição cuja janela (centrada no corte, ou a partir do início numa entrada) contém o instante, com o progresso 0…1.</summary>
    public static (Transition Transition, Clip? From, Clip To, double Progress)? ActiveTransition(Track track, MediaTime t)
    {
        foreach (var tr in track.Transitions)
        {
            if (tr.Duration <= MediaTime.Zero) continue;
            var to = track.Clips.Find(c => c.Id == tr.ToClipId);
            if (to is null) continue;
            var from = tr.IsEntrance ? null : track.Clips.Find(c => c.Id == tr.FromClipId);
            if (!tr.IsEntrance && (from is null || from.End != to.Start)) continue;
            // Entrada: começa no início do clipe; entre clipes: centrada no corte.
            var start = tr.IsEntrance ? to.Start : to.Start - new MediaTime(tr.Duration.Ticks / 2);
            var end = start + tr.Duration;
            if (t < start || t >= end) continue;
            return (tr, from, to, Math.Clamp((double)(t - start).Ticks / tr.Duration.Ticks, 0, 1));
        }
        return null;
    }

    private static void AddTransitionLayers(Project project, Sequence sequence, Track track, TransitionKind kind, Clip? from, Clip to, double p,
        MediaTime t, int width, int height, List<VisualLayer> layers)
    {
        var a = from is null ? null : Layer(project, track, from, t, sequence);
        var b = Layer(project, track, to, t, sequence);
        var eased = ClipAnimation.Ease(Easing.EaseInOut, p);

        static VisualLayer? Move(VisualLayer? l, double dx, double dy) =>
            l is null ? null : l with { Transform = l.Transform with { X = l.Transform.X + dx, Y = l.Transform.Y + dy } };

        static VisualLayer? Zoom(VisualLayer? l, double factor) =>
            l is null ? null : l with { Transform = l.Transform with { ScaleX = l.Transform.ScaleX * factor, ScaleY = l.Transform.ScaleY * factor } };

        static VisualLayer? Fade(VisualLayer? l, double factor) => l is null ? null : l with { Opacity = l.Opacity * Math.Clamp(factor, 0, 1) };

        switch (kind)
        {
            case TransitionKind.Dissolve:
                b = Fade(b, p);
                break;
            case TransitionKind.FadeBlack:
                // Primeira metade: o clipe de saída some; segunda metade: o de entrada aparece.
                a = p < 0.5 ? Fade(a, 1 - p * 2) : null;
                b = p >= 0.5 ? Fade(b, p * 2 - 1) : null;
                break;
            case TransitionKind.Zoom:
                a = Fade(Zoom(a, 1 + 0.6 * eased), 1 - p);
                b = Fade(Zoom(b, 0.6 + 0.4 * eased), p);
                break;
            case TransitionKind.SlideLeft: b = Move(b, width * (1 - eased), 0); break;
            case TransitionKind.SlideRight: b = Move(b, -width * (1 - eased), 0); break;
            case TransitionKind.SlideUp: b = Move(b, 0, height * (1 - eased)); break;
            case TransitionKind.SlideDown: b = Move(b, 0, -height * (1 - eased)); break;
            case TransitionKind.PushLeft:
                a = Move(a, -width * eased, 0);
                b = Move(b, width * (1 - eased), 0);
                break;
            case TransitionKind.PushRight:
                a = Move(a, width * eased, 0);
                b = Move(b, -width * (1 - eased), 0);
                break;
            default:
                // Cortinas e formas: o clipe de entrada é revelado por uma máscara.
                if (b is not null) b = b with { Mask = new TransitionMask(kind, p) };
                break;
        }

        if (a is { Opacity: > 0 }) layers.Add(a);
        if (b is { Opacity: > 0 }) layers.Add(b);
    }

    /// <summary>Camada de um clipe no instante (aceita instantes fora do clipe, usados pelas transições).</summary>
    /// <param name="sequence">Sequência (resolve vínculos ao rastreamento de outros clipes); nula = sem vínculos.</param>
    public static VisualLayer? Layer(Project project, Track track, Clip clip, MediaTime t, Sequence? sequence = null)
    {
        var layer = BaseLayer(project, track, clip, t);
        if (layer is null) return null;
        var offset = MediaTime.Max(MediaTime.Zero, MediaTime.Min(clip.Duration, t - clip.Start));
        if (clip.Masks.Count > 0)
        {
            var masks = clip.Masks.Where(m => m.Enabled).Select(m => CompositionMath.Resolve(m, clip, offset, layer.SourceTime)).ToList();
            layer = layer with { Masks = masks };
        }
        if (sequence is not null && clip.MotionLink is { } link && CompositionMath.LinkOffset(project, sequence, link, t) is { } follow)
        {
            var tr = layer.Transform;
            layer = layer with
            {
                Transform = tr with { X = tr.X + follow.Dx, Y = tr.Y + follow.Dy, ScaleX = tr.ScaleX * follow.Scale, ScaleY = tr.ScaleY * follow.Scale },
            };
        }
        if (sequence is not null && clip.FaceLink is { } face && FaceAnchorMath.Resolve(project, sequence, face, t) is { } anchor)
        {
            // Sem rosto além do tempo de espera, o elemento some (regra em FaceAnchorMath).
            if (!anchor.Visible) return null;
            var tr = layer.Transform;
            layer = layer with
            {
                Transform = tr with
                {
                    X = tr.X + anchor.X, Y = tr.Y + anchor.Y,
                    ScaleX = tr.ScaleX * anchor.Scale, ScaleY = tr.ScaleY * anchor.Scale,
                    RotationDegrees = tr.RotationDegrees + anchor.RotationDegrees,
                },
            };
        }
        return layer;
    }

    private static VisualLayer? BaseLayer(Project project, Track track, Clip clip, MediaTime t)
    {
        if (!clip.Enabled) return null;
        if (clip.IsAdjustment || clip.IsCompound) return GeneratedLayerOf(project, track, clip, t);
        if (clip.IsText) return TextLayerOf(project, track, clip, t);
        if (clip.IsShape) return ShapeLayerOf(project, track, clip, t);
        if (clip.MediaAssetId is not { } id || project.FindMedia(id) is not { HasVideo: true } asset) return null;

        var offset = MediaTime.Max(MediaTime.Zero, MediaTime.Min(clip.Duration, t - clip.Start));
        var opacity = ClipAnimation.OpacityAt(clip, offset);
        if (opacity <= 0) return null;

        var isMoving = asset.Kind is MediaKind.Video or MediaKind.ImageSequence or MediaKind.AnimatedGif;
        var source = clip.FreezeAt ?? SourceTimeAt(clip, t);
        source = ClampSource(asset, source);

        MediaTime? blendSource = null;
        var blendWeight = 0.0;
        if ((clip.FrameBlending || clip.OpticalFlow) && clip.FreezeAt is null && isMoving && clip.EffectiveSpeedAt(t) < 1 && asset.FrameRate is { } fr && fr.Value > 0)
        {
            // Mistura o quadro de origem atual com o seguinte, pela fração de tempo entre eles.
            var frame = fr.TimeToFrame(source);
            var frameStart = fr.FrameToTime(frame);
            var next = ClampSource(asset, fr.FrameToTime(frame + 1));
            var weight = (double)(source - frameStart).Ticks / fr.FrameDuration.Ticks;
            if (next > frameStart && weight > 0.02)
            {
                source = frameStart;
                blendSource = next;
                blendWeight = Math.Clamp(weight, 0, 1);
            }
        }

        var transform = ClipAnimation.TransformAt(clip, offset);
        if (clip.Stabilization is { } stab && asset.Width > 0 && asset.Height > 0)
        {
            var correction = CompositionMath.Correction(stab, source, (double)asset.Width / asset.Height);
            var fitted = asset.Width * CompositionMath.FitScale(asset.Width, asset.Height, project.Settings.Width, project.Settings.Height);
            transform = CompositionMath.Apply(transform, correction, fitted);
        }

        return new VisualLayer(clip.Id, track.Id, asset, source, transform, opacity,
            EffectCatalog.ActiveEffects(clip, offset))
        {
            BlendMode = clip.BlendMode,
            BlendSourceTime = blendSource,
            BlendWeight = blendWeight,
            OpticalFlow = clip.OpticalFlow && blendSource is not null,
            MotionTrail = Trail(project, clip, offset),
        };
    }

    /// <summary>Amostras do desfoque de movimento por keyframes.</summary>
    public const int MotionBlurSamples = 6;

    /// <summary>
    /// Transformações nos instantes anteriores dentro do "obturador" (até um quadro inteiro com <see cref="Clip.MotionBlur"/> = 1).
    /// Vazia quando o clipe não tem desfoque ou a posição, escala e rotação não estão animadas.
    /// </summary>
    public static IReadOnlyList<Transform> Trail(Project project, Clip clip, MediaTime offset)
    {
        if (clip.MotionBlur <= 0) return [];
        if (!new[] { AnimatedProperty.X, AnimatedProperty.Y, AnimatedProperty.Scale, AnimatedProperty.Rotation }.Any(p => ClipAnimation.IsAnimated(clip, p)))
            return [];
        var shutter = project.Settings.FrameRate.FrameDuration.Ticks * Math.Clamp(clip.MotionBlur, 0, 1);
        var current = ClipAnimation.TransformAt(clip, offset);
        var trail = new List<Transform>(MotionBlurSamples - 1);
        for (var i = MotionBlurSamples - 1; i >= 1; i--)
        {
            var at = new MediaTime(Math.Max(0, offset.Ticks - (long)(shutter * i / (MotionBlurSamples - 1))));
            var tr = ClipAnimation.TransformAt(clip, at);
            if (tr != current) trail.Add(tr);
        }
        return trail;
    }

    /// <summary>Camada de ajuste ou de clipe composto (sem mídia própria).</summary>
    private static VisualLayer? GeneratedLayerOf(Project project, Track track, Clip clip, MediaTime t)
    {
        var offset = MediaTime.Max(MediaTime.Zero, MediaTime.Min(clip.Duration, t - clip.Start));
        var opacity = ClipAnimation.OpacityAt(clip, offset);
        if (opacity <= 0) return null;
        if (clip.IsAdjustment)
            return new VisualLayer(clip.Id, track.Id, null, offset, Transform.Identity, opacity, EffectCatalog.ActiveEffects(clip, offset))
            {
                IsAdjustment = true,
            };
        if (project.Sequences.Find(s => s.Id == clip.NestedSequenceId) is not { } nested) return null;
        var source = clip.FreezeAt ?? SourceTimeAt(clip, t);
        return new VisualLayer(clip.Id, track.Id, null, MediaTime.Max(MediaTime.Zero, source), ClipAnimation.TransformAt(clip, offset), opacity,
            EffectCatalog.ActiveEffects(clip, offset))
        {
            BlendMode = clip.BlendMode,
            NestedSequenceId = nested.Id,
            MotionTrail = Trail(project, clip, offset),
        };
    }

    /// <summary>Camada de um elemento gráfico gerado (forma vetorial).</summary>
    private static VisualLayer? ShapeLayerOf(Project project, Track track, Clip clip, MediaTime t)
    {
        var offset = MediaTime.Max(MediaTime.Zero, MediaTime.Min(clip.Duration, t - clip.Start));
        var opacity = ClipAnimation.OpacityAt(clip, offset);
        if (opacity <= 0) return null;
        return new VisualLayer(clip.Id, track.Id, null, offset, ClipAnimation.TransformAt(clip, offset), opacity, EffectCatalog.ActiveEffects(clip, offset))
        {
            BlendMode = clip.BlendMode,
            Shape = clip.Shape,
            MotionTrail = Trail(project, clip, offset),
        };
    }

    /// <summary>Camada de um clipe de texto: animações de entrada/saída, keyframes, entrada/saída gradual e rolagem dos créditos.</summary>
    private static VisualLayer? TextLayerOf(Project project, Track track, Clip clip, MediaTime t)
    {
        var text = clip.Text ?? "";
        if (text.Trim().Length == 0) return null;
        var offset = MediaTime.Max(MediaTime.Zero, MediaTime.Min(clip.Duration, t - clip.Start));
        var anim = TextAnimator.At(clip, offset, project.Settings.Width, project.Settings.Height);
        var opacity = ClipAnimation.OpacityAt(clip, offset) * anim.Opacity;
        if (opacity <= 0) return null;
        var visible = TextAnimator.VisibleCharacters(text, anim.Visible);
        if (visible == 0) return null;

        var transform = ClipAnimation.TransformAt(clip, offset);
        transform = transform with
        {
            X = transform.X + anim.OffsetX,
            Y = transform.Y + anim.OffsetY,
            ScaleX = transform.ScaleX * anim.Scale,
            ScaleY = transform.ScaleY * anim.Scale,
        };
        var format = clip.TextFormat ?? TextFormat.Default;
        double? roll = format.Kind == TextKind.Credits && clip.Duration > MediaTime.Zero
            ? Math.Clamp((double)offset.Ticks / clip.Duration.Ticks, 0, 1)
            : null;

        return new VisualLayer(clip.Id, track.Id, null, offset, transform, opacity, EffectCatalog.ActiveEffects(clip, offset))
        {
            BlendMode = clip.BlendMode,
            Text = new TextLayer(text, visible, format, roll),
        };
    }

    private static MediaTime ClampSource(MediaAsset asset, MediaTime source)
    {
        if (source < MediaTime.Zero) return MediaTime.Zero;
        if (asset.Kind is MediaKind.Video or MediaKind.ImageSequence && asset.Duration > MediaTime.Zero && source >= asset.Duration)
            return asset.Duration - new MediaTime(1);
        return source;
    }

    /// <summary>Clipe da trilha que cobre o instante (início inclusivo, fim exclusivo).</summary>
    public static Clip? ClipAt(Track track, MediaTime t)
    {
        // Clipes ordenados por início e sem sobreposição: busca binária.
        var clips = track.Clips;
        int lo = 0, hi = clips.Count - 1;
        while (lo <= hi)
        {
            var mid = (lo + hi) / 2;
            var c = clips[mid];
            if (t < c.Start) hi = mid - 1;
            else if (t >= c.End) lo = mid + 1;
            else return c;
        }
        return null;
    }

    /// <summary>
    /// Trechos de áudio audíveis em [<paramref name="from"/>, <paramref name="to"/>).
    /// Com alguma trilha em solo, só as trilhas em solo soam; trilhas mudas nunca soam (RF130).
    /// </summary>
    public static IReadOnlyList<AudioSegment> AudioIn(Project project, Sequence sequence, MediaTime from, MediaTime to)
    {
        var result = new List<AudioSegment>();
        if (to <= from) return result;
        var anySolo = sequence.Tracks.Exists(t => t.Kind == TrackKind.Audio && t.IsSolo);
        AddNestedAudio(project, sequence, from, to, anySolo, result, depth: 0);
        foreach (var track in sequence.Tracks)
        {
            if (track.Kind != TrackKind.Audio || track.IsMuted || track.Volume <= 0) continue;
            if (anySolo && !track.IsSolo) continue;
            foreach (var clip in track.Clips)
            {
                if (clip.End <= from) continue;
                if (clip.Start >= to) break;
                if (!clip.Enabled) continue;
                if (clip.MediaAssetId is not { } id || project.FindMedia(id) is not { HasAudio: true } asset) continue;
                if (clip.Volume <= 0 && !ClipAnimation.IsAnimated(clip, AnimatedProperty.Volume)) continue;
                var start = MediaTime.Max(from, clip.Start);
                var end = MediaTime.Min(to, clip.End);
                result.Add(new AudioSegment(clip.Id, asset, start, end, SourceTimeAt(clip, start), clip.Speed, clip.Volume)
                {
                    Clip = clip,
                    Track = track,
                });
            }
        }
        return result;
    }

    /// <summary>
    /// Som dos clipes compostos (nas trilhas visuais): os trechos da sequência aninhada são trazidos para o tempo da linha do
    /// tempo, com o clipe interno deslocado (keyframes e fades continuam valendo) e o volume do clipe composto aplicado. Só com
    /// velocidade normal; trilhas em solo silenciam o composto. Congelar quadro não afeta o áudio (como num clipe de mídia).
    /// Com velocidade diferente de 1×, curva ou inversão, o trecho sai como <see cref="AudioSegment.Nested"/>: o mixer mixa a
    /// sequência aninhada num fluxo próprio e aplica velocidade/curva/inversão por cima, com o mesmo código dos clipes normais.
    /// </summary>
    private static void AddNestedAudio(Project project, Sequence sequence, MediaTime from, MediaTime to, bool anySolo, List<AudioSegment> result, int depth)
    {
        if (anySolo || depth > 4) return;
        foreach (var track in sequence.Tracks)
        {
            if (!track.IsVisual || track.IsMuted) continue;
            foreach (var clip in track.Clips)
            {
                if (clip.End <= from) continue;
                if (clip.Start >= to) break;
                if (!clip.IsCompound || !clip.Enabled) continue;
                var processed = clip.Reverse || clip.Speed != Rational.One || clip.SpeedRamp.Count >= 2;
                if (clip.Volume <= 0 && !(processed && ClipAnimation.IsAnimated(clip, AnimatedProperty.Volume))) continue;
                if (project.Sequences.Find(s => s.Id == clip.NestedSequenceId) is not { } nested || nested.Id == sequence.Id) continue;
                if (processed)
                {
                    var marker = new MediaAsset { Id = clip.Id, Kind = MediaKind.Audio, Name = nested.Name, OriginalPath = "" };
                    var s0 = MediaTime.Max(from, clip.Start);
                    result.Add(new AudioSegment(clip.Id, marker, s0, MediaTime.Min(to, clip.End), SourceTimeAt(clip, s0), clip.Speed, clip.Volume)
                    {
                        Clip = clip,
                        Track = track,
                        Nested = new NestedAudio(project, nested),
                    });
                    continue;
                }
                var delta = clip.Start - clip.SourceIn;
                var start = MediaTime.Max(from, clip.Start);
                var end = MediaTime.Min(to, clip.End);
                foreach (var seg in AudioIn(project, nested, start - delta, end - delta))
                {
                    result.Add(seg with
                    {
                        TimelineStart = seg.TimelineStart + delta,
                        TimelineEnd = seg.TimelineEnd + delta,
                        Volume = seg.Volume * clip.Volume,
                        Clip = seg.Clip with { Start = seg.Clip.Start + delta, Volume = seg.Clip.Volume * clip.Volume },
                    });
                }
            }
        }
    }

    /// <summary>Mídias usadas por algum clipe (para liberar decodificadores ociosos).</summary>
    public static IReadOnlySet<Guid> AssetsInUse(Sequence sequence) =>
        sequence.Tracks.SelectMany(t => t.Clips).Select(c => c.MediaAssetId).OfType<Guid>().ToHashSet();

    /// <summary>Mídias usadas pela sequência e pelas sequências dos clipes compostos dela.</summary>
    public static IReadOnlySet<Guid> AssetsInUse(Project project, Sequence sequence)
    {
        var result = new HashSet<Guid>();
        var seen = new HashSet<Guid>();
        var pending = new Stack<Sequence>([sequence]);
        while (pending.TryPop(out var s))
        {
            if (!seen.Add(s.Id)) continue;
            foreach (var c in s.Tracks.SelectMany(t => t.Clips))
            {
                if (c.MediaAssetId is { } id) result.Add(id);
                if (c.NestedSequenceId is { } n && project.Sequences.Find(x => x.Id == n) is { } nested) pending.Push(nested);
            }
        }
        return result;
    }
}
