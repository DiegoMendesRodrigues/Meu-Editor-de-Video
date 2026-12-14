// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels.Preview;
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.ImageEngine.Effects;

namespace MeuEditorDeVideo.Presentation.ViewModels.Inspector;

/// <summary>
/// Propriedades do clipe visual selecionado (painel C): transformação e keyframes, recorte, opacidade, mistura,
/// velocidade, congelamento, repetição, transição de entrada, efeitos e correção de cor (F6).
/// </summary>
public sealed partial class ClipInspectorViewModel : ObservableObject, IClipEditor, IDisposable
{
    private static readonly CultureInfo Pt = CultureInfo.GetCultureInfo("pt-BR");
    private readonly IDialogService _dialogs;
    private Guid? _clipId;
    private bool _updating;

    public ClipInspectorViewModel(TimelineViewModel timeline, PreviewViewModel preview, IDialogService dialogs,
        AIEngine.Models.CatalogModelInstaller? installer = null, Core.AI.IModelRegistry? models = null,
        Microsoft.Extensions.Logging.ILogger<ClipInspectorViewModel>? logger = null)
    {
        InitFaceModel(installer, models, logger);
        Timeline = timeline;
        Preview = preview;
        _dialogs = dialogs;
        SelectedPanelEffectCategory = PanelEffectCategories[0];

        Animated =
        [
            new(this, AnimatedProperty.X, "Posição X", -4000, 4000, " px", 1, 0),
            new(this, AnimatedProperty.Y, "Posição Y", -4000, 4000, " px", 1, 0),
            new(this, AnimatedProperty.Scale, "Escala", 1, 1000, "%", 100, 1),
            new(this, AnimatedProperty.Rotation, "Rotação", -360, 360, "°", 1, 0),
            new(this, AnimatedProperty.Opacity, "Opacidade", 0, 100, "%", 100, 1),
        ];
        Animated3D =
        [
            new(this, AnimatedProperty.RotationX, "Giro X", -180, 180, "°", 1, 0),
            new(this, AnimatedProperty.RotationY, "Giro Y", -180, 180, "°", 1, 0),
            new(this, AnimatedProperty.Depth, "Profundidade", -1500, 5000, " px", 1, 0),
        ];
        Crop =
        [
            new(this, "crop.l", "Esquerda", 0, 95, "%", c => c.Transform.CropLeft * 100, (c, v) => c with { Transform = c.Transform with { CropLeft = v / 100 } }),
            new(this, "crop.t", "Topo", 0, 95, "%", c => c.Transform.CropTop * 100, (c, v) => c with { Transform = c.Transform with { CropTop = v / 100 } }),
            new(this, "crop.r", "Direita", 0, 95, "%", c => c.Transform.CropRight * 100, (c, v) => c with { Transform = c.Transform with { CropRight = v / 100 } }),
            new(this, "crop.b", "Base", 0, 95, "%", c => c.Transform.CropBottom * 100, (c, v) => c with { Transform = c.Transform with { CropBottom = v / 100 } }),
        ];
        Fades =
        [
            new(this, "fade.in", "Entrada gradual", 0, 10, " s", c => c.FadeIn.TotalSeconds,
                (c, v) => c with { FadeIn = MediaTime.Min(c.Duration, MediaTime.FromSecondsApprox(v)) }, step: 0.1),
            new(this, "fade.out", "Saída gradual", 0, 10, " s", c => c.FadeOut.TotalSeconds,
                (c, v) => c with { FadeOut = MediaTime.Min(c.Duration, MediaTime.FromSecondsApprox(v)) }, step: 0.1),
        ];

        Timeline.Invalidated += OnTimelineInvalidated;
        Refresh();
    }

    public TimelineViewModel Timeline { get; }

    /// <summary>Monitor (comparação antes/depois na aba Cor).</summary>
    public PreviewViewModel Preview { get; }

    public IReadOnlyList<AnimatedValueViewModel> Animated { get; }

    /// <summary>Giros 3D e profundidade (composição 2,5D, RF154).</summary>
    public IReadOnlyList<AnimatedValueViewModel> Animated3D { get; }

    /// <summary>Animações 2D prontas (RF153).</summary>
    public IReadOnlyList<Option<AnimationPreset>> AnimationPresetOptions { get; } =
        AnimationPresets.All.Select(p => new Option<AnimationPreset>(p, p.Name)).ToList();

    [ObservableProperty]
    public partial Option<AnimationPreset>? SelectedAnimationPreset { get; set; }

    /// <summary>Aplica a animação pronta escolhida (substitui os keyframes das propriedades que ela usa).</summary>
    [RelayCommand]
    private void ApplyAnimationPreset()
    {
        if (SelectedAnimationPreset?.Value is not { } preset || Timeline.Project is not { } project) return;
        UpdateClip(c => AnimationPresets.Apply(c, preset.Id, project.Settings), $"Animação: {preset.Name}");
    }

    /// <summary>Efeito 3D pronto: o clipe vira como um cartão (giro Y de 90° a 0° na entrada), RF154.</summary>
    [RelayCommand]
    private void ApplyCardFlip()
    {
        if (Current() is not { } cur || Timeline.Project is not { } project) return;
        var fr = project.Settings.FrameRate;
        var d = cur.Clip.Duration;
        var t = fr.SnapToFrame(MediaTime.Min(MediaTime.FromSecondsApprox(0.8), new MediaTime(d.Ticks / 2)));
        if (t <= MediaTime.Zero) return;
        UpdateClip(c => c with
        {
            Keyframes = c.Keyframes.SetItem(AnimatedProperty.RotationY,
                [new Keyframe(MediaTime.Zero, 90, Easing.EaseOut), new Keyframe(t, c.Transform.RotationY, Easing.EaseInOut)]),
        }, "Animação: virar cartão 3D");
    }
    public IReadOnlyList<ClipValueViewModel> Crop { get; }
    public IReadOnlyList<ClipValueViewModel> Fades { get; }
    public ObservableCollection<EffectItemViewModel> ColorEffects { get; } = [];
    public ObservableCollection<EffectItemViewModel> OtherEffects { get; } = [];

    public IReadOnlyList<Option<BlendMode>> BlendModes { get; } =
    [
        new(BlendMode.Normal, "Normal"), new(BlendMode.Multiply, "Multiplicar"), new(BlendMode.Screen, "Tela"),
        new(BlendMode.Overlay, "Sobrepor"), new(BlendMode.SoftLight, "Luz suave"), new(BlendMode.Add, "Adicionar"),
        new(BlendMode.Darken, "Escurecer"), new(BlendMode.Lighten, "Clarear"), new(BlendMode.Difference, "Diferença"),
    ];

    // ---------------------------------------------------------------- Track Matte

    /// <summary>Como a fonte fosca decide o que aparece.</summary>
    public IReadOnlyList<Option<TrackMatteMode>> MatteModes { get; } =
        [new(TrackMatteMode.Alpha, "Alpha Matte"), new(TrackMatteMode.Luma, "Luma Matte")];

    /// <summary>Trilhas que podem servir de fonte fosca ao clipe (visuais, exceto a dele).</summary>
    public ObservableCollection<Option<Guid>> MatteTracks { get; } = [];

    public bool HasMatteTracks => MatteTracks.Count > 0;

    /// <summary>Sem nenhuma outra trilha com clipe, o recurso não tem o que usar como máscara: a tela explica como começar.</summary>
    public bool NeedsMatteSource => !HasMatteTracks;

    [ObservableProperty]
    public partial bool MatteEnabled { get; set; }

    [ObservableProperty]
    public partial Option<Guid>? SelectedMatteTrack { get; set; }

    [ObservableProperty]
    public partial Option<TrackMatteMode>? SelectedMatteMode { get; set; }

    [ObservableProperty]
    public partial bool MatteInvert { get; set; }

    partial void OnMatteEnabledChanged(bool value) => ApplyMatte();

    partial void OnSelectedMatteTrackChanged(Option<Guid>? value) => ApplyMatte();

    partial void OnSelectedMatteModeChanged(Option<TrackMatteMode>? value) => ApplyMatte();

    partial void OnMatteInvertChanged(bool value) => ApplyMatte();

    private void ApplyMatte()
    {
        if (_updating) return;
        TrackMatte? matte = null;
        if (MatteEnabled && (SelectedMatteTrack ?? MatteTracks.FirstOrDefault()) is { } source)
            matte = new TrackMatte { SourceTrackId = source.Value, Mode = (SelectedMatteMode ?? MatteModes[0]).Value, Invert = MatteInvert };
        UpdateClip(c => c with { Matte = matte }, matte is null ? "Desativar o Track Matte" : "Track Matte");
    }

    private void RefreshMatte(Track track, Clip clip)
    {
        MatteTracks.Clear();
        if (Timeline.Sequence is { } seq)
            foreach (var t in seq.Tracks.Where(t => t.IsVisual && t.Id != track.Id && (t.Clips.Count > 0 || t.Id == clip.Matte?.SourceTrackId)))
                MatteTracks.Add(new Option<Guid>(t.Id, t.Name));
        OnPropertyChanged(nameof(HasMatteTracks));
        OnPropertyChanged(nameof(NeedsMatteSource));
        var matte = clip.Matte is { } m && MatteTracks.Any(o => o.Value == m.SourceTrackId) ? m : null;
        MatteEnabled = matte is not null;
        SelectedMatteTrack = matte is not null ? MatteTracks.First(o => o.Value == matte.SourceTrackId) : MatteTracks.FirstOrDefault();
        SelectedMatteMode = MatteModes.First(o => o.Value == (matte?.Mode ?? TrackMatteMode.Alpha));
        MatteInvert = matte?.Invert ?? false;
    }

    public IReadOnlyList<Option<double>> SpeedPresets { get; } =
    [
        new(0.25, "0,25× (câmera lenta)"), new(0.5, "0,5× (câmera lenta)"), new(0.75, "0,75×"), new(1, "1× (normal)"),
        new(1.5, "1,5×"), new(2, "2× (acelerado)"), new(4, "4× (acelerado)"), new(8, "8× (acelerado)"),
    ];

    public IReadOnlyList<Option<TransitionKind?>> TransitionOptions => AllTransitions;

    private static readonly IReadOnlyList<Option<TransitionKind?>> AllTransitions =
    [
        new(null, "Corte seco (nenhuma)"),
        new(TransitionKind.Dissolve, "Dissolver"), new(TransitionKind.FadeBlack, "Escurecer e clarear (fade)"),
        new(TransitionKind.Zoom, "Zoom"),
        new(TransitionKind.SlideLeft, "Deslizar para a esquerda"), new(TransitionKind.SlideRight, "Deslizar para a direita"),
        new(TransitionKind.SlideUp, "Deslizar para cima"), new(TransitionKind.SlideDown, "Deslizar para baixo"),
        new(TransitionKind.PushLeft, "Empurrar para a esquerda"), new(TransitionKind.PushRight, "Empurrar para a direita"),
        new(TransitionKind.WipeLeft, "Cortina para a esquerda"), new(TransitionKind.WipeRight, "Cortina para a direita"),
        new(TransitionKind.WipeUp, "Cortina para cima"), new(TransitionKind.WipeDown, "Cortina para baixo"),
        new(TransitionKind.Circle, "Círculo"), new(TransitionKind.Diamond, "Losango"),
        new(TransitionKind.Clock, "Relógio"), new(TransitionKind.Blinds, "Persianas"),
    ];

    public IReadOnlyList<Option<Easing>> Easings { get; } =
    [
        new(Easing.EaseInOut, "Suave (entrada e saída)"), new(Easing.Linear, "Linear"),
        new(Easing.EaseIn, "Acelerando"), new(Easing.EaseOut, "Desacelerando"), new(Easing.Hold, "Manter (salto)"),
    ];

    /// <summary>Itens das seções Transições/Efeitos/Cor da biblioteca (painel A).</summary>
    public IReadOnlyList<LibraryEffectItem> LibraryTransitions { get; } =
        AllTransitions.Skip(1).Select(o => new LibraryEffectItem(o.Value!.Value.ToString(), o.Label, "Aplica ao corte antes do clipe selecionado.", "")).ToList();

    /// <summary>Efeitos prontos por categoria e, em Utilitários, os efeitos básicos do catálogo.</summary>
    public IReadOnlyList<LibraryEffectItem> LibraryEffects { get; } =
    [
        .. VideoEffectPresets.All.Select(p => new LibraryEffectItem(p.Key, p.Name, PresetDescription(p), "") { Category = p.Category, HasPreview = true }),
        .. EffectCatalog.All.Where(d => d.Category is not (EffectCategory.Color or EffectCategory.Audio or EffectCategory.Ai) && !VideoEffects.IsVideoEffect(d.Type))
            .Select(d => new LibraryEffectItem(d.Type, d.Name, d.Description, "") { Category = VideoEffectPresets.Utilities, HasPreview = true }),
    ];

    /// <summary>Efeitos básicos do catálogo (aba Efeitos das propriedades).</summary>
    public IReadOnlyList<LibraryEffectItem> LibraryBasicEffects => field ??= LibraryEffects.Where(e => e.Category == VideoEffectPresets.Utilities).ToList();

    /// <summary>Categorias dos efeitos no painel de propriedades (as mesmas da seção Efeitos da biblioteca).</summary>
    public IReadOnlyList<Option<string>> PanelEffectCategories { get; } =
        VideoEffectPresets.Categories.Select(c => new Option<string>(c, Localization.Translator.T(c))).ToList();

    /// <summary>Categoria mostrada na aba Efeitos das propriedades.</summary>
    [ObservableProperty]
    public partial Option<string>? SelectedPanelEffectCategory { get; set; }

    partial void OnSelectedPanelEffectCategoryChanged(Option<string>? value) => OnPropertyChanged(nameof(PanelEffects));

    /// <summary>Efeitos da categoria escolhida: o mesmo conteúdo da seção Efeitos da biblioteca.</summary>
    public IReadOnlyList<LibraryEffectItem> PanelEffects =>
        LibraryEffects.Where(e => e.Category == (SelectedPanelEffectCategory?.Value ?? VideoEffectPresets.Categories[0])).ToList();

    /// <summary>Cor na biblioteca: predefinições e ferramentas de cor, como na aba Cor das propriedades.</summary>
    public IReadOnlyList<LibraryEffectItem> LibraryColorAll =>
    [
        .. ColorPresets.All.Select(p => new LibraryEffectItem(p.PreviewKey, p.Name, p.Description, "") { Category = ColorPresetsCategory, HasPreview = true }),
        .. LibraryColor.Select(i => i with { Category = ColorToolsCategory }),
    ];

    public const string ColorPresetsCategory = "Predefinições";

    public const string ColorToolsCategory = "Ferramentas de cor";

    public IReadOnlyList<LibraryEffectItem> LibraryColor { get; } =
        EffectCatalog.All.Where(d => d.Category == EffectCategory.Color).Select(d => new LibraryEffectItem(d.Type, d.Name, d.Description, "") { HasPreview = true }).ToList();

    /// <summary>Filtros (seção Filtros da biblioteca), com a categoria de cada um.</summary>
    public IReadOnlyList<LibraryEffectItem> LibraryFilters { get; } =
        FilterPresets.All.Select(p => new LibraryEffectItem(p.Key, p.Name, "Filtro: muda a cor, o clima e o estilo de uma vez (fica editável na aba Efeitos).", "") { Category = p.Category, HasPreview = true }).ToList();

    /// <summary>Descrição do efeito pronto: a do primeiro efeito do catálogo que ele usa.</summary>
    private static string PresetDescription(VideoEffectPreset p) =>
        p.Build() is [var first, ..] && EffectCatalog.Find(first.Type) is { } d ? d.Description : "";

    [ObservableProperty]
    public partial bool HasClip { get; set; }

    [ObservableProperty]
    public partial string ClipTitle { get; set; } = "";

    [ObservableProperty]
    public partial bool FlipHorizontal { get; set; }

    [ObservableProperty]
    public partial bool FlipVertical { get; set; }

    [ObservableProperty]
    public partial Option<BlendMode>? SelectedBlendMode { get; set; }

    [ObservableProperty]
    public partial Option<double>? SelectedSpeed { get; set; }

    [ObservableProperty]
    public partial string SpeedText { get; set; } = "1×";

    [ObservableProperty]
    public partial bool FrameBlending { get; set; }

    /// <summary>Câmera lenta por interpolação de quadros (fluxo óptico).</summary>
    [ObservableProperty]
    public partial bool OpticalFlow { get; set; }

    /// <summary>Desfoque de movimento dos keyframes (0–100 %).</summary>
    [ObservableProperty]
    public partial double MotionBlur { get; set; }

    /// <summary>Curvas de velocidade: "Nenhuma" e as prontas (índice − 1 em <see cref="SpeedRamps.Presets"/>).</summary>
    public IReadOnlyList<Option<int>> SpeedRampOptions { get; } =
        [new(-1, "Constante (sem curva)"), .. SpeedRamps.Presets.Select((p, i) => new Option<int>(i, p.Name)), new(-2, "Personalizada")];

    [ObservableProperty]
    public partial Option<int>? SelectedSpeedRamp { get; set; }

    /// <summary>Time Warp: interpolação suave (em S) entre os pontos da curva de velocidade.</summary>
    [ObservableProperty]
    public partial bool SpeedRampSmooth { get; set; }

    /// <summary>O clipe tem curva de velocidade (mostra o desenho e a opção de suavizar).</summary>
    [ObservableProperty]
    public partial bool HasSpeedRamp { get; set; }

    /// <summary>Desenho da curva de velocidade (geometria numa caixa de <see cref="SpeedRampPreviewWidth"/> × <see cref="SpeedRampPreviewHeight"/>).</summary>
    [ObservableProperty]
    public partial string SpeedRampPath { get; set; } = "";

    /// <summary>Pontos mostrados no editor da curva (do clipe como ele aparece). Sem curva, uma linha reta em 1×: o primeiro arraste a cria.</summary>
    [ObservableProperty]
    public partial System.Collections.Immutable.ImmutableList<SpeedPoint> SpeedRampPoints { get; set; } = FlatSpeedRamp;

    /// <summary>Ponto selecionado no editor da curva (0 = primeiro).</summary>
    [ObservableProperty]
    public partial int SelectedSpeedPoint { get; set; }

    /// <summary>Leitura numérica do ponto selecionado ("Ponto 2 de 5: 40 % do clipe, 0,3×").</summary>
    [ObservableProperty]
    public partial string SpeedPointReadout { get; set; } = "";

    private static readonly System.Collections.Immutable.ImmutableList<SpeedPoint> FlatSpeedRamp = [new(0, 1), new(1, 1)];

    partial void OnSpeedRampPointsChanged(System.Collections.Immutable.ImmutableList<SpeedPoint> value) =>
        SpeedPointReadout = MeuEditorDeVideo.Presentation.Media.SpeedRampEditing.Describe(value, SelectedSpeedPoint, Pt);

    partial void OnSelectedSpeedPointChanged(int value) =>
        SpeedPointReadout = MeuEditorDeVideo.Presentation.Media.SpeedRampEditing.Describe(SpeedRampPoints, value, Pt);

    /// <summary>Chamado pelo editor da curva a cada mudança dos pontos; um arraste inteiro vira um único passo do histórico (<c>MergeKey</c>).</summary>
    [RelayCommand]
    private void EditSpeedRamp(IReadOnlyList<SpeedPoint>? points)
    {
        if (_updating || points is null || points.Count < 2 || Current() is not { } cur) return;
        Timeline.Execute(new SetSpeedRampCommand(Timeline.SequenceId, cur.Clip.Id, points, Name: null, Smooth: cur.Clip.SpeedRampSmooth));
    }

    public const double SpeedRampPreviewWidth = 200;
    public const double SpeedRampPreviewHeight = 44;

    [ObservableProperty]
    public partial bool IsFrozen { get; set; }

    /// <summary>Reproduzir ao contrário (o clipe e o áudio vinculado).</summary>
    [ObservableProperty]
    public partial bool ReverseClip { get; set; }

    [ObservableProperty]
    public partial bool IsAnyAnimated { get; set; }

    [ObservableProperty]
    public partial Option<Easing>? SelectedEasing { get; set; }

    /// <summary>Existe um clipe encostado antes do selecionado; sem ele, a transição é só de entrada.</summary>
    [ObservableProperty]
    public partial bool HasTransitionSlot { get; set; }

    [ObservableProperty]
    public partial Option<TransitionKind?>? SelectedTransition { get; set; }

    [ObservableProperty]
    public partial double TransitionSeconds { get; set; } = 1;

    [ObservableProperty]
    public partial double TransitionMaxSeconds { get; set; } = 2;

    public string TransitionDisplay => TransitionSeconds.ToString("0.0#", Pt) + " s";

    // ---------------------------------------------------------------- estado

    private void OnTimelineInvalidated(object? sender, EventArgs e) => Refresh();

    /// <summary>Clipe visual (com mídia) selecionado — o primeiro, de cima para baixo.</summary>
    private (Track Track, Clip Clip)? Current()
    {
        if (Timeline.Sequence is not { } seq || Timeline.Selection.Count == 0) return null;
        foreach (var t in seq.Tracks)
        {
            if (!t.IsVisual) continue;
            foreach (var c in t.Clips)
                if (Timeline.Selection.Contains(c.Id) && (c.MediaAssetId is not null || c.IsText || c.IsShape || c.IsAdjustment || c.IsCompound)) return (t, c);
        }
        return null;
    }

    /// <summary>Primeira linha do texto, para títulos de clipes de texto.</summary>
    public static string TextTitle(string text)
    {
        var line = text.Replace("\r\n", "\n").Split('\n').FirstOrDefault(l => l.Trim().Length > 0)?.Trim() ?? "";
        return "T  " + (line.Length > 40 ? line[..40] + "…" : line);
    }

    // ---------------------------------------------------------------- alças no monitor

    /// <summary>
    /// Caixa do clipe selecionado no instante do cursor (pixels do projeto, relativos ao centro), para as alças de
    /// mover, girar e redimensionar no monitor. Nula sem clipe visual visível (legendas e camadas de ajuste não têm).
    /// </summary>
    public MeuEditorDeVideo.RenderingEngine.LayerBox? MonitorBox()
    {
        if (Current() is not { } cur || cur.Track.IsLocked || cur.Track.Kind == TrackKind.Subtitle || cur.Clip.IsAdjustment
            || Timeline.Project is not { } project || Timeline.Sequence is not { } seq) return null;
        return MeuEditorDeVideo.RenderingEngine.LayerBounds.Of(project, seq, cur.Clip.Id, Timeline.FrameRate.SnapToFrame(Timeline.Playhead));
    }

    /// <summary>Textos só se movem e giram no monitor; imagens, figurinhas, vídeos e formas também mudam de tamanho.</summary>
    public bool CanScaleOnMonitor => Current() is { } cur && !cur.Clip.IsText;

    /// <summary>Posição, escala e giro do clipe no instante do cursor (valores animados, se houver keyframes).</summary>
    public (double X, double Y, double Scale, double Rotation)? MonitorValues()
    {
        if (Current() is not { } cur) return null;
        var c = cur.Clip;
        var o = Offset(c);
        return (ClipAnimation.ValueAt(c, AnimatedProperty.X, o), ClipAnimation.ValueAt(c, AnimatedProperty.Y, o),
            ClipAnimation.ValueAt(c, AnimatedProperty.Scale, o), ClipAnimation.ValueAt(c, AnimatedProperty.Rotation, o));
    }

    /// <summary>Arraste no monitor: cada gesto vira uma única entrada no histórico (mesma chave enquanto arrasta).</summary>
    public void SetFromMonitor(string property, double value, string description, string gesture) =>
        UpdateClip(c => ClipAnimation.SetValue(c, property, Offset(c), value), description, string.Join(":", "monitor", gesture, property));

    public void SetPositionFromMonitor(double x, double y, string gesture) =>
        UpdateClip(c => ClipAnimation.SetValue(ClipAnimation.SetValue(c, AnimatedProperty.X, Offset(c), Math.Round(x)), AnimatedProperty.Y, Offset(c), Math.Round(y)),
            "Mover no monitor", string.Join(":", "monitor", gesture, "pos"));

    public MediaTime Offset(Clip c)
    {
        var fr = Timeline.FrameRate;
        var offset = fr.SnapToFrame(Timeline.Playhead) - c.Start;
        return MediaTime.Max(MediaTime.Zero, MediaTime.Min(c.Duration, offset));
    }

    private void Refresh()
    {
        var current = Current();
        HasClip = current is not null;
        if (current is not { } cur)
        {
            _clipId = null;
            ColorEffects.Clear();
            OtherEffects.Clear();
            AppliedKeys = EmptyKeys;
            return;
        }

        var (track, clip) = cur;
        var offset = Offset(clip);
        _updating = true;
        try
        {
            var asset = clip.MediaAssetId is { } id ? Timeline.Project?.FindMedia(id) : null;
            ClipTitle = asset?.Name ?? (clip.IsText ? TextTitle(clip.Text!) : clip.Shape is { } shape ? "◆  " + ShapePresets.Name(shape)
                : clip.IsAdjustment ? "☰  Camada de ajuste" : clip.IsCompound ? "⧉  Clipe composto" : "Clipe");
            foreach (var a in Animated) a.Refresh(clip, offset);
            foreach (var a in Animated3D) a.Refresh(clip, offset);
            foreach (var c in Crop) c.Refresh(clip);
            foreach (var f in Fades) f.Refresh(clip);
            FlipHorizontal = clip.Transform.FlipHorizontal;
            FlipVertical = clip.Transform.FlipVertical;
            SelectedBlendMode = BlendModes.First(b => b.Value == clip.BlendMode);
            RefreshMatte(track, clip);
            SelectedSpeed = SpeedPresets.FirstOrDefault(s => Math.Abs(s.Value - clip.Speed.Value) < 1e-6);
            SpeedText = clip.Speed.Value.ToString("0.##", Pt) + "×";
            FrameBlending = clip.FrameBlending;
            OpticalFlow = clip.OpticalFlow;
            MotionBlur = Math.Round(clip.MotionBlur * 100);
            SelectedSpeedRamp = clip.SpeedRamp.Count < 2 ? SpeedRampOptions[0]
                : SpeedRampOptions.FirstOrDefault(o => o.Value >= 0 && SpeedRamps.Presets[o.Value].Points.SequenceEqual(clip.SpeedRamp)
                    && SpeedRamps.Presets[o.Value].Smooth == clip.SpeedRampSmooth) ?? SpeedRampOptions[^1];
            HasSpeedRamp = clip.SpeedRamp.Count >= 2;
            SpeedRampSmooth = clip.SpeedRampSmooth;
            SpeedRampPath = BuildSpeedRampPath(clip);
            SpeedRampPoints = clip.SpeedRamp.Count >= 2 ? clip.LocalSpeedRamp() : FlatSpeedRamp;
            SelectedSpeedPoint = Math.Clamp(SelectedSpeedPoint, 0, SpeedRampPoints.Count - 1);
            IsFrozen = clip.FreezeAt is not null;
            ReverseClip = clip.Reverse;
            IsAnyAnimated = !clip.Keyframes.IsEmpty;
            SelectedEasing ??= Easings[0];

            var previous = track.Clips.Find(c => c.End == clip.Start && c.Id != clip.Id);
            // Sem clipe encostado antes (falso), a transição é de entrada: revela o clipe sobre as trilhas de baixo.
            HasTransitionSlot = previous is not null;
            var transition = TransitionOps.Incoming(track, clip.Id);
            SelectedTransition = TransitionOptions.First(o => o.Value == transition?.Kind);
            TransitionMaxSeconds = Math.Max(0.1, (previous is not null
                ? TransitionOps.MaxDuration(previous, clip, Timeline.FrameRate)
                : clip.Duration).TotalSeconds);
            TransitionSeconds = transition?.Duration.TotalSeconds ?? Math.Min(1, TransitionMaxSeconds);
        }
        finally
        {
            _updating = false;
        }

        SyncEffects(clip);
    }

    /// <summary>Recria a lista de efeitos só quando a estrutura muda (mantém o arraste dos controles fluido).</summary>
    private void SyncEffects(Clip clip)
    {
        var color = clip.Effects.Where(e => EffectCatalog.Find(e.Type)?.Category == EffectCategory.Color).ToList();
        var other = clip.Effects.Where(e => EffectCatalog.Find(e.Type) is { Category: not (EffectCategory.Color or EffectCategory.Audio) }).ToList();
        var sameClip = _clipId == clip.Id;
        _clipId = clip.Id;
        var offset = Offset(clip);
        Sync(ColorEffects, color, sameClip, offset);
        Sync(OtherEffects, other, sameClip, offset);
        AppliedKeys = ComputeAppliedKeys(clip);
        CameraTracking = OtherEffects.FirstOrDefault(e => e.Effect.Type == EffectCatalog.CameraTrack);
        Beauty = OtherEffects.FirstOrDefault(e => e.Effect.Type == EffectCatalog.Beauty);
        Makeup = OtherEffects.FirstOrDefault(e => e.Effect.Type == EffectCatalog.Makeup);
        FaceBlurEffect = OtherEffects.FirstOrDefault(e => e.Effect.Type == EffectCatalog.FaceBlur);
        Accessory = OtherEffects.FirstOrDefault(e => e.Effect.Type == EffectCatalog.Accessory);
    }

    /// <summary>Efeito de rastreamento de câmera do clipe (aba Vídeo), ou null.</summary>
    [ObservableProperty]
    public partial EffectItemViewModel? CameraTracking { get; set; }

    /// <summary>Desfocar rostos do clipe (aba Vídeo › Retocar), ou null.</summary>
    [ObservableProperty]
    public partial EffectItemViewModel? FaceBlurEffect { get; set; }

    /// <summary>Retoque de beleza do clipe (aba Vídeo › Retocar), ou null.</summary>
    [ObservableProperty]
    public partial EffectItemViewModel? Beauty { get; set; }

    /// <summary>Maquiagem do clipe (aba Vídeo › Retocar), ou null.</summary>
    [ObservableProperty]
    public partial EffectItemViewModel? Makeup { get; set; }

    /// <summary>Acessórios no rosto do clipe (aba Vídeo › Retocar), ou null.</summary>
    [ObservableProperty]
    public partial EffectItemViewModel? Accessory { get; set; }

    /// <summary>Adiciona a beleza ("beauty") ou a maquiagem ("makeup") ao clipe, se ainda não houver.</summary>
    [RelayCommand]
    public void StartRetouch(string kind)
    {
        if (!EnsureClip() || Current() is not { } cur) return;
        var (type, label) = kind switch
        {
            "makeup" => (EffectCatalog.Makeup, "Maquiagem"),
            "faceblur" => (EffectCatalog.FaceBlur, "Desfocar rostos"),
            "accessory" => (EffectCatalog.Accessory, "Acessórios no rosto"),
            _ => (EffectCatalog.Beauty, "Beleza"),
        };
        if (cur.Clip.Effects.Any(e => e.Type == type)) return;
        UpdateClip(c => c with { Effects = c.Effects.Add(EffectCatalog.Create(type)) }, $"Retocar: {label}");
    }

    /// <summary>
    /// Ativa o rastreamento de câmera acompanhando a cabeça ("0") ou o corpo ("1"). Se já estiver ativo, só troca o alvo.
    /// </summary>
    [RelayCommand]
    public void StartCameraTracking(string target)
    {
        if (!EnsureClip() || Current() is not { } cur) return;
        var value = target == "1" ? 1 : 0;
        var label = value == 1 ? "corpo" : "cabeça";
        if (cur.Clip.Effects.FirstOrDefault(e => e.Type == EffectCatalog.CameraTrack) is { } existing)
        {
            UpdateEffect(existing.Id, e => EffectCatalog.WithValue(e, "target", value), $"Rastrear {label}", null);
            return;
        }
        var effect = EffectCatalog.WithValue(EffectCatalog.Create(EffectCatalog.CameraTrack), "target", value);
        UpdateClip(c => c with { Effects = c.Effects.Add(effect) }, $"Rastreamento de câmera: {label}");
    }

    private static readonly IReadOnlySet<string> EmptyKeys = new HashSet<string>();

    /// <summary>
    /// Opções do catálogo já aplicadas ao clipe: tipos de efeito presentes e predefinições de cor cujos efeitos estão
    /// na pilha com os valores originais. Os cartões aplicados ficam destacados; duplo clique neles desaplica.
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlySet<string> AppliedKeys { get; set; } = EmptyKeys;

    private static HashSet<string> ComputeAppliedKeys(Clip clip)
    {
        var keys = clip.Effects.Select(e => e.Type).ToHashSet(StringComparer.Ordinal);
        foreach (var preset in ColorPresets.All)
            if (FindPreset(clip, preset) is not null) keys.Add(preset.PreviewKey);
        return keys;
    }

    private static List<Guid>? FindPreset(Clip clip, ColorPreset preset) => ColorPresets.FindApplied(clip, preset);

    /// <summary>
    /// Desaplica uma opção do catálogo (duplo clique num cartão aplicado): remove todos os efeitos desse tipo ou todas
    /// as ocorrências da predefinição de cor. Uma edição só no histórico.
    /// </summary>
    public void RemoveApplied(string key)
    {
        if (Current() is not { } cur) return;
        var preset = ColorPresets.All.FirstOrDefault(p => p.PreviewKey == key);
        string name;
        Func<Clip, Clip> change;
        if (preset is not null)
        {
            name = preset.Name;
            change = c =>
            {
                while (FindPreset(c, preset) is { } ids) c = c with { Effects = c.Effects.RemoveAll(e => ids.Contains(e.Id)) };
                return c;
            };
        }
        else
        {
            if (EffectCatalog.Find(key) is not { } definition) return;
            name = definition.Name;
            change = c => c with { Effects = c.Effects.RemoveAll(e => e.Type == key) };
        }
        if (!cur.Clip.Effects.SequenceEqual(change(cur.Clip).Effects)) UpdateClip(change, $"Remover {name}");
    }

    private void Sync(ObservableCollection<EffectItemViewModel> target, List<EffectInstance> effects, bool sameClip, MediaTime offset)
    {
        if (sameClip && target.Select(t => t.Id).SequenceEqual(effects.Select(e => e.Id)))
        {
            // Efeito animado é relido a cada movimento do cursor: o valor mostrado depende do instante.
            for (var i = 0; i < effects.Count; i++)
                if (!ReferenceEquals(target[i].Effect, effects[i]) || !effects[i].Keyframes.IsEmpty) target[i].Load(effects[i], offset);
            return;
        }
        var expanded = target.Where(t => !t.IsExpanded).Select(t => t.Id).ToHashSet();
        target.Clear();
        foreach (var e in effects) target.Add(new EffectItemViewModel(this, e, offset) { IsExpanded = !expanded.Contains(e.Id) });
    }

    // ---------------------------------------------------------------- edição

    public void UpdateClip(Func<Clip, Clip> change, string description, string? mergeKey = null)
    {
        if (Current() is not { } cur) return;
        Timeline.Execute(new UpdateClipCommand(Timeline.SequenceId, cur.Clip.Id, change, description,
            mergeKey is null ? null : $"{cur.Clip.Id}:{mergeKey}"));
    }

    public void UpdateEffect(Guid effectId, Func<EffectInstance, EffectInstance> change, string description, string? mergeKey) =>
        UpdateClip(c =>
        {
            var index = c.Effects.FindIndex(e => e.Id == effectId);
            return index < 0 ? c : c with { Effects = c.Effects.SetItem(index, change(c.Effects[index])) };
        }, description, mergeKey);

    public void SetEffectKeyframe(Guid effectId, string key, double value, bool onlyIfAnimated)
    {
        if (Current() is not { } cur) return;
        Timeline.Execute(new SetEffectKeyframeCommand(Timeline.SequenceId, cur.Clip.Id, effectId, key, Offset(cur.Clip), value, onlyIfAnimated));
    }

    public void RemoveEffectKeyframe(Guid effectId, string key)
    {
        if (Current() is not { } cur) return;
        Timeline.Execute(new RemoveEffectKeyframeCommand(Timeline.SequenceId, cur.Clip.Id, effectId, key, Offset(cur.Clip)));
    }

    public void ClearEffectAnimation(Guid effectId, string key)
    {
        if (Current() is not { } cur) return;
        Timeline.Execute(new ClearEffectAnimationCommand(Timeline.SequenceId, cur.Clip.Id, effectId, key, Offset(cur.Clip)));
    }

    public void GoToEffectKeyframe(Guid effectId, string key, bool forward)
    {
        if (Current() is not { } cur || cur.Clip.Effects.Find(e => e.Id == effectId) is not { } effect) return;
        if (EffectAnimation.Adjacent(effect, key, Offset(cur.Clip), forward) is { } offset)
            Timeline.Playhead = cur.Clip.Start + offset;
    }

    public void RemoveEffect(Guid effectId)
    {
        var name = AllEffects().FirstOrDefault(e => e.Id == effectId)?.Name ?? "efeito";
        UpdateClip(c => c with { Effects = c.Effects.RemoveAll(e => e.Id == effectId) }, $"Remover {name}");
    }

    public void MoveEffect(Guid effectId, int direction) =>
        UpdateClip(c =>
        {
            var index = c.Effects.FindIndex(e => e.Id == effectId);
            var target = index + direction;
            if (index < 0 || target < 0 || target >= c.Effects.Count) return c;
            var item = c.Effects[index];
            return c with { Effects = c.Effects.RemoveAt(index).Insert(target, item) };
        }, "Reordenar efeitos");

    private IEnumerable<EffectItemViewModel> AllEffects() => ColorEffects.Concat(OtherEffects);

    /// <summary>Adiciona um efeito do catálogo ao clipe selecionado (RF077, RF086).</summary>
    [RelayCommand]
    public void AddEffect(string type)
    {
        if (!EnsureClip()) return;
        if (FilterPresets.Find(type) is { } filter)
        {
            var effects = filter.Build();
            UpdateClip(c => c with { Effects = c.Effects.AddRange(effects) }, $"Filtro: {Localization.Translator.T(filter.Name)}");
            return;
        }
        if (VideoEffectPresets.Find(type) is { } preset)
        {
            var added = preset.Build();
            UpdateClip(c => c with { Effects = c.Effects.AddRange(added) }, $"Adicionar {Localization.Translator.T(preset.Name)}");
            return;
        }
        var definition = EffectCatalog.Find(type);
        if (definition is null) return;
        string? resource = null;
        if (type == EffectCatalog.AudioVisualizer)
        {
            resource = PickVisualizerAudio(null);
            if (resource is null) return;
        }
        else if (definition.UsesResource)
        {
            resource = _dialogs.PickFile("Escolher LUT", "LUT 3D (*.cube)|*.cube", null);
            if (resource is null || !ValidateLut(resource)) return;
        }
        var effect = EffectCatalog.Create(type, resource);
        UpdateClip(c => c with { Effects = c.Effects.Add(effect) }, $"Adicionar {definition.Name}");
    }

    /// <summary>Predefinições de cor (aba Cor).</summary>
    public IReadOnlyList<ColorPreset> LibraryColorPresets => ColorPresets.All;

    /// <summary>
    /// Aplica uma predefinição de cor: acrescenta os efeitos dela à pilha (ficam editáveis). Uma edição só no histórico.
    /// </summary>
    [RelayCommand]
    public void ApplyColorPreset(string id)
    {
        if (!EnsureClip()) return;
        var preset = ColorPresets.All.FirstOrDefault(p => p.Id == id);
        if (preset is null) return;
        var effects = preset.Build();
        UpdateClip(c => c with { Effects = c.Effects.AddRange(effects) }, $"Predefinição de cor: {preset.Name}");
    }

    /// <summary>Música do visualizador de áudio: escolhida entre as mídias com áudio da biblioteca.</summary>
    private string? PickVisualizerAudio(string? current)
    {
        if (Timeline.Project is not { } project) return null;
        var audio = project.Media.Where(m => m.HasAudio).OrderBy(m => m.Kind == MediaKind.Audio ? 0 : 1).ThenBy(m => m.Name).ToList();
        if (audio.Count == 0)
        {
            _dialogs.ShowInfo("Visualizador de áudio", "Importe uma música (ou um vídeo com som) para a biblioteca antes de usar o visualizador.");
            return null;
        }
        var selected = Math.Max(0, audio.FindIndex(m => m.Id.ToString() == current));
        return _dialogs.Choose("Visualizador de áudio", "Música que move as barras (ela precisa estar na linha do tempo):",
            audio.Select(m => m.Name).ToList(), selected, "Usar") is >= 0 and var index ? audio[index].Id.ToString() : null;
    }

    /// <summary>Nome da mídia escolhida como recurso (visualizador de áudio).</summary>
    public string? MediaName(string? id) =>
        Guid.TryParse(id, out var g) && Timeline.Project?.FindMedia(g) is { } m ? m.Name : null;

    public void ChooseLut(EffectItemViewModel item)
    {
        if (item.Effect.Type == EffectCatalog.AudioVisualizer)
        {
            if (PickVisualizerAudio(item.Effect.Resource) is { } id) item.Update(e => e with { Resource = id }, "Trocar música do visualizador", null);
            return;
        }
        var path = _dialogs.PickFile("Escolher LUT", "LUT 3D (*.cube)|*.cube", null);
        if (path is null || !ValidateLut(path)) return;
        item.Update(e => e with { Resource = path }, "Trocar LUT", null);
    }

    private bool ValidateLut(string path)
    {
        try
        {
            CubeLut.Load(path);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            _dialogs.ShowInfo("LUT inválida", $"Não foi possível usar \"{Path.GetFileName(path)}\": {ex.Message}");
            return false;
        }
    }

    /// <summary>Aplica uma transição ao corte antes do clipe selecionado (painel A).</summary>
    [RelayCommand]
    private void ApplyLibraryTransition(string kind)
    {
        if (!EnsureClip()) return;
        SelectedTransition = TransitionOptions.First(o => o.Value?.ToString() == kind);
    }

    private bool EnsureClip()
    {
        if (HasClip) return true;
        _dialogs.ShowInfo("Selecione um clipe", "Selecione um clipe de vídeo ou imagem na linha do tempo.");
        return false;
    }

    partial void OnFlipHorizontalChanged(bool value)
    {
        if (!_updating) UpdateClip(c => c with { Transform = c.Transform with { FlipHorizontal = value } }, "Espelhar horizontalmente");
    }

    partial void OnFlipVerticalChanged(bool value)
    {
        if (!_updating) UpdateClip(c => c with { Transform = c.Transform with { FlipVertical = value } }, "Espelhar verticalmente");
    }

    partial void OnSelectedBlendModeChanged(Option<BlendMode>? value)
    {
        if (!_updating && value is not null) UpdateClip(c => c with { BlendMode = value.Value }, $"Modo de mistura: {value.Label}");
    }

    partial void OnFrameBlendingChanged(bool value)
    {
        if (!_updating) UpdateClip(c => c with { FrameBlending = value }, value ? "Ativar câmera lenta suavizada" : "Desativar câmera lenta suavizada");
    }

    partial void OnOpticalFlowChanged(bool value)
    {
        if (!_updating) UpdateClip(c => c with { OpticalFlow = value }, value ? "Ativar interpolação de quadros" : "Desativar interpolação de quadros");
    }

    partial void OnMotionBlurChanged(double value)
    {
        if (!_updating) UpdateClip(c => c with { MotionBlur = Math.Clamp(value / 100, 0, 1) }, "Desfoque de movimento", "motionblur");
    }

    partial void OnSelectedSpeedRampChanged(Option<int>? value)
    {
        if (_updating || value is null || value.Value == -2 || Current() is not { } cur) return;
        var preset = value.Value >= 0 ? SpeedRamps.Presets[value.Value] : default;
        var points = value.Value >= 0 ? preset.Points : [];
        Timeline.Execute(new SetSpeedRampCommand(Timeline.SequenceId, cur.Clip.Id, points, value.Value >= 0 ? value.Label : null, value.Value >= 0 && preset.Smooth));
    }

    partial void OnSpeedRampSmoothChanged(bool value)
    {
        if (_updating || Current() is not { } cur || cur.Clip.SpeedRamp.Count < 2 || cur.Clip.SpeedRampSmooth == value) return;
        Timeline.Execute(new SetSpeedRampCommand(Timeline.SequenceId, cur.Clip.Id, cur.Clip.LocalSpeedRamp(), Name: null, Smooth: value));
    }

    /// <summary>Geometria ("M x,y L …") da velocidade relativa ao longo do clipe, em 0…1 no eixo X e 0…<see cref="SpeedRamps.MaxSpeed"/> (escala raiz) no Y.</summary>
    public static string BuildSpeedRampPath(Clip clip)
    {
        if (clip.SpeedRamp.Count < 2) return "";
        const int steps = 64;
        var local = clip.LocalSpeedRamp();
        var max = Math.Max(1.5, local.Max(p => p.Speed) * 1.1);
        var sb = new System.Text.StringBuilder();
        for (var i = 0; i <= steps; i++)
        {
            var f = (double)i / steps;
            var v = SpeedRamps.Raw(local, f, clip.SpeedRampSmooth);
            var x = f * SpeedRampPreviewWidth;
            var y = SpeedRampPreviewHeight - Math.Clamp(v / max, 0, 1) * SpeedRampPreviewHeight;
            sb.Append(i == 0 ? "M " : " L ").Append(x.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)).Append(',')
              .Append(y.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture));
        }
        return sb.ToString();
    }

    /// <summary>Recorte › Aplicar recorte ao vídeo: o projeto (e a exportação) passa a ter o tamanho da área recortada.</summary>
    [RelayCommand]
    private void ApplyCrop()
    {
        if (Current() is not { } cur) return;
        Timeline.Execute(new ApplyCropCommand(Timeline.SequenceId, cur.Clip.Id));
    }

    /// <summary>Clipe de vídeo ou imagem selecionado para Cortar e ampliar, com a mídia; nulo se não houver.</summary>
    public (Clip Clip, MediaAsset Asset)? CropZoomTarget() =>
        Current() is { } cur && Timeline.Project is { } project && cur.Clip.MediaAssetId is { } id
        && project.FindMedia(id) is { HasVideo: true, Width: > 0, Height: > 0 } asset ? (cur.Clip, asset) : null;

    /// <summary>Aplica Cortar e ampliar ao clipe selecionado (frações da mídia em cada borda).</summary>
    public void ApplyCropZoom(Guid clipId, double left, double top, double right, double bottom) =>
        Timeline.Execute(new CropZoomCommand(Timeline.SequenceId, clipId, left, top, right, bottom));

    partial void OnReverseClipChanged(bool value)
    {
        if (_updating || Current() is not { } cur || cur.Clip.Reverse == value) return;
        Timeline.Execute(new SetClipReverseCommand(Timeline.SequenceId, cur.Clip.Id, value));
    }

    partial void OnSelectedSpeedChanged(Option<double>? value)
    {
        if (_updating || value is null || Current() is not { } cur) return;
        Timeline.Execute(new SetClipSpeedCommand(Timeline.SequenceId, cur.Clip.Id, new Rational((long)Math.Round(value.Value * 1000), 1000)));
    }

    partial void OnSelectedEasingChanged(Option<Easing>? value)
    {
        if (_updating || value is null || Current() is not { } cur) return;
        var offset = Offset(cur.Clip);
        UpdateClip(c => AnimatedProperty.All.Aggregate(c, (acc, p) => ClipAnimation.SetEasing(acc, p, offset, value.Value)), $"Interpolação: {value.Label}");
    }

    partial void OnSelectedTransitionChanged(Option<TransitionKind?>? value)
    {
        if (!_updating && value is not null) ApplyTransition(value.Value, TransitionSeconds);
    }

    partial void OnTransitionSecondsChanged(double value)
    {
        OnPropertyChanged(nameof(TransitionDisplay));
        if (!_updating && SelectedTransition?.Value is { } kind) ApplyTransition(kind, value);
    }

    private void ApplyTransition(TransitionKind? kind, double seconds)
    {
        if (Current() is not { } cur) return;
        var previous = cur.Track.Clips.Find(c => c.End == cur.Clip.Start && c.Id != cur.Clip.Id);
        // Transição já gravada (entre clipes ou de entrada) continua no mesmo par; sem vizinho, é de entrada.
        var fromId = TransitionOps.Incoming(cur.Track, cur.Clip.Id)?.FromClipId ?? previous?.Id ?? Guid.Empty;
        Timeline.Execute(new SetTransitionCommand(Timeline.SequenceId, fromId, cur.Clip.Id, kind, MediaTime.FromSecondsApprox(seconds)));
    }

    [RelayCommand]
    private void ResetTransform() =>
        UpdateClip(c => c with { Transform = Transform.Identity, Opacity = 1, Keyframes = c.Keyframes.Clear() }, "Redefinir transformação");

    [RelayCommand]
    private void RotateRight() => Rotate(90);

    [RelayCommand]
    private void RotateLeft() => Rotate(-90);

    private void Rotate(double degrees) =>
        UpdateClip(c => ClipAnimation.SetValue(c, AnimatedProperty.Rotation, Offset(c),
            ClipAnimation.ValueAt(c, AnimatedProperty.Rotation, Offset(c)) + degrees), "Girar");

    /// <summary>Ajusta a escala para preencher o quadro (sem barras), útil para vídeos verticais (RF068).</summary>
    [RelayCommand]
    private void FillFrame()
    {
        if (Current() is not { } cur || Timeline.Project is not { } project || cur.Clip.MediaAssetId is not { } assetId || project.FindMedia(assetId) is not { } asset) return;
        if (asset.Width <= 0 || asset.Height <= 0) return;
        double pw = project.Settings.Width, ph = project.Settings.Height;
        var contain = Math.Min(pw / asset.Width, ph / asset.Height);
        var cover = Math.Max(pw / asset.Width, ph / asset.Height);
        var scale = cover / contain;
        UpdateClip(c => ClipAnimation.SetValue(c, AnimatedProperty.Scale, Offset(c), scale), "Preencher o quadro");
    }

    [RelayCommand]
    private void PreviousKeyframe() => JumpKeyframe(forward: false);

    [RelayCommand]
    private void NextKeyframe() => JumpKeyframe(forward: true);

    private void JumpKeyframe(bool forward)
    {
        if (Current() is not { } cur) return;
        if (ClipAnimation.Adjacent(cur.Clip, Offset(cur.Clip), forward) is { } offset)
            Timeline.Playhead = cur.Clip.Start + offset;
    }

    /// <summary>Congela o quadro sob o cursor por alguns segundos (RF073).</summary>
    [RelayCommand]
    private void FreezeFrame()
    {
        if (!EnsureClip() || Current() is not { } cur) return;
        var input = _dialogs.Prompt("Congelar quadro", "Duração do quadro congelado (segundos)", "2");
        if (input is null) return;
        if (!double.TryParse(input, NumberStyles.Float, Pt, out var seconds) || seconds <= 0 || seconds > 600)
        {
            _dialogs.ShowInfo("Duração inválida", "Informe um número de segundos entre 0,1 e 600, por exemplo 2 ou 1,5.");
            return;
        }
        var command = new FreezeFrameCommand(Timeline.SequenceId, cur.Clip.Id, Timeline.Playhead, MediaTime.FromSecondsApprox(seconds));
        if (Timeline.Execute(command)) Timeline.Select(command.FreezeClipId, additive: false);
    }

    /// <summary>Repete o clipe selecionado logo após ele (RF074).</summary>
    [RelayCommand]
    private void RepeatClip()
    {
        if (!EnsureClip() || Current() is not { } cur) return;
        var input = _dialogs.Prompt("Repetir trecho", "Quantas repetições depois do clipe?", "1");
        if (input is null) return;
        if (!int.TryParse(input, NumberStyles.Integer, Pt, out var count) || count is < 1 or > 100)
        {
            _dialogs.ShowInfo("Número inválido", "Informe um número inteiro entre 1 e 100.");
            return;
        }
        Timeline.Execute(new RepeatClipCommand(Timeline.SequenceId, cur.Clip.Id, count));
    }

    [RelayCommand]
    private void CustomSpeed() => Timeline.SetSpeedCommand.Execute(null);

    public void Dispose()
    {
        Timeline.Invalidated -= OnTimelineInvalidated;
        if (_models is not null) _models.Changed -= OnFaceModelsChanged;
    }
}
