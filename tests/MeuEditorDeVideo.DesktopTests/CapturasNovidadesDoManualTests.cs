// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Application.Projects;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Desktop.Views;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Media;
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>
/// Capturas das novidades de IA local e máscaras para os manuais, nos seis idiomas do programa, em
/// <c>documentation/imagens/&lt;idioma&gt;/</c>: <c>ia-local-cor</c>, <c>ia-local-voz</c>, <c>ia-local-ampliar</c>, <c>mascaras-pincel</c> e
/// <c>mascaras-acompanhar</c>. A interface é a real (editor completo, com o tradutor do idioma); o modelo de seleção é falso (devolve um
/// contorno de exemplo) e o quadro do monitor vem de <c>MED_CAPTURAS_QUADRO</c> (um JPG). Só roda com
/// <c>MED_GERAR_CAPTURAS_NOVIDADES=&lt;pasta documentation/imagens&gt;</c> (liga o tradutor, que é estático); sem a variável, não faz nada.
/// </summary>
public class CapturasNovidadesDoManualTests
{
    private const int LarguraMaxima = 1400;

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

    /// <summary>Modelo de exemplo: o contorno é uma silhueta de pessoa em volta do ponto clicado; o acompanhamento anda 1,5 % por quadro.</summary>
    private sealed class SmartDeExemplo : IInteractiveSegmentationService
    {
        public bool IsAvailable => true;

        public bool UsesGpu => true;

        public Task<ISmartMaskSession> OpenAsync(BgraImage frame, CancellationToken cancellationToken = default) => Task.FromResult<ISmartMaskSession>(new Session());

        public Task<IReadOnlyList<SmartTrackedFrame>> TrackAsync(SmartTrackRequest request, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
        {
            var frames = request.Indices.Select(i =>
            {
                var shift = 0.015 * (i - request.SeedIndex);
                return new SmartTrackedFrame(i, [.. request.SeedOutline.Select(p => new MaskPoint(Math.Clamp(p.X + shift, 0, 1), p.Y))], true, 0.9);
            }).ToList();
            progress?.Report(1);
            return Task.FromResult<IReadOnlyList<SmartTrackedFrame>>(frames);
        }

        private sealed class Session : ISmartMaskSession
        {
            public SmartMaskOutline? Segment(IReadOnlyList<SmartPrompt> prompts)
            {
                if (prompts.LastOrDefault(p => p.Positive) is not { } p) return null;
                // Contorno de um objeto alongado (o abacaxi do quadro de exemplo), 40 pontos, com leve irregularidade.
                var pts = new List<MaskPoint>();
                for (var k = 0; k < 40; k++)
                {
                    var a = 2 * Math.PI * k / 40;
                    var r = 1 + 0.04 * Math.Sin(5 * a);
                    pts.Add(new MaskPoint(Math.Clamp(p.X + 0.108 * r * Math.Cos(a), 0, 1), Math.Clamp(p.Y + 0.35 * r * Math.Sin(a), 0, 1)));
                }
                return new SmartMaskOutline(pts, 0.92, 0.12);
            }

            public void Dispose() { }
        }
    }

    private static string Repo()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Repositório não encontrado.");
    }

    private static void Pump()
    {
        for (var i = 0; i < 12; i++)
        {
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(30);
        }
    }

    private static void Pump(Func<bool> done)
    {
        for (var i = 0; i < 400 && !done(); i++)
        {
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(10);
        }
        Assert.True(done(), "A tela não chegou ao estado esperado a tempo.");
    }

    private static BgraImage? QuadroDoMonitor()
    {
        var arquivo = Environment.GetEnvironmentVariable("MED_CAPTURAS_QUADRO");
        if (string.IsNullOrWhiteSpace(arquivo) || !File.Exists(arquivo)) return null;
        using var origem = SKBitmap.Decode(arquivo);
        using var bgra = origem.Copy(SKColorType.Bgra8888);
        return new BgraImage(bgra.Width, bgra.Height, bgra.GetPixelSpan().ToArray());
    }

    private static (Guid Video, Guid? Audio) AddVideo(IProjectService projects, TimelineViewModel timeline, string file)
    {
        var asset = new MediaAsset
        {
            Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "Cena.mp4", OriginalPath = file, Duration = MediaTime.FromSeconds(10),
            Width = 1280, Height = 720, FrameRate = FrameRate.Fps30,
            Info = new MediaTechnicalInfo { VideoCodec = "h264", AudioCodec = "aac", SampleRate = 48000, Channels = 2 },
        };
        projects.Execute(new AddMediaAssetsCommand([asset]));
        var seq = timeline.Sequence!;
        var video = seq.Tracks.First(t => t.Kind == TrackKind.Video);
        var audio = seq.Tracks.First(t => t.Kind == TrackKind.Audio);
        var add = new AddMediaToTimelineCommand(seq.Id, asset.Id, video.Id, audio.Id, MediaTime.FromSeconds(60), MediaTime.FromSeconds(10));
        projects.Execute(add);
        projects.RefreshMediaAsync().GetAwaiter().GetResult();
        return (add.VideoClipId, add.AudioClipId);
    }

    /// <summary>Texto do título de seção (já traduzido) → rola o painel até ele.</summary>
    private static void IrParaSecao(Window window, string titulo)
    {
        var alvo = window.GetVisualDescendants().OfType<TextBlock>().FirstOrDefault(t => t.IsEffectivelyVisible && t.Text == Translator.T(titulo));
        Assert.True(alvo is not null, "Título não encontrado: " + titulo);
        alvo.BringIntoView();
        Pump();
        // Alinha o título ao topo da área rolável, para a seção aparecer inteira abaixo dele.
        if (alvo.FindAncestorOfType<ScrollViewer>() is { } rolagem && alvo.TranslatePoint(new Point(0, 0), rolagem) is { } p)
        {
            rolagem.Offset = new Vector(0, Math.Max(0, rolagem.Offset.Y + p.Y - 8));
            Pump();
        }
    }

    [Fact]
    public void Gera_as_capturas_das_novidades_para_os_manuais()
    {
        var destino = Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_NOVIDADES");
        if (string.IsNullOrWhiteSpace(destino)) return;
        var i18n = Path.Combine(Repo(), "resources", "i18n");
        var filtro = Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_IDIOMAS")?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        (string Idioma, string Pasta, string Cultura)[] idiomas =
            [("en", "en", "en-US"), ("es", "es", "es-ES"), ("fr", "fr", "fr-FR"), ("de", "de", "de-DE"), ("pt-PT", "pt-PT", "pt-PT"), ("pt-BR", "pt-BR", "pt-BR")];
        var arquivo = Path.Combine(Path.GetTempPath(), "Cena das capturas " + Guid.NewGuid().ToString("N")[..8] + ".mp4");
        File.WriteAllBytes(arquivo, [0, 0, 0, 0x18]);
        try
        {
            foreach (var (idioma, pasta, cultura) in idiomas)
            {
                if (filtro is { Length: > 0 } && !filtro.Contains(idioma)) continue;
                Translator.Reset();
                if (idioma != "pt-BR") Translator.Load(idioma, i18n);
                var saida = Path.Combine(destino, pasta);
                Directory.CreateDirectory(saida);
                Ui.Run(() =>
                {
                    System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo(cultura);
                    System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.CurrentCulture;
                    MeuEditorDeVideo.Desktop.Localization.LocalizationHook.Install();
                    Capturar(saida, arquivo);
                });
            }
        }
        finally
        {
            Translator.Reset();
            File.Delete(arquivo);
        }
    }

    /// <summary>Projeto limpo para as capturas: sem as mídias de exemplo da fixture (que apareceriam como "arquivo não encontrado").</summary>
    private static void LimparProjeto(IProjectService projects, TimelineViewModel timeline)
    {
        var seq = timeline.Sequence!;
        var clips = seq.Tracks.SelectMany(t => t.Clips).Select(c => c.Id).ToList();
        if (clips.Count > 0) projects.Execute(new RemoveClipsCommand(seq.Id, clips));
        foreach (var asset in timeline.Project!.Media.ToList()) projects.Execute(new RemoveMediaAssetCommand(asset.Id));
        projects.Execute(new RenameProjectCommand("Demonstração"));
    }

    private static void Capturar(string saida, string arquivo)
    {
        using var fx = new EditorFixture();
        var projects = fx.Services.GetRequiredService<IProjectService>();
        LimparProjeto(projects, fx.Editor.Timeline!);
        var (clip, audioClip) = AddVideo(projects, fx.Editor.Timeline!, arquivo);
        var timeline = fx.Editor.Timeline!;
        var quadro = QuadroDoMonitor();
        fx.Editor.Preview!.Image = new DisplayFrame(quadro ?? TimelineFixture.Gradient(640, 360, 0));
        // Modelo de exemplo no lugar do SAM 2: a tela mostra o recurso disponível e instalado.
        fx.Editor.CompositionInspector?.Dispose();
        var composicao = ActivatorUtilities.CreateInstance<CompositionInspectorViewModel>(fx.Services, timeline, new FakeFrames(), new SmartDeExemplo());
        fx.Editor.CompositionInspector = composicao;

        if (Avalonia.Application.Current is { } app) app.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light;
        var view = new EditorView { Services = fx.Services, DataContext = fx.Editor };
        var window = new Window { Width = 1500, Height = 1700, Content = view };
        window.Show();
        Pump();
        view.MostrarPropriedades(true);
        Pump();
        var abas = view.FindControl<TabControl>("AbasPropriedades")!;
        try
        {
            // IA Local: Cor, Ampliar vídeo (clipe de vídeo) e Voz (clipe de áudio).
            timeline.Select(clip, additive: false);
            abas.SelectedItem = view.FindControl<TabItem>("AbaIa");
            Pump();
            IrParaSecao(window, "Cor");
            Salvar(window, abas, saida, "ia-local-cor");
            IrParaSecao(window, "Ampliar vídeo (4×)");
            Salvar(window, abas, saida, "ia-local-ampliar");
            if (audioClip is { } linkedAudio) timeline.Select(linkedAudio, additive: false);
            Pump();
            Assert.True(fx.Editor.AiInspector!.HasAudio, $"Sem áudio: audioClip={audioClip}, clipes de áudio={string.Join(',', timeline.Sequence!.Tracks.Where(t => t.Kind == TrackKind.Audio).Select(t => t.Clips.Count))}, seleção={timeline.Selection.Count}");
            IrParaSecao(window, "Voz");
            Salvar(window, abas, saida, "ia-local-voz");
            // Trechos curtos: a janela baixa mostra só a seção e a faixa de abas (sem o branco embaixo).
            window.Height = 560;
            Pump();
            IrParaSecao(window, "Voz");
            Salvar(window, abas, saida, "ia-local-isolar-voz");
            timeline.Select(clip, additive: false);
            Pump();
            IrParaSecao(window, "Legendas automáticas");
            Salvar(window, abas, saida, "ia-local-legendas");
            window.Height = 1700;
            Pump();
            timeline.Select(clip, additive: false);
            Pump();

            // Máscaras: pincel inteligente no monitor, depois acompanhar e usar o objeto.
            timeline.Select(clip, additive: false);
            timeline.PlayheadSeconds = 60 + 4;
            abas.SelectedItem = view.FindControl<TabItem>("AbaComposicao");
            Pump();
            window.Height = 1000;
            fx.Editor.Preview!.Image = new DisplayFrame(quadro ?? TimelineFixture.Gradient(640, 360, 0));
            Pump();
            composicao.StartSmartBrushCommand.Execute(null);
            Pump(() => composicao.SmartBrushActive && !composicao.SmartBrushBusy);
            composicao.AddSmartPrompt(new PointD(0.49, 0.5), true);
            Pump(() => composicao.SmartBrushHasMask);
            Pump();
            Salvar(window, window, saida, "mascaras-pincel");

            window.Height = 1700;
            composicao.AcceptSmartBrushCommand.Execute(null);
            Pump(() => !composicao.SmartBrushActive);
            composicao.SmartTrackCommand.Execute(null);
            Pump(() => composicao.SmartTrackStatus.Contains(Translator.F("Objeto acompanhado em {0} quadros.", 1).Split('1')[0].Trim(), StringComparison.Ordinal) || !composicao.IsBusy);
            Pump(() => !composicao.IsBusy);
            composicao.ApplyObjectUseCommand.Execute("background-blur");
            Pump();
            IrParaSecao(window, "Usar o objeto");
            Salvar(window, abas, saida, "mascaras-acompanhar");
            window.Height = 760;
            Pump();
            IrParaSecao(window, "Máscaras");
            Salvar(window, abas, saida, "mascaras-formas");
            IrParaSecao(window, "Combinação");
            Salvar(window, abas, saida, "mascaras-ajustes");
            IrParaSecao(window, "Rastreamento de movimento");
            Salvar(window, abas, saida, "rastreamento");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Tira a faixa vazia do fim da imagem (a cor do canto inferior esquerdo), deixando uma margem.</summary>
    private static SKBitmap AparaBranco(SKBitmap imagem)
    {
        var fundo = imagem.GetPixel(2, imagem.Height - 2);
        bool Igual(SKColor c) => Math.Abs(c.Red - fundo.Red) < 8 && Math.Abs(c.Green - fundo.Green) < 8 && Math.Abs(c.Blue - fundo.Blue) < 8;
        var ultima = 0;
        for (var y = imagem.Height - 1; y >= 0 && ultima == 0; y--)
            for (var x = 0; x < imagem.Width; x += 2)
                if (!Igual(imagem.GetPixel(x, y))) { ultima = y; break; }
        var altura = Math.Min(imagem.Height, ultima + 24);
        if (altura >= imagem.Height - 4) return imagem.Copy();
        var r = new SKBitmap(imagem.Width, altura);
        imagem.ExtractSubset(r, new SKRectI(0, 0, imagem.Width, altura));
        return r;
    }

    /// <summary>Captura a janela e grava um JPG de até 1400 px de largura, recortado na região do controle (ou a janela inteira).</summary>
    private static void Salvar(Window window, Control regiao, string pasta, string nome)
    {
        var png = Ui.Capture(window, "novidades-" + nome);
        using var origem = SKBitmap.Decode(png);
        SKBitmap recorte;
        if (ReferenceEquals(window, regiao)) recorte = origem.Copy();
        else
        {
            var topo = regiao.TranslatePoint(new Point(0, 0), window) ?? new Point(0, 0);
            var escala = origem.Width / window.Bounds.Width;
            var r = new SKRectI((int)(topo.X * escala), (int)(topo.Y * escala), (int)((topo.X + regiao.Bounds.Width) * escala), (int)((topo.Y + regiao.Bounds.Height) * escala));
            r.Intersect(new SKRectI(0, 0, origem.Width, origem.Height));
            recorte = new SKBitmap(r.Width, r.Height);
            origem.ExtractSubset(recorte, r);
        }
        var aparado = AparaBranco(recorte);
        recorte.Dispose();
        recorte = aparado;
        using (recorte)
        {
            var largura = Math.Min(recorte.Width, LarguraMaxima);
            var altura = (int)Math.Round(recorte.Height * (largura / (double)recorte.Width));
            using var imagem = largura == recorte.Width ? recorte.Copy() : recorte.Resize(new SKImageInfo(largura, altura), SKSamplingOptions.Default);
            using var final = SKImage.FromBitmap(imagem);
            using var dados = final.Encode(SKEncodedImageFormat.Jpeg, 85);
            File.WriteAllBytes(Path.Combine(pasta, nome + ".jpg"), dados.ToArray());
        }
    }
}
