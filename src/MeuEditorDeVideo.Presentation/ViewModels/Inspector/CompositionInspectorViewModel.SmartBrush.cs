// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.AIEngine.Models;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.TimelineEngine;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Media;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.Presentation.ViewModels.Inspector;

/// <summary>Ponto do pincel inteligente em pixels do projeto (relativos ao centro) e se inclui ou exclui.</summary>
public readonly record struct SmartBrushDot(PointD Point, bool Positive);

/// <summary>
/// Pincel inteligente (aba Composição › Máscaras): o usuário passa o pincel sobre um objeto no monitor, o SAM 2 devolve o
/// contorno na hora e, ao aceitar, ele vira uma máscara livre editável. O quadro é preparado uma vez; cada pincelada só roda o
/// decodificador. Tudo local; sem o modelo, a própria tela oferece instalá-lo.
/// </summary>
public sealed partial class CompositionInspectorViewModel
{
    private const string SmartModelId = "sam2-tiny";
    private const int MaxSmartPrompts = 60;
    private ISmartMaskSession? _smartSession;
    private readonly List<SmartPrompt> _smartPrompts = [];
    private SmartMaskOutline? _smartOutline;
    private Guid _smartClipId;
    private CancellationTokenSource? _smartOpen;
    private bool _smartRunning, _smartDirty;

    /// <summary>O modelo de seleção inteligente está instalado.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartSmartBrushCommand))]
    public partial bool SmartBrushAvailable { get; set; }

    /// <summary>O modelo não está instalado e consta do catálogo: a tela mostra o botão de instalar.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InstallSmartModelCommand))]
    public partial bool SmartBrushNeedsInstall { get; set; }

    [ObservableProperty] public partial string SmartBrushInstallText { get; set; } = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InstallSmartModelCommand), nameof(StartSmartBrushCommand))]
    public partial bool IsInstallingSmartModel { get; set; }

    [ObservableProperty] public partial double SmartInstallProgress { get; set; }

    /// <summary>O pincel está ligado: o monitor recebe as pinceladas.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartSmartBrushCommand), nameof(AcceptSmartBrushCommand), nameof(CancelSmartBrushCommand), nameof(UndoSmartPointCommand), nameof(SmartTrackCommand),
        nameof(ObjectAutoColorCommand), nameof(ObjectToLayerCommand), nameof(RemoveObjectCommand), nameof(ContinueAtCutCommand))]
    public partial bool SmartBrushActive { get; set; }

    /// <summary>Preparando o quadro (codificador do modelo).</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AcceptSmartBrushCommand), nameof(UndoSmartPointCommand))]
    public partial bool SmartBrushBusy { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AcceptSmartBrushCommand))]
    public partial bool SmartBrushHasMask { get; set; }

    [ObservableProperty] public partial string SmartBrushStatus { get; set; } = "";

    /// <summary>A seleção atual pode virar máscara (há clipe com imagem na posição do cursor).</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartSmartBrushCommand))]
    public partial bool CanSmartBrush { get; set; }

    /// <summary>Contorno candidato, em pixels do projeto (relativos ao centro).</summary>
    public IReadOnlyList<PointD> SmartBrushOutline { get; private set; } = [];

    /// <summary>Pontos já marcados, em pixels do projeto.</summary>
    public IReadOnlyList<SmartBrushDot> SmartBrushDots { get; private set; } = [];

    private void RefreshSmartModel()
    {
        SmartBrushAvailable = _smart.IsAvailable;
        UpdateSmartTrackVisible();
        var entry = SmartBrushAvailable ? null : _installer.Catalog.Find(SmartModelId);
        SmartBrushNeedsInstall = entry is not null;
        SmartBrushInstallText = entry is null ? "" : $"Instalar o modelo de seleção inteligente ({ModelItemViewModel.FormatBytes(entry.TotalBytes)})";
    }

    private bool CanStartSmartBrush() => SmartBrushAvailable && CanSmartBrush && !SmartBrushActive && !IsInstallingSmartModel;

    /// <summary>Liga o pincel: prepara o quadro do cursor e passa a receber pinceladas no monitor.</summary>
    [RelayCommand(CanExecute = nameof(CanStartSmartBrush))]
    private async Task StartSmartBrushAsync()
    {
        if (Current() is not { } cur || AssetOf(cur.Clip) is not { } asset) return;
        if (_projects.Current?.Media.AvailablePaths.TryGetValue(asset.Id, out var path) != true || path is null)
        {
            _dialogs.ShowInfo("Mídia indisponível", "O arquivo deste clipe não foi encontrado. Reconecte a mídia e tente de novo.");
            return;
        }
        var time = SourceTime(cur.Clip);
        _smartClipId = cur.Clip.Id;
        _smartPrompts.Clear();
        _smartOutline = null;
        SmartBrushActive = true;
        SmartBrushBusy = true;
        SmartBrushHasMask = false;
        SmartBrushStatus = Translator.T("Preparando o quadro…");
        SetSmartOverlay();
        _smartOpen?.Cancel();
        var cts = _smartOpen = new CancellationTokenSource();
        try
        {
            var session = await Task.Run(async () =>
            {
                using var source = _frames.Create(false);
                var frame = source.GetFrame(asset, path, time, 1024, 1024)
                    ?? throw new InvalidOperationException("Não foi possível ler o quadro do clipe.");
                return await _smart.OpenAsync(frame, cts.Token);
            }, cts.Token);
            if (cts.IsCancellationRequested || !SmartBrushActive)
            {
                session.Dispose();
                return;
            }
            _smartSession = session;
            SmartBrushBusy = false;
            SmartBrushStatus = Translator.T("Passe o pincel sobre o objeto. Clique inclui; Alt+clique ou botão direito exclui.");
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or Microsoft.ML.OnnxRuntime.OnnxRuntimeException
                                       or DllNotFoundException or TypeInitializationException or OpenCvSharp.OpenCVException)
        {
            _logger.LogWarning(ex, "Falha ao preparar o pincel inteligente");
            EndSmartBrush();
            _dialogs.ShowInfo("Pincel inteligente", $"Não foi possível preparar o quadro: {ex.Message}");
        }
    }

    /// <summary>Uma pincelada do monitor (pixels do projeto relativos ao centro): inclui ou exclui a região sob o ponto.</summary>
    public void AddSmartPrompt(PointD projectPoint, bool positive)
    {
        if (!SmartBrushActive || SmartBrushBusy || _smartSession is null || Current() is not { } cur || cur.Clip.Id != _smartClipId
            || Geometry(cur.Track, cur.Clip) is not { } g) return;
        var (u, v) = CompositionMath.FromProject(g.Transform, projectPoint.X, projectPoint.Y, g.ImageWidth, g.ImageHeight, g.Fit);
        AddSmartPromptUv(u, v, positive);
    }

    /// <summary>Uma pincelada em coordenadas da imagem do clipe (0…1).</summary>
    private void AddSmartPromptUv(double u, double v, bool positive)
    {
        if (!SmartBrushActive || SmartBrushBusy || _smartSession is null) return;
        if (u < 0 || u > 1 || v < 0 || v > 1) return;
        _smartPrompts.Add(new SmartPrompt(u, v, positive));
        if (_smartPrompts.Count > MaxSmartPrompts) _smartPrompts.RemoveAt(0);
        SmartBrushStatus = Translator.T("Continue pincelando para incluir ou excluir partes; depois clique em Aceitar.");
        SetSmartOverlay();
        _ = SegmentAsync();
    }

    /// <summary>Roda o decodificador com os pontos atuais; se chegarem pinceladas durante a conta, refaz uma vez só com as mais novas.</summary>
    private async Task SegmentAsync()
    {
        if (_smartRunning)
        {
            _smartDirty = true;
            return;
        }
        _smartRunning = true;
        try
        {
            do
            {
                _smartDirty = false;
                var session = _smartSession;
                var prompts = _smartPrompts.ToList();
                if (session is null) break;
                var outline = await Task.Run(() => session.Segment(prompts));
                if (!SmartBrushActive || session != _smartSession) break;
                _smartOutline = outline;
                SmartBrushHasMask = outline is not null;
                if (outline is null) SmartBrushStatus = Translator.T("Nenhum objeto encontrado nesse ponto. Tente outro lugar do objeto.");
                SetSmartOverlay();
            }
            while (_smartDirty);
        }
        catch (Exception ex) when (ex is Microsoft.ML.OnnxRuntime.OnnxRuntimeException or InvalidOperationException or OpenCvSharp.OpenCVException)
        {
            _logger.LogWarning(ex, "Falha no pincel inteligente");
            SmartBrushStatus = Translator.T("Não foi possível calcular a seleção.");
        }
        finally
        {
            _smartRunning = false;
        }
    }

    private bool CanAcceptSmartBrush() => SmartBrushActive && !SmartBrushBusy && SmartBrushHasMask;

    /// <summary>Aceita o contorno: vira uma máscara livre editável (alças no monitor, suavização, inversão, forma-chave).</summary>
    [RelayCommand(CanExecute = nameof(CanAcceptSmartBrush))]
    private void AcceptSmartBrush()
    {
        if (_smartOutline is not { } outline) return;
        var id = Guid.NewGuid();
        var points = outline.Points.ToImmutableList();
        UpdateClip(c =>
        {
            c = CompositionOps.AddMask(c, MaskKind.Path, id);
            var n = c.Masks.Count;
            return CompositionOps.UpdateMask(c, id, m => m with { Name = $"Objeto {n}", Points = points, Smooth = false, Feather = 0.004 });
        }, "Adicionar máscara (pincel inteligente)");
        EndSmartBrush();
        SelectedMask = Masks.FirstOrDefault(m => m.Id == id);
        _overlayTarget = OverlayTarget.Mask;
    }

    private bool CanChangeSmartBrush() => SmartBrushActive && !SmartBrushBusy;

    /// <summary>Desfaz o último ponto marcado.</summary>
    [RelayCommand(CanExecute = nameof(CanChangeSmartBrush))]
    private void UndoSmartPoint()
    {
        if (_smartPrompts.Count == 0) return;
        _smartPrompts.RemoveAt(_smartPrompts.Count - 1);
        if (_smartPrompts.Count == 0)
        {
            _smartOutline = null;
            SmartBrushHasMask = false;
            SmartBrushStatus = Translator.T("Passe o pincel sobre o objeto. Clique inclui; Alt+clique ou botão direito exclui.");
            SetSmartOverlay();
            return;
        }
        SetSmartOverlay();
        _ = SegmentAsync();
    }

    /// <summary>Desliga o pincel sem criar máscara.</summary>
    [RelayCommand(CanExecute = nameof(SmartBrushActive))]
    private void CancelSmartBrush() => EndSmartBrush();

    private void EndSmartBrush()
    {
        _smartOpen?.Cancel();
        _smartSession?.Dispose();
        _smartSession = null;
        _smartPrompts.Clear();
        _smartOutline = null;
        SmartBrushActive = false;
        SmartBrushBusy = false;
        SmartBrushHasMask = false;
        SmartBrushStatus = "";
        SetSmartOverlay();
    }

    /// <summary>Converte o contorno e os pontos para pixels do projeto e avisa a camada do monitor.</summary>
    private void SetSmartOverlay()
    {
        if (!SmartBrushActive || Current() is not { } cur || Geometry(cur.Track, cur.Clip) is not { } g)
        {
            SmartBrushOutline = [];
            SmartBrushDots = [];
        }
        else
        {
            PointD P(double u, double v)
            {
                var (x, y) = CompositionMath.ToProject(g.Transform, u, v, g.ImageWidth, g.ImageHeight, g.Fit);
                return new PointD(x, y);
            }
            SmartBrushOutline = _smartOutline is { } o ? [.. o.Points.Select(p => P(p.X, p.Y))] : [];
            SmartBrushDots = [.. _smartPrompts.Select(p => new SmartBrushDot(P(p.X, p.Y), p.Positive))];
        }
        OverlayChanged?.Invoke(this, EventArgs.Empty);
    }

    private bool CanInstallSmartModel() => SmartBrushNeedsInstall && !IsInstallingSmartModel && !SmartBrushActive;

    /// <summary>Baixa e instala o modelo do catálogo oficial (origem fixa, SHA-256 conferido), depois de o usuário confirmar.</summary>
    [RelayCommand(CanExecute = nameof(CanInstallSmartModel))]
    private async Task InstallSmartModelAsync()
    {
        if (_installer.Catalog.Find(SmartModelId) is not { } entry) return;
        var plan = _installer.Plan([entry.Id]);
        var bytes = _installer.DownloadBytes(plan);
        if (!_dialogs.Confirm("Instalar modelo de IA", $"Baixar e instalar \"{Translator.T(entry.Name)}\"?\n\n"
            + $"Serão baixados {ModelItemViewModel.FormatBytes(bytes)} de huggingface.co, em endereço fixo e com a assinatura SHA-256 conferida. "
            + "Nenhum dado seu é enviado: o vídeo continua somente neste computador.")) return;
        IsInstallingSmartModel = true;
        SmartInstallProgress = 0;
        try
        {
            var report = new Progress<ModelInstallProgress>(p => SmartInstallProgress = Math.Round(p.TotalBytes > 0 ? 100.0 * p.Bytes / p.TotalBytes : 0));
            await _installer.InstallAsync(plan, report, CancellationToken.None);
            _models.Refresh();
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException or InvalidDataException)
        {
            _logger.LogWarning(ex, "Falha ao instalar o modelo de seleção inteligente");
            _dialogs.ShowInfo("Instalar modelo de IA", $"Não foi possível instalar o modelo: {ex.Message}");
        }
        finally
        {
            IsInstallingSmartModel = false;
            RefreshSmartModel();
        }
    }

    // ---------------------------------------------------------------- acompanhar o objeto no vídeo

    /// <summary>Quantos quadros o modelo processa: o intervalo entre eles; os de entremeio vêm da interpolação das formas-chave.</summary>
    public IReadOnlyList<Option<int>> SmartTrackModes { get; } =
    [
        new(4, "Rápido (1 a cada 4 quadros)"),
        new(2, "Equilibrado (1 a cada 2 quadros)"),
        new(1, "Preciso (todos os quadros)"),
    ];

    public IReadOnlyList<Option<int>> SmartTrackDirections { get; } =
    [
        new(0, "Do cursor até o fim do clipe"),
        new(1, "Do cursor até o início do clipe"),
        new(2, "Clipe inteiro, a partir do cursor"),
    ];

    [ObservableProperty] public partial Option<int> SelectedSmartTrackMode { get; set; }

    [ObservableProperty] public partial Option<int> SelectedSmartTrackDirection { get; set; }

    /// <summary>A máscara selecionada é livre, o clipe é de vídeo e o modelo está instalado: a seção de acompanhamento aparece.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SmartTrackCommand))]
    public partial bool SmartTrackVisible { get; set; }

    /// <summary>Resumo do último acompanhamento ou do que o próximo vai processar.</summary>
    [ObservableProperty] public partial string SmartTrackStatus { get; set; } = "";

    partial void OnSelectedSmartTrackModeChanged(Option<int> value) => UpdateSmartTrackPlan();

    partial void OnSelectedSmartTrackDirectionChanged(Option<int> value) => UpdateSmartTrackPlan();

    private void InitSmartTrack()
    {
        SelectedSmartTrackMode = SmartTrackModes[1];
        SelectedSmartTrackDirection = SmartTrackDirections[0];
    }

    private void UpdateSmartTrackVisible() =>
        SmartTrackVisible = SmartBrushAvailable && IsVideo && HasSelectedMask && MaskIsPath;

    /// <summary>Plano do acompanhamento: quadros do clipe, quadro semente (o do cursor) e os quadros a processar em cada sentido.</summary>
    private (int Frames, int Seed, List<int> Forward, List<int> Backward)? PlanSmartTrack(Clip clip)
    {
        var rate = Timeline.FrameRate;
        var frames = (int)Math.Min(int.MaxValue, rate.TimeToFrame(clip.Duration));
        if (frames < 2) return null;
        var seed = (int)Math.Clamp(rate.TimeToFrame(Offset(clip)), 0, frames - 1);
        var stride = Math.Max(1, SelectedSmartTrackMode?.Value ?? 2);
        var direction = SelectedSmartTrackDirection?.Value ?? 0;
        var forward = new List<int>();
        var backward = new List<int>();
        if (direction is 0 or 2)
        {
            for (var i = seed + stride; i < frames; i += stride) forward.Add(i);
            if (seed < frames - 1 && (forward.Count == 0 || forward[^1] != frames - 1)) forward.Add(frames - 1);
        }
        if (direction is 1 or 2)
        {
            for (var i = seed - stride; i >= 0; i -= stride) backward.Add(i);
            if (seed > 0 && (backward.Count == 0 || backward[^1] != 0)) backward.Add(0);
        }
        return (frames, seed, forward, backward);
    }

    private void UpdateSmartTrackPlan()
    {
        if (!SmartTrackVisible || Current() is not { } cur || PlanSmartTrack(cur.Clip) is not { } plan) return;
        var n = plan.Forward.Count + plan.Backward.Count;
        SmartTrackStatus = n == 0
            ? Translator.T("O cursor está no último quadro: escolha outra direção ou mova o cursor.")
            : Translator.F("Vai processar {0} de {1} quadros, a partir do quadro do cursor. Tempo estimado: {2}.", n, plan.Frames, EstimateText(n))
              + (_smart.UsesGpu || n < 60 ? "" : " " + Translator.T("Na placa de vídeo é cerca de 10 vezes mais rápido (Configurações › Dispositivo da IA)."));
    }

    /// <summary>Segundos por quadro processado medidos no último acompanhamento; sem medida, o valor típico da CPU ou da placa de vídeo.</summary>
    private double? _smartSecondsPerFrame;

    private string EstimateText(int frames)
    {
        var seconds = frames * (_smartSecondsPerFrame ?? (_smart.UsesGpu ? 0.3 : 2.2));
        // Sem ponto final: algumas línguas abreviam a unidade com ponto ("Sek."), e a frase já termina com o seu.
        return (seconds < 90
            ? Translator.F("cerca de {0} s", Math.Max(5, (int)Math.Round(seconds / 5) * 5))
            : Translator.F("cerca de {0} min", (int)Math.Round(seconds / 60))).TrimEnd('.');
    }

    private int? _cutFrame;
    private IReadOnlyList<MaskPoint>? _cutShape;

    /// <summary>O último acompanhamento parou num corte de cena: o botão "Continuar no próximo plano" aparece.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ContinueAtCutCommand))]
    public partial bool SmartCanContinue { get; set; }

    private bool CanContinueAtCut() => SmartCanContinue && !IsBusy && !SmartBrushActive && SmartBrushAvailable;

    /// <summary>
    /// Leva o cursor ao primeiro quadro do plano seguinte ao corte e liga o pincel inteligente já com um ponto no lugar onde o objeto
    /// estava (se ele continua por ali, a seleção já sai pronta; senão é só pincelar o objeto). Depois de Aceitar, "Acompanhar objeto"
    /// segue dali.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanContinueAtCut))]
    private async Task ContinueAtCutAsync()
    {
        if (_cutFrame is not { } frame || Current() is not { } cur) return;
        var rate = Timeline.FrameRate;
        Timeline.PlayheadSeconds = (cur.Clip.Start + rate.FrameToTime(frame)).TotalSeconds;
        await StartSmartBrushAsync();
        if (_cutShape is { Count: > 0 } shape && SmartBrushActive && !SmartBrushBusy)
            AddSmartPromptUv(shape.Average(p => p.X), shape.Average(p => p.Y), true);
        SmartCanContinue = false;
    }

    private bool CanSmartTrackNow() => SmartTrackVisible && !IsBusy && !SmartBrushActive;

    /// <summary>
    /// Acompanhar objeto: a forma da máscara livre no quadro do cursor (a que o pincel criou ou o usuário ajustou) é entregue ao
    /// SAM 2, que a segue pelos quadros pedidos. O resultado vira formas-chave da própria máscara (mesmo número de pontos, alinhados e
    /// suavizados no tempo), editáveis como qualquer forma-chave. Para corrigir um trecho, ajuste a forma num quadro e acompanhe de novo dali.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSmartTrackNow))]
    private async Task SmartTrackAsync()
    {
        if (Current() is not { } cur || SelectedMaskOf(cur.Clip) is not { Kind: MaskKind.Path } mask || AssetOf(cur.Clip) is not { Kind: MediaKind.Video } asset) return;
        var clip = cur.Clip;
        if (clip.FreezeAt is not null)
        {
            _dialogs.ShowInfo("Acompanhar objeto", "Este clipe está congelado num quadro: não há movimento para acompanhar.");
            return;
        }
        if (_projects.Current?.Media.AvailablePaths.TryGetValue(asset.Id, out var path) != true || path is null)
        {
            _dialogs.ShowInfo("Mídia indisponível", "O arquivo deste clipe não foi encontrado. Reconecte a mídia e tente de novo.");
            return;
        }
        if (PlanSmartTrack(clip) is not { } plan || plan.Forward.Count + plan.Backward.Count == 0)
        {
            _dialogs.ShowInfo("Acompanhar objeto", "Não há quadros para acompanhar nessa direção. Mova o cursor ou escolha outra direção.");
            return;
        }
        var rate = Timeline.FrameRate;
        var clipId = clip.Id;
        var maskId = mask.Id;
        var seedOffset = rate.FrameToTime(plan.Seed);
        var seedOutline = CompositionMath.ShapeAt(mask, seedOffset);
        MediaTime SourceAt(int frame) => TimelineEvaluator.SourceTimeAt(clip, clip.Start + rate.FrameToTime(frame));
        var lists = new[] { plan.Forward, plan.Backward }.Where(l => l.Count > 0).ToList();
        var total = lists.Sum(l => l.Count);

        var cuts = new List<int>();
        _cutFrame = null;
        SmartCanContinue = false;
        var tracked = await RunAnalysis("Acompanhando o objeto…", (report, token) =>
        {
            using var source = _frames.Create(false);
            // Instantes em que o modelo pede cada quadro: o tempo por quadro sai da diferença entre eles, sem o carregamento do modelo
            // nem os dois primeiros quadros (a primeira conta na placa de vídeo é mais lenta).
            var stamps = new List<long>();
            BgraImage? Frame(int i)
            {
                stamps.Add(System.Diagnostics.Stopwatch.GetTimestamp());
                return source.GetFrame(asset, path, SourceAt(i), 1024, 1024);
            }
            var all = new List<(bool Forward, IReadOnlyList<SmartTrackedFrame> Frames)>();
            var done = 0;
            double measuredSeconds = 0;
            var measuredFrames = 0;
            foreach (var list in lists)
            {
                var before = done;
                stamps.Clear();
                var result = _smart.TrackAsync(new SmartTrackRequest(seedOutline, plan.Seed, list, Frame),
                    new Progress<double>(p => report((before + p * list.Count) / total)), token).GetAwaiter().GetResult();
                all.Add((list == plan.Forward, result));
                if (result.Count < list.Count) cuts.Add(list[result.Count]); // parou num corte de cena
                if (stamps.Count >= 6)
                {
                    measuredSeconds += (stamps[^1] - stamps[2]) / (double)System.Diagnostics.Stopwatch.Frequency;
                    measuredFrames += stamps.Count - 3;
                }
                done += list.Count;
            }
            if (measuredFrames >= 3) _smartSecondsPerFrame = measuredSeconds / measuredFrames;
            return all;
        });
        if (tracked is null) return;
        if (tracked.Sum(t => t.Frames.Count) == 0)
        {
            SmartTrackStatus = Translator.T("O quadro seguinte já é de outro plano (corte de cena): não há o que acompanhar nessa direção.");
            return;
        }

        // Formas na ordem do tempo: cada sentido parte da forma semente e alinha cada contorno ao anterior (ponto N ↔ ponto N).
        var seedShape = MaskMorph.Resample(seedOutline);
        var shapes = new SortedDictionary<int, System.Collections.Immutable.ImmutableList<MaskPoint>> { [plan.Seed] = seedShape };
        var lost = 0;
        foreach (var (forward, frames) in tracked)
        {
            var previous = seedShape;
            foreach (var f in frames)
            {
                if (f.Visible && f.Outline is { Count: >= 3 } outline) previous = MaskMorph.AlignTo(previous, MaskMorph.Resample(outline));
                else lost++; // objeto não encontrado: mantém a última forma
                shapes[f.Index] = previous;
            }
        }
        var ordered = shapes.ToList();
        var smoothed = MaskMorph.Smooth([.. ordered.Select(k => k.Value)], new HashSet<int> { ordered.FindIndex(k => k.Key == plan.Seed) });
        var first = ordered[0].Key;
        var last = ordered[^1].Key;
        var newKeys = ordered.Select((k, i) => new MaskShapeKey(rate.FrameToTime(k.Key), smoothed[i], Easing.Linear)).ToList();
        var from = rate.FrameToTime(first);
        var to = rate.FrameToTime(last);

        UpdateClip(c => CompositionOps.UpdateMask(c, maskId, m =>
        {
            // Formas-chave antigas fora da faixa acompanhada ficam (com o mesmo número de pontos); as de dentro são substituídas.
            var kept = m.Keys.Where(k => k.Offset < from || k.Offset > to)
                .Select(k => k with { Points = MaskMorph.Resample(k.Points) });
            var keys = kept.Concat(newKeys).OrderBy(k => k.Offset.Ticks).ToList();
            return m with { Keys = [.. keys], Points = seedShape };
        }), $"Acompanhar objeto ({newKeys.Count} formas-chave)");
        SmartTrackStatus = lost == 0
            ? Translator.F("Objeto acompanhado em {0} quadros. Para corrigir, ajuste a forma num quadro e acompanhe de novo.", newKeys.Count)
            : Translator.F("Objeto acompanhado em {0} quadros; em {1} ele não foi encontrado e a forma foi mantida. Ajuste e acompanhe de novo dali.", newKeys.Count, lost);
        if (cuts.Count > 0)
        {
            // O plano seguinte ao corte, no sentido da frente (ou o do começo, se só foi para trás): "Continuar no próximo plano".
            _cutFrame = cuts.Max();
            _cutShape = shapes.TryGetValue(_cutFrame.Value > plan.Seed ? shapes.Keys.Where(k => k < _cutFrame.Value).DefaultIfEmpty(plan.Seed).Max() : shapes.Keys.Where(k => k > _cutFrame.Value).DefaultIfEmpty(plan.Seed).Min(), out var lastShape)
                ? lastShape : seedShape;
            SmartCanContinue = true;
        }
        if (cuts.Count > 0)
            SmartTrackStatus += " " + Translator.F("O acompanhamento parou no corte de cena (quadro {0}); dali em diante a máscara não foi alterada.", string.Join(", ", cuts.Order()));
    }
}
