// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Desktop.Views;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Media;
using MeuEditorDeVideo.Presentation.ViewModels;
using SkiaSharp;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>
/// Capturas do editor (janela inteira, menus e abas) para os manuais, nos seis idiomas do programa, em
/// <c>documentation/imagens/&lt;idioma&gt;/</c>. A interface é a real, com o tradutor do idioma; o monitor e a biblioteca mostram quadros reais
/// de <c>MED_FRAMES_DIR</c> (<c>praia.jpg</c> e <c>floresta.jpg</c>). Só roda com <c>MED_GERAR_CAPTURAS_EDITOR=&lt;pasta documentation/imagens&gt;</c>
/// (liga o tradutor, que é estático); sem a variável, não faz nada. <c>MED_GERAR_CAPTURAS_IDIOMAS</c> (lista) e <c>MED_CAPTURAS_ITENS</c> (lista de
/// nomes de arquivo, sem extensão) limitam o que é gerado.
/// </summary>
public class CapturasDoEditorTests
{
    private const int LarguraMaxima = 1500;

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
            Thread.Sleep(25);
        }
    }

    private static BgraImage Quadro(string nome)
    {
        var pasta = Environment.GetEnvironmentVariable("MED_FRAMES_DIR") ?? throw new InvalidOperationException("MED_FRAMES_DIR não definido.");
        using var origem = SKBitmap.Decode(Path.Combine(pasta, nome));
        using var bgra = origem.Copy(SKColorType.Bgra8888);
        return new BgraImage(bgra.Width, bgra.Height, bgra.GetPixelSpan().ToArray());
    }

    [Fact]
    public void Gera_as_capturas_do_editor_para_os_manuais()
    {
        var destino = Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_EDITOR");
        if (string.IsNullOrWhiteSpace(destino)) return;
        var i18n = Path.Combine(Repo(), "resources", "i18n");
        var filtro = Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_IDIOMAS")?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var itens = Environment.GetEnvironmentVariable("MED_CAPTURAS_ITENS")?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        (string Idioma, string Pasta, string Cultura)[] idiomas =
            [("en", "en", "en-US"), ("es", "es", "es-ES"), ("fr", "fr", "fr-FR"), ("de", "de", "de-DE"), ("pt-PT", "pt-PT", "pt-PT"), ("pt-BR", "pt-BR", "pt-BR")];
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
                    Capturar(saida, itens, idioma);
                });
            }
        }
        finally
        {
            Translator.Reset();
        }
    }

    private static void Capturar(string saida, string[]? itens, string idioma)
    {
        using var fx = new EditorFixture();
        var editor = fx.Editor;
        var praia = Quadro("praia.jpg");
        var floresta = Quadro("floresta.jpg");
        foreach (var asset in editor.Timeline!.Project!.Media)
            editor.Library!.Find(asset.Id)?.SetPreview(asset.Name.StartsWith("Praia", StringComparison.OrdinalIgnoreCase) ? praia : floresta, TimelineFixture.Sine(12));
        editor.Preview!.Image = new DisplayFrame(praia);
        editor.Timeline.PlayheadSeconds = 3;

        if (Avalonia.Application.Current is { } app) app.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
        var view = new EditorView { Services = fx.Services, DataContext = editor };
        var window = new Window { Width = 1700, Height = 950, Content = view };
        window.Show();
        Pump();
        view.MostrarPropriedades(true);
        Pump();
        var abas = view.FindControl<TabControl>("AbasPropriedades")!;

        bool Quer(string nome) => itens is not { Length: > 0 } || itens.Contains(nome);
        void Foto2() => Foto();
        void Foto()
        {
            editor.Preview!.Image = new DisplayFrame(praia);
            Pump();
        }
        void Aba(string nome)
        {
            abas.SelectedItem = view.FindControl<TabItem>(nome);
            Pump();
        }
        void Secao(LibrarySection s)
        {
            editor.SelectedSection = s;
            Pump();
        }
        void Menu(int indice, string nome)
        {
            var principal = view.FindControl<Menu>("MenuPrincipal")!;
            var item = (MenuItem)principal.Items[indice]!;
            item.IsSubMenuOpen = true;
            Pump();
            Foto();
            Foto2(); Salvar(window, window, saida, nome);
            item.IsSubMenuOpen = false;
            Pump();
        }

        try
        {
            // Janela de edição (biblioteca, monitor, propriedades e linha do tempo).
            editor.Timeline.Select(fx.BeachClip, additive: false);
            Aba("AbaVideo");
            Secao(LibrarySection.Media);
            if (Quer("edicao")) { Foto2(); Salvar(window, window, saida, "edicao"); }
            if (Quer("importar")) { Foto2(); Salvar(window, window, saida, "importar"); }
            if (Quer("formatos")) { Foto2(); Salvar(window, view.FindControl<Control>("PainelBiblioteca")!, saida, "formatos"); }
            if (Quer("colocar")) { Foto2(); Salvar(window, window, saida, "colocar"); }
            if (Quer("ima")) Salvar(window, view.FindControl<Control>("AreaInferior")!, saida, "ima", alturaMaxima: 64);
            if (Quer("aba-video")) { Foto2(); Salvar(window, window, saida, "aba-video"); }
            if (Quer("menus")) Menu(4, "menus");
            if (Quer("camadas")) Menu(3, "camadas");
            if (Quer("abrir-existente")) Menu(0, "abrir-existente");

            if (Quer("organizar"))
            {
                var lista = view.FindControl<ListBox>("ListaMidias")!;
                lista.SelectedIndex = 0;
                Pump();
                if (lista.ContextMenu is { } menuLista)
                {
                    menuLista.Placement = PlacementMode.Bottom;
                    menuLista.PlacementRect = new Rect(70, 50, 1, 1);
                    menuLista.Open(lista);
                }
                Pump();
                Foto2(); Salvar(window, window, saida, "organizar");
                lista.ContextMenu?.Close();
                Pump();
            }
            if (Quer("mover"))
            {
                var linha = view.FindControl<Control>("LinhaDoTempo")!;
                if (linha.ContextMenu is { } menuLinha)
                {
                    menuLinha.Placement = PlacementMode.Bottom;
                    menuLinha.PlacementRect = new Rect(330, 40, 1, 1);
                    menuLinha.Open(linha);
                }
                Pump();
                Foto2(); Salvar(window, window, saida, "mover");
                linha.ContextMenu?.Close();
                Pump();
            }
            if (Quer("trilhas"))
            {
                var botao = view.FindControl<Button>("BotaoAdicionarTrilha")!;
                botao.Flyout?.ShowAt(botao);
                Pump();
                Foto2(); Salvar(window, window, saida, "trilhas");
                botao.Flyout?.Hide();
                Pump();
            }

            Secao(LibrarySection.Transitions);
            if (Quer("transicoes")) { Foto2(); Salvar(window, window, saida, "transicoes"); }
            Secao(LibrarySection.Effects);
            Aba("AbaEfeitos");
            if (Quer("efeitos")) { Foto2(); Salvar(window, window, saida, "efeitos"); }
            Secao(LibrarySection.Color);
            Aba("AbaCor");
            if (Quer("cor")) { Foto2(); Salvar(window, window, saida, "cor"); }
            Secao(LibrarySection.Graphics);
            if (Quer("graficos")) { Foto2(); Salvar(window, window, saida, "graficos"); }
            Secao(LibrarySection.Texts);
            Aba("AbaTexto");
            if (Quer("textos")) { Foto2(); Salvar(window, window, saida, "textos"); }

            Secao(LibrarySection.Media);
            Aba("AbaComposicao");
            if (Quer("mascaras")) { Foto2(); Salvar(window, window, saida, "mascaras"); }

            editor.Timeline.Select(fx.ForestAudioClip, additive: false);
            Aba("AbaAudio");
            if (Quer("aba-audio")) { Foto2(); Salvar(window, window, saida, "aba-audio"); }
            if (Quer("efeitos-audio"))
            {
                IrParaSecao(window, "Efeitos de áudio");
                Foto2(); Salvar(window, window, saida, "efeitos-audio");
            }

            // Painel de Propriedades recolhido: só a faixa de ícones, à direita.
            if (Quer("painel-recolhido"))
            {
                editor.Timeline.Select(fx.BeachClip, additive: false);
                view.MostrarPropriedades(false);
                Pump();
                Foto2(); Salvar(window, window, saida, "painel-recolhido");
                view.MostrarPropriedades(true);
                Pump();
            }

            // Assistente virtual aberto, com uma pergunta já respondida.
            if (Quer("assistente"))
            {
                view.MostrarAssistente(true);
                Pump();
                var painel = view.FindControl<Control>("Assistente")!;
                if (painel.DataContext is AssistantViewModel assistente)
                {
                    var pergunta = idioma switch
                    {
                        "en" => "How do I import a video?", "es" => "¿Cómo importo un vídeo?", "fr" => "Comment importer une vidéo ?",
                        "de" => "Wie importiere ich ein Video?", _ => "Como importo um vídeo?",
                    };
                    assistente.AskCommand.Execute(pergunta);
                    for (var i = 0; i < 300 && (assistente.IsBusy || assistente.Messages.Count < 2); i++)
                    {
                        Dispatcher.UIThread.RunJobs();
                        Thread.Sleep(10);
                    }
                    Pump();
                }
                Foto2(); Salvar(window, window, saida, "assistente");
                view.MostrarAssistente(false);
                Pump();
            }

            editor.Timeline.Select(fx.BeachClip, additive: false);
            Aba("AbaIa");
            if (Quer("ia")) { Foto2(); Salvar(window, window, saida, "ia"); }
            if (Quer("remover-fundo"))
            {
                IrParaSecao(window, "Fundo e pessoas");
                Foto2(); Salvar(window, window, saida, "remover-fundo");
            }
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Texto do título de seção (já traduzido) → rola o painel até ele, no topo da área rolável.</summary>
    private static void IrParaSecao(Window window, string titulo)
    {
        var alvo = window.GetVisualDescendants().OfType<TextBlock>().FirstOrDefault(t => t.IsEffectivelyVisible && t.Text == Translator.T(titulo));
        if (alvo is null) return;
        alvo.BringIntoView();
        Pump();
        if (alvo.FindAncestorOfType<ScrollViewer>() is { } rolagem && alvo.TranslatePoint(new Point(0, 0), rolagem) is { } p)
        {
            rolagem.Offset = new Vector(0, Math.Max(0, rolagem.Offset.Y + p.Y - 8));
            Pump();
        }
    }

    /// <summary>Captura a janela e grava um JPG de até 1500 px de largura, recortado na região do controle (ou a janela inteira).</summary>
    private static void Salvar(Window window, Control regiao, string pasta, string nome, double alturaMaxima = double.MaxValue)
    {
        var png = Ui.Capture(window, "editor-" + nome);
        using var origem = SKBitmap.Decode(png);
        SKBitmap recorte;
        if (ReferenceEquals(window, regiao)) recorte = origem.Copy();
        else
        {
            var topo = regiao.TranslatePoint(new Point(0, 0), window) ?? new Point(0, 0);
            var escala = origem.Width / window.Bounds.Width;
            var altura = Math.Min(regiao.Bounds.Height, alturaMaxima);
            var r = new SKRectI((int)(topo.X * escala), (int)(topo.Y * escala), (int)((topo.X + regiao.Bounds.Width) * escala), (int)((topo.Y + altura) * escala));
            r.Intersect(new SKRectI(0, 0, origem.Width, origem.Height));
            recorte = new SKBitmap(r.Width, r.Height);
            origem.ExtractSubset(recorte, r);
        }
        using (recorte)
        {
            var largura = Math.Min(recorte.Width, LarguraMaxima);
            var h = (int)Math.Round(recorte.Height * (largura / (double)recorte.Width));
            using var imagem = largura == recorte.Width ? recorte.Copy() : recorte.Resize(new SKImageInfo(largura, h), SKSamplingOptions.Default);
            using var final = SKImage.FromBitmap(imagem);
            using var dados = final.Encode(SKEncodedImageFormat.Jpeg, 85);
            File.WriteAllBytes(Path.Combine(pasta, nome + ".jpg"), dados.ToArray());
        }
    }
}
