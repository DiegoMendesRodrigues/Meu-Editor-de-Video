// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.Localization;
using Microsoft.Extensions.Logging;

namespace MeuEditorDeVideo.Presentation.ViewModels.Inspector;

// Atalhos de uso do objeto: combinam as opções que a máscara já tem (Inverter e Máscara de cor) com um efeito, em uma só edição.
public sealed partial class CompositionInspectorViewModel
{
    /// <summary>O que o último atalho fez e qual é o próximo passo.</summary>
    [ObservableProperty] public partial string ObjectUseStatus { get; set; } = "";

    /// <summary>Uma tarefa do objeto (cor automática, remover objeto) está rodando: a barra de progresso desta seção aparece.</summary>
    [ObservableProperty] public partial bool ObjectBusy { get; set; }

    /// <summary>
    /// Atalhos para a máscara selecionada: "color" (cor só no objeto), "background-blur" (desfocar o fundo), "background-gray" (fundo em
    /// preto e branco) e "isolate" (só o objeto, sem fundo). Os efeitos da pilha do clipe passam a valer só dentro (ou fora) da máscara.
    /// </summary>
    [RelayCommand]
    private void ApplyObjectUse(string kind)
    {
        if (SelectedMask is null) return;
        (bool EffectsOnly, bool Invert, string? Effect, string Description, string Status) plan = kind switch
        {
            "color" => (true, false, null, "Cor só no objeto",
                "Pronto: os efeitos e a correção de cor deste clipe agora valem só no objeto. Escolha um efeito ou uma cor nas abas Cor ou Efeitos."),
            "background-blur" => (true, true, EffectCatalog.Blur, "Desfocar o fundo",
                "Fundo desfocado. Ajuste a intensidade do desfoque na aba Efeitos."),
            "background-gray" => (true, true, EffectCatalog.Grayscale, "Fundo em preto e branco",
                "Fundo em preto e branco; o objeto mantém as cores."),
            "isolate" => (false, false, null, "Isolar o objeto",
                "Só o objeto aparece; o resto do quadro fica transparente (ou mostra a trilha de baixo)."),
            _ => default,
        };
        if (plan.Description is null) return;
        UpdateClip(c =>
        {
            c = WithMask(c, m => m with { EffectsOnly = plan.EffectsOnly, Invert = plan.Invert, Enabled = true });
            return plan.Effect is null ? c : c with { Effects = c.Effects.Add(EffectCatalog.Create(plan.Effect)) };
        }, plan.Description);
        ObjectUseStatus = Translator.T(plan.Status);
    }

    private bool CanObjectAction() => !IsBusy && !SmartBrushActive && SelectedMask is not null;

    /// <summary>
    /// Cor só no objeto com um clique: mede só os pixels dentro da máscara (seguindo as formas-chave), acrescenta um efeito "Ajustes de
    /// cor" com a correção calculada e liga a máscara de cor, para a correção valer só no objeto. Local, sem modelo de IA.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanObjectAction))]
    private async Task ObjectAutoColorAsync()
    {
        if (Current() is not { } cur || SelectedMaskOf(cur.Clip) is not { } mask || Timeline.Project is not { } project) return;
        var clip = cur.Clip;
        var maskId = mask.Id;
        var paths = Timeline.MediaPaths;
        ObjectBusy = true;
        var effect = await RunAnalysis("Analisando a cor do objeto…", (_, token) => _media.AutoColorOfRegionAsync(project, clip, mask, paths, token).GetAwaiter().GetResult());
        ObjectBusy = false;
        if (effect is null) return;
        var neutral = EffectCatalog.IsNeutral(effect);
        UpdateClip(c =>
        {
            c = CompositionOps.UpdateMask(c, maskId, m => m with { EffectsOnly = true, Invert = false, Enabled = true });
            return neutral ? c : c with { Effects = c.Effects.Insert(0, effect) };
        }, "Corrigir a cor do objeto");
        ObjectUseStatus = Translator.T(neutral
            ? "A cor do objeto já está equilibrada: só a máscara de cor foi ligada."
            : "Cor do objeto corrigida. Ajuste os valores em Cor › Ajustes de cor, ou desfaça com Ctrl+Z.");
    }

    /// <summary>
    /// Objeto em camada própria: copia o clipe para uma trilha nova acima, só com o objeto (a máscara sem inversão), para mover, girar,
    /// ampliar ou aplicar efeitos nele sem mexer no fundo, que continua no clipe de baixo. A cópia não leva o áudio.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanObjectAction))]
    private void ObjectToLayer()
    {
        if (Current() is not { } cur || SelectedMaskOf(cur.Clip) is not { } mask) return;
        var clip = cur.Clip;
        var track = new AddTrackCommand(Timeline.SequenceId, TrackKind.Video, Translator.T("Objeto"), 0);
        var copy = clip with
        {
            LinkId = null,
            GroupId = null,
            Volume = 0,
            Masks = [.. clip.Masks.Where(m => m.Id == mask.Id).Select(m => m with { Invert = false, EffectsOnly = false, Enabled = true, Mode = MaskMode.Add })],
        };
        var paste = PasteClipsCommand.Create(Timeline.SequenceId, [new ClipboardItem(track.TrackId, copy)], clip.Start, "Objeto em camada própria");
        Timeline.Execute(new CompositeCommand("Objeto em camada própria", [track, paste]));
        if (paste.NewClipIds.FirstOrDefault() is { } id && id != Guid.Empty) Timeline.Select(id, additive: false);
        ObjectUseStatus = Translator.T("O objeto foi copiado para uma camada própria, acima do clipe. Mova, gire ou aplique efeitos nele sem mexer no fundo.");
    }

    // ---------------------------------------------------------------- remover objeto (MI-GAN ou LaMa)

    private const string InpaintModelId = "migan-inpaint";

    [ObservableProperty] public partial bool InpaintAvailable { get; set; }

    [ObservableProperty] public partial bool InpaintNeedsInstall { get; set; }

    [ObservableProperty] public partial string InpaintInstallText { get; set; } = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InstallInpaintModelCommand))]
    public partial bool IsInstallingInpaint { get; set; }

    [ObservableProperty] public partial double InpaintInstallProgress { get; set; }

    private void RefreshInpaintModel()
    {
        InpaintAvailable = _inpaint.IsAvailable;
        var entry = InpaintAvailable ? null : _installer.Catalog.Find(InpaintModelId);
        InpaintNeedsInstall = entry is not null;
        InpaintInstallText = entry is null ? "" : $"Instalar o modelo de remoção de objetos ({ModelItemViewModel.FormatBytes(entry.TotalBytes)})";
        RemoveObjectCommand.NotifyCanExecuteChanged();
    }

    private bool CanInstallInpaint() => InpaintNeedsInstall && !IsInstallingInpaint && !IsBusy;

    /// <summary>Baixa e instala o modelo de remoção de objetos do catálogo oficial (origem fixa, SHA-256 conferido), depois de o usuário confirmar.</summary>
    [RelayCommand(CanExecute = nameof(CanInstallInpaint))]
    private async Task InstallInpaintModelAsync()
    {
        if (_installer.Catalog.Find(InpaintModelId) is not { } entry) return;
        var plan = _installer.Plan([entry.Id]);
        var bytes = _installer.DownloadBytes(plan);
        if (!_dialogs.Confirm("Instalar modelo de IA", $"Baixar e instalar \"{Translator.T(entry.Name)}\"?\n\n"
            + $"Serão baixados {ModelItemViewModel.FormatBytes(bytes)} de huggingface.co, em endereço fixo e com a assinatura SHA-256 conferida. "
            + "Nenhum dado seu é enviado: o vídeo continua somente neste computador.")) return;
        IsInstallingInpaint = true;
        InpaintInstallProgress = 0;
        try
        {
            var report = new Progress<ModelInstallProgress>(p => InpaintInstallProgress = Math.Round(p.TotalBytes > 0 ? 100.0 * p.Bytes / p.TotalBytes : 0));
            await _installer.InstallAsync(plan, report, CancellationToken.None);
            _models.Refresh();
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException or InvalidDataException)
        {
            _logger.LogWarning(ex, "Falha ao instalar o modelo de remoção de objetos");
            _dialogs.ShowInfo("Instalar modelo de IA", $"Não foi possível instalar o modelo: {ex.Message}");
        }
        finally
        {
            IsInstallingInpaint = false;
            RefreshInpaintModel();
        }
    }

    private bool CanRemoveObject() => CanObjectAction() && InpaintAvailable;

    /// <summary>
    /// Remover objeto: a máscara (acompanhando o objeto, se tiver formas-chave) marca o que sai; o modelo preenche essa área em cada
    /// quadro do clipe com o fundo que provavelmente existe atrás dela. Gera um novo vídeo (com o áudio original) que passa a ser usado
    /// pelo clipe, sem a máscara; Desfazer volta ao original.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanRemoveObject))]
    private async Task RemoveObjectAsync()
    {
        if (Current() is not { } cur || SelectedMaskOf(cur.Clip) is not { } mask || AssetOf(cur.Clip) is not { Kind: MediaKind.Video, Width: > 0, Height: > 0 } asset) return;
        var clip = cur.Clip;
        if (clip.FreezeAt is not null || clip.Reverse || clip.SpeedRamp.Count > 0)
        {
            _dialogs.ShowInfo("Remover objeto", "Este clipe está congelado, invertido ou com rampa de velocidade. Use a remoção num clipe com velocidade constante.");
            return;
        }
        if (_projects.Current?.Media.AvailablePaths.TryGetValue(asset.Id, out var path) != true || path is null)
        {
            _dialogs.ShowInfo("Mídia indisponível", "O arquivo deste clipe não foi encontrado. Reconecte a mídia e tente de novo.");
            return;
        }
        // A máscara só acompanha o objeto até a última forma-chave; depois disso ela fica parada e o objeto, que se move, fica de fora.
        if (TrackedUntil(mask, clip.Duration) is { } until)
        {
            if (!_dialogs.Confirm("Remover objeto", Translator.F("O acompanhamento desta máscara termina em {0} s, mas o clipe vai até {1} s. Depois disso a máscara fica parada e o objeto pode não ser coberto: o resto do vídeo ficaria como está.\n\nPreencher mesmo assim? Para cobrir o clipe todo, cancele e use Acompanhar objeto (ou Continuar no próximo plano).", until.TotalSeconds.ToString("0.0"), clip.Duration.TotalSeconds.ToString("0.0")))) return;
        }
        var fps = asset.FrameRate?.Value ?? 30;
        var sourceSeconds = clip.Speed.SourceDurationOf(clip.Duration).TotalSeconds;
        var frames = Math.Max(1, sourceSeconds * fps);
        var estimate = frames * _inpaint.EstimatedSecondsPerFrame;
        var estimateText = estimate < 90 ? Translator.F("cerca de {0} s", Math.Max(5, (int)Math.Round(estimate / 5) * 5)) : Translator.F("cerca de {0} min", (int)Math.Round(estimate / 60));
        if (!_dialogs.Confirm("Remover objeto", Translator.F("Preencher a área da máscara \"{0}\" em {1} quadros, com o fundo que provavelmente existe atrás dela?\n\nTempo estimado: {2}. O trabalho roda neste computador, quadro a quadro, e o editor fica ocupado até terminar (você pode cancelar). O vídeo novo substitui o do clipe; Desfazer volta ao original.", mask.Name, (int)frames, estimateText.TrimEnd('.')))) return;

        var maskId = mask.Id;
        var duration = clip.Duration;
        var sourceIn = clip.SourceIn.TotalSeconds;
        var folder = _projects.Current?.FilePath is { } file ? Path.GetDirectoryName(file)!
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments, Environment.SpecialFolderOption.DoNotVerify), "Meu Editor de Vídeo");
        folder = Path.Combine(folder, "Mídias geradas (IA)");
        Directory.CreateDirectory(folder);
        var output = Path.Combine(folder, $"{Path.GetFileNameWithoutExtension(asset.Name)}-{SafeName(mask.Name)}-{DateTime.Now:yyyyMMdd-HHmmss}.mp4");
        IReadOnlyList<MaskPoint>? Polygon(double seconds)
        {
            var offset = new MediaTime((long)(duration.Ticks * Math.Clamp(seconds / Math.Max(0.001, sourceSeconds), 0, 1)));
            var p = MaskMorph.PolygonAt(mask, offset);
            return p.Count >= 3 ? p : null;
        }
        var job = new InpaintJob(path, output, asset.Width, asset.Height, fps, sourceIn, sourceSeconds, Polygon);
        ObjectBusy = true;
        var done = await RunAnalysis("Removendo o objeto…", (report, token) =>
        {
            _inpaint.InpaintAsync(job, new Progress<double>(report), token).GetAwaiter().GetResult();
            return output;
        });
        ObjectBusy = false;
        if (done is null) return;
        var imported = await _import.ImportAsync([output], "IA", null, CancellationToken.None);
        if (imported.Imported.Count == 0)
        {
            ObjectUseStatus = Translator.T("O vídeo foi gerado, mas não pôde ser importado.");
            return;
        }
        var newId = imported.Imported[0].Id;
        UpdateClip(c => c with { MediaAssetId = newId, SourceIn = MediaTime.Zero, Masks = [.. c.Masks.Where(m => m.Id != maskId)] }, "Remover objeto (IA)");
        ObjectUseStatus = Translator.T("Objeto removido. A máscara foi retirada do clipe; Desfazer (Ctrl+Z) volta ao vídeo original.");
    }

    /// <summary>
    /// Instante (no clipe) em que termina o acompanhamento da máscara, quando ele para antes do fim do clipe; nulo se a máscara
    /// não é animada ou cobre o clipe até o fim (com folga de meio segundo).
    /// </summary>
    public static MediaTime? TrackedUntil(Mask mask, MediaTime clipDuration)
    {
        if (mask.Keys.Count < 2) return null;
        var last = mask.Keys[^1].Offset;
        return clipDuration.TotalSeconds - last.TotalSeconds > 0.5 ? last : null;
    }

    private static string SafeName(string name) => string.Concat(name.Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '_' : ch));
}
