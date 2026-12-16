// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Desktop.Services;
using MeuEditorDeVideo.Desktop.Views;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Infrastructure.Hosting;
using MeuEditorDeVideo.Infrastructure.Paths;
using MeuEditorDeVideo.Application.Projects;
using MeuEditorDeVideo.Presentation.Hosting;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SkiaSharp;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>
/// Capturas das páginas do site (<c>website2/assets/img/telas/&lt;idioma&gt;/*.webp</c>), uma por assunto, nos seis idiomas do site. É o editor
/// real, com vídeos reais importados, o motor de pré-visualização, os efeitos e os modelos de IA instalados; só a Central de IA usa dados de
/// exemplo (sem rede e sem chaves). Só roda com <c>MED_GERAR_CAPTURAS_PAGINAS=&lt;pasta telas do site&gt;</c> e
/// <c>MED_VIDEOS_DEMO=&lt;pasta com Praia.mp4, Floresta Amazônica.mp4, Leitura.mp4, Casa.mp4&gt;</c>, mais <c>MED_NARRACAO=&lt;.wav com fala&gt;</c>.
/// Com <c>MED_GERAR_CAPTURAS_LOJA</c>, as dez capturas da Microsoft Store saem na mesma passada. <c>MED_GERAR_CAPTURAS_IDIOMAS</c> (lista) e
/// <c>MED_CAPTURAS_ITENS</c> (lista de nomes de arquivo, sem extensão) limitam o que é gerado.
/// </summary>
public partial class CapturasDasPaginasDoSiteTests
{
    private const double Escala = 1.5;

    private static string Repo()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Repositório não encontrado.");
    }

    private static string[]? Lista(string variavel) =>
        Environment.GetEnvironmentVariable(variavel)?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) is { Length: > 0 } l ? l : null;

    [Fact]
    public void Gera_as_capturas_das_paginas_do_site()
    {
        var destino = Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_PAGINAS");
        if (string.IsNullOrWhiteSpace(destino)) return;
        var videos = Environment.GetEnvironmentVariable("MED_VIDEOS_DEMO") ?? throw new InvalidOperationException("Defina MED_VIDEOS_DEMO.");
        var i18n = Path.Combine(Repo(), "resources", "i18n");
        var filtro = Lista("MED_GERAR_CAPTURAS_IDIOMAS");
        (string Idioma, string Cultura)[] idiomas = [("pt-BR", "pt-BR"), ("en", "en-US"), ("es", "es-ES"), ("fr", "fr-FR"), ("de", "de-DE"), ("pt-PT", "pt-PT")];
        try
        {
            foreach (var (idioma, cultura) in idiomas)
            {
                if (filtro is not null && !filtro.Contains(idioma)) continue;
                Translator.Reset();
                if (idioma != "pt-BR") Translator.Load(idioma, i18n);
                var saida = Path.Combine(destino, idioma);
                Directory.CreateDirectory(saida);
                Ui.Run(() =>
                {
                    System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo(cultura);
                    System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.CurrentCulture;
                    MeuEditorDeVideo.Desktop.Localization.LocalizationHook.Install();
                    if (Avalonia.Application.Current is { } app) app.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
                    using var estudio = new Estudio(videos, saida, idioma, Lista("MED_CAPTURAS_ITENS"));
                    Roteiro(estudio);
                });
            }
        }
        finally
        {
            Translator.Reset();
        }
    }

    /// <summary>Aplicativo de verdade (serviços reais, pastas temporárias) com o editor aberto numa janela sem tela.</summary>
    private sealed class Estudio : IDisposable
    {
        private readonly IHost _host;
        private readonly string _raiz;
        private readonly string _videos;
        private readonly string _saida;
        private readonly string[]? _itens;

        public Estudio(string videos, string saida, string idioma, string[]? itens)
        {
            (_videos, _saida, Idioma, _itens) = (videos, saida, idioma, itens);
            _raiz = Path.Combine(Path.GetTempPath(), "Editor de Vídeo capturas " + Guid.NewGuid().ToString("N")[..8]);
            var paths = new AppPaths(Path.Combine(_raiz, "roaming"), Path.Combine(_raiz, "local"));
            LigarModelosInstalados(Path.Combine(_raiz, "local"));
            _host = Host.CreateDefaultBuilder()
                .UseMeuEditorInfrastructure(paths)
                .ConfigureServices(s =>
                {
                    s.AddMeuEditor();
                    s.AddSingleton<IDialogService>(Dialogos);
                    s.AddSingleton<IThemeService, ThemeService>();
                    s.AddSingleton<MeuEditorDeVideo.Core.Languages.ILanguageCatalog>(new IdiomasDoSite());
                })
                .Build();
            Projetos = Servicos.GetRequiredService<IProjectService>();
            Projetos.CreateUntitled(T("Férias no Brasil", "Holidays in Brazil", "Vacaciones en Brasil", "Vacances au Brésil", "Urlaub in Brasilien", "Férias no Brasil"));
            Editor = Servicos.GetRequiredService<EditorViewModel>();
            Editor.OnNavigatedTo();
            View = new EditorView { Services = Servicos, DataContext = Editor };
            Janela = new Window { Width = 1600, Height = 900, Content = View };
            Janela.SetRenderScaling(Escala);
            Janela.Show();
            Bombear();
            View.MostrarPropriedades(true);
            Bombear();
        }

        public FakeDialogService Dialogos { get; } = new();

        public string Idioma { get; }

        public string Raiz => _raiz;

        public IServiceProvider Servicos => _host.Services;

        public IProjectService Projetos { get; }

        public EditorViewModel Editor { get; }

        public EditorView View { get; }

        public Window Janela { get; }

        public Sequence Seq => Editor.Timeline!.Sequence!;

        /// <summary>Texto de exemplo (títulos, legendas, nomes) no idioma da captura.</summary>
        public string T(string pt, string en, string es, string fr, string de, string ptPT) => Idioma switch
        {
            "en" => en, "es" => es, "fr" => fr, "de" => de, "pt-PT" => ptPT, _ => pt,
        };

        public bool Quer(params string[] nomes) => _itens is null || nomes.Any(_itens.Contains);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
        private static extern bool CreateHardLink(string novo, string existente, IntPtr seguranca);

        /// <summary>Usa os modelos de IA já instalados neste computador, por links (sem copiar e sem mexer nos originais).</summary>
        private static void LigarModelosInstalados(string local)
        {
            var origem = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MeuEditorDeVideo", "ai-models");
            if (!OperatingSystem.IsWindows() || !Directory.Exists(origem)) return;
            foreach (var pasta in Directory.GetDirectories(origem))
            {
                if (Path.GetFileName(pasta).StartsWith("phi", StringComparison.OrdinalIgnoreCase)) continue; // 3 GB: o assistente responde pelo manual
                var destino = Path.Combine(local, "ai-models", Path.GetFileName(pasta));
                Directory.CreateDirectory(destino);
                foreach (var arquivo in Directory.GetFiles(pasta))
                {
                    var novo = Path.Combine(destino, Path.GetFileName(arquivo));
                    if (!CreateHardLink(novo, arquivo, IntPtr.Zero)) File.Copy(arquivo, novo);
                }
            }
        }

        public void Bombear(int vezes = 10)
        {
            for (var i = 0; i < vezes; i++)
            {
                Dispatcher.UIThread.RunJobs();
                Thread.Sleep(20);
            }
        }

        public bool Esperar(Func<bool> pronto, double segundos = 30)
        {
            var fim = DateTime.UtcNow.AddSeconds(segundos);
            while (!pronto() && DateTime.UtcNow < fim) Bombear(2);
            return pronto();
        }

        public void Esperar(Task tarefa, double segundos = 240)
        {
            Assert.True(Esperar(() => tarefa.IsCompleted, segundos), "A operação não terminou a tempo.");
            tarefa.GetAwaiter().GetResult();
        }

        /// <summary>Pacotes de idioma do site (o índice publicado), sem acessar a rede.</summary>
        private sealed class IdiomasDoSite : MeuEditorDeVideo.Core.Languages.ILanguageCatalog
        {
            public Task<IReadOnlyList<MeuEditorDeVideo.Core.Languages.LanguagePackInfo>> FetchAsync(CancellationToken cancellationToken = default) =>
                Task.FromResult<IReadOnlyList<MeuEditorDeVideo.Core.Languages.LanguagePackInfo>>(
                [
                    new("da-DK", "Dansk", "Danish", "1.1.91", "1.5.0", "da.zip", 151_713, new string('a', 64), 100),
                    new("nl-NL", "Nederlands", "Dutch", "1.1.91", "1.5.0", "nl.zip", 156_437, new string('b', 64), 100),
                    new("id-ID", "Bahasa Indonesia", "Indonesian", "1.1.91", "1.5.0", "id.zip", 144_876, new string('c', 64), 100),
                    new("it-IT", "Italiano", "Italian", "1.1.91", "1.5.0", "it.zip", 153_987, new string('d', 64), 100),
                    new("fil-PH", "Tagalog", "Tagalog", "1.1.91", "1.5.0", "fil.zip", 154_098, new string('e', 64), 100),
                    new("tr-TR", "Türkçe", "Turkish", "1.1.91", "1.5.0", "tr.zip", 154_549, new string('f', 64), 100),
                ]);
        }

        /// <summary>Roda o ffmpeg do programa para preparar uma mídia de exemplo.</summary>
        public static void FFmpeg(params string[] argumentos)
        {
            var info = new System.Diagnostics.ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, "ffmpeg", "ffmpeg.exe")) { RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
            foreach (var a in (string[])["-y", "-v", "error", .. argumentos]) info.ArgumentList.Add(a);
            using var p = System.Diagnostics.Process.Start(info)!;
            var erro = p.StandardError.ReadToEnd();
            p.WaitForExit();
            Assert.True(p.ExitCode == 0, erro);
        }

        /// <summary>Foto da janela do editor em PNG (para montar a gravação de tela de exemplo).</summary>
        public SKBitmap FotoDoEditor() => Fotografar(Janela, "gravacao");

        public MediaAsset Importar(string nome, string? pasta = null)
        {
            var existente = Editor.Timeline!.Project!.Media.FirstOrDefault(m => m.Name == nome);
            if (existente is not null) return existente;
            Esperar(Editor.Library!.ImportPathsAsync([Path.Combine(pasta ?? _videos, nome)]));
            var asset = Editor.Timeline.Project!.Media.First(m => m.Name == nome);
            var item = Editor.Library.Find(asset.Id)!;
            Esperar(() => item.Thumbnail is not null, 40);
            Esperar(() => asset.Info?.AudioCodec is null || item.Waveform is not null, 40);
            return asset;
        }

        public void Executar(IEditCommand comando)
        {
            Projetos.Execute(comando);
            Bombear(2);
        }

        public Clip Clipe(Guid id) => Seq.Tracks.SelectMany(t => t.Clips).First(c => c.Id == id);

        public void Mudar(Guid clipe, Func<Clip, Clip> mudanca) => Executar(new UpdateClipCommand(Seq.Id, clipe, mudanca, "Captura"));

        /// <summary>Põe a mídia numa trilha de vídeo (0 = a de baixo), do segundo <paramref name="de"/> da mídia, por <paramref name="duracao"/> segundos.</summary>
        public Guid Colocar(string nome, double em, double de, double duracao, int trilha = 0, bool comAudio = true, bool preencher = true)
        {
            var asset = Importar(nome);
            while (Seq.Tracks.Count(t => t.Kind == TrackKind.Video) <= trilha)
                Executar(new AddTrackCommand(Seq.Id, TrackKind.Video, Translator.T("Vídeo") + " " + (Seq.Tracks.Count(t => t.Kind == TrackKind.Video) + 1), 0));
            var video = Seq.Tracks.Where(t => t.Kind == TrackKind.Video).Reverse().ElementAt(trilha);
            Guid? audio = comAudio && asset.Info?.AudioCodec is not null ? Seq.Tracks.First(t => t.Kind == TrackKind.Audio).Id : null;
            var novo = new AddMediaToTimelineCommand(Seq.Id, asset.Id, video.Id, audio, MediaTime.FromSecondsApprox(em), MediaTime.FromSecondsApprox(5));
            Executar(novo);
            var ids = new List<Guid> { novo.VideoClipId };
            foreach (var id in ids)
            {
                if (Seq.Tracks.SelectMany(t => t.Clips).All(c => c.Id != id)) continue;
                Executar(new TrimClipCommand(Seq.Id, id, ClipEdge.End, MediaTime.FromSecondsApprox(em + duracao)));
                Mudar(id, c => c with { SourceIn = MediaTime.FromSecondsApprox(de) });
            }
            if (preencher && asset.Height > asset.Width)
            {
                // Vídeo vertical num projeto horizontal: amplia até cobrir a largura do quadro.
                var zoom = 1920.0 / asset.Width * asset.Height / 1080.0;
                Mudar(novo.VideoClipId, c => c with { Transform = c.Transform with { ScaleX = zoom, ScaleY = zoom } });
            }
            NumerarTrilhas();
            return novo.VideoClipId;
        }

        /// <summary>Vídeo 1, Vídeo 2… de baixo para cima (criar e remover trilhas deixaria nomes repetidos).</summary>
        private void NumerarTrilhas()
        {
            var n = 0;
            foreach (var t in Seq.Tracks.Where(t => t.Kind == TrackKind.Video).Reverse().ToList())
            {
                var nome = Translator.T("Vídeo") + " " + ++n;
                if (t.Name != nome) Executar(new UpdateTrackCommand(Seq.Id, t.Id, x => x with { Name = nome }, "Captura"));
            }
        }

        public Guid Texto(TextKind tipo, string texto, double em, double duracao, Func<Clip, Clip>? ajuste = null)
        {
            var clipe = TextPresets.Create(tipo, Editor.Timeline!.Project!.Settings, MediaTime.FromSecondsApprox(em)) with { Text = texto, Duration = MediaTime.FromSecondsApprox(duracao) };
            if (ajuste is not null) clipe = ajuste(clipe);
            Executar(new AddTextClipCommand(Seq.Id, clipe, TextPresets.TrackKindFor(tipo)));
            return clipe.Id;
        }

        public void LimparLinhaDoTempo()
        {
            var ids = Seq.Tracks.SelectMany(t => t.Clips).Select(c => c.Id).ToList();
            if (ids.Count > 0) Executar(new RemoveClipsCommand(Seq.Id, ids));
            foreach (var t in Seq.Tracks.ToList())
                if (Seq.Tracks.Count(x => x.Kind == t.Kind) > 1 || t.Kind is not (TrackKind.Video or TrackKind.Audio)) Executar(new RemoveTrackCommand(Seq.Id, t.Id));
            foreach (var m in Seq.Markers.ToList()) Executar(new RemoveMarkerCommand(Seq.Id, m.Id));
        }

        /// <summary>Leva o cursor ao instante e espera o motor de pré-visualização entregar o quadro (inteiro, sem redução).</summary>
        public void IrPara(double segundos)
        {
            var preview = Editor.Preview!;
            preview.Quality = preview.Qualities.First(q => !q.IsAuto && (int)q.Value == 1);
            Bombear(3);
            preview.Image = null;
            Editor.Timeline!.PlayheadSeconds = segundos + 0.2;
            Bombear(2);
            Editor.Timeline.PlayheadSeconds = segundos;
            Assert.True(Esperar(() => preview.Image is not null, 60), "O motor não entregou o quadro em " + segundos + " s.");
            var ultimo = preview.Image;
            for (var i = 0; i < 8; i++)
            {
                Bombear(8);
                if (ReferenceEquals(ultimo, preview.Image)) break;
                ultimo = preview.Image;
            }
        }

        public void Selecionar(Guid clipe)
        {
            Editor.Timeline!.Select(clipe, additive: false);
            Bombear();
        }

        public void Aba(string nome)
        {
            View.FindControl<TabControl>("AbasPropriedades")!.SelectedItem = View.FindControl<TabItem>(nome);
            Bombear();
        }

        public void Secao(LibrarySection secao)
        {
            Editor.SelectedSection = secao;
            Bombear();
        }

        /// <summary>Rola o painel até o título da seção (texto em pt-BR, traduzido aqui).</summary>
        public void IrParaTitulo(string titulo, double folga = 8)
        {
            var alvo = Janela.GetVisualDescendants().OfType<TextBlock>().FirstOrDefault(t => t.IsEffectivelyVisible && t.Text == Translator.T(titulo));
            Assert.True(alvo is not null, "Título não encontrado: " + titulo);
            alvo.BringIntoView();
            Bombear();
            if (alvo.FindAncestorOfType<ScrollViewer>() is { } rolagem && alvo.TranslatePoint(new Point(0, 0), rolagem) is { } p)
            {
                rolagem.Offset = new Vector(0, Math.Max(0, rolagem.Offset.Y + p.Y - folga));
                Bombear();
            }
        }

        /// <summary>Altura da linha do tempo (a parte de baixo do editor).</summary>
        public void AlturaDaLinhaDoTempo(double altura)
        {
            View.FindControl<Grid>("GradeEditor")!.RowDefinitions[3].Height = new GridLength(altura);
            Bombear();
        }

        public Rect Regiao(string controle)
        {
            var c = View.FindControl<Control>(controle)!;
            var p = c.TranslatePoint(new Point(0, 0), Janela) ?? default;
            return new Rect(p, c.Bounds.Size);
        }

        // ------------------------------------------------------------------ gravação

        private SKBitmap Fotografar(Window janela, string nome) => SKBitmap.Decode(Ui.Capture(janela, $"pagina-{Idioma}-{nome}"));

        /// <summary>Janela inteira do editor.</summary>
        public void Tela(string nome)
        {
            if (!Quer(nome)) return;
            using var foto = Fotografar(Janela, nome);
            Gravar(foto, nome, 1600);
        }

        /// <summary>Recorte 16:9 do editor: <paramref name="largura"/> pontos a partir do canto dado.</summary>
        public void Recorte(string nome, double x, double y, double largura)
        {
            if (!Quer(nome)) return;
            using var foto = Fotografar(Janela, nome);
            var k = foto.Width / Janela.Bounds.Width;
            var altura = largura * 9 / 16;
            x = Math.Clamp(x, 0, Janela.Bounds.Width - largura);
            y = Math.Clamp(y, 0, Janela.Bounds.Height - altura);
            using var parte = new SKBitmap();
            foto.ExtractSubset(parte, new SKRectI((int)(x * k), (int)(y * k), (int)((x + largura) * k), (int)((y + altura) * k)));
            Gravar(parte, nome, 1200);
        }

        /// <summary>Janela de diálogo sobre o editor escurecido, em 16:9.</summary>
        public void Dialogo(Window dialogo, string nome, double ocupacao = 0.94, Action? antes = null)
        {
            if (!Quer(nome))
            {
                return;
            }
            dialogo.SetRenderScaling(Escala);
            dialogo.Show();
            Bombear();
            antes?.Invoke();
            Bombear();
            try
            {
                using var frente = Fotografar(dialogo, nome + "-dialogo");
                using var fundo = Fotografar(Janela, nome + "-fundo");
                const int L = 1920, A = 1080;
                using var tela = new SKBitmap(L, A);
                using (var c = new SKCanvas(tela))
                {
                    // Fundo desfocado: reduzir e ampliar de volta.
                    using (var pequeno = fundo.Resize(new SKImageInfo(200, 113), new SKSamplingOptions(SKCubicResampler.Mitchell)))
                    using (var imgFundo = SKImage.FromBitmap(pequeno)) c.DrawImage(imgFundo, new SKRect(0, 0, L, A), new SKSamplingOptions(SKCubicResampler.Mitchell), null);
                    using (var veu = new SKPaint { Color = new SKColor(8, 16, 30, 110) }) c.DrawRect(0, 0, L, A, veu);
                    var z = Math.Min(L * ocupacao / frente.Width, A * ocupacao / frente.Height);
                    var (w, h) = ((float)(frente.Width * z), (float)(frente.Height * z));
                    var r = SKRect.Create((L - w) / 2, (A - h) / 2, w, h);
                    using var sombra = new SKPaint { Color = new SKColor(0, 0, 0, 150), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 22) };
                    c.DrawRoundRect(SKRect.Create(r.Left, r.Top + 8, r.Width, r.Height), 10, 10, sombra);
                    c.Save();
                    c.ClipRoundRect(new SKRoundRect(r, 9), antialias: true);
                    using (var imgFrente = SKImage.FromBitmap(frente)) c.DrawImage(imgFrente, r, new SKSamplingOptions(SKCubicResampler.Mitchell), null);
                    c.Restore();
                }
                Gravar(tela, nome, 1400);
            }
            finally
            {
                dialogo.Close();
                Bombear();
            }
        }

        /// <summary>Captura de outra janela (a Central de IA), inteira ou num recorte 16:9.</summary>
        public void Outra(Window janela, string nome, Rect? recorte = null)
        {
            if (!Quer(nome)) return;
            using var foto = Fotografar(janela, nome);
            if (recorte is not { } r)
            {
                Gravar(foto, nome, 1600);
                return;
            }
            var k = foto.Width / janela.Bounds.Width;
            using var parte = new SKBitmap();
            foto.ExtractSubset(parte, new SKRectI((int)(r.X * k), (int)(r.Y * k), (int)Math.Min(foto.Width, r.Right * k), (int)Math.Min(foto.Height, r.Bottom * k)));
            Gravar(parte, nome, 1200);
        }

        /// <summary>Recorte 16:9 de uma janela de diálogo (sem o editor atrás), para mostrar uma parte dela de perto.</summary>
        public void JanelaRecortada(Window dialogo, string nome, double x, double y, double largura, Action? antes = null)
        {
            dialogo.SetRenderScaling(2);
            dialogo.Show();
            Bombear(20);
            antes?.Invoke();
            Bombear();
            try
            {
                if (largura <= 1) largura *= dialogo.Bounds.Width; // fração da janela
                largura = Math.Min(largura, Math.Min(dialogo.Bounds.Width, dialogo.Bounds.Height * 16 / 9));
                var altura = largura * 9 / 16;
                Outra(dialogo, nome, new Rect(Math.Clamp(x, 0, dialogo.Bounds.Width - largura), Math.Clamp(y, 0, dialogo.Bounds.Height - altura), largura, altura));
            }
            finally
            {
                dialogo.Close();
                Bombear();
            }
        }

        /// <summary>Capturas que também servem à página da Microsoft Store, na ordem em que aparecem lá.</summary>
        private static readonly Dictionary<string, string> DaLoja = new()
        {
            ["inicio-editor"] = "1-edicao", ["cor-editor"] = "2-cor", ["efeitos-editor"] = "3-efeitos", ["exportacao-janela"] = "4-exportacao",
            ["composicao-editor"] = "5-composicao", ["ia-local-assistente"] = "6-assistente", ["central-catalogo"] = "7-central-de-ia",
            ["geracao-tarefas"] = "8-ia-remota-tarefas", ["geracao-biblioteca"] = "9-biblioteca-ia", ["audio-editor"] = "10-audio-e-legendas",
        };

        /// <summary>PNG de 1920 × 1080 em <c>MED_GERAR_CAPTURAS_LOJA=&lt;pasta installer/Store/capturas&gt;</c>, na pasta do idioma da listagem.</summary>
        private void GravarParaALoja(SKBitmap foto, string nome)
        {
            if (Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_LOJA") is not { Length: > 0 } loja || !DaLoja.TryGetValue(nome, out var arquivo)) return;
            Assert.Equal(16 / 9.0, foto.Width / (double)foto.Height, 0.01);
            var pasta = Path.Combine(loja, Idioma switch { "en" => "en-US", "es" => "es-ES", "fr" => "fr-FR", "de" => "de-DE", _ => Idioma });
            Directory.CreateDirectory(pasta);
            using var cheia = foto.Resize(new SKImageInfo(1920, 1080), new SKSamplingOptions(SKCubicResampler.Mitchell));
            using var imagem = SKImage.FromBitmap(cheia);
            using var dados = imagem.Encode(SKEncodedImageFormat.Png, 100);
            File.WriteAllBytes(Path.Combine(pasta, arquivo + ".png"), dados.ToArray());
        }

        private void Gravar(SKBitmap foto, string nome, int larguraMaxima)
        {
            var largura = Math.Min(foto.Width, larguraMaxima);
            var altura = (int)Math.Round(foto.Height * (largura / (double)foto.Width));
            using var menor = foto.Resize(new SKImageInfo(largura, altura), new SKSamplingOptions(SKCubicResampler.Mitchell));
            using var imagem = SKImage.FromBitmap(menor);
            using var dados = imagem.Encode(SKEncodedImageFormat.Webp, 86);
            File.WriteAllBytes(Path.Combine(_saida, nome + ".webp"), dados.ToArray());
            GravarParaALoja(foto, nome);
        }

        public void Dispose()
        {
            Janela.Close();
            Editor.OnNavigatedFrom();
            _host.Dispose();
            try
            {
                Directory.Delete(_raiz, true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // Pasta temporária: o sistema limpa depois.
            }
        }
    }
}
