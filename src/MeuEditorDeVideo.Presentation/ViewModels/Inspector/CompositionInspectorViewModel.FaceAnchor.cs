// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.AIEngine.Models;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.TimelineEngine;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.Presentation.ViewModels.Inspector;

/// <summary>
/// Ancorar ao rosto (aba Composição): o elemento selecionado (texto, imagem, forma, figurinha, legenda) acompanha um ponto do rosto de
/// um vídeo de uma trilha abaixo. O rosto é medido uma vez por vídeo, com o modelo Face Mesh, e a medida fica no clipe de vídeo para
/// servir a vários elementos. Tudo local. Sem o modelo, a própria tela oferece instalá-lo.
/// </summary>
public sealed partial class CompositionInspectorViewModel
{
    private const string FaceMeshModelId = "facemesh-v2";
    private readonly IFaceAnchorService _faceAnchor;

    /// <summary>Pontos do rosto na ordem de escolha do usuário.</summary>
    public IReadOnlyList<Option<FaceAnchorPoint>> FacePoints { get; } =
    [
        new(FaceAnchorPoint.EyesCenter, "Centro dos olhos"), new(FaceAnchorPoint.LeftEye, "Olho esquerdo"), new(FaceAnchorPoint.RightEye, "Olho direito"),
        new(FaceAnchorPoint.Nose, "Nariz"), new(FaceAnchorPoint.Mouth, "Boca"), new(FaceAnchorPoint.Forehead, "Testa"),
        new(FaceAnchorPoint.Chin, "Queixo"), new(FaceAnchorPoint.LeftCheek, "Bochecha esquerda"), new(FaceAnchorPoint.RightCheek, "Bochecha direita"),
    ];

    /// <summary>Vídeos de trilhas abaixo do elemento, com um rosto possível.</summary>
    public ObservableCollection<Option<Guid>> FaceSources { get; } = [];

    public IReadOnlyList<ClipValueViewModel> FaceValues { get; private set; } = [];

    [ObservableProperty] public partial Option<Guid>? SelectedFaceSource { get; set; }
    [ObservableProperty] public partial Option<FaceAnchorPoint>? SelectedFacePoint { get; set; }
    [ObservableProperty] public partial bool FaceFollowScale { get; set; } = true;
    [ObservableProperty] public partial bool FaceFollowRotation { get; set; } = true;

    /// <summary>O elemento selecionado pode ser ancorado ao rosto (há um vídeo abaixo dele).</summary>
    [ObservableProperty] public partial bool FaceAnchorVisible { get; set; }

    [ObservableProperty] public partial bool IsFaceAnchored { get; set; }

    /// <summary>Estado do rastreio no quadro do cursor: "Rosto encontrado", "Sem rosto neste quadro", "Modelo … não instalado"…</summary>
    [ObservableProperty] public partial string FaceStatus { get; set; } = "";

    /// <summary>Resumo da análise (quantos quadros tiveram rosto), vazio sem análise.</summary>
    [ObservableProperty] public partial string FaceSummary { get; set; } = "";

    [ObservableProperty] public partial bool FaceModelNeedsInstall { get; set; }
    [ObservableProperty] public partial string FaceModelInstallText { get; set; } = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InstallFaceModelCommand), nameof(AttachFaceCommand), nameof(ReanalyzeFaceCommand))]
    public partial bool IsInstallingFaceModel { get; set; }

    [ObservableProperty] public partial double FaceModelInstallProgress { get; set; }

    private void InitFaceAnchor()
    {
        FacePointSelectionDefault();
        FaceValues =
        [
            new(this, "face.dx", "Deslocamento X", -600, 600, " px", c => c.FaceLink?.OffsetX ?? 0,
                (c, v) => c.FaceLink is { } l ? c with { FaceLink = l with { OffsetX = v } } : c),
            new(this, "face.dy", "Deslocamento Y", -600, 600, " px", c => c.FaceLink?.OffsetY ?? 0,
                (c, v) => c.FaceLink is { } l ? c with { FaceLink = l with { OffsetY = v } } : c),
            new(this, "face.smooth", "Suavização", 0, 100, "%", c => (c.FaceLink?.Smoothing ?? 0.5) * 100,
                (c, v) => c.FaceLink is { } l ? c with { FaceLink = l with { Smoothing = Math.Clamp(v / 100, 0, 1) } } : c, 50),
        ];
        OnPropertyChanged(nameof(FaceValues));
        RefreshFaceModel();
    }

    private void FacePointSelectionDefault() => SelectedFacePoint = FacePoints[0];

    private void RefreshFaceModel()
    {
        var entry = !_faceAnchor.IsAvailable ? _installer.Catalog.Find(FaceMeshModelId) : null;
        FaceModelNeedsInstall = entry is not null;
        FaceModelInstallText = entry is null ? "" : $"Instalar o modelo de pontos do rosto ({ModelItemViewModel.FormatBytes(entry.TotalBytes)})";
    }

    private bool CanInstallFaceModel() => FaceModelNeedsInstall && !IsInstallingFaceModel;

    /// <summary>Baixa e instala o Face Mesh V2 do catálogo oficial, depois de o usuário confirmar (mesmo caminho do Retocar).</summary>
    [RelayCommand(CanExecute = nameof(CanInstallFaceModel))]
    private async Task InstallFaceModelAsync()
    {
        if (_installer.Catalog.Find(FaceMeshModelId) is not { } entry) return;
        var plan = _installer.Plan([entry.Id]);
        var bytes = _installer.DownloadBytes(plan);
        if (!_dialogs.Confirm("Instalar modelo de IA", $"Baixar e instalar \"{Translator.T(entry.Name)}\"?\n\n"
            + $"Serão baixados {ModelItemViewModel.FormatBytes(bytes)} de huggingface.co, em endereço fixo e com a assinatura SHA-256 conferida. "
            + "Nenhum dado seu é enviado: o vídeo continua somente neste computador.")) return;
        IsInstallingFaceModel = true;
        FaceModelInstallProgress = 0;
        try
        {
            var report = new Progress<ModelInstallProgress>(p => FaceModelInstallProgress = Math.Round(p.TotalBytes > 0 ? 100.0 * p.Bytes / p.TotalBytes : 0));
            await _installer.InstallAsync(plan, report, CancellationToken.None);
            _models.Refresh();
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException or InvalidDataException)
        {
            _logger.LogWarning(ex, "Falha ao instalar o modelo de pontos do rosto");
            _dialogs.ShowInfo("Instalar modelo de IA", $"Não foi possível instalar o modelo: {ex.Message}");
        }
        finally
        {
            IsInstallingFaceModel = false;
            RefreshFaceModel();
            Refresh();
        }
    }

    /// <summary>Atualiza a lista de vídeos, os controles e o estado do rastreio (chamado por <see cref="Refresh"/>).</summary>
    private void RefreshFaceAnchor(Track track, Clip clip)
    {
        var sources = new List<Option<Guid>>();
        if (Timeline.Sequence is { } seq && !clip.IsAdjustment)
        {
            var index = seq.Tracks.FindIndex(t => t.Id == track.Id);
            var playhead = Timeline.Playhead;
            var candidates = seq.Tracks.Skip(index + 1).Where(t => t.IsVisual)
                .SelectMany(t => t.Clips)
                .Where(c => c.MediaAssetId is { } id && Timeline.Project?.FindMedia(id) is { HasVideo: true })
                .OrderByDescending(c => c.Start <= playhead && playhead < c.End)
                .ToList();
            sources.AddRange(candidates.Select(c => new Option<Guid>(c.Id, ClipName(c))));
        }
        FaceAnchorVisible = sources.Count > 0 || clip.FaceLink is not null;
        SyncList(FaceSources, sources, (a, b) => a.Value == b.Value && a.Label == b.Label);
        IsFaceAnchored = clip.FaceLink is not null;
        if (clip.FaceLink is { } link)
        {
            SelectedFaceSource = FaceSources.FirstOrDefault(o => o.Value == link.ClipId) ?? SelectedFaceSource;
            SelectedFacePoint = FacePoints.First(p => p.Value == link.Point);
            FaceFollowScale = link.FollowScale;
            FaceFollowRotation = link.FollowRotation;
        }
        else if (SelectedFaceSource is null || !FaceSources.Contains(SelectedFaceSource))
        {
            SelectedFaceSource = FaceSources.FirstOrDefault();
        }
        foreach (var v in FaceValues) v.Refresh(clip);
        RefreshFaceModel();
        UpdateFaceStatus(clip);
        AttachFaceCommand.NotifyCanExecuteChanged();
        ReanalyzeFaceCommand.NotifyCanExecuteChanged();
    }

    private Clip? FindClip(Guid id) => Timeline.Sequence?.Tracks.SelectMany(t => t.Clips).FirstOrDefault(c => c.Id == id);

    private void UpdateFaceStatus(Clip clip)
    {
        FaceSummary = "";
        var source = clip.FaceLink is { } l ? FindClip(l.ClipId) : SelectedFaceSource is { } s ? FindClip(s.Value) : null;
        if (source?.FaceTrack is { Samples.Count: > 0 } analysed)
        {
            var found = analysed.Samples.Count(x => x.Found);
            FaceSummary = Translator.F("Rosto encontrado em {0} de {1} quadros analisados.", found, analysed.Samples.Count);
        }
        if (clip.FaceLink is not { } link)
        {
            FaceStatus = !_faceAnchor.IsAvailable && source?.FaceTrack is null
                ? Translator.T("Modelo de pontos do rosto não instalado")
                : Translator.T("Escolha o vídeo com o rosto e use Ancorar.");
            return;
        }
        if (FindClip(link.ClipId) is not { } src)
        {
            FaceStatus = Translator.T("O vídeo com o rosto não está mais na linha do tempo.");
            return;
        }
        if (src.FaceTrack is not { Samples.Count: > 0 } track)
        {
            FaceStatus = !_faceAnchor.IsAvailable ? Translator.T("Modelo de pontos do rosto não instalado") : Translator.T("Rosto ainda não analisado. Use Refazer análise.");
            return;
        }
        var at = Timeline.FrameRate.SnapToFrame(Timeline.Playhead);
        var clamped = MediaTime.Max(src.Start, MediaTime.Min(src.End, at));
        var sourceTime = src.FreezeAt ?? TimelineEvaluator.SourceTimeAt(src, clamped);
        FaceStatus = FaceAnchorMath.RawPoseAt(track, link.Point, sourceTime) is not null
            ? Translator.T("Rosto encontrado")
            : Translator.T("Sem rosto neste quadro");
    }

    private FaceLink BuildFaceLink(Guid sourceId, FaceLink? existing) => new()
    {
        ClipId = sourceId,
        Point = SelectedFacePoint?.Value ?? FaceAnchorPoint.EyesCenter,
        OffsetX = existing?.OffsetX ?? 0,
        OffsetY = existing?.OffsetY ?? 0,
        FollowScale = FaceFollowScale,
        FollowRotation = FaceFollowRotation,
        Smoothing = existing?.Smoothing ?? 0.5,
        ReferenceTime = existing?.ReferenceTime ?? Timeline.FrameRate.SnapToFrame(Timeline.Playhead),
    };

    private bool CanAttachFace() => !IsBusy && !IsInstallingFaceModel && SelectedFaceSource is not null && FaceAnchorVisible;

    /// <summary>
    /// Ancora o elemento ao ponto do rosto do vídeo escolhido. Se o vídeo ainda não tem o rosto medido, analisa o trecho usado
    /// (em segundo plano, com progresso e cancelamento); a medida fica no vídeo e serve aos outros elementos.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanAttachFace))]
    private Task AttachFaceAsync() => AnchorAsync(force: false);

    /// <summary>Mede o rosto de novo (por exemplo, depois de trocar o vídeo ou se a detecção falhou) e mantém a âncora.</summary>
    [RelayCommand(CanExecute = nameof(CanAttachFace))]
    private Task ReanalyzeFaceAsync() => AnchorAsync(force: true);

    private async Task AnchorAsync(bool force)
    {
        if (Current() is not { } cur || SelectedFaceSource is not { } chosen || FindClip(chosen.Value) is not { } source) return;
        var link = BuildFaceLink(source.Id, cur.Clip.FaceLink is { } old && old.ClipId == source.Id ? old : null);
        FaceTrack? measured = null;
        if (force || source.FaceTrack is null)
        {
            if (!_faceAnchor.IsAvailable)
            {
                _dialogs.ShowInfo("Ancorar ao rosto", "Instale o modelo de pontos do rosto (botão abaixo) para medir o rosto do vídeo.");
                return;
            }
            var project = _projects.Current;
            if (project is null || Timeline.Project is not { } model) return;
            var paths = project.Media.AvailablePaths;
            measured = await RunAnalysis("Medindo o rosto…", (progress, token) =>
                _faceAnchor.AnalyzeAsync(model, source, paths, new Progress<double>(progress), token).GetAwaiter().GetResult());
            if (measured is null) return;
            if (!measured.Samples.Any(s => s.Found))
            {
                _dialogs.ShowInfo("Ancorar ao rosto", "Nenhum rosto foi encontrado neste vídeo. Confira se o rosto aparece de frente e com boa luz, ou escolha outro vídeo.");
                return;
            }
        }
        Timeline.Execute(new AnchorToFaceCommand(Timeline.SequenceId, cur.Clip.Id, link, measured));
    }

    /// <summary>Solta o elemento do rosto (a medida do rosto fica no vídeo).</summary>
    [RelayCommand]
    private void ReleaseFace() => Timeline.Execute(new ClearFaceAnchorCommand(Timeline.SequenceId, SelectedClipId()));

    /// <summary>Solta o elemento e apaga a medida do rosto do vídeo (se nenhum outro elemento a usa).</summary>
    [RelayCommand]
    private void ClearFaceAnalysis() => Timeline.Execute(new ClearFaceAnchorCommand(Timeline.SequenceId, SelectedClipId(), ClearTrack: true));

    private Guid SelectedClipId() => Current()?.Clip.Id ?? Guid.Empty;

    partial void OnSelectedFaceSourceChanged(Option<Guid>? value)
    {
        AttachFaceCommand.NotifyCanExecuteChanged();
        ReanalyzeFaceCommand.NotifyCanExecuteChanged();
    }

    partial void OnSelectedFacePointChanged(Option<FaceAnchorPoint>? value) => CommitFaceOptions("ponto");

    partial void OnFaceFollowScaleChanged(bool value) => CommitFaceOptions("scale");

    partial void OnFaceFollowRotationChanged(bool value) => CommitFaceOptions("rot");

    /// <summary>Com o elemento já ancorado, trocar ponto ou opções vale na hora (sem nova análise).</summary>
    private void CommitFaceOptions(string merge)
    {
        if (_updating || Current() is not { Clip.FaceLink: { } link } cur) return;
        var updated = link with
        {
            Point = SelectedFacePoint?.Value ?? link.Point,
            FollowScale = FaceFollowScale,
            FollowRotation = FaceFollowRotation,
        };
        if (updated == link) return;
        Timeline.Execute(new AnchorToFaceCommand(Timeline.SequenceId, cur.Clip.Id, updated, Merge: merge));
    }
}
