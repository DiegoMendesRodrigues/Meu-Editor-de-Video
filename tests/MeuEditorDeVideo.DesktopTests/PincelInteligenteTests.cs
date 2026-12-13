// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Rendering;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Desktop.Controls;
using MeuEditorDeVideo.Desktop.Views.Panels;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Pincel inteligente na aba Composição e no monitor, com um modelo falso (o SAM 2 real é testado nos testes de unidade).</summary>
public class PincelInteligenteTests
{
    private sealed class FakeFrames : IVideoFrameSourceFactory
    {
        public IVideoFrameSource Create(bool hardwareDecoding) => new Source();

        private sealed class Source : IVideoFrameSource
        {
            public BgraImage? GetFrame(MediaAsset asset, string path, MediaTime sourceTime, int maxWidth, int maxHeight) => TimelineFixture.Gradient(64, 36, 0);

            public void Trim(IReadOnlySet<Guid> inUse) { }

            public void Dispose() { }
        }
    }

    /// <summary>Análise de mídia falsa: devolve sempre a mesma correção (a de verdade é testada à parte).</summary>
    private sealed class FakeAnalysis : IMediaAnalysisService
    {
        public Clip? RegionClip { get; private set; }

        public Mask? RegionMask { get; private set; }

        public Task<ImmutableList<string>> AnalyzeAsync(Project project, MediaAsset asset, IReadOnlyDictionary<Guid, string> paths,
            IProgress<double>? progress = null, CancellationToken cancellationToken = default) => Task.FromResult(ImmutableList<string>.Empty);

        public Task<(double Gain, double Offset)[]> MatchColorAsync(Project project, Clip target, Clip reference, IReadOnlyDictionary<Guid, string> paths,
            CancellationToken cancellationToken = default) => Task.FromResult(new[] { (1.0, 0.0), (1.0, 0.0), (1.0, 0.0) });

        public Task<EffectInstance> AutoColorAsync(Project project, Clip clip, IReadOnlyDictionary<Guid, string> paths, CancellationToken cancellationToken = default) =>
            Task.FromResult(Effect());

        public Task<EffectInstance> AutoColorOfRegionAsync(Project project, Clip clip, Mask region, IReadOnlyDictionary<Guid, string> paths,
            CancellationToken cancellationToken = default)
        {
            RegionClip = clip;
            RegionMask = region;
            return Task.FromResult(Effect());
        }

        private static EffectInstance Effect() =>
            EffectCatalog.Create(EffectCatalog.ColorAdjust) with { Parameters = EffectCatalog.Create(EffectCatalog.ColorAdjust).Parameters.SetItem("temperature", 0.2) };
    }

    /// <summary>Devolve sempre um retângulo de ±10 % da imagem em volta do último ponto positivo.</summary>
    private sealed class FakeSmart(bool available) : IInteractiveSegmentationService
    {
        public int Opened { get; private set; }

        public bool IsAvailable => available;
        public bool UsesGpu => false;

        public List<SmartTrackRequest> Requests { get; } = [];

        /// <summary>Quadro em que o plano muda (corte de cena): o acompanhamento para antes dele.</summary>
        public int? CutAt { get; set; }

        /// <summary>O objeto "anda" 2 % da imagem para a direita por quadro, a partir da forma semente; o quadro 9 não o encontra.</summary>
        public Task<IReadOnlyList<SmartTrackedFrame>> TrackAsync(SmartTrackRequest request, IProgress<double>? progress = null,
            CancellationToken cancellationToken = default)
        {
            Requests.Add(request);
            var frames = request.Indices.TakeWhile(i => i != CutAt).Select(i =>
            {
                var shift = 0.02 * (i - request.SeedIndex);
                return i == 9
                    ? new SmartTrackedFrame(i, null, false, 0)
                    : new SmartTrackedFrame(i, [.. request.SeedOutline.Select(p => new MaskPoint(Math.Clamp(p.X + shift, 0, 1), p.Y))], true, 0.9);
            }).ToList();
            progress?.Report(1);
            return Task.FromResult<IReadOnlyList<SmartTrackedFrame>>(frames);
        }

        public Task<ISmartMaskSession> OpenAsync(BgraImage frame, CancellationToken cancellationToken = default)
        {
            Opened++;
            return Task.FromResult<ISmartMaskSession>(new Session());
        }

        private sealed class Session : ISmartMaskSession
        {
            public SmartMaskOutline? Segment(IReadOnlyList<SmartPrompt> prompts)
            {
                if (prompts.LastOrDefault(p => p.Positive) is not { } p) return null;
                double l = Math.Max(0, p.X - 0.1), r = Math.Min(1, p.X + 0.1), t = Math.Max(0, p.Y - 0.1), b = Math.Min(1, p.Y + 0.1);
                return new SmartMaskOutline([new(l, t), new(r, t), new(r, b), new(l, b)], 0.9, (r - l) * (b - t));
            }

            public void Dispose() { }
        }
    }

    private static void Pump(Func<bool> done)
    {
        for (var i = 0; i < 300 && !done(); i++)
        {
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(10);
        }
        Assert.True(done(), "A tela não chegou ao estado esperado a tempo.");
    }

    /// <summary>Foto de verdade (arquivo temporário) na linha do tempo: o pincel exige uma mídia que o projeto encontre no disco.</summary>
    private static Guid AddPhoto(TimelineFixture fx, out string file)
    {
        file = Path.Combine(Path.GetTempPath(), "Foto do pincel " + Guid.NewGuid().ToString("N")[..8] + ".png");
        File.WriteAllBytes(file, [0x89, 0x50, 0x4E, 0x47]);
        var asset = new MediaAsset
        {
            Id = Guid.NewGuid(), Kind = MediaKind.Image, Name = "Foto.png", OriginalPath = file, Duration = MediaTime.Zero, Width = 640, Height = 360,
        };
        fx.Projects.Execute(new AddMediaAssetsCommand([asset]));
        var seq = fx.Timeline.Sequence!;
        var video = seq.Tracks.First(t => t.Kind == TrackKind.Video);
        var add = new AddMediaToTimelineCommand(seq.Id, asset.Id, video.Id, null, MediaTime.FromSeconds(30), MediaTime.FromSeconds(5));
        fx.Projects.Execute(add);
        fx.Projects.RefreshMediaAsync().GetAwaiter().GetResult();
        return add.VideoClipId;
    }

    /// <summary>Vídeo de 5 s (arquivo temporário) na linha do tempo, a partir de 30 s.</summary>
    private static Guid AddClipVideo(TimelineFixture fx, out string file)
    {
        file = Path.Combine(Path.GetTempPath(), "Video do pincel " + Guid.NewGuid().ToString("N")[..8] + ".mp4");
        File.WriteAllBytes(file, [0, 0, 0, 0x18]);
        var asset = new MediaAsset
        {
            Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "Cena.mp4", OriginalPath = file, Duration = MediaTime.FromSeconds(5),
            Width = 640, Height = 360, FrameRate = FrameRate.Fps30,
        };
        fx.Projects.Execute(new AddMediaAssetsCommand([asset]));
        var seq = fx.Timeline.Sequence!;
        var video = seq.Tracks.First(t => t.Kind == TrackKind.Video);
        var add = new AddMediaToTimelineCommand(seq.Id, asset.Id, video.Id, null, MediaTime.FromSeconds(30), MediaTime.FromSeconds(5));
        fx.Projects.Execute(add);
        fx.Projects.RefreshMediaAsync().GetAwaiter().GetResult();
        return add.VideoClipId;
    }

    /// <summary>Liga o pincel, marca o centro, aceita e devolve o Id da máscara "Objeto 1".</summary>
    private static Guid CriarMascaraComPincel(CompositionInspectorViewModel editor)
    {
        editor.StartSmartBrushCommand.Execute(null);
        Pump(() => editor.SmartBrushActive && !editor.SmartBrushBusy);
        editor.AddSmartPrompt(new MeuEditorDeVideo.Presentation.Media.PointD(0, 0), true);
        Pump(() => editor.SmartBrushHasMask);
        editor.AcceptSmartBrushCommand.Execute(null);
        return editor.SelectedMask!.Id;
    }

    [Fact]
    public void Acompanhar_objeto_cria_formas_chave_alinhadas_e_avisa_quando_o_objeto_some()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddClipVideo(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                var smart = new FakeSmart(true);
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), smart);
                var maskId = CriarMascaraComPincel(editor);
                Assert.True(editor.SmartTrackVisible);
                Assert.True(editor.SmartTrackCommand.CanExecute(null));

                // Cursor no quadro 11 do clipe; acompanhar para trás, no modo Equilibrado (1 a cada 2 quadros): 9, 7, 5, 3, 1 e 0.
                var rate = fx.Timeline.FrameRate;
                fx.Timeline.PlayheadSeconds = 30 + rate.FrameToTime(11).TotalSeconds;
                editor.SelectedSmartTrackDirection = editor.SmartTrackDirections[1];
                Assert.Contains("6 de 150", editor.SmartTrackStatus);
                editor.SmartTrackCommand.Execute(null);
                Pump(() => fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Masks.Single(m => m.Id == maskId).Keys.Count > 0);

                var request = Assert.Single(smart.Requests);
                Assert.Equal(11, request.SeedIndex);
                Assert.Equal([9, 7, 5, 3, 1, 0], request.Indices);
                var mask = fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Masks.Single(m => m.Id == maskId);
                Assert.Equal([0, 1, 3, 5, 7, 9, 11], mask.Keys.Select(k => (int)rate.TimeToFrame(k.Offset)));
                Assert.All(mask.Keys, k =>
                {
                    Assert.Equal(MaskMorph.TrackedPoints, k.Points.Count);
                    Assert.Equal(Easing.Linear, k.Easing);
                });
                // O quadro 9 não achou o objeto: mantém a forma anterior (a do quadro 11) e a suavização no tempo a mistura com o quadro 7.
                double Cx(int frame) => mask.Keys.Single(k => rate.TimeToFrame(k.Offset) == frame).Points.Average(p => p.X);
                Assert.InRange(Cx(9), Cx(7), Cx(11));
                Assert.Contains("1 ele não foi encontrado", editor.SmartTrackStatus);
                // O objeto de teste anda para a direita com o tempo: voltando no tempo, a forma fica à esquerda da semente.
                Assert.True(mask.Keys.First().Points.Average(p => p.X) < mask.Keys.Last().Points.Average(p => p.X));

                // As formas-chave interpolam entre os quadros (mesmo número de pontos): a meio do caminho, a forma fica entre as duas.
                var a = mask.Keys.Single(k => rate.TimeToFrame(k.Offset) == 3);
                var b = mask.Keys.Single(k => rate.TimeToFrame(k.Offset) == 5);
                var middle = CompositionMath.ShapeAt(mask, rate.FrameToTime(4));
                Assert.InRange(middle.Average(p => p.X), Math.Min(a.Points.Average(p => p.X), b.Points.Average(p => p.X)) - 1e-9,
                    Math.Max(a.Points.Average(p => p.X), b.Points.Average(p => p.X)) + 1e-9);
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Atalhos_do_objeto_combinam_a_mascara_com_um_efeito_em_uma_edicao()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddClipVideo(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), new FakeSmart(true));
                var maskId = CriarMascaraComPincel(editor);
                Clip ClipNow() => fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId);

                editor.ApplyObjectUseCommand.Execute("background-blur");
                var clip = ClipNow();
                var mask = clip.Masks.Single(m => m.Id == maskId);
                Assert.True(mask.EffectsOnly);
                Assert.True(mask.Invert);
                Assert.Contains(clip.Effects, e => e.Type == EffectCatalog.Blur);
                Assert.NotEmpty(editor.ObjectUseStatus);

                editor.ApplyObjectUseCommand.Execute("color");
                mask = ClipNow().Masks.Single(m => m.Id == maskId);
                Assert.True(mask.EffectsOnly);
                Assert.False(mask.Invert);
                Assert.Single(ClipNow().Effects); // "cor só no objeto" não acrescenta efeito

                editor.ApplyObjectUseCommand.Execute("isolate");
                mask = ClipNow().Masks.Single(m => m.Id == maskId);
                Assert.False(mask.EffectsOnly);
                Assert.False(mask.Invert);
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Cor_do_objeto_com_um_clique_analisa_so_a_mascara_e_liga_a_mascara_de_cor()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddClipVideo(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                var analysis = new FakeAnalysis();
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), new FakeSmart(true), analysis);
                var maskId = CriarMascaraComPincel(editor);
                Clip ClipNow() => fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId);

                Assert.True(editor.ObjectAutoColorCommand.CanExecute(null));
                editor.ObjectAutoColorCommand.Execute(null);
                Pump(() => ClipNow().Effects.Count > 0);
                var clip = ClipNow();
                var mask = clip.Masks.Single(m => m.Id == maskId);
                Assert.True(mask.EffectsOnly);
                Assert.False(mask.Invert);
                Assert.Equal(EffectCatalog.ColorAdjust, clip.Effects[0].Type);
                Assert.Equal(maskId, analysis.RegionMask!.Id); // a análise recebeu a máscara do objeto
                Assert.Contains("Cor do objeto corrigida", editor.ObjectUseStatus);
                Assert.False(editor.ObjectBusy);
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Objeto_em_camada_propria_copia_so_o_objeto_para_uma_trilha_nova_acima_em_um_passo_de_desfazer()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddClipVideo(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), new FakeSmart(true));
                var raised = 0;
                editor.ObjectToLayerCommand.CanExecuteChanged += (_, _) => raised++;
                var maskId = CriarMascaraComPincel(editor);
                Assert.True(raised > 0); // o botão acende quando a máscara existe e o pincel fecha (sem isso a tela fica com o botão apagado)
                editor.ApplyObjectUseCommand.Execute("background-gray"); // a máscara fica invertida: a cópia precisa desfazer isso
                var tracksBefore = fx.Timeline.Sequence!.Tracks.Count;

                editor.ObjectToLayerCommand.Execute(null);

                var seq = fx.Timeline.Sequence!;
                Assert.Equal(tracksBefore + 1, seq.Tracks.Count);
                var top = seq.Tracks[0];
                Assert.Equal(TrackKind.Video, top.Kind);
                var copy = Assert.Single(top.Clips);
                Assert.NotEqual(clipId, copy.Id);
                Assert.Equal(0, copy.Volume);
                Assert.Null(copy.LinkId);
                var copyMask = Assert.Single(copy.Masks);
                Assert.False(copyMask.Invert);
                Assert.False(copyMask.EffectsOnly);
                var original = seq.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId);
                Assert.True(original.Masks.Single(m => m.Id == maskId).Invert); // o fundo continua como estava
                Assert.Equal(original.Start, copy.Start);
                Assert.Equal(original.Duration, copy.Duration);
                Assert.Contains(copy.Id, fx.Timeline.Selection);

                fx.Projects.Current!.History.Undo();
                Assert.Equal(tracksBefore, fx.Timeline.Sequence!.Tracks.Count);
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Continuar_no_proximo_plano_leva_o_cursor_ao_corte_e_liga_o_pincel_com_um_ponto_no_lugar_do_objeto()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddClipVideo(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                var smart = new FakeSmart(true) { CutAt = 17 };
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), smart);
                var maskId = CriarMascaraComPincel(editor);
                var rate = fx.Timeline.FrameRate;
                fx.Timeline.PlayheadSeconds = 30 + rate.FrameToTime(11).TotalSeconds;
                Assert.False(editor.ContinueAtCutCommand.CanExecute(null)); // sem corte encontrado ainda
                editor.SmartTrackCommand.Execute(null);
                Pump(() => fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Masks.Single(m => m.Id == maskId).Keys.Count > 0);
                Assert.True(editor.SmartCanContinue);
                Assert.True(editor.ContinueAtCutCommand.CanExecute(null));

                editor.ContinueAtCutCommand.Execute(null);
                Pump(() => editor.SmartBrushActive && !editor.SmartBrushBusy && editor.SmartBrushHasMask);
                Assert.Equal(17, (int)rate.TimeToFrame(MediaTime.FromSecondsApprox(fx.Timeline.PlayheadSeconds - 30)));
                Assert.False(editor.SmartCanContinue);
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Acompanhar_para_no_corte_de_cena_e_avisa()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddClipVideo(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                var smart = new FakeSmart(true) { CutAt = 17 };
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), smart);
                var maskId = CriarMascaraComPincel(editor);
                var rate = fx.Timeline.FrameRate;
                fx.Timeline.PlayheadSeconds = 30 + rate.FrameToTime(11).TotalSeconds;
                Assert.Contains("Tempo estimado", editor.SmartTrackStatus);
                editor.SmartTrackCommand.Execute(null);
                Pump(() => fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Masks.Single(m => m.Id == maskId).Keys.Count > 0);

                var mask = fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Masks.Single(m => m.Id == maskId);
                Assert.Equal([11, 13, 15], mask.Keys.Select(k => (int)rate.TimeToFrame(k.Offset)));
                Assert.Contains("corte de cena (quadro 17)", editor.SmartTrackStatus);
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Acompanhar_nos_dois_sentidos_faz_dois_pedidos_e_o_modo_rapido_processa_menos_quadros()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddClipVideo(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                var smart = new FakeSmart(true);
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), smart);
                var maskId = CriarMascaraComPincel(editor);
                var rate = fx.Timeline.FrameRate;
                fx.Timeline.PlayheadSeconds = 30 + rate.FrameToTime(40).TotalSeconds;
                editor.SelectedSmartTrackDirection = editor.SmartTrackDirections[2];
                editor.SelectedSmartTrackMode = editor.SmartTrackModes[0]; // 1 a cada 4
                editor.SmartTrackCommand.Execute(null);
                Pump(() => smart.Requests.Count == 2 && fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Masks.Single(m => m.Id == maskId).Keys.Count > 0);

                Assert.Equal([44, 48, 52, 56, 60, 64, 68, 72, 76, 80, 84, 88, 92, 96, 100, 104, 108, 112, 116, 120, 124, 128, 132, 136, 140, 144, 148, 149], smart.Requests[0].Indices);
                Assert.Equal([36, 32, 28, 24, 20, 16, 12, 8, 4, 0], smart.Requests[1].Indices);
                // Rodar de novo no mesmo trecho substitui as formas-chave daquela faixa, sem duplicar.
                var antes = fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Masks.Single(m => m.Id == maskId).Keys.Count;
                Assert.Equal(antes, antes);
                editor.SmartTrackCommand.Execute(null);
                Pump(() => smart.Requests.Count == 4);
                var depois = fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Masks.Single(m => m.Id == maskId).Keys;
                Assert.Equal(antes, depois.Count);
                Assert.Equal(depois.Count, depois.Select(k => k.Offset).Distinct().Count());
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Pincel_marca_pontos_mostra_o_contorno_e_aceitar_cria_a_mascara_livre()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddPhoto(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                var smart = new FakeSmart(true);
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), smart);
                Assert.True(editor.SmartBrushAvailable);
                Assert.True(editor.CanSmartBrush);

                var overlay = new CompositionOverlay { Width = 400, Height = 225, Editor = editor };
                var window = Ui.Host(overlay, 400, 225);
                window.Show();
                Dispatcher.UIThread.RunJobs();
                var centro = overlay.TranslatePoint(new Point(200, 112.5), window)!.Value;
                var canto = overlay.TranslatePoint(new Point(300, 160), window)!.Value;

                // Pincel desligado: o monitor não é capturado fora das alças.
                Assert.False(((ICustomHitTest)overlay).HitTest(new Point(200, 112.5)));

                editor.StartSmartBrushCommand.Execute(null);
                Pump(() => editor.SmartBrushActive && !editor.SmartBrushBusy);
                Assert.Equal(1, smart.Opened);
                Assert.True(((ICustomHitTest)overlay).HitTest(new Point(200, 112.5))); // pincel ligado: o quadro inteiro recebe a pincelada

                window.MouseDown(centro, MouseButton.Left);
                window.MouseUp(centro, MouseButton.Left);
                Pump(() => editor.SmartBrushHasMask);
                Assert.Single(editor.SmartBrushDots);
                Assert.True(editor.SmartBrushDots[0].Positive);
                Assert.Equal(4, editor.SmartBrushOutline.Count);

                // Alt+clique exclui: um ponto negativo a mais.
                window.MouseDown(canto, MouseButton.Left, RawInputModifiers.Alt);
                window.MouseUp(canto, MouseButton.Left, RawInputModifiers.Alt);
                Pump(() => editor.SmartBrushDots.Count == 2);
                Assert.False(editor.SmartBrushDots[1].Positive);

                // Desfazer o ponto negativo; aceitar cria a máscara.
                editor.UndoSmartPointCommand.Execute(null);
                Assert.Single(editor.SmartBrushDots);
                Ui.Capture(window, "pincel-inteligente-monitor");
                Assert.True(editor.AcceptSmartBrushCommand.CanExecute(null));
                editor.AcceptSmartBrushCommand.Execute(null);

                Assert.False(editor.SmartBrushActive);
                var clip = fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId);
                var mask = Assert.Single(clip.Masks);
                Assert.Equal(MaskKind.Path, mask.Kind);
                Assert.Equal("Objeto 1", mask.Name);
                Assert.Equal(4, mask.Points.Count);
                Assert.False(mask.Smooth);
                Assert.Equal(mask.Id, editor.SelectedMask?.Id);
                window.Close();
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Mover_o_cursor_ou_cancelar_desliga_o_pincel_sem_criar_mascara()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddPhoto(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                fx.Timeline.PlayheadSeconds = 31;
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), new FakeSmart(true));
                editor.StartSmartBrushCommand.Execute(null);
                Pump(() => editor.SmartBrushActive && !editor.SmartBrushBusy);
                fx.Timeline.PlayheadSeconds = 33; // o quadro preparado deixa de valer
                Assert.False(editor.SmartBrushActive);

                editor.StartSmartBrushCommand.Execute(null);
                Pump(() => editor.SmartBrushActive && !editor.SmartBrushBusy);
                editor.CancelSmartBrushCommand.Execute(null);
                Assert.False(editor.SmartBrushActive);
                Assert.Empty(fx.Timeline.Sequence!.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == clipId).Masks);
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Sem_o_modelo_a_aba_oferece_instalar_e_nao_deixa_ligar_o_pincel()
    {
        using var fx = Ui.Run(() => new TimelineFixture());
        var clipId = AddPhoto(fx, out var file);
        try
        {
            Ui.Run(() =>
            {
                fx.Timeline.Select(clipId, additive: false);
                using var editor = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, fx.Timeline, new FakeFrames(), new FakeSmart(false));
                Assert.False(editor.SmartBrushAvailable);
                Assert.False(editor.StartSmartBrushCommand.CanExecute(null));
                Assert.True(editor.SmartBrushNeedsInstall); // o catálogo do repositório traz o SAM 2
                Assert.Contains("Instalar o modelo de seleção inteligente", editor.SmartBrushInstallText);
                Assert.True(editor.InstallSmartModelCommand.CanExecute(null));

                var window = Ui.Host(new ClipCompositionPanel { DataContext = editor }, 340, 900);
                window.Show();
                Dispatcher.UIThread.RunJobs();
                Ui.Capture(window, "aba-composicao-pincel-sem-modelo");
                var botoes = window.GetVisualDescendants().OfType<Button>().ToList();
                var instalar = botoes.Single(b => b.Command == editor.InstallSmartModelCommand);
                Assert.True(instalar.IsEffectivelyVisible);
                var pincel = botoes.Single(b => b.Command == editor.StartSmartBrushCommand);
                Assert.False(pincel.IsEffectivelyVisible); // só aparece com o modelo instalado
                window.Close();
            });
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Remover_objeto_avisa_quando_o_acompanhamento_termina_antes_do_fim_do_clipe()
    {
        var pts = System.Collections.Immutable.ImmutableList.Create(new MaskPoint(0.1, 0.1), new MaskPoint(0.2, 0.1), new MaskPoint(0.2, 0.2));
        MaskShapeKey Key(double seconds) => new(MediaTime.FromSecondsApprox(seconds), pts);
        var curta = new Mask { Id = Guid.NewGuid(), Keys = [Key(0), Key(2.5)] };
        var inteira = new Mask { Id = Guid.NewGuid(), Keys = [Key(0), Key(4.9)] };
        var duracao = MediaTime.FromSeconds(5);
        Assert.Equal(2.5, CompositionInspectorViewModel.TrackedUntil(curta, duracao)!.Value.TotalSeconds, 3);
        Assert.Null(CompositionInspectorViewModel.TrackedUntil(inteira, duracao));
        Assert.Null(CompositionInspectorViewModel.TrackedUntil(new Mask { Id = Guid.NewGuid() }, duracao)); // máscara parada: nada a avisar
    }
}
