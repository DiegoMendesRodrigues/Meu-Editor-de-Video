// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;
using MeuEditorDeVideo.AIEngine.Models;
using MeuEditorDeVideo.Application.Media;
using MeuEditorDeVideo.Application.Projects;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.Presentation.ViewModels.Inspector;

/// <summary>
/// Aba IA do painel de propriedades (F10): recursos de IA local sobre o clipe selecionado. Cada recurso só fica ativo
/// quando há um modelo instalado para ele; senão aparece como "indisponível" com a orientação para instalar (§8.3).
/// Todo o processamento é local (RF155, RF169).
/// </summary>
public sealed partial class AiInspectorViewModel : ObservableObject, IDisposable
{
    private static readonly CultureInfo Pt = CultureInfo.GetCultureInfo("pt-BR");
    private const string Install = "Indisponível — instale o modelo em Ferramentas › Modelos de IA.";

    private readonly IModelRegistry _models;
    private readonly ISegmentationService _segmentation;
    private readonly ISpeechRecognitionService _speech;
    private readonly IVoiceActivityService _vad;
    private readonly IVoiceEnhancementService _voice;
    private readonly ISceneDetectionService _scenes;
    private readonly IReframeService _reframe;
    private readonly ISpeechSynthesisService _tts;
    private readonly IMediaAnalysisService _analysis;
    private readonly IAudioAnalysisService _audioAnalysis;
    private readonly IImageEnhancementService _enhancer;
    private readonly IVideoUpscaleService _upscale;
    private readonly CatalogModelInstaller _installer;
    private readonly IMediaImportService _import;
    private readonly IProjectService _projects;
    private readonly IDialogService _dialogs;
    private readonly ILogger<AiInspectorViewModel> _logger;
    private CancellationTokenSource? _work;
    private bool _updating;

    public AiInspectorViewModel(TimelineViewModel timeline, IModelRegistry models, ISegmentationService segmentation,
        ISpeechRecognitionService speech, IVoiceActivityService vad, IVoiceEnhancementService voice, ISceneDetectionService scenes,
        IImageEnhancementService enhancer, IMediaImportService import, IProjectService projects, IDialogService dialogs,
        ILogger<AiInspectorViewModel> logger, IReframeService reframe, ISpeechSynthesisService tts, IMediaAnalysisService analysis,
        IVideoUpscaleService upscale, CatalogModelInstaller installer, IAudioAnalysisService audioAnalysis)
    {
        Timeline = timeline;
        _models = models;
        _segmentation = segmentation;
        _speech = speech;
        _vad = vad;
        _voice = voice;
        _scenes = scenes;
        _reframe = reframe;
        _tts = tts;
        _analysis = analysis;
        _enhancer = enhancer;
        _upscale = upscale;
        _installer = installer;
        _audioAnalysis = audioAnalysis;
        _import = import;
        _projects = projects;
        _dialogs = dialogs;
        _logger = logger;
        SelectedLanguage = DefaultSpeechLanguage(Translator.Language);
        SelectedBackgroundMode = BackgroundModes[0];
        _models.Changed += OnModelsChanged;
        Timeline.Invalidated += OnTimelineInvalidated;
        Refresh();
    }

    public TimelineViewModel Timeline { get; }

    /// <summary>
    /// Idiomas da fala para as legendas automáticas: códigos ISO 639-1 passados como estão ao Whisper (modelo multilíngue),
    /// um para cada idioma da interface, mais a detecção automática.
    /// </summary>
    public static IReadOnlyList<Option<string>> SpeechLanguages { get; } =
    [
        new("pt", "Português"),
        new("en", "Inglês"),
        new("es", "Espanhol"),
        new("fr", "Francês"),
        new("de", "Alemão"),
        new("auto", "Detectar automaticamente"),
    ];

    public IReadOnlyList<Option<string>> Languages => SpeechLanguages;

    /// <summary>
    /// Idioma da fala inicial: o da interface (pt-BR e pt-PT → português), para quem usa o programa em francês não
    /// transcrever em português sem perceber. Idioma sem correspondência na lista: o primeiro (português).
    /// </summary>
    public static Option<string> DefaultSpeechLanguage(string? uiLanguage)
    {
        var code = (uiLanguage ?? "").Split('-')[0].ToLowerInvariant();
        return SpeechLanguages.FirstOrDefault(l => l.Value == code && l.Value != "auto") ?? SpeechLanguages[0];
    }

    public IReadOnlyList<Option<int>> BackgroundModes { get; } =
    [
        new(0, "Transparente"),
        new(1, "Cor sólida"),
        new(2, "Desfoque"),
        new(3, "Imagem ou vídeo da biblioteca"),
    ];

    /// <summary>Imagens e vídeos da biblioteca para o fundo substituto (RF105, RF106).</summary>
    [ObservableProperty]
    public partial IReadOnlyList<Option<Guid>> BackgroundMedia { get; set; } = [];

    [ObservableProperty]
    public partial Option<Guid>? SelectedBackgroundMedia { get; set; }

    [ObservableProperty]
    public partial Option<string> SelectedLanguage { get; set; }

    [ObservableProperty]
    public partial Option<int> SelectedBackgroundMode { get; set; }

    [ObservableProperty]
    public partial bool HasClip { get; set; }

    [ObservableProperty]
    public partial string ClipTitle { get; set; } = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveBackgroundCommand), nameof(PrecomputeMattesCommand), nameof(TrackPersonCommand), nameof(MatchColorCommand), nameof(AutoColorCommand), nameof(ApplyColorPaletteCommand))]
    public partial bool IsVisualMedia { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DetectScenesCommand))]
    public partial bool IsVideo { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EnhanceImageCommand))]
    public partial bool IsImage { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GenerateSubtitlesCommand), nameof(IsolateVoiceCommand), nameof(DenoiseCommand), nameof(RemoveSilenceCommand),
        nameof(EnhanceVoiceCommand), nameof(BeautifyVoiceCommand), nameof(RemoveVoiceEnhanceCommand), nameof(RemoveVoiceBeautyCommand), nameof(ApplyVoiceScenarioCommand))]
    public partial bool HasAudio { get; set; }

    [ObservableProperty]
    public partial bool HasBackgroundEffect { get; set; }

    // Disponibilidade de cada recurso (modelo instalado).
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveBackgroundCommand), nameof(PrecomputeMattesCommand), nameof(TrackPersonCommand))]
    public partial bool SegmentationAvailable { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GenerateSubtitlesCommand))]
    public partial bool SpeechAvailable { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(IsolateVoiceCommand), nameof(DenoiseCommand))]
    public partial bool VoiceAvailable { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveSilenceCommand))]
    public partial bool VadAvailable { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EnhanceImageCommand))]
    public partial bool EnhancerAvailable { get; set; }

    /// <summary>O modelo de melhoria de voz (GTCRN) ainda não está instalado e consta do catálogo: mostra o botão de instalar.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InstallVoiceModelCommand))]
    public partial bool VoiceNeedsInstall { get; set; }

    [ObservableProperty]
    public partial string VoiceInstallText { get; set; } = "";

    /// <summary>O modelo de melhoria de imagem ainda não está instalado e consta do catálogo: mostra o botão de instalar.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InstallEnhancerModelCommand))]
    public partial bool EnhancerNeedsInstall { get; set; }

    [ObservableProperty]
    public partial string EnhancerInstallText { get; set; } = "";

    [ObservableProperty]
    public partial string SegmentationStatus { get; set; } = "";

    [ObservableProperty]
    public partial string SpeechStatus { get; set; } = "";

    [ObservableProperty]
    public partial string VoiceStatus { get; set; } = "";

    [ObservableProperty]
    public partial string VadStatus { get; set; } = "";

    [ObservableProperty]
    public partial string SceneStatus { get; set; } = "";

    [ObservableProperty]
    public partial string EnhancerStatus { get; set; } = "";

    // Ampliação de vídeo 4× (Real-ESRGAN, APISR).
    [ObservableProperty]
    public partial IReadOnlyList<Option<string>> UpscaleChoices { get; set; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpscaleVideoCommand))]
    public partial Option<string>? SelectedUpscale { get; set; }

    /// <summary>Para que serve o modelo escolhido e quanto deve demorar neste computador.</summary>
    [ObservableProperty]
    public partial string UpscaleDetail { get; set; } = "";

    /// <summary>O tempo estimado (ex.: "cerca de 4 min"), mostrado em negrito entre <see cref="UpscaleDetail"/> e <see cref="UpscaleDetailEnd"/>.</summary>
    [ObservableProperty]
    public partial string UpscaleEstimate { get; set; } = "";

    /// <summary>Texto que vem depois do tempo estimado (ponto final e o aviso de modelo não instalado).</summary>
    [ObservableProperty]
    public partial string UpscaleDetailEnd { get; set; } = "";

    /// <summary>Resumo do hardware e do que ele significa para a escolha do modelo.</summary>
    [ObservableProperty]
    public partial string UpscaleAdvice { get; set; } = "";

    [ObservableProperty]
    public partial bool UpscaleFit4K { get; set; } = true;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpscaleVideoCommand))]
    public partial bool UpscaleAvailable { get; set; }

    private IReadOnlyList<UpscaleOption> _upscaleOptions = [];

    /// <summary>O modelo escolhido ainda não está instalado: mostra o botão de instalar.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InstallUpscaleModelCommand))]
    public partial bool UpscaleNeedsInstall { get; set; }

    [ObservableProperty]
    public partial string UpscaleInstallText { get; set; } = "";

    partial void OnSelectedUpscaleChanged(Option<string>? value) => UpdateUpscaleDetail();

    private void UpdateUpscaleDetail()
    {
        var o = SelectedUpscale is { } s ? _upscaleOptions.FirstOrDefault(x => x.Id == s.Value) : null;
        if (o is null)
        {
            UpscaleDetail = UpscaleEstimate = UpscaleDetailEnd = "";
            return;
        }
        // O tempo vai numa parte própria (em negrito na tela); a frase traduzida é partida no ponto onde ele entra.
        var estimated = o.EstimateSeconds > 0;
        var sentence = estimated
            ? Translator.F(" Tempo estimado neste computador para o trecho selecionado: {0}.", EstimateMarker).Split(EstimateMarker)
            : [""];
        UpscaleDetail = Translator.T(o.WhenToUse) + sentence[0];
        UpscaleEstimate = estimated ? FormatDuration(o.EstimateSeconds) : "";
        UpscaleDetailEnd = (estimated && sentence.Length > 1 ? sentence[1] : "")
            + (o.Installed ? "" : Translator.T(" Este modelo ainda não está instalado: instale-o aqui mesmo, no botão abaixo."));
        UpscaleNeedsInstall = o is { Installed: false };
        UpscaleInstallText = o is { Installed: false } && _installer.Catalog.Find(o.Id) is { } entry
            ? $"Instalar este modelo ({ModelItemViewModel.FormatBytes(entry.TotalBytes)})"
            : "";
    }

    private const string EstimateMarker = "\u0001";

    private static string FormatDuration(double seconds) =>
        seconds < 90 ? Translator.F("cerca de {0} s", Math.Max(1, Math.Round(seconds)).ToString("0", Pt))
        : seconds < 5400 ? Translator.F("cerca de {0} min", Math.Round(seconds / 60).ToString("0", Pt))
        : Translator.F("cerca de {0} h", (seconds / 3600).ToString(seconds < 36000 ? "0.0" : "0", Pt));

    private string HardwareText()
    {
        var h = _upscale.Hardware;
        var gpu = h.GpuName.Length == 0 ? Translator.T("sem placa de vídeo detectada")
            : h.VideoMemoryGb > 0 ? Translator.F("{0} ({1} GB de memória de vídeo)", h.GpuName, h.VideoMemoryGb.ToString("0.#", Pt))
            : h.Dedicated ? h.GpuName : Translator.F("{0} (integrada)", h.GpuName);
        var use = Translator.T(h.GpuInUse ? "A IA usará a placa de vídeo." : "A IA usará o processador (a placa de vídeo está desligada nas configurações ou indisponível).");
        return Translator.F("Seu computador: {0}; {1} GB de memória. {2}", gpu, h.MemoryGb.ToString("0.#", Pt), use);
    }

    /// <summary>Lê o trecho do clipe selecionado (arquivo, tamanho, taxa e intervalo de origem), ou nulo.</summary>
    private (string Path, MediaAsset Asset, double Start, double Seconds)? UpscaleTarget()
    {
        if (VisualClip() is not { } cur || Timeline.Project is not { } project || cur.Clip.MediaAssetId is not { } id
            || project.FindMedia(id) is not { Kind: MediaKind.Video, Width: > 0, Height: > 0 } asset
            || !Timeline.MediaPaths.TryGetValue(id, out var path)) return null;
        var seconds = cur.Clip.Speed.SourceDurationOf(cur.Clip.Duration).TotalSeconds;
        return (path, asset, cur.Clip.SourceIn.TotalSeconds, seconds);
    }

    /// <summary>Quanto do som original é removido na redução de ruído (%).</summary>
    [ObservableProperty]
    public partial double DenoiseStrength { get; set; } = 85;

    public string DenoiseStrengthDisplay => DenoiseStrength.ToString("0", Pt) + "%";

    partial void OnDenoiseStrengthChanged(double value) => OnPropertyChanged(nameof(DenoiseStrengthDisplay));

    [ObservableProperty]
    public partial double SilenceMinSeconds { get; set; } = 0.6;

    public string SilenceMinDisplay => SilenceMinSeconds.ToString("0.0", Pt) + " s";

    partial void OnSilenceMinSecondsChanged(double value) => OnPropertyChanged(nameof(SilenceMinDisplay));

    [ObservableProperty]
    public partial double SceneSensitivity { get; set; } = 50;

    public string SceneSensitivityDisplay => SceneSensitivity.ToString("0", Pt) + "%";

    partial void OnSceneSensitivityChanged(double value) => OnPropertyChanged(nameof(SceneSensitivityDisplay));

    [ObservableProperty]
    public partial bool SplitAtScenes { get; set; }

    [ObservableProperty]
    public partial bool MuteOriginal { get; set; } = true;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveBackgroundCommand), nameof(PrecomputeMattesCommand), nameof(TrackPersonCommand),
        nameof(GenerateSubtitlesCommand), nameof(IsolateVoiceCommand), nameof(DenoiseCommand), nameof(RemoveSilenceCommand),
        nameof(DetectScenesCommand), nameof(EnhanceImageCommand), nameof(UpscaleVideoCommand), nameof(InstallUpscaleModelCommand), nameof(CancelCommand), nameof(ReframeProjectCommand),
        nameof(TextToSpeechCommand), nameof(AnalyzeMediaCommand), nameof(MatchColorCommand), nameof(AutoColorCommand), nameof(ApplyColorPaletteCommand), nameof(InstallEnhancerModelCommand),
        nameof(EnhanceVoiceCommand), nameof(BeautifyVoiceCommand), nameof(RemoveVoiceEnhanceCommand), nameof(RemoveVoiceBeautyCommand), nameof(ApplyVoiceScenarioCommand), nameof(InstallVoiceModelCommand))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string BusyText { get; set; } = "";

    [ObservableProperty]
    public partial double Progress { get; set; }

    /// <summary>Resultado da última operação.</summary>
    [ObservableProperty]
    public partial string Status { get; set; } = "";

    // ---------------------------------------------------------------- estado

    private void OnModelsChanged(object? sender, EventArgs e) =>
        UiThread.Dispatcher.Post(Refresh);

    private void OnTimelineInvalidated(object? sender, EventArgs e) => Refresh();

    private static string StatusText(bool available, string ready) => available ? ready : Install;

    public void Refresh()
    {
        _updating = true;
        try
        {
            SegmentationAvailable = _segmentation.IsAvailable;
            SpeechAvailable = _speech.IsAvailable;
            VoiceAvailable = _voice.IsAvailable;
            VadAvailable = _vad.IsAvailable;
            EnhancerAvailable = _enhancer.IsAvailable;
            UpscaleAvailable = _upscale.IsAvailable;
            SegmentationStatus = StatusText(SegmentationAvailable, Ready(ModelCapability.PersonSegmentation));
            SpeechStatus = StatusText(SpeechAvailable, Ready(ModelCapability.SpeechRecognition));
            VoiceStatus = StatusText(VoiceAvailable, Ready(ModelCapability.SpeechEnhancement));
            VadStatus = StatusText(VadAvailable, Ready(ModelCapability.VoiceActivity));
            EnhancerStatus = StatusText(EnhancerAvailable, Translator.F("Pronto · {0}", Translator.T(_enhancer.ModelName)));
            var voiceEntry = VoiceAvailable ? null : _installer.Catalog.Find(VoiceModelId);
            VoiceNeedsInstall = voiceEntry is not null;
            VoiceInstallText = voiceEntry is null ? "" : $"Instalar o modelo de melhoria de voz ({ModelItemViewModel.FormatBytes(voiceEntry.TotalBytes)})";
            var enhancerEntry = EnhancerAvailable ? null : _installer.Catalog.Find(EnhancerModelId);
            EnhancerNeedsInstall = enhancerEntry is not null;
            EnhancerInstallText = enhancerEntry is null ? "" : $"Instalar o modelo de melhoria ({ModelItemViewModel.FormatBytes(enhancerEntry.TotalBytes)})";
            SceneStatus = _scenes.ModelAvailable
                ? Ready(ModelCapability.SceneDetection)
                : "Sem modelo: usa comparação de cores entre quadros (menos precisa). Instale o modelo de cenas para melhor resultado.";

            var visual = VisualClip();
            var audio = AudioClip();
            var project = Timeline.Project;
            var clip = visual?.Clip ?? audio?.Clip;
            HasClip = clip is not null;
            var asset = clip?.MediaAssetId is { } id ? project?.FindMedia(id) : null;
            ClipTitle = asset?.Name ?? "";
            var visualAsset = visual?.Clip.MediaAssetId is { } vid ? project?.FindMedia(vid) : null;
            IsVisualMedia = visualAsset?.Kind is MediaKind.Video or MediaKind.Image;
            IsVideo = visualAsset?.Kind == MediaKind.Video;
            IsImage = visualAsset?.Kind == MediaKind.Image;
            HasAudio = audio is not null;
            SyncVoiceControls(audio?.Clip);
            RefreshUpscale(visualAsset);

            var effect = visual is { } v ? v.Clip.Effects.FirstOrDefault(e => e.Type == EffectCatalog.AiBackground) : null;
            HasBackgroundEffect = effect is not null;
            if (effect is not null)
            {
                var mode = (int)Math.Round(EffectCatalog.Value(effect, "mode"));
                SelectedBackgroundMode = BackgroundModes.FirstOrDefault(m => m.Value == mode) ?? BackgroundModes[0];
            }

            var media = (project?.Media ?? [])
                .Where(m => m.Kind is MediaKind.Image or MediaKind.Video && m.Id != visualAsset?.Id)
                .Select(m => new Option<Guid>(m.Id, m.Name))
                .ToList();
            if (!media.Select(m => m.Value).SequenceEqual(BackgroundMedia.Select(m => m.Value))) BackgroundMedia = media;
            var resource = effect is not null && Guid.TryParse(effect.Resource, out var r) ? r : (Guid?)null;
            SelectedBackgroundMedia = BackgroundMedia.FirstOrDefault(m => m.Value == resource);
        }
        finally
        {
            _updating = false;
        }
    }

    private void RefreshUpscale(MediaAsset? asset)
    {
        if (asset is not { Kind: MediaKind.Video, Width: > 0, Height: > 0 })
        {
            _upscaleOptions = [];
            UpscaleChoices = [];
            SelectedUpscale = null;
            return;
        }
        var target = UpscaleTarget();
        var fps = asset.FrameRate?.Value ?? 30;
        _upscaleOptions = _upscale.Describe(asset.Width, asset.Height, fps, target?.Seconds ?? asset.Duration.TotalSeconds);
        var keep = SelectedUpscale?.Value;
        UpscaleChoices = _upscaleOptions
            .Select(o => new Option<string>(o.Id, Translator.T(o.Name) + (o.Recommended ? " (recomendado)" : "") + (o.Installed ? "" : " · não instalado")))
            .ToList();
        SelectedUpscale = UpscaleChoices.FirstOrDefault(c => c.Value == keep)
            ?? UpscaleChoices.FirstOrDefault(c => _upscaleOptions.First(o => o.Id == c.Value) is { Recommended: true, Installed: true })
            ?? UpscaleChoices.FirstOrDefault(c => _upscaleOptions.First(o => o.Id == c.Value).Installed)
            ?? UpscaleChoices.FirstOrDefault();
        var best = _upscaleOptions.FirstOrDefault(o => o.Recommended);
        UpscaleAdvice = HardwareText() + " "
            + (best is null ? "" : Translator.F("Indicado: {0}. ", Translator.T(best.Name)))
            + Translator.T("Em vídeo de anime ou desenho, prefira o APISR. O processamento é feito neste computador e pode demorar; você pode cancelar a qualquer momento.");
        UpdateUpscaleDetail();
    }

    private string Ready(ModelCapability capability) =>
        _models.Find(capability) is { } m ? Translator.F("Pronto · {0} {1}", Translator.T(m.Manifest.Name), m.Manifest.Version) : Install;

    /// <summary>Clipe de vídeo/imagem selecionado.</summary>
    private (Track Track, Clip Clip)? VisualClip()
    {
        if (Timeline.Sequence is not { } seq || Timeline.Selection.Count == 0) return null;
        foreach (var t in seq.Tracks.Where(t => t.IsVisual))
            foreach (var c in t.Clips)
                if (Timeline.Selection.Contains(c.Id) && c.MediaAssetId is not null) return (t, c);
        return null;
    }

    /// <summary>Clipe de áudio selecionado, ou o áudio vinculado ao vídeo selecionado.</summary>
    private (Track Track, Clip Clip)? AudioClip()
    {
        if (Timeline.Sequence is not { } seq || Timeline.Selection.Count == 0) return null;
        var audioTracks = seq.Tracks.Where(t => t.Kind == TrackKind.Audio).ToList();
        foreach (var t in audioTracks)
            foreach (var c in t.Clips)
                if (Timeline.Selection.Contains(c.Id) && c.MediaAssetId is not null) return (t, c);
        var links = seq.Tracks.SelectMany(t => t.Clips).Where(c => Timeline.Selection.Contains(c.Id) && c.LinkId is not null)
            .Select(c => c.LinkId).ToHashSet();
        foreach (var t in audioTracks)
            foreach (var c in t.Clips)
                if (c.LinkId is not null && links.Contains(c.LinkId) && c.MediaAssetId is not null) return (t, c);
        return null;
    }

    /// <summary>
    /// Todos os clipes de áudio selecionados (ou vinculados aos vídeos selecionados), em ordem de tempo — ex.: os trechos
    /// que sobraram depois de remover silêncios.
    /// </summary>
    private List<Clip> AudioClips()
    {
        if (Timeline.Sequence is not { } seq || Timeline.Selection.Count == 0) return [];
        var links = seq.Tracks.SelectMany(t => t.Clips).Where(c => Timeline.Selection.Contains(c.Id) && c.LinkId is not null)
            .Select(c => c.LinkId).ToHashSet();
        return seq.Tracks.Where(t => t.Kind == TrackKind.Audio)
            .SelectMany(t => t.Clips)
            .Where(c => c.MediaAssetId is not null && (Timeline.Selection.Contains(c.Id) || (c.LinkId is not null && links.Contains(c.LinkId))))
            .OrderBy(c => c.Start.Ticks)
            .ToList();
    }

    /// <summary>Progresso de uma etapa <paramref name="index"/> de <paramref name="count"/>.</summary>
    private static IProgress<double> Part(IProgress<double> total, int index, int count) =>
        new Progress<double>(p => total.Report((index + Math.Clamp(p, 0, 1)) / count));

    // ---------------------------------------------------------------- fundo (RF102–RF109, RF156, RF162, RF163)

    private bool CanSegment() => !IsBusy && IsVisualMedia && SegmentationAvailable;

    /// <summary>Adiciona (ou reconfigura) o efeito "Remover fundo (IA)" no clipe.</summary>
    [RelayCommand(CanExecute = nameof(CanSegment))]
    private void RemoveBackground()
    {
        if (VisualClip() is not { } cur) return;
        var mode = SelectedBackgroundMode.Value;
        if (cur.Clip.Effects.FirstOrDefault(e => e.Type == EffectCatalog.AiBackground) is { } existing)
        {
            UpdateEffect(cur.Clip, existing.Id, e => EffectCatalog.WithValue(e, "mode", mode), "Fundo (IA)");
            return;
        }
        var effect = EffectCatalog.WithValue(EffectCatalog.Create(EffectCatalog.AiBackground, SelectedBackgroundMedia?.Value.ToString()), "mode", mode);
        // Primeiro da pilha: os demais efeitos (cor, refinamento) atuam sobre o recorte.
        Timeline.Execute(new UpdateClipCommand(Timeline.SequenceId, cur.Clip.Id, c => c with { Effects = c.Effects.Insert(0, effect) },
            "Remover fundo (IA)"));
        Status = "Fundo removido. Ajuste bordas, cor e suavização entre quadros no efeito \"Remover fundo (IA)\" da aba Efeitos.";
    }

    partial void OnSelectedBackgroundModeChanged(Option<int> value)
    {
        if (_updating || value is null || VisualClip() is not { } cur) return;
        if (cur.Clip.Effects.FirstOrDefault(e => e.Type == EffectCatalog.AiBackground) is { } existing
            && (int)Math.Round(EffectCatalog.Value(existing, "mode")) != value.Value)
            UpdateEffect(cur.Clip, existing.Id, e => EffectCatalog.WithValue(e, "mode", value.Value), "Fundo (IA)");
    }

    partial void OnSelectedBackgroundMediaChanged(Option<Guid>? value)
    {
        if (_updating || value is null || VisualClip() is not { } cur) return;
        if (cur.Clip.Effects.FirstOrDefault(e => e.Type == EffectCatalog.AiBackground) is { } existing && existing.Resource != value.Value.ToString())
            UpdateEffect(cur.Clip, existing.Id, e => EffectCatalog.WithValue(e with { Resource = value.Value.ToString() }, "mode", 3),
                "Trocar fundo (IA)");
    }

    private void UpdateEffect(Clip clip, Guid effectId, Func<EffectInstance, EffectInstance> change, string description) =>
        Timeline.Execute(new UpdateClipCommand(Timeline.SequenceId, clip.Id, c =>
        {
            var i = c.Effects.FindIndex(e => e.Id == effectId);
            return i < 0 ? c : c with { Effects = c.Effects.SetItem(i, change(c.Effects[i])) };
        }, description));

    /// <summary>Processamento em lote em segundo plano: calcula as máscaras de todos os quadros e guarda no cache.</summary>
    [RelayCommand(CanExecute = nameof(CanSegment))]
    private async Task PrecomputeMattesAsync()
    {
        if (VisualClip() is not { } cur || Timeline.Project is not { } project) return;
        await RunAsync("Calculando as máscaras da pessoa…", async (progress, ct) =>
        {
            await _segmentation.PrecomputeAsync(project, cur.Clip, Timeline.MediaPaths, progress, ct);
            Status = "Máscaras prontas: a reprodução e a exportação usam o cache.";
            Timeline.Invalidate();
        });
    }

    /// <summary>Rastreamento inteligente (RF163): cria um rastreamento a partir da posição da pessoa em cada quadro.</summary>
    [RelayCommand(CanExecute = nameof(CanSegment))]
    private async Task TrackPersonAsync()
    {
        if (VisualClip() is not { } cur || Timeline.Project is not { } project) return;
        await RunAsync("Localizando a pessoa em cada quadro…", async (progress, ct) =>
        {
            var samples = await _segmentation.TrackPersonAsync(project, cur.Clip, Timeline.MediaPaths, progress, ct);
            if (samples.Count == 0)
            {
                Status = "Nenhuma pessoa encontrada no clipe.";
                return;
            }
            var id = Guid.NewGuid();
            Timeline.Execute(new UpdateClipCommand(Timeline.SequenceId, cur.Clip.Id, c =>
            {
                var n = c.Trackers.Count(t => t.Name.StartsWith("Pessoa", StringComparison.Ordinal)) + 1;
                var added = CompositionOps.AddTracker(c, samples[0], id);
                added = CompositionOps.UpdateTracker(added, id, t => t with { Name = $"Pessoa (IA) {n}" });
                return CompositionOps.AddSamples(added, id, samples);
            }, "Rastrear pessoa (IA)"));
            Status = $"Pessoa rastreada em {samples.Count} quadros. Vincule elementos na aba Composição.";
        });
    }

    // ---------------------------------------------------------------- fala (RF142, RF157, RF158)

    private bool CanTranscribe() => !IsBusy && HasAudio && SpeechAvailable;

    [RelayCommand(CanExecute = nameof(CanTranscribe))]
    private async Task GenerateSubtitlesAsync()
    {
        var sources = AudioClips();
        if (sources.Count == 0 || Timeline.Project is not { } project) return;
        var language = SelectedLanguage.Value;
        await RunAsync("Transcrevendo a fala…", async (progress, ct) =>
        {
            var segments = new List<TranscriptSegment>();
            for (var i = 0; i < sources.Count; i++)
                segments.AddRange(await _speech.TranscribeAsync(project, sources[i], Timeline.MediaPaths, language, Part(progress, i, sources.Count), ct));
            if (segments.Count == 0)
            {
                Status = "Nenhuma fala reconhecida no clipe.";
                return;
            }
            var clips = SubtitleOps.ToClips(segments.Select(s => new SubtitleEntry(s.Start, s.End, s.Text)), project.Settings);
            var name = "Legendas (IA) · " + ClipTitle;
            Timeline.Execute(new ImportSubtitlesCommand(Timeline.SequenceId, clips)
            {
                NewTrackName = name,
                Description = $"Gerar legendas ({clips.Count})",
            });
            Status = $"{clips.Count} legendas geradas. Revise o texto em Ferramentas › Editor de legendas.";
        });
    }

    // ---------------------------------------------------------------- aprimorar e embelezar a voz (efeitos em tempo real)

    /// <summary>Clareza da voz (0 a 100): redução de ruído, corte de graves e presença.</summary>
    [ObservableProperty]
    public partial double VoiceClarity { get; set; } = VoiceEnhancement.DefaultClarity;

    /// <summary>Riqueza da voz (0 a 100): corpo nos graves e brilho nos agudos.</summary>
    [ObservableProperty]
    public partial double VoiceRichness { get; set; } = VoiceEnhancement.DefaultRichness;

    /// <summary>Embelezamento da voz (0 a 100): calor, brilho e uma reverberação curta.</summary>
    [ObservableProperty]
    public partial double VoiceBeauty { get; set; } = VoiceEnhancement.DefaultBeauty;

    /// <summary>Os efeitos do "Aprimorar voz" estão na pilha do clipe de áudio selecionado.</summary>
    [ObservableProperty]
    public partial bool VoiceEnhanceApplied { get; set; }

    /// <summary>Os efeitos do "Embelezar voz" estão na pilha do clipe de áudio selecionado.</summary>
    [ObservableProperty]
    public partial bool VoiceBeautyApplied { get; set; }

    public string VoiceClarityDisplay => VoiceClarity.ToString("0", Pt);
    public string VoiceRichnessDisplay => VoiceRichness.ToString("0", Pt);
    public string VoiceBeautyDisplay => VoiceBeauty.ToString("0", Pt);

    partial void OnVoiceClarityChanged(double value)
    {
        OnPropertyChanged(nameof(VoiceClarityDisplay));
        LiveUpdateVoice(enhance: true);
    }

    partial void OnVoiceRichnessChanged(double value)
    {
        OnPropertyChanged(nameof(VoiceRichnessDisplay));
        LiveUpdateVoice(enhance: true);
    }

    partial void OnVoiceBeautyChanged(double value)
    {
        OnPropertyChanged(nameof(VoiceBeautyDisplay));
        LiveUpdateVoice(enhance: false);
    }

    private bool CanChangeVoiceEffects() => !IsBusy && HasAudio;

    /// <summary>Aplica uma alteração de efeitos aos clipes de áudio selecionados numa edição só; arrastar um controle junta os passos no histórico.</summary>
    private void ChangeVoiceEffects(Func<Clip, Clip> change, string description, string? mergeKey)
    {
        var clips = AudioClips();
        if (clips.Count == 0) return;
        var commands = clips.Select(c => (IEditCommand)new UpdateClipCommand(Timeline.SequenceId, c.Id, change, description,
            mergeKey is null ? null : mergeKey + c.Id)).ToList();
        Timeline.Execute(commands.Count == 1 ? commands[0] : new CompositeCommand(description, commands));
    }

    /// <summary>Move um controle: com o conjunto já na pilha, os efeitos acompanham em tempo real (mesma etapa no histórico).</summary>
    private void LiveUpdateVoice(bool enhance)
    {
        if (_updating || IsBusy) return;
        if (enhance && VoiceEnhanceApplied)
        {
            double clarity = VoiceClarity, richness = VoiceRichness;
            ChangeVoiceEffects(c => VoiceEnhancement.HasEnhance(c) ? VoiceEnhancement.WithEnhance(c, clarity, richness) : c,
                "Ajustar o aprimoramento da voz", "voz-aprimorar:");
        }
        else if (!enhance && VoiceBeautyApplied)
        {
            double beauty = VoiceBeauty;
            ChangeVoiceEffects(c => VoiceEnhancement.HasBeauty(c) ? VoiceEnhancement.WithBeauty(c, beauty) : c,
                "Ajustar o embelezamento da voz", "voz-embelezar:");
        }
    }

    /// <summary>
    /// Aprimorar voz: acrescenta à pilha do clipe redução de ruído, equalizador (corte de graves e presença) e compressor, já
    /// calibrados pela clareza e pela riqueza. Nada é reescrito no arquivo de áudio: os efeitos rodam em tempo real e continuam
    /// editáveis na aba Efeitos. A redução de ruído por IA (GTCRN) é o botão "Reduzir ruído", que se aplica uma vez.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanChangeVoiceEffects))]
    private void EnhanceVoice()
    {
        double clarity = VoiceClarity, richness = VoiceRichness;
        ChangeVoiceEffects(c => VoiceEnhancement.WithEnhance(c, clarity, richness), "Aprimorar voz", null);
        Status = "Voz aprimorada com efeitos em tempo real. Mova Clareza e Riqueza para ajustar ou edite na aba Efeitos.";
    }

    /// <summary>Embelezar voz: calor, brilho e uma reverberação curta, em tempo real e editáveis, no nível escolhido.</summary>
    [RelayCommand(CanExecute = nameof(CanChangeVoiceEffects))]
    private void BeautifyVoice()
    {
        var beauty = VoiceBeauty;
        ChangeVoiceEffects(c => VoiceEnhancement.WithBeauty(c, beauty), "Embelezar voz", null);
        Status = "Voz embelezada com efeitos em tempo real. Mova Embelezamento para ajustar ou edite na aba Efeitos.";
    }

    [RelayCommand(CanExecute = nameof(CanChangeVoiceEffects))]
    private void RemoveVoiceEnhance() =>
        ChangeVoiceEffects(c => VoiceEnhancement.Remove(c, VoiceEnhancement.EnhanceTag), "Remover o aprimoramento da voz", null);

    [RelayCommand(CanExecute = nameof(CanChangeVoiceEffects))]
    private void RemoveVoiceBeauty() =>
        ChangeVoiceEffects(c => VoiceEnhancement.Remove(c, VoiceEnhancement.BeautyTag), "Remover o embelezamento da voz", null);

    /// <summary>Cenários de voz prontos (vlog, entrevista, locução, voz com música de fundo).</summary>
    public IReadOnlyList<VoiceScenario> VoiceScenarios => VoiceEnhancement.Scenarios;

    private const double MusicDuckGainDb = -12, MusicDuckFadeSeconds = 0.3;

    /// <summary>Calibra o cenário pelo som do clipe (ruído, rumor, tom, dinâmica e sala) em vez de usar valores fixos.</summary>
    [ObservableProperty]
    public partial bool ScenarioCalibrate { get; set; } = true;

    /// <summary>Antes dos efeitos, passa o áudio pela redução de ruído por IA (GTCRN), que gera um áudio novo e silencia o original.</summary>
    [ObservableProperty]
    public partial bool ScenarioAiDenoise { get; set; }

    /// <summary>Áudio que este recurso já gerou (voz, ambiente ou sem ruído): não passa pela IA de novo.</summary>
    private static bool IsAiGenerated(MediaAsset? asset) => GeneratedAudioNames.IsGenerated(asset?.Name);

    private static Clip WithoutVoiceEffects(Clip c) =>
        VoiceEnhancement.Remove(VoiceEnhancement.Remove(c, VoiceEnhancement.EnhanceTag), VoiceEnhancement.BeautyTag);

    /// <summary>Clipes de áudio de outras trilhas (não mudas) que tocam junto com <paramref name="voice"/>: a música de fundo.</summary>
    private List<Clip> MusicClipsAlong(Project project, Sequence seq, Clip voice) =>
        [.. seq.Tracks.Where(t => t.Kind == TrackKind.Audio && !t.IsMuted)
            .SelectMany(t => t.Clips)
            .Where(c => c.Id != voice.Id && !(voice.LinkId is not null && c.LinkId == voice.LinkId)
                        && c.Start < voice.End && c.End > voice.Start
                        && c.MediaAssetId is { } mid && project.FindMedia(mid) is { HasAudio: true } && !IsAiGenerated(project.FindMedia(mid)))];

    /// <summary>
    /// Aplica um cenário de voz, em até quatro etapas:
    /// 1) mede o som do clipe e calibra Clareza, Riqueza e Embelezamento (se a calibração estiver ligada);
    /// 2) opcionalmente passa o áudio pela redução de ruído por IA (GTCRN), que gera um áudio novo, e os efeitos vão para ele
    /// (o original é silenciado só se "Silenciar o áudio original" está marcado);
    /// 3) no cenário com música de fundo, se a música está misturada na mesma faixa, separa voz e ambiente com o mesmo modelo;
    /// 4) acrescenta os efeitos em tempo real à pilha e, no cenário com música, abaixa a música sob a fala.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanChangeVoiceEffects))]
    private async Task ApplyVoiceScenarioAsync(string id)
    {
        if (VoiceEnhancement.Scenarios.FirstOrDefault(x => x.Id == id) is not { } scenario
            || AudioClips() is not { Count: > 0 } sources || Timeline.Project is not { } project0 || Timeline.Sequence is not { } seq0) return;
        var primary = sources[0];
        bool calibrate = ScenarioCalibrate, wantsAi = ScenarioAiDenoise, mute = MuteOriginal;
        await RunAsync("Preparando o cenário de voz…", async (progress, ct) =>
        {
            // 1) calibração
            var settings = new VoiceSettings(scenario.Clarity, scenario.Richness, scenario.Beauty);
            var notes = new List<string>();
            if (calibrate)
            {
                try
                {
                    var profile = await _audioAnalysis.MeasureVoiceProfileAsync(project0, primary, Timeline.MediaPaths, ct);
                    settings = VoiceEnhancement.Calibrate(scenario, profile);
                    notes.Add(profile.HasSpeech ? "Valores calibrados pelo áudio do clipe." : "Sem fala clara para calibrar: valores padrão do cenário.");
                }
                catch (InvalidOperationException ex)
                {
                    _logger.LogWarning(ex, "Calibração do cenário de voz");
                    notes.Add("Não foi possível medir o áudio: valores padrão do cenário.");
                }
            }
            progress.Report(0.1);

            // 2 e 3) IA: redução de ruído ou separação de voz e música, conforme o cenário
            var primaryAsset = primary.MediaAssetId is { } pid ? project0.FindMedia(pid) : null;
            var generated = IsAiGenerated(primaryAsset);
            var music = scenario.BalanceMusic ? MusicClipsAlong(project0, seq0, primary) : [];
            var separate = scenario.BalanceMusic && music.Count == 0 && VoiceAvailable && !generated;
            var aiDenoise = !separate && wantsAi && VoiceAvailable && !generated;
            var targetIds = sources.Select(c => c.Id).ToList();
            var musicIds = music.Select(c => c.Id).ToList();
            var speechId = primary.Id;
            if (separate || aiDenoise)
            {
                var mode = separate ? VoiceProcessingMode.Isolate : VoiceProcessingMode.Denoise;
                var strength = separate ? 1.0 : DenoiseStrength / 100;
                var folder = GeneratedFolder();
                var results = new List<(Clip Source, VoiceProcessingResult Result)>();
                for (var i = 0; i < sources.Count; i++)
                    results.Add((sources[i], await _voice.ProcessAsync(project0, WithoutVoiceEffects(sources[i]), Timeline.MediaPaths, mode, strength, folder,
                        new Progress<double>(p => progress.Report(0.1 + 0.6 * (i + Math.Clamp(p, 0, 1)) / sources.Count)), ct)));
                var files = results.SelectMany(r => r.Result.ResidualPath is { } res ? new[] { r.Result.VoicePath, res } : [r.Result.VoicePath]).ToList();
                var imported = await _import.ImportAsync(files, "IA", null, ct);
                var byPath = imported.Imported.ToDictionary(a => Path.GetFullPath(a.OriginalPath), a => a.Id, StringComparer.OrdinalIgnoreCase);
                if (files.Any(f => !byPath.ContainsKey(Path.GetFullPath(f))))
                {
                    Status = "Os arquivos foram gerados, mas não puderam ser importados: " + string.Join("; ", imported.Failed.Select(f => f.Reason));
                    return;
                }
                var items = results.Select(r => new GeneratedAudio(r.Source.Id,
                    (r.Result.ResidualPath is { } res ? new[] { r.Result.VoicePath, res } : [r.Result.VoicePath])
                        .Select(f => byPath[Path.GetFullPath(f)]).ToList())).ToList();
                string[] names = separate ? ["Voz (IA)", "Ambiente (IA)"] : ["Sem ruído (IA)"];
                if (!Timeline.Execute(new PlaceGeneratedAudioCommand(Timeline.SequenceId, items, names, mute, separate ? "Separar voz e música (IA)" : "Reduzir ruído (IA)")))
                {
                    Status = "Não foi possível inserir o áudio processado.";
                    return;
                }
                var placed = Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).ToList();
                targetIds = items.Select(i => placed.FirstOrDefault(c => c.MediaAssetId == i.AssetIds[0])?.Id).OfType<Guid>().ToList();
                musicIds = separate ? items.Select(i => placed.FirstOrDefault(c => c.MediaAssetId == i.AssetIds[1])?.Id).OfType<Guid>().ToList() : [];
                if (targetIds.Count == 0) return;
                speechId = targetIds[0];
                Timeline.Select(speechId, additive: false);
                notes.Add(separate
                    ? (mute ? "Voz e ambiente separados em trilhas novas; o original foi silenciado." : "Voz e ambiente separados em trilhas novas; o original continua audível.")
                    : (mute ? "Áudio sem ruído (IA) numa trilha nova; o original foi silenciado." : "Áudio sem ruído (IA) numa trilha nova; o original continua audível."));
            }
            progress.Report(0.75);

            // 4) efeitos em tempo real (a redução de ruído clássica sai quando a IA já limpou o áudio)
            var classicDenoise = !(separate || aiDenoise);
            var s = settings;
            var seqId = Timeline.SequenceId;
            var effectCommands = targetIds.Select(cid => (IEditCommand)new UpdateClipCommand(seqId, cid, c =>
            {
                c = VoiceEnhancement.WithEnhance(c, s.Clarity, s.Richness, classicDenoise);
                return s.Beauty > 0 ? VoiceEnhancement.WithBeauty(c, s.Beauty) : VoiceEnhancement.Remove(c, VoiceEnhancement.BeautyTag);
            }, $"Voz: {scenario.Name}")).ToList();
            Timeline.Execute(effectCommands.Count == 1 ? effectCommands[0] : new CompositeCommand($"Voz: {scenario.Name}", effectCommands));
            _updating = true;
            try
            {
                VoiceClarity = s.Clarity;
                VoiceRichness = s.Richness;
                if (s.Beauty > 0) VoiceBeauty = s.Beauty;
            }
            finally
            {
                _updating = false;
            }

            // música sob a fala
            if (scenario.BalanceMusic)
            {
                if (musicIds.Count == 0)
                    notes.Add("Nenhuma música toca junto com a voz; coloque-a em outra trilha de áudio, ou use um clipe com voz e música misturadas e ligue a IA (modelo de melhoria de voz).");
                else if (!_vad.IsAvailable)
                    notes.Add("Para abaixar a música sob a fala, instale o modelo de detecção de fala (Ferramentas › Modelos de IA).");
                else if (Timeline.Project is { } project && Timeline.Sequence is { } seq
                         && seq.Tracks.SelectMany(t => t.Clips).FirstOrDefault(c => c.Id == speechId) is { } speechClip)
                {
                    var speech = await _vad.DetectSpeechAsync(project, speechClip, Timeline.MediaPaths, 0.5,
                        new Progress<double>(p => progress.Report(0.8 + 0.2 * Math.Clamp(p, 0, 1))), ct);
                    var fade = MediaTime.FromSecondsApprox(MusicDuckFadeSeconds);
                    var found = Ducking.Merge(Ducking.ToClipOffsets(speechClip, speech), Ducking.DefaultMergeGap + fade + fade).Count;
                    if (found == 0)
                        notes.Add("Nenhuma fala encontrada no clipe de voz; a música não foi alterada.");
                    else
                    {
                        var duck = musicIds.Select(mid => (IEditCommand)new UpdateClipCommand(Timeline.SequenceId, mid,
                            c => Ducking.Apply(c, speech, MusicDuckGainDb, fade), "Abaixar a música sob a voz")).ToList();
                        Timeline.Execute(new CompositeCommand("Abaixar a música sob a voz", duck));
                        notes.Add(Translator.F("Música abaixada em {0} trechos com fala.", found));
                    }
                }
            }
            Status = Translator.F("Cenário \"{0}\" aplicado. Ajuste Clareza, Riqueza e Embelezamento ou edite na aba Efeitos.", Translator.T(scenario.Name))
                + (notes.Count > 0 ? " " + string.Join(" ", notes.Select(n => Translator.T(n))) : "");
        });
    }

    /// <summary>Lê da pilha do clipe de áudio os conjuntos aplicados e põe os controles nos mesmos valores (sem mexer nos efeitos).</summary>
    private void SyncVoiceControls(Clip? audio)
    {
        VoiceEnhanceApplied = audio is not null && VoiceEnhancement.HasEnhance(audio);
        VoiceBeautyApplied = audio is not null && VoiceEnhancement.HasBeauty(audio);
        if (audio is null) return;
        if (VoiceEnhancement.ReadEnhance(audio) is { } e)
        {
            if (Math.Abs(VoiceClarity - e.Clarity) >= 1) VoiceClarity = e.Clarity;
            if (Math.Abs(VoiceRichness - e.Richness) >= 1) VoiceRichness = e.Richness;
        }
        if (VoiceEnhancement.ReadBeauty(audio) is { } b && Math.Abs(VoiceBeauty - b) >= 1) VoiceBeauty = b;
    }

    // ---------------------------------------------------------------- voz (RF127, RF159, RF160)

    private bool CanEnhanceVoice() => !IsBusy && HasAudio && VoiceAvailable;

    [RelayCommand(CanExecute = nameof(CanEnhanceVoice))]
    private Task IsolateVoiceAsync() => ProcessVoiceAsync(VoiceProcessingMode.Isolate);

    [RelayCommand(CanExecute = nameof(CanEnhanceVoice))]
    private Task DenoiseAsync() => ProcessVoiceAsync(VoiceProcessingMode.Denoise);

    private async Task ProcessVoiceAsync(VoiceProcessingMode mode)
    {
        var sources = AudioClips();
        if (sources.Count == 0 || Timeline.Project is not { } project) return;
        var strength = DenoiseStrength / 100;
        var mute = MuteOriginal;
        await RunAsync(mode == VoiceProcessingMode.Isolate ? "Separando a voz dos demais sons…" : "Reduzindo o ruído…", async (progress, ct) =>
        {
            var folder = GeneratedFolder();
            var results = new List<(Clip Source, VoiceProcessingResult Result)>();
            for (var i = 0; i < sources.Count; i++)
                results.Add((sources[i], await _voice.ProcessAsync(project, sources[i], Timeline.MediaPaths, mode, strength, folder,
                    Part(progress, i, sources.Count), ct)));
            var files = results.SelectMany(r => r.Result.ResidualPath is { } res ? new[] { r.Result.VoicePath, res } : [r.Result.VoicePath]).ToList();
            var imported = await _import.ImportAsync(files, "IA", null, ct);
            var byPath = imported.Imported.ToDictionary(a => Path.GetFullPath(a.OriginalPath), a => a.Id, StringComparer.OrdinalIgnoreCase);
            if (files.Any(f => !byPath.ContainsKey(Path.GetFullPath(f))))
            {
                Status = "Os arquivos foram gerados, mas não puderam ser importados: " +
                         string.Join("; ", imported.Failed.Select(f => f.Reason));
                return;
            }
            var items = results.Select(r => new GeneratedAudio(r.Source.Id,
                (r.Result.ResidualPath is { } res ? new[] { r.Result.VoicePath, res } : [r.Result.VoicePath])
                    .Select(f => byPath[Path.GetFullPath(f)]).ToList())).ToList();
            string[] names = mode == VoiceProcessingMode.Isolate ? ["Voz (IA)", "Ambiente (IA)"] : ["Sem ruído (IA)"];
            var done = Timeline.Execute(new PlaceGeneratedAudioCommand(Timeline.SequenceId, items, names, mute,
                mode == VoiceProcessingMode.Isolate ? "Isolar voz (IA)" : "Reduzir ruído (IA)"));
            Status = !done ? "Não foi possível inserir o áudio processado."
                : mode == VoiceProcessingMode.Isolate
                    ? "Voz e ambiente em trilhas separadas" + (mute ? "; o áudio original foi silenciado." : ".")
                    : "Áudio sem ruído numa trilha nova" + (mute ? "; o original foi silenciado." : ".");
        });
    }

    /// <summary>Pasta dos arquivos gerados: ao lado do projeto salvo ou em Documentos.</summary>
    private string GeneratedFolder()
    {
        var baseDir = _projects.Current?.FilePath is { } file ? Path.GetDirectoryName(file)! :
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments, Environment.SpecialFolderOption.DoNotVerify), "Meu Editor de Vídeo");
        return Path.Combine(baseDir, "Mídias geradas (IA)");
    }

    // ---------------------------------------------------------------- silêncio (RF165)

    private bool CanVad() => !IsBusy && HasAudio && VadAvailable;

    /// <summary>Remove os trechos sem fala (detectada por IA), fechando os espaços com os clipes vinculados.</summary>
    [RelayCommand(CanExecute = nameof(CanVad))]
    private async Task RemoveSilenceAsync()
    {
        if (AudioClip() is not { } cur || Timeline.Project is not { } project) return;
        var min = MediaTime.FromSecondsApprox(SilenceMinSeconds);
        await RunAsync("Detectando a fala…", async (progress, ct) =>
        {
            var speech = await _vad.DetectSpeechAsync(project, cur.Clip, Timeline.MediaPaths, 0.5, progress, ct);
            var gaps = SilenceGaps(cur.Clip, speech, min);
            if (gaps.Count == 0)
            {
                Status = speech.Count == 0 ? "Nenhuma fala detectada no clipe; nada foi removido." : "Nenhum silêncio longo entre as falas.";
                return;
            }
            var total = gaps.Sum(g => g.Duration.TotalSeconds);
            Status = Timeline.Execute(new RemoveTimeRangesCommand(Timeline.SequenceId, cur.Clip.Id, gaps,
                    $"Remover {gaps.Count} {(gaps.Count == 1 ? "silêncio" : "silêncios")} (IA)"))
                ? $"{gaps.Count} {Localization.Translator.T(gaps.Count == 1 ? "trecho sem fala removido" : "trechos sem fala removidos")} ({total.ToString("0.0", Pt)} s)."
                : "Não foi possível remover os silêncios.";
        });
    }

    /// <summary>Intervalos sem fala dentro do clipe com pelo menos <paramref name="min"/> de duração.</summary>
    public static IReadOnlyList<TimeRange> SilenceGaps(Clip clip, IReadOnlyList<TimeRange> speech, MediaTime min)
    {
        var gaps = new List<TimeRange>();
        if (speech.Count == 0) return gaps;
        var cursor = clip.Start;
        foreach (var s in speech.OrderBy(s => s.Start.Ticks))
        {
            if (s.Start - cursor >= min) gaps.Add(new TimeRange(cursor, s.Start));
            if (s.End > cursor) cursor = s.End;
        }
        if (clip.End - cursor >= min) gaps.Add(new TimeRange(cursor, clip.End));
        return gaps;
    }

    // ---------------------------------------------------------------- cenas (RF161)

    private bool CanDetectScenes() => !IsBusy && IsVideo;

    [RelayCommand(CanExecute = nameof(CanDetectScenes))]
    private async Task DetectScenesAsync()
    {
        if (VisualClip() is not { } cur || Timeline.Project is not { } project) return;
        var sensitivity = SceneSensitivity / 100;
        var split = SplitAtScenes;
        await RunAsync("Procurando mudanças de cena…", async (progress, ct) =>
        {
            var result = await _scenes.DetectAsync(project, cur.Clip, Timeline.MediaPaths, sensitivity, progress, ct);
            if (result.Cuts.Count == 0)
            {
                Status = "Nenhuma mudança de cena encontrada.";
                return;
            }
            var seq = Timeline.Sequence;
            var existing = seq?.Markers.Count(m => m.Name.StartsWith("Cena", StringComparison.Ordinal)) ?? 0;
            var commands = new List<IEditCommand>();
            for (var i = 0; i < result.Cuts.Count; i++)
                commands.Add(new AddMarkerCommand(Timeline.SequenceId, result.Cuts[i], $"Cena {existing + i + 2}"));
            if (split)
            {
                // Do fim para o começo: a parte esquerda mantém o Id do clipe a cada divisão.
                foreach (var cut in result.Cuts.OrderByDescending(c => c.Ticks))
                    commands.Add(new SplitClipsCommand(Timeline.SequenceId, cut, [cur.Clip.Id]));
            }
            var n = result.Cuts.Count;
            Timeline.Execute(new CompositeCommand(split ? $"Dividir nas cenas ({n})" : $"Marcar cenas ({n})", commands));
            Status = $"{n} {Localization.Translator.T(n == 1 ? "mudança de cena marcada" : "mudanças de cena marcadas")}" +
                     (split ? Localization.Translator.T(" e clipe dividido") : "") + (result.UsedModel ? " (TransNetV2)." : Localization.Translator.T(" (comparação de cores)."));
        });
    }

    // ---------------------------------------------------------------- melhoria de imagem (RF164)

    private bool CanEnhanceImage() => !IsBusy && IsImage && EnhancerAvailable;

    /// <summary>Amplia a foto 2× com IA e troca a mídia do clipe pela versão melhorada (desfazer volta à original).</summary>
    [RelayCommand(CanExecute = nameof(CanEnhanceImage))]
    private async Task EnhanceImageAsync()
    {
        if (VisualClip() is not { } cur || Timeline.Project is not { } project || cur.Clip.MediaAssetId is not { } id
            || project.FindMedia(id) is not { } asset || !Timeline.MediaPaths.TryGetValue(id, out var path)) return;
        await RunAsync("Melhorando a imagem…", async (progress, ct) =>
        {
            var folder = GeneratedFolder();
            Directory.CreateDirectory(folder);
            var output = UniquePath(Path.Combine(folder, Path.GetFileNameWithoutExtension(asset.Name) + " (melhorada).png"));
            await _enhancer.EnhanceImageAsync(path, output, progress, ct);
            var imported = await _import.ImportAsync([output], "IA", null, ct);
            if (imported.Imported.Count == 0)
            {
                Status = "A imagem foi gerada, mas não pôde ser importada.";
                return;
            }
            var newId = imported.Imported[0].Id;
            Timeline.Execute(new UpdateClipCommand(Timeline.SequenceId, cur.Clip.Id, c => c with { MediaAssetId = newId }, "Melhorar imagem (IA)"));
            Status = $"Imagem ampliada para {imported.Imported[0].Width}×{imported.Imported[0].Height}.";
        });
    }

    // ---------------------------------------------------------------- ampliação de vídeo 4×

    private bool CanInstallUpscaleModel() => !IsBusy && UpscaleNeedsInstall;

    /// <summary>Baixa e instala o modelo escolhido a partir do catálogo oficial (origem fixa, SHA-256 conferido), depois de o usuário confirmar.</summary>
    [RelayCommand(CanExecute = nameof(CanInstallUpscaleModel))]
    private async Task InstallUpscaleModelAsync()
    {
        if (SelectedUpscale is not { } choice) return;
        await InstallCatalogModelAsync(choice.Value);
    }

    private const string EnhancerModelId = "swin2sr-x2";

    private const string VoiceModelId = "gtcrn-voz";

    private bool CanInstallVoiceModel() => !IsBusy && VoiceNeedsInstall;

    /// <summary>Instala o modelo de melhoria de voz (isolar voz, reduzir ruído e a redução por IA dos cenários) sem sair desta tela.</summary>
    [RelayCommand(CanExecute = nameof(CanInstallVoiceModel))]
    private Task InstallVoiceModelAsync() => InstallCatalogModelAsync(VoiceModelId);

    private bool CanInstallEnhancerModel() => !IsBusy && EnhancerNeedsInstall;

    /// <summary>Instala o modelo de melhoria de imagem (ampliação 2×) sem sair desta tela.</summary>
    [RelayCommand(CanExecute = nameof(CanInstallEnhancerModel))]
    private Task InstallEnhancerModelAsync() => InstallCatalogModelAsync(EnhancerModelId);

    private async Task InstallCatalogModelAsync(string modelId)
    {
        if (_installer.Catalog.Find(modelId) is not { } entry) return;
        var plan = _installer.Plan([entry.Id]);
        var bytes = _installer.DownloadBytes(plan);
        if (!_dialogs.Confirm("Instalar modelo de IA", $"Baixar e instalar \"{Translator.T(entry.Name)}\"?\n\n"
            + $"Serão baixados {ModelItemViewModel.FormatBytes(bytes)} de huggingface.co, em endereço fixo e com a assinatura SHA-256 conferida. "
            + "Nenhum dado seu é enviado: o vídeo continua somente neste computador.")) return;
        await RunAsync("Instalando o modelo…", async (progress, ct) =>
        {
            var report = new Progress<ModelInstallProgress>(p => ((IProgress<double>)progress).Report(p.TotalBytes > 0 ? p.Bytes / (double)p.TotalBytes : 0));
            await _installer.InstallAsync(plan, report, ct);
            _models.Refresh();
            Refresh();
            Status = $"Modelo instalado: {Translator.T(entry.Name)}.";
        });
    }

    private bool CanUpscaleVideo() => !IsBusy && IsVideo && UpscaleAvailable && SelectedUpscale is not null
        && _upscaleOptions.FirstOrDefault(o => o.Id == SelectedUpscale.Value) is { Installed: true };

    /// <summary>Amplia o trecho do clipe com IA, gera um novo vídeo na biblioteca e o coloca no lugar do original (desfazer volta ao original).</summary>
    [RelayCommand(CanExecute = nameof(CanUpscaleVideo))]
    private async Task UpscaleVideoAsync()
    {
        if (UpscaleTarget() is not { } t || SelectedUpscale is not { } choice || VisualClip() is not { } cur) return;
        var (width, height) = _upscale.OutputSize(t.Asset.Width, t.Asset.Height, UpscaleFit4K);
        var option = _upscaleOptions.FirstOrDefault(o => o.Id == choice.Value);
        if (!_dialogs.Confirm("Ampliar vídeo", $"Ampliar {t.Asset.Width}×{t.Asset.Height} para {width}×{height} com {Translator.T(option?.Name ?? "")}?\n\n"
            + (option is { EstimateSeconds: > 0 } ? Translator.F("Tempo estimado: {0}. ", FormatDuration(option.EstimateSeconds)) : "")
            + "O trabalho roda neste computador, quadro a quadro, e o editor fica ocupado até terminar (você pode cancelar).")) return;
        await RunAsync("Ampliando o vídeo…", async (progress, ct) =>
        {
            var folder = GeneratedFolder();
            Directory.CreateDirectory(folder);
            var output = UniquePath(Path.Combine(folder, Path.GetFileNameWithoutExtension(t.Asset.Name) + $" (ampliado {width}x{height}).mp4"));
            await _upscale.UpscaleAsync(new UpscaleJob(t.Path, output, choice.Value, t.Asset.Width, t.Asset.Height,
                t.Asset.FrameRate?.Value ?? 30, t.Start, t.Seconds, UpscaleFit4K), progress, ct);
            var imported = await _import.ImportAsync([output], "IA", null, ct);
            if (imported.Imported.Count == 0)
            {
                Status = "O vídeo foi gerado, mas não pôde ser importado.";
                return;
            }
            var newId = imported.Imported[0].Id;
            Timeline.Execute(new UpdateClipCommand(Timeline.SequenceId, cur.Clip.Id,
                c => c with { MediaAssetId = newId, SourceIn = MediaTime.Zero }, "Ampliar vídeo (IA)"));
            Status = $"Vídeo ampliado para {imported.Imported[0].Width}×{imported.Imported[0].Height}.";
        });
    }

    private static string UniquePath(string path)
    {
        if (!File.Exists(path)) return path;
        var dir = Path.GetDirectoryName(path)!;
        var name = Path.GetFileNameWithoutExtension(path);
        var ext = Path.GetExtension(path);
        for (var i = 2; ; i++)
        {
            var candidate = Path.Combine(dir, $"{name} ({i}){ext}");
            if (!File.Exists(candidate)) return candidate;
        }
    }

    // ---------------------------------------------------------------- reenquadrar

    private bool CanReframe() => !IsBusy && Timeline.Project is not null;

    /// <summary>
    /// Projeto › Reenquadrar automaticamente: muda o formato do projeto e reposiciona os clipes de vídeo e imagem para
    /// cobrir o novo quadro, acompanhando a pessoa quando há modelo de segmentação. Uma única etapa de desfazer.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReframe))]
    private async Task ReframeProjectAsync()
    {
        if (Timeline.Project is not { } project || Timeline.Sequence is not { } seq) return;
        var settings = project.Settings;
        if (_dialogs.AskReframe($"{settings.Width}×{settings.Height}", _reframe.IsAvailable) is not { } choice) return;
        var (aw, ah) = (choice.AspectWidth, choice.AspectHeight);
        var follow = choice.FollowHead;
        var (width, height) = Reframe.Size(settings, aw, ah);

        var targets = seq.Tracks
            .Where(t => t.Kind is TrackKind.Video or TrackKind.Image)
            .SelectMany(t => t.Clips)
            .Where(c => c.MediaAssetId is { } id && project.FindMedia(id) is { HasVideo: true, Width: > 0, Height: > 0 })
            .ToList();

        // Mesmo formato, sem acompanhar e com os clipes já cobrindo o quadro centralizados: nada mudaria. Avisa em vez
        // de parecer que o comando não funcionou (e de criar uma etapa vazia no desfazer).
        if (width == settings.Width && height == settings.Height && follow is null && targets.All(c =>
            {
                var asset = project.FindMedia(c.MediaAssetId!.Value)!;
                var r = Reframe.Apply(c, asset.Width, asset.Height, width, height);
                return r.Transform == c.Transform && r.Keyframes.Count == c.Keyframes.Count;
            }))
        {
            _dialogs.ShowInfo("Reenquadrar automaticamente",
                $"O projeto já está no formato {aw}:{ah} ({width}×{height}) e os vídeos já cobrem o quadro, centralizados. Não há nada para mudar.\n\n" +
                "Para cortar as bordas do vídeo, use Recorte na aba Vídeo. Para outro formato, escolha 9:16, 1:1 ou 4:5.");
            return;
        }

        await RunAsync("Reenquadrando…", async (progress, ct) =>
        {
            var commands = new List<IEditCommand> { new ChangeProjectSettingsCommand(settings with { Width = width, Height = height }) };
            for (var i = 0; i < targets.Count; i++)
            {
                var clip = targets[i];
                var asset = project.FindMedia(clip.MediaAssetId!.Value)!;
                IReadOnlyList<FocusSample>? samples = null;
                if (follow is { } head && _reframe.IsAvailable && asset.Kind is MediaKind.Video or MediaKind.ImageSequence)
                {
                    var n = i;
                    var inner = new Progress<double>(p => ((IProgress<double>)progress).Report((n + p) / targets.Count));
                    samples = await _reframe.AnalyzeAsync(project, clip, Timeline.MediaPaths, head, inner, ct);
                }
                commands.Add(new UpdateClipCommand(Timeline.SequenceId, clip.Id,
                    c => Reframe.Apply(c, asset.Width, asset.Height, width, height, samples), "Reenquadrar clipe"));
                ((IProgress<double>)progress).Report((i + 1.0) / targets.Count);
            }
            Timeline.Execute(new CompositeCommand($"Reenquadrar para {aw}:{ah}", commands));
            Status = $"Projeto reenquadrado para {width}×{height} ({targets.Count} {(targets.Count == 1 ? "clipe" : "clipes")}).";
        });
    }

    // ---------------------------------------------------------------- texto para fala, análise de mídia, combinar cor

    private bool CanUseProject() => !IsBusy && Timeline.Project is not null;

    /// <summary>Ferramentas › Texto para fala: gera a narração com as vozes do Windows e a insere no cursor.</summary>
    [RelayCommand(CanExecute = nameof(CanUseProject))]
    private async Task TextToSpeechAsync()
    {
        if (Timeline.Project is null) return;
        if (!_tts.IsAvailable)
        {
            _dialogs.ShowInfo("Texto para fala", _tts.UnavailableReason);
            return;
        }
        IReadOnlyList<string> voices;
        try { voices = _tts.Voices(); }
        catch (InvalidOperationException ex)
        {
            _dialogs.ShowInfo("Texto para fala", ex.Message);
            return;
        }
        if (_dialogs.AskTextToSpeech(voices) is not { } request) return;
        var (text, voice, rate, at) = (request.Text, request.Voice, request.Rate, Timeline.Playhead);
        await RunAsync("Gerando a narração…", async (progress, ct) =>
        {
            var folder = GeneratedFolder();
            var words = string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(5));
            var safe = string.Concat(words.Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '_' : ch));
            var output = UniquePath(Path.Combine(folder, $"Narração - {safe}.wav"));
            await _tts.SynthesizeAsync(text, voice, rate, output, ct);
            ((IProgress<double>)progress).Report(0.7);
            var imported = await _import.ImportAsync([output], "Narração", null, ct);
            if (imported.Imported.Count == 0)
            {
                Status = "A narração foi gerada, mas não pôde ser importada: " + string.Join("; ", imported.Failed.Select(f => f.Reason));
                return;
            }
            Status = Timeline.Execute(new AddNarrationCommand(Timeline.SequenceId, imported.Imported[0].Id, at))
                ? $"Narração inserida ({imported.Imported[0].Duration.TotalSeconds.ToString("0.0", CultureInfo.GetCultureInfo("pt-BR"))} s)."
                : "Não foi possível inserir a narração na linha do tempo.";
        });
    }

    /// <summary>Ferramentas › Analisar mídia: etiquetas (formato, fala, cenas, pessoas) em todas as mídias da biblioteca.</summary>
    [RelayCommand(CanExecute = nameof(CanUseProject))]
    private async Task AnalyzeMediaAsync()
    {
        if (Timeline.Project is not { } project) return;
        var assets = project.Media.Where(m => Timeline.MediaPaths.ContainsKey(m.Id)).ToList();
        if (assets.Count == 0)
        {
            _dialogs.ShowInfo("Analisar mídia", "Não há mídias disponíveis na biblioteca para analisar.");
            return;
        }
        await RunAsync("Analisando as mídias…", async (progress, ct) =>
        {
            var tags = new Dictionary<Guid, System.Collections.Immutable.ImmutableList<string>>();
            for (var i = 0; i < assets.Count; i++)
            {
                var n = i;
                var inner = new Progress<double>(p => ((IProgress<double>)progress).Report((n + p) / assets.Count));
                try { tags[assets[i].Id] = await _analysis.AnalyzeAsync(project, assets[i], Timeline.MediaPaths, inner, ct); }
                catch (Exception ex) when (ex is InvalidOperationException or IOException)
                {
                    _logger.LogWarning(ex, "Falha ao analisar {Midia}", assets[i].Name);
                    tags[assets[i].Id] = [.. MediaTags.Basic(assets[i])];
                }
            }
            Timeline.Execute(new SetMediaTagsCommand(tags));
            Status = $"{assets.Count} {(assets.Count == 1 ? "mídia analisada" : "mídias analisadas")}. Pesquise na biblioteca por etiquetas como \"fala\", \"pessoa\" ou \"vertical\".";
        });
    }

    private bool CanMatchColor() => !IsBusy && IsVisualMedia;

    /// <summary>
    /// Combinar cor: iguala a cor do clipe selecionado à do clipe anterior da mesma trilha (ou, sem ele, ao primeiro clipe de
    /// vídeo do projeto). Cria ou atualiza o efeito "Combinar cor", ajustável na aba Cor.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanMatchColor))]
    private async Task MatchColorAsync()
    {
        if (VisualClip() is not { } cur || Timeline.Project is not { } project || Timeline.Sequence is not { } seq) return;
        var reference = cur.Track.Clips.Where(c => c.End <= cur.Clip.Start && c.MediaAssetId is not null).MaxBy(c => c.End)
            ?? seq.Tracks.Where(t => t.IsVisual).SelectMany(t => t.Clips)
                .FirstOrDefault(c => c.Id != cur.Clip.Id && c.MediaAssetId is { } id && project.FindMedia(id) is { HasVideo: true });
        if (reference is null)
        {
            _dialogs.ShowInfo("Combinar cor", "Não há outro clipe de vídeo ou imagem para usar como referência.");
            return;
        }
        await RunAsync("Combinando a cor…", async (progress, ct) =>
        {
            var match = await _analysis.MatchColorAsync(project, cur.Clip, reference, Timeline.MediaPaths, ct);
            Timeline.Execute(new UpdateClipCommand(Timeline.SequenceId, cur.Clip.Id, c =>
            {
                var existing = c.Effects.FirstOrDefault(e => e.Type == EffectCatalog.ColorMatch);
                var effect = existing ?? EffectCatalog.Create(EffectCatalog.ColorMatch);
                string[] channels = ["r", "g", "b"];
                for (var i = 0; i < 3; i++)
                    effect = EffectCatalog.WithValue(EffectCatalog.WithValue(effect, channels[i] + ".gain", match[i].Gain), channels[i] + ".offset", match[i].Offset);
                return c with { Effects = existing is null ? c.Effects.Insert(0, effect) : c.Effects.Replace(existing, effect) };
            }, "Combinar cor"));
            Status = "Cor combinada com o clipe anterior. Ajuste a intensidade em Vídeo › Cor › Combinar cor.";
        });
    }

    private bool CanAutoColor() => !IsBusy && IsVisualMedia;

    /// <summary>
    /// Corrigir cor automaticamente: analisa alguns quadros do clipe (exposição, contraste, dominante de cor e saturação) e
    /// acrescenta um efeito "Ajustes de cor" com os valores calculados, editável na aba Cor. Local, sem modelo de IA.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanAutoColor))]
    private async Task AutoColorAsync()
    {
        if (VisualClip() is not { } cur || Timeline.Project is not { } project) return;
        await RunAsync("Analisando a cor…", async (progress, ct) =>
        {
            var effect = await _analysis.AutoColorAsync(project, cur.Clip, Timeline.MediaPaths, ct);
            if (EffectCatalog.IsNeutral(effect))
            {
                Status = "A cor deste clipe já está equilibrada; nada foi alterado.";
                return;
            }
            Timeline.Execute(new UpdateClipCommand(Timeline.SequenceId, cur.Clip.Id,
                c => c with { Effects = c.Effects.Insert(0, effect) }, "Corrigir cor automaticamente"));
            Status = "Cor corrigida. Ajuste cada valor em Cor › Ajustes de cor, ou desfaça com Ctrl+Z.";
        });
    }

    /// <summary>Paletas de cor de um clique: as predefinições da aba Cor, aplicadas aqui sobre a correção automática.</summary>
    public IReadOnlyList<ColorPreset> ColorPalettes => ColorPresets.All;

    private bool CanApplyColorPalette() => !IsBusy && IsVisualMedia;

    /// <summary>Acrescenta à pilha do clipe os efeitos da paleta (uma edição no histórico); se ela já está aplicada, avisa e não repete.</summary>
    [RelayCommand(CanExecute = nameof(CanApplyColorPalette))]
    private void ApplyColorPalette(string id)
    {
        if (VisualClip() is not { } cur || ColorPresets.All.FirstOrDefault(p => p.Id == id) is not { } palette) return;
        if (ColorPresets.FindApplied(cur.Clip, palette) is not null)
        {
            Status = $"A paleta \"{Translator.T(palette.Name)}\" já está aplicada a este clipe.";
            return;
        }
        var effects = palette.Build();
        Timeline.Execute(new UpdateClipCommand(Timeline.SequenceId, cur.Clip.Id,
            c => c with { Effects = c.Effects.AddRange(effects) }, $"Paleta de cor: {palette.Name}"));
        Status = $"Paleta \"{Translator.T(palette.Name)}\" aplicada. Ajuste em Cor ou desfaça com Ctrl+Z.";
    }

    // ---------------------------------------------------------------- execução em segundo plano

    private async Task RunAsync(string text, Func<IProgress<double>, CancellationToken, Task> work)
    {
        _work?.Cancel();
        _work = new CancellationTokenSource();
        var token = _work.Token;
        IsBusy = true;
        BusyText = text;
        Status = "";
        Progress = 0;
        var progress = new Progress<double>(p => Progress = Math.Round(Math.Clamp(p, 0, 1) * 100));
        try
        {
            await work(progress, token);
        }
        catch (OperationCanceledException)
        {
            Status = "Cancelado.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException or InvalidDataException
                                       or Microsoft.ML.OnnxRuntime.OnnxRuntimeException or DllNotFoundException or OpenCvSharp.OpenCVException
                                       or TypeInitializationException)
        {
            _logger.LogWarning(ex, "Falha no recurso de IA");
            _dialogs.ShowInfo("Inteligência artificial", $"Não foi possível concluir: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
            BusyText = "";
        }
    }

    [RelayCommand(CanExecute = nameof(IsBusy))]
    private void Cancel() => _work?.Cancel();

    public void Dispose()
    {
        _work?.Cancel();
        _models.Changed -= OnModelsChanged;
        Timeline.Invalidated -= OnTimelineInvalidated;
    }
}
