// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Application.Export;
using MeuEditorDeVideo.Application.Languages;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Export;
using MeuEditorDeVideo.Desktop.Views.Dialogs;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.Export;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;
using MeuEditorDeVideo.Presentation.ViewModels.Media;
using MeuEditorDeVideo.Presentation.ViewModels.Timeline;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;

namespace MeuEditorDeVideo.DesktopTests;

public partial class CapturasDasPaginasDoSiteTests
{
    private static MediaTime S(double segundos) => MediaTime.FromSecondsApprox(segundos);

    /// <summary>O que cada captura mostra. O nome do arquivo é o usado no HTML das páginas (ver o LEIA-ME do site).</summary>
    private static void Roteiro(Estudio e)
    {
        Edicao(e);
        Composicao(e);
        Cor(e);
        Efeitos(e);
        Audio(e);
        IaLocal(e);
        Gravacao(e);
        Exportacao(e);
        Aplicativo(e);
        Central(e);
    }

    private static string Titulo(Estudio e) =>
        e.T("Férias no Brasil", "Holidays in Brazil", "Vacaciones en Brasil", "Vacances au Brésil", "Urlaub in Brasilien", "Férias no Brasil");

    /// <summary>Viagem: praia, floresta e casa em sequência, com transições, título e marcador.</summary>
    private static (Guid Praia, Guid Mata, Guid Casa, Guid Titulo) Viagem(Estudio e, double zoom = 44)
    {
        e.LimparLinhaDoTempo();
        var praia = e.Colocar("Praia.mp4", 0, 8, 8);
        var mata = e.Colocar("Floresta Amazônica.mp4", 8, 17, 8);
        var casa = e.Colocar("Casa.mp4", 16, 1, 7);
        var titulo = e.Texto(TextKind.Title, Titulo(e), 1, 5);
        e.Executar(new SetTransitionCommand(e.Seq.Id, praia, mata, TransitionKind.Dissolve, S(1)));
        e.Executar(new SetTransitionCommand(e.Seq.Id, mata, casa, TransitionKind.Circle, S(1)));
        e.Executar(new AddMarkerCommand(e.Seq.Id, S(12), ""));
        e.Editor.Timeline!.SetZoom(zoom, 0);
        return (praia, mata, casa, titulo);
    }

    private static void Edicao(Estudio e)
    {
        if (e.Quer("inicio-editor", "linha-do-tempo", "edicao-editor", "edicao-trilhas", "edicao-velocidade", "edicao-transicoes", "edicao-textos", "edicao-audio",
                "velocidade-editor", "velocidade-clipe", "velocidade-curva", "velocidade-transformacao"))
        {
            var (praia, mata, _, titulo) = Viagem(e);
            e.Colocar("Leitura.mp4", 10, 0.5, 4.5, trilha: 1, comAudio: false, preencher: false);
            var pip = e.Seq.Tracks.SelectMany(t => t.Clips).First(c => c.Start == S(10));
            e.Mudar(pip.Id, c => c with { Transform = c.Transform with { ScaleX = 0.62, ScaleY = 0.62, X = 700, Y = 170 } });
            e.Secao(LibrarySection.Media);
            e.Selecionar(praia);
            e.Aba("AbaVideo");
            e.IrPara(3);
            e.Tela("inicio-editor");

            // Linha do tempo alta: trilhas, transições, título e áudio.
            e.AlturaDaLinhaDoTempo(430);
            e.Editor.Timeline!.SetZoom(48, 0);
            e.IrPara(11.5);
            e.Selecionar(mata);
            e.Tela("edicao-editor");
            e.Recorte("linha-do-tempo", 0, 300, 1066);
            e.AlturaDaLinhaDoTempo(400);
            e.Editor.Timeline.SetZoom(38, 0);
            e.Recorte("edicao-trilhas", 0, 400, 888);
            e.AlturaDaLinhaDoTempo(300);
            e.Editor.Timeline.SetZoom(44, 0);

            e.Secao(LibrarySection.Transitions);
            e.Selecionar(mata);
            e.IrPara(16.05);
            e.Recorte("edicao-transicoes", 0, 40, 1195);

            e.Secao(LibrarySection.Texts);
            e.Selecionar(titulo);
            e.Aba("AbaTexto");
            e.IrPara(3);
            e.Recorte("edicao-textos", 565, 40, 1035);

            e.Secao(LibrarySection.Media);
            var audio = e.Seq.Tracks.First(t => t.Kind == TrackKind.Audio).Clips[0];
            e.Selecionar(audio.Id);
            e.Aba("AbaAudio");
            e.Recorte("edicao-audio", 565, 40, 1035);

            // Velocidade: curva no clipe da praia.
            e.Executar(new SetSpeedRampCommand(e.Seq.Id, praia, SpeedRamps.Presets[6].Points, "Lenta no meio", true));
            e.Selecionar(praia);
            e.Aba("AbaVideo");
            e.IrPara(4);
            e.IrParaTitulo("Velocidade");
            e.Tela("velocidade-editor");
            e.Recorte("velocidade-curva", 640, 40, 960);
            e.Recorte("edicao-velocidade", 850, 140, 750);
            e.Executar(new SetSpeedRampCommand(e.Seq.Id, praia, [], null));
            e.Executar(new SetClipSpeedCommand(e.Seq.Id, praia, new Rational(1, 2)));
            e.Selecionar(praia);
            e.IrPara(2);
            e.IrParaTitulo("Velocidade");
            e.Recorte("velocidade-clipe", 640, 40, 960);
            e.Executar(new SetClipSpeedCommand(e.Seq.Id, praia, Rational.One));
            e.Mudar(praia, c => c with { Transform = c.Transform with { ScaleX = 0.72, ScaleY = 0.72, RotationDegrees = -6, X = 60, Y = -20 } });
            e.Selecionar(praia);
            e.IrPara(0.5);
            e.IrParaTitulo("Transformação");
            e.Recorte("velocidade-transformacao", 640, 40, 960);
        }

        if (e.Quer("velocidade-keyframes"))
        {
            e.LimparLinhaDoTempo();
            var praia = e.Colocar("Praia.mp4", 0, 8, 10);
            e.Mudar(praia, c => c with
            {
                Keyframes = c.Keyframes
                    .SetItem(AnimatedProperty.Scale, [new Keyframe(S(0), 1), new Keyframe(S(3), 1.35), new Keyframe(S(7), 1.1)])
                    .SetItem(AnimatedProperty.X, [new Keyframe(S(0), 0), new Keyframe(S(3), -140), new Keyframe(S(7), 60)])
                    .SetItem(AnimatedProperty.Opacity, [new Keyframe(S(0), 0.2), new Keyframe(S(1), 1)]),
            });
            e.Editor.Timeline!.SetZoom(90, 0);
            e.Selecionar(praia);
            e.Aba("AbaVideo");
            e.IrPara(3);
            e.IrParaTitulo("Transformação");
            e.Recorte("velocidade-keyframes", 640, 40, 960);
        }

        if (e.Quer("velocidade-batidas"))
        {
            e.LimparLinhaDoTempo();
            e.Colocar("Praia.mp4", 0, 8, 12);
            var audio = e.Seq.Tracks.First(t => t.Kind == TrackKind.Audio).Clips[0];
            e.Executar(new AddMarkersCommand(e.Seq.Id, [.. Enumerable.Range(1, 11).Select(i => S(i * 1.05))]));
            e.AlturaDaLinhaDoTempo(360);
            e.Editor.Timeline!.SetZoom(72, 0);
            e.Selecionar(audio.Id);
            e.Aba("AbaAudio");
            e.IrPara(4.2);
            e.IrParaTitulo("Batidas");
            e.Recorte("velocidade-batidas", 640, 360, 960);
            e.AlturaDaLinhaDoTempo(300);
        }
    }

    private static void Composicao(Estudio e)
    {
        if (e.Quer("composicao-editor", "composicao-trilhas", "composicao-sobreposicao", "composicao-mascara", "composicao-formas", "composicao-opacidade"))
        {
            e.LimparLinhaDoTempo();
            var fundo = e.Colocar("Praia.mp4", 0, 8, 10);
            var janela = e.Colocar("Floresta Amazônica.mp4", 0, 17, 10, trilha: 1, comAudio: false);
            e.Mudar(janela, c => c with { Transform = c.Transform with { ScaleX = 0.42, ScaleY = 0.42, X = -480, Y = -230 } });
            var pessoa = e.Colocar("Leitura.mp4", 0, 0, 5, trilha: 2, comAudio: false, preencher: false);
            e.Mudar(pessoa, c => c with
            {
                Transform = c.Transform with { ScaleX = 1.1, ScaleY = 1.1, X = 560, Y = 120 },
                Masks = [new Mask { Id = Guid.NewGuid(), Name = Translator.T("Máscara"), Kind = MaskKind.Ellipse, Points = [new MaskPoint(0.04, 0.3), new MaskPoint(0.96, 0.84)], Feather = 0.01 }],
            });
            e.Texto(TextKind.LowerThird, Titulo(e) + "\n" + e.T("Praia, floresta e histórias", "Beach, forest and stories", "Playa, selva e historias", "Plage, forêt et récits", "Strand, Wald und Geschichten", "Praia, floresta e histórias"), 0, 10);
            e.Editor.Timeline!.SetZoom(86, 0);
            e.Secao(LibrarySection.Media);
            e.AlturaDaLinhaDoTempo(370);
            e.Selecionar(janela);
            e.Aba("AbaVideo");
            e.IrPara(3);
            e.Tela("composicao-editor");
            e.Recorte("composicao-trilhas", 0, 400, 888);
            e.AlturaDaLinhaDoTempo(300);
            e.Recorte("composicao-sobreposicao", 640, 40, 960);

            e.Selecionar(pessoa);
            e.Aba("AbaComposicao");
            e.IrPara(3);
            e.Editor.CompositionInspector!.SelectedMask = e.Editor.CompositionInspector.Masks.FirstOrDefault();
            e.Bombear();
            e.IrParaTitulo("Máscaras");
            e.Recorte("composicao-mascara", 640, 40, 960);
            e.IrParaTitulo("Combinação");
            e.Recorte("composicao-formas", 900, 40, 700);

            e.Mudar(janela, c => c with { Opacity = 0.65, Transform = Transform.Identity });
            e.Mudar(pessoa, c => c with { Enabled = false });
            e.Selecionar(janela);
            e.Aba("AbaVideo");
            e.IrPara(3);
            e.IrParaTitulo("Transformação");
            e.Recorte("composicao-opacidade", 640, 40, 960);
            _ = fundo;
        }

        if (e.Quer("composicao-composto"))
        {
            var (praia, mata, casa, _) = Viagem(e);
            e.Executar(new CreateCompoundClipCommand(e.Seq.Id, [praia, mata], e.T("Abertura", "Opening", "Apertura", "Ouverture", "Vorspann", "Abertura")));
            e.Executar(new AddAdjustmentLayerCommand(e.Seq.Id, S(2), S(8)));
            e.AlturaDaLinhaDoTempo(360);
            e.Editor.Timeline!.SetZoom(44, 0);
            e.IrPara(5);
            e.Selecionar(casa);
            e.Recorte("composicao-composto", 0, 400, 888);
            e.AlturaDaLinhaDoTempo(300);
        }
    }

    private static void Cor(Estudio e)
    {
        if (!e.Quer("cor-editor", "cor-ferramentas")) return;
        e.LimparLinhaDoTempo();
        var praia = e.Colocar("Praia.mp4", 0, 8, 10);
        e.Colocar("Floresta Amazônica.mp4", 10, 17, 8);
        e.Editor.Timeline!.SetZoom(56, 0);
        e.Selecionar(praia);
        e.Secao(LibrarySection.Color);
        e.Aba("AbaCor");
        e.Editor.Inspector!.ApplyColorPreset(ColorPresets.All.First(p => p.Name == "Quente").Id);
        e.Bombear();
        e.IrPara(3);
        e.Editor.Preview!.CompareMode = true;
        e.Editor.Preview.CompareSplit = 0.5;
        e.IrPara(3.2);
        e.Tela("cor-editor");
        e.Recorte("cor-ferramentas", 640, 40, 960);
        e.Editor.Preview.CompareMode = false;
        e.Bombear();
    }

    private static void Efeitos(Estudio e)
    {
        if (!e.Quer("efeitos-editor", "efeitos-cinema", "efeitos-filtros", "efeitos-foco", "efeitos-glitch", "efeitos-luz", "efeitos-paineis")) return;

        Guid Cena(string video, double de, params string[] predefinicoes)
        {
            e.LimparLinhaDoTempo();
            var id = e.Colocar(video, 0, de, 5);
            var efeitos = predefinicoes.SelectMany(p => VideoEffectPresets.All.First(x => x.Id == p).Build()).ToImmutableList();
            e.Mudar(id, c => c with { Effects = efeitos });
            e.Editor.Timeline!.SetZoom(150, 0);
            e.Selecionar(id);
            e.Aba("AbaEfeitos");
            e.IrPara(1.2);
            return id;
        }

        void Pilha(string nome, double y = 40)
        {
            var titulo = e.View.GetVisualDescendants().OfType<TextBlock>().FirstOrDefault(t => t.Name == "TituloPilha" && t.IsEffectivelyVisible);
            if (titulo?.Text is { Length: > 0 } texto) e.IrParaTitulo(texto);
            e.Recorte(nome, 640, y, 960);
        }

        e.Secao(LibrarySection.Effects);
        Cena("Floresta Amazônica.mp4", 46, "cinema.look", "luzes.raios");
        e.Tela("efeitos-editor");
        Cena("Floresta Amazônica.mp4", 46, "cinema.look", "cinema.graofino");
        Pilha("efeitos-cinema");
        Cena("Praia.mp4", 8, "cor.tiltshift");
        Pilha("efeitos-foco", 200);
        Cena("Leitura.mp4", 0.2, "tendencia.rgb", "sinal.interferencia");
        Pilha("efeitos-glitch", 200);
        Cena("Casa.mp4", 1, "ambiente.brasas", "luzes.varredura");
        Pilha("efeitos-luz");

        e.Secao(LibrarySection.Filters);
        e.LimparLinhaDoTempo();
        var praia = e.Colocar("Praia.mp4", 0, 8, 6);
        e.Mudar(praia, c => c with { Effects = [.. FilterPresets.All.First(f => f.Category == FilterPresets.Mono).Build()] });
        e.Selecionar(praia);
        e.IrPara(2);
        e.Recorte("efeitos-filtros", 0, 40, 1195);

        e.Secao(LibrarySection.Media);
        e.LimparLinhaDoTempo();
        var a = e.Colocar("Praia.mp4", 0, 8, 5, trilha: 0);
        var b = e.Colocar("Floresta Amazônica.mp4", 0, 46, 5, trilha: 1, comAudio: false);
        var c2 = e.Colocar("Leitura.mp4", 0, 0.2, 5, trilha: 2, comAudio: false);
        var d = e.Colocar("Casa.mp4", 0, 1, 5, trilha: 3, comAudio: false);
        e.Executar(new SplitScreenCommand(e.Seq.Id, [a, b, c2, d], SplitScreenLayouts.All.First(x => x.Cells.Count == 4).Id));
        e.Selecionar(b);
        e.Aba("AbaVideo");
        e.IrPara(2);
        e.Recorte("efeitos-paineis", 565, 40, 1035);
    }

    private static string[] Falas(Estudio e) => e.Idioma switch
    {
        "en" => ["Welcome to Rio de Janeiro.", "The sea is calm today.", "Then we head to the forest."],
        "es" => ["Bienvenidos a Río de Janeiro.", "Hoy el mar está tranquilo.", "Después, rumbo a la selva."],
        "fr" => ["Bienvenue à Rio de Janeiro.", "La mer est calme aujourd’hui.", "Ensuite, cap sur la forêt."],
        "de" => ["Willkommen in Rio de Janeiro.", "Das Meer ist heute ruhig.", "Danach geht es in den Wald."],
        "pt-PT" => ["Bem-vindos ao Rio de Janeiro.", "O mar está calmo hoje.", "Depois, seguimos para a floresta."],
        _ => ["Bem-vindos ao Rio de Janeiro.", "O mar está calmo hoje.", "Depois, seguimos para a floresta."],
    };

    private static string Narracao(Estudio e)
    {
        var origem = Environment.GetEnvironmentVariable("MED_NARRACAO") ?? throw new InvalidOperationException("Defina MED_NARRACAO (um .wav com fala).");
        var nome = e.T("Narração.wav", "Narration.wav", "Narración.wav", "Narration.wav", "Sprechertext.wav", "Narração.wav");
        var destino = Path.Combine(e.Raiz, nome);
        if (!File.Exists(destino)) File.Copy(origem, destino);
        return nome;
    }

    private static Guid ColocarAudio(Estudio e, string nome, double em, double duracao)
    {
        var asset = e.Importar(nome, e.Raiz);
        var trilha = e.Seq.Tracks.FirstOrDefault(t => t.Kind == TrackKind.Audio && t.Clips.Count == 0);
        if (trilha is null)
        {
            e.Executar(new AddTrackCommand(e.Seq.Id, TrackKind.Audio, Translator.T("Áudio") + " " + (e.Seq.Tracks.Count(t => t.Kind == TrackKind.Audio) + 1)));
            trilha = e.Seq.Tracks.Last(t => t.Kind == TrackKind.Audio);
        }
        e.Executar(new AddMediaToTimelineCommand(e.Seq.Id, asset.Id, null, trilha.Id, S(em), S(duracao)));
        var clipe = e.Seq.Tracks.First(t => t.Id == trilha.Id).Clips[^1];
        e.Mudar(clipe.Id, c => c with { Duration = S(Math.Min(duracao, asset.Duration.TotalSeconds)) });
        return clipe.Id;
    }

    private static void Audio(Estudio e)
    {
        if (!e.Quer("audio-editor", "audio-legendas", "audio-aprimorar", "audio-ruido", "audio-separar", "audio-narracao", "audio-editor-legendas", "audio-voz", "audio-mixer",
                "ia-local-legendas", "ia-local-voz", "ia-local-silencio")) return;
        e.LimparLinhaDoTempo();
        var praia = e.Colocar("Praia.mp4", 0, 8, 12, comAudio: false);
        var narracao = ColocarAudio(e, Narracao(e), 0, 12);
        var falas = Falas(e);
        for (var i = 0; i < falas.Length; i++) e.Texto(TextKind.Subtitle, falas[i], 0.4 + i * 3.6, 3.2);
        e.Secao(LibrarySection.Media);
        e.Editor.Timeline!.SetZoom(78, 0);
        e.Selecionar(narracao);
        e.Aba("AbaAudio");
        e.IrPara(5);
        e.Tela("audio-editor");
        e.Recorte("audio-legendas", 565, 318, 1035);

        e.Editor.AudioInspector!.AddEffect(EffectCatalog.Denoise);
        e.Bombear();
        e.IrParaTitulo("Adicionar efeito de áudio");
        e.Recorte("audio-ruido", 640, 360, 960);
        e.Mudar(narracao, c => c with { Effects = [] });
        e.Editor.AudioInspector.AddEffect(EffectCatalog.VoiceChanger);
        e.Bombear();
        e.IrParaTitulo("Adicionar efeito de áudio");
        e.Recorte("audio-voz", 640, 360, 960);
        e.Mudar(narracao, c => c with { Effects = [] });

        // Aba IA Local: voz, silêncios e legendas.
        var ia = e.Editor.AiInspector!;
        e.Selecionar(narracao);
        e.Aba("AbaIa");
        e.IrParaTitulo("Aprimorar voz");
        e.Recorte("audio-aprimorar", 640, 40, 960);
        e.IrParaTitulo("Voz");
        e.Recorte("ia-local-voz", 640, 40, 960);
        e.IrParaTitulo("Silêncios");
        e.Recorte("ia-local-silencio", 640, 360, 960);
        ia.SpeechAvailable = true;
        ia.SpeechStatus = "";
        e.Bombear();
        e.IrParaTitulo("Legendas automáticas");
        e.Recorte("ia-local-legendas", 640, 40, 960);

        if (e.Quer("audio-separar"))
        {
            // Salvo na pasta temporária: sem isso os áudios gerados iriam para a pasta Documentos do usuário.
            e.Esperar(e.Projetos.SaveAsAsync(Path.Combine(e.Raiz, "projeto.med")));
            e.Esperar(ia.IsolateVoiceCommand.ExecuteAsync(null));
            e.Bombear();
            e.AlturaDaLinhaDoTempo(430);
            e.IrPara(5);
            e.Recorte("audio-separar", 0, 400, 888);
            e.AlturaDaLinhaDoTempo(300);
            e.Editor.UndoCommand.Execute(null);
            e.Bombear();
        }

        var fala = new TextToSpeechWindow([e.T("Microsoft Maria - Portuguese (Brazil)", "Microsoft Zira - English (United States)", "Microsoft Helena - Spanish (Spain)",
            "Microsoft Hortense - French (France)", "Microsoft Hedda - German (Germany)", "Microsoft Helia - Portuguese (Portugal)")]);
        e.Dialogo(fala, "audio-narracao", 0.86, () => fala.GetVisualDescendants().OfType<TextBox>().First().Text = string.Join(" ", falas));
        if (e.Quer("audio-editor-legendas"))
            e.Dialogo(new SubtitleEditorWindow(new SubtitleEditorViewModel(e.Editor.Timeline!, e.Editor.TextLibrary!, e.Dialogos), e.Editor.UndoCommand, e.Editor.RedoCommand), "audio-editor-legendas");
        if (e.Quer("audio-mixer"))
            e.Dialogo(new MixerWindow(new MixerViewModel(e.Editor.Timeline!, e.Editor.Preview!), e.Editor.UndoCommand, e.Editor.RedoCommand), "audio-mixer", 0.85);
        _ = praia;
    }

    private static void IaLocal(Estudio e)
    {
        if (e.Quer("ia-local-assistente", "ia-local-assistente-resposta"))
        {
            Viagem(e);
            e.Secao(LibrarySection.Media);
            e.View.MostrarPropriedades(false);
            e.View.MostrarAssistente(true);
            e.Bombear();
            var painel = e.View.FindControl<Control>("Assistente")!;
            if (painel.DataContext is AssistantViewModel assistente)
            {
                assistente.AskCommand.Execute(e.T("Como removo o fundo de um vídeo?", "How do I remove the background from a video?", "¿Cómo quito el fondo de un vídeo?",
                    "Comment supprimer l’arrière-plan d’une vidéo ?", "Wie entferne ich den Hintergrund eines Videos?", "Como removo o fundo de um vídeo?"));
                e.Esperar(() => !assistente.IsBusy && assistente.Messages.Count >= 2, 60);
                // O aviso para instalar o modelo de linguagem sai da frente das respostas.
                var depois = painel.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => b.IsEffectivelyVisible && b.Content as string == Translator.T("Agora não"));
                depois?.Command?.Execute(depois.CommandParameter);
                e.Bombear();
            }
            e.IrPara(3);
            e.Tela("ia-local-assistente");
            var r = e.Regiao("Assistente");
            e.Recorte("ia-local-assistente-resposta", r.Right - 860, 40, 860);
            e.View.MostrarAssistente(false);
            e.View.MostrarPropriedades(true);
            e.Bombear();
        }

        if (e.Quer("ia-local-fundo"))
        {
            e.LimparLinhaDoTempo();
            e.Colocar("Praia.mp4", 0, 8, 5);
            var pessoa = e.Colocar("Leitura.mp4", 0, 0.2, 5, trilha: 1, comAudio: false, preencher: false);
            e.Mudar(pessoa, c => c with { Transform = c.Transform with { ScaleX = 1.6, ScaleY = 1.6, X = 250, Y = 60 } });
            e.Editor.Timeline!.SetZoom(150, 0);
            e.Selecionar(pessoa);
            e.Aba("AbaIa");
            e.Editor.AiInspector!.RemoveBackgroundCommand.Execute(null);
            e.Bombear();
            e.IrPara(2);
            e.Bombear(60);
            e.IrPara(2);
            e.IrParaTitulo("Fundo e pessoas");
            e.Recorte("ia-local-fundo", 640, 40, 960);
        }

        if (e.Quer("ia-local-pincel"))
        {
            e.LimparLinhaDoTempo();
            var casa = e.Colocar("Casa.mp4", 0, 1, 5);
            e.Editor.Timeline!.SetZoom(150, 0);
            e.Selecionar(casa);
            e.Aba("AbaComposicao");
            e.IrPara(2);
            var composicao = e.Editor.CompositionInspector!;
            composicao.StartSmartBrushCommand.Execute(null);
            Assert.True(e.Esperar(() => composicao.SmartBrushActive && !composicao.SmartBrushBusy, 120), "O pincel inteligente não abriu.");
            composicao.AddSmartPrompt(new MeuEditorDeVideo.Presentation.Media.PointD(0.62, 0.62), true);
            Assert.True(e.Esperar(() => composicao.SmartBrushHasMask, 60), "O pincel inteligente não achou o objeto.");
            e.Bombear();
            e.IrParaTitulo("Máscaras");
            e.Recorte("ia-local-pincel", 640, 40, 960);
            composicao.CancelSmartBrushCommand.Execute(null);
            e.Bombear();
        }

        if (e.Quer("ia-local-modelos"))
            e.JanelaRecortada(new ModelManagerWindow(new ModelManagerViewModel(e.Servicos.GetRequiredService<IModelRegistry>(), new DialogsFakes.MemorySettings(), e.Dialogos)), "ia-local-modelos", 0, 0, 0.74); // sem o caminho da pasta, que fica mais abaixo
    }

    /// <summary>Gravação de tela de exemplo: o próprio editor, com a câmera num canto; a segunda metade tem o zoom de 25% e o cursor em dobro.</summary>
    private static string GravacaoDeTela(Estudio e)
    {
        var nome = e.T("Gravação de tela.mp4", "Screen recording.mp4", "Grabación de pantalla.mp4", "Enregistrement d’écran.mp4", "Bildschirmaufnahme.mp4", "Gravação de ecrã.mp4");
        var destino = Path.Combine(e.Raiz, nome);
        if (File.Exists(destino)) return nome;
        Viagem(e);
        e.Secao(LibrarySection.Media);
        e.IrPara(3);
        var camera = Path.Combine(e.Raiz, "camera.png");
        Estudio.FFmpeg("-ss", "1", "-i", Path.Combine(Environment.GetEnvironmentVariable("MED_VIDEOS_DEMO")!, "Leitura.mp4"), "-frames:v", "1", "-vf", "crop=1950:1097:210:1250,scale=480:-2", camera);
        using var tela = e.FotoDoEditor();
        using var rosto = SKBitmap.Decode(camera);
        for (var parte = 0; parte < 2; parte++)
        {
            using var quadro = new SKBitmap(1920, 1080);
            using (var c = new SKCanvas(quadro))
            {
                var zoom = parte == 0 ? 1f : 1.25f;
                var (cx, cy) = (1190f, 520f); // o cursor, sobre o monitor do editor
                var (ox, oy) = (Math.Clamp(cx - 1920 / zoom / 2, 0, 1920 - 1920 / zoom), Math.Clamp(cy - 1080 / zoom / 2, 0, 1080 - 1080 / zoom));
                using var imagem = SKImage.FromBitmap(tela);
                var k = tela.Width / 1920f;
                c.DrawImage(imagem, new SKRect(ox * k, oy * k, (ox + 1920 / zoom) * k, (oy + 1080 / zoom) * k), new SKRect(0, 0, 1920, 1080), new SKSamplingOptions(SKCubicResampler.Mitchell), null);
                c.Save();
                c.Translate((cx - ox) * zoom, (cy - oy) * zoom);
                c.Scale(parte == 0 ? 1.6f : 3.2f);
                using var desenho = new SKPathBuilder();
                desenho.AddPoly([new(0, 0), new(0, 17), new(4, 13), new(7, 20), new(10, 19), new(7, 12), new(12, 12)], true);
                using var seta = desenho.Detach();
                using var preto = new SKPaint { Color = SKColors.Black, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };
                using var branco = new SKPaint { Color = SKColors.White, IsAntialias = true };
                c.DrawPath(seta, branco);
                c.DrawPath(seta, preto);
                c.Restore();
                using var foto = SKImage.FromBitmap(rosto);
                c.DrawImage(foto, SKRect.Create(1920 - 330 - 24, 1080 - 186 - 24, 330, 186), new SKSamplingOptions(SKCubicResampler.Mitchell), null);
            }
            using var final = SKImage.FromBitmap(quadro);
            using var png = final.Encode(SKEncodedImageFormat.Png, 100);
            File.WriteAllBytes(Path.Combine(e.Raiz, $"parte{parte}.png"), png.ToArray());
        }
        Estudio.FFmpeg("-loop", "1", "-t", "6", "-i", Path.Combine(e.Raiz, "parte0.png"), "-loop", "1", "-t", "6", "-i", Path.Combine(e.Raiz, "parte1.png"),
            "-i", Environment.GetEnvironmentVariable("MED_NARRACAO")!, "-filter_complex", "[0:v][1:v]concat=n=2:v=1:a=0,fps=30,format=yuv420p[v]", "-map", "[v]", "-map", "2:a",
            "-c:v", "libx264", "-crf", "16", "-c:a", "aac", "-t", "12", destino);
        e.LimparLinhaDoTempo();
        return nome;
    }

    private static void Gravacao(Estudio e)
    {
        if (!e.Quer("gravacao-janela", "gravacao-tela", "gravacao-arquivo", "gravacao-cursor", "gravacao-zoom", "gravacao-microfone", "gravacao-webcam", "gravacao-linha-do-tempo")) return;
        MeuEditorDeVideo.Desktop.Services.GlobalHotkeys.Current = new AtalhoGlobal();
        var nome = GravacaoDeTela(e);
        var asset = e.Importar(nome, e.Raiz);
        e.Executar(new SetMediaCategoryCommand([asset.Id], Translator.T("Gravações")));
        var audio = e.Seq.Tracks.First(t => t.Kind == TrackKind.Audio);
        var video = e.Seq.Tracks.First(t => t.Kind == TrackKind.Video);
        e.Executar(new AddMediaToTimelineCommand(e.Seq.Id, asset.Id, video.Id, audio.Id, S(0), S(5)));
        var clipe = e.Seq.Tracks.First(t => t.Kind == TrackKind.Video).Clips[0].Id;
        e.Editor.Timeline!.SetZoom(78, 0);
        e.Editor.Library!.SelectedItem = e.Editor.Library.Find(asset.Id);
        e.Secao(LibrarySection.Media);
        e.Selecionar(clipe);
        e.Aba("AbaMidia");
        e.IrPara(2);
        e.Recorte("gravacao-cursor", 725, 175, 460);
        e.Recorte("gravacao-arquivo", 0, 40, 960);
        e.Recorte("gravacao-webcam", 560, 100, 640);
        e.IrPara(8);
        e.Recorte("gravacao-zoom", 560, 100, 640);

        e.Dialogo(new ScreenRecordWindow(new GravadorDeExemplo(), Path.Combine(e.Raiz, nome), e.Servicos.GetService<ShortcutService>()), "gravacao-janela");
        ScreenRecordWindow Outra() => new(new GravadorDeExemplo(), Path.Combine(e.Raiz, nome), e.Servicos.GetService<ShortcutService>());
        if (e.Quer("gravacao-tela"))
        {
            var janela = Outra();
            e.Dialogo(janela, "gravacao-tela", 1.25, () =>
            {
                var combos = janela.GetVisualDescendants().OfType<ComboBox>().ToList();
                combos[1].SelectedIndex = 1; // Apenas uma janela
                e.Bombear();
                if (combos[2].ItemCount > 1) combos[2].SelectedIndex = 1;
            });
        }
        if (e.Quer("gravacao-microfone"))
        {
            var janela = Outra();
            e.Dialogo(janela, "gravacao-microfone", 1.25, () =>
            {
                foreach (var combo in janela.GetVisualDescendants().OfType<ComboBox>().Where(c => c.IsEffectivelyVisible))
                    if (combo.Items.Cast<object>().Any(i => i.ToString()!.Contains("USB", StringComparison.Ordinal))) combo.SelectedIndex = combo.ItemCount - 1;
            });
        }

        // Na linha do tempo: cortes, título e legenda sobre a gravação.
        e.Executar(new SplitClipsCommand(e.Seq.Id, S(6)));
        e.Texto(TextKind.LowerThird, e.T("Primeiros passos\nComo montar o seu vídeo", "First steps\nHow to build your video", "Primeros pasos\nCómo montar su vídeo",
            "Premiers pas\nComment monter votre vidéo", "Erste Schritte\nSo schneiden Sie Ihr Video", "Primeiros passos\nComo montar o seu vídeo"), 0.5, 5);
        e.AlturaDaLinhaDoTempo(340);
        e.IrPara(3);
        e.Recorte("gravacao-linha-do-tempo", 0, 228, 1195);
        e.AlturaDaLinhaDoTempo(300);
    }

    /// <summary>Como no Windows: os atalhos valem com outro programa em primeiro plano (aqui, sem registrar nada).</summary>
    private sealed class AtalhoGlobal : MeuEditorDeVideo.Desktop.Services.IGlobalHotkey
    {
        private readonly MeuEditorDeVideo.Desktop.Services.NoGlobalHotkey _nada = new();

        public bool IsGlobal => true;

        public IDisposable Register(MeuEditorDeVideo.Presentation.Input.MedKey key, Action pressed) => _nada.Register(key, pressed);

        public IDisposable Register(MeuEditorDeVideo.Presentation.Input.MedKey key, MeuEditorDeVideo.Presentation.Input.MedModifiers modifiers, Action pressed) => _nada.Register(key, modifiers, pressed);
    }

    /// <summary>Gravador sem dispositivos reais: telas, janelas, câmera e microfones de exemplo.</summary>
    private sealed class GravadorDeExemplo : MeuEditorDeVideo.Core.Media.IScreenRecorder
    {
        private readonly FakeScreenRecorder _base = new();

        public bool IsAvailable => true;

        public string? ScreenCaptureUnavailableReason => null;

        public IReadOnlyList<MeuEditorDeVideo.Core.Media.ScreenArea> Screens() => _base.Screens();

        public IReadOnlyList<MeuEditorDeVideo.Core.Media.CaptureWindow> Windows(MeuEditorDeVideo.Core.Media.ScreenArea? area) =>
            [new(1, "Meu Editor de Vídeos", "editor"), new(2, "PowerPoint", "slides")];

        public Task<MeuEditorDeVideo.Core.Media.CaptureDevices> ListDevicesAsync(CancellationToken ct = default) =>
            Task.FromResult(new MeuEditorDeVideo.Core.Media.CaptureDevices(["HD Webcam"], ["Realtek Audio", "USB Microphone"]));

        public Task<MeuEditorDeVideo.Core.Media.IScreenRecording> StartAsync(MeuEditorDeVideo.Core.Media.ScreenRecordingOptions options, CancellationToken ct = default) => _base.StartAsync(options, ct);
    }

    private static void Exportacao(Estudio e)
    {
        if (e.Quer("exportacao-janela", "exportacao-perfis", "exportacao-formatos", "exportacao-qualidade"))
        {
            Viagem(e);
            e.IrPara(3);
            ExportWindow Janela(string modelo)
            {
                var vm = new ExportViewModel(e.Servicos.GetRequiredService<IExportTemplateStore>(), Stub.Of<IRenderQueueService>(), e.Servicos.GetRequiredService<IRenderEngine>(), e.Dialogos,
                    new DialogsFakes.MemorySettings(new AppSettings { DefaultExportDirectory = "D:\\" + Translator.T("Exportações") }), e.Projetos, MediaTime.Zero);
                var janela = new ExportWindow(vm);
                e.Bombear(20);
                vm.SelectedTemplate = vm.Templates.FirstOrDefault(t => t.Template.Name.Contains(modelo, StringComparison.OrdinalIgnoreCase)) ?? vm.Templates.First();
                return janela;
            }
            // A janela abre com o foco no nome do arquivo, no fim do formulário: rola até a parte que interessa.
            static void Rolar(ExportWindow janela, double ate, Action<ExportWindow, Action> foto) => foto(janela, () =>
            {
                foreach (var r in janela.GetVisualDescendants().OfType<ScrollViewer>().Where(r => r.Extent.Height > r.Viewport.Height + 20 && r.FindAncestorOfType<ListBox>() is null)) r.Offset = new Vector(0, ate);
            });
            if (e.Quer("exportacao-janela")) Rolar(Janela("YouTube"), 0, (j, r) => e.Dialogo(j, "exportacao-janela", antes: r));
            if (e.Quer("exportacao-perfis")) Rolar(Janela("Reels"), 0, (j, r) => e.JanelaRecortada(j, "exportacao-perfis", 0, 0, 760, r));
            if (e.Quer("exportacao-formatos")) Rolar(Janela("YouTube"), 0, (j, r) => e.JanelaRecortada(j, "exportacao-formatos", 250, 0, 640, r));
            if (e.Quer("exportacao-qualidade")) Rolar(Janela("TikTok"), 230, (j, r) => e.JanelaRecortada(j, "exportacao-qualidade", 250, 60, 640, r));
        }

        if (e.Quer("exportacao-fila"))
        {
            RenderJob Trabalho(string nome, RenderJobStatus estado, string modelo) => new()
            {
                Id = Guid.NewGuid(), Name = nome, OutputPath = "D:\\" + Translator.T("Exportações") + "\\" + nome + ".mp4", Settings = new ExportSettings(), TemplateName = modelo, Status = estado,
                Files = estado == RenderJobStatus.Completed ? ["D:\\" + nome + ".mp4"] : [], CreatedAt = DateTimeOffset.Now,
            };
            var trabalhos = new List<RenderJob>
            {
                Trabalho(Titulo(e), RenderJobStatus.Running, "YouTube"), Trabalho(Titulo(e) + " - Reels", RenderJobStatus.Queued, "Instagram Reels"),
                Trabalho(Titulo(e) + " - TikTok", RenderJobStatus.Completed, "TikTok"),
            };
            var fila = new RenderQueueViewModel(Stub.Of<IRenderQueueService>(s => s.Returns(nameof(IRenderQueueService.Jobs), trabalhos)));
            fila.Jobs[0].Apply(new RenderProgress(RenderStage.Encoding, 0.62, 428, 690, 72, TimeSpan.FromSeconds(6), TimeSpan.FromSeconds(4), 1, 1));
            e.Dialogo(new RenderQueueWindow(fila), "exportacao-fila", 0.9);
        }

        if (e.Quer("exportacao-projetos"))
        {
            var vm = new NewProjectViewModel(e.Dialogos, new DialogsFakes.MemorySettings(new AppSettings { DefaultProjectsDirectory = "D:\\" + Translator.T("Projetos") })) { Name = Titulo(e) };
            e.Dialogo(new NewProjectWindow(vm), "exportacao-projetos");
        }

        if (e.Quer("exportacao-biblioteca", "exportacao-seguranca"))
        {
            Viagem(e);
            foreach (var v in (string[])["Leitura.mp4", "Balança.mp4", "Dois pés na janela.mp4"]) e.Importar(v);
            e.Importar(Narracao(e), e.Raiz);
            e.Secao(LibrarySection.Media);
            e.IrPara(3);
            e.Recorte("exportacao-biblioteca", 0, 40, 900);
            var menu = e.View.FindControl<Menu>("MenuPrincipal")!;
            var arquivo = (MenuItem)menu.Items[0]!;
            arquivo.IsSubMenuOpen = true;
            e.Bombear();
            e.Recorte("exportacao-seguranca", 0, 0, 900);
            arquivo.IsSubMenuOpen = false;
            e.Bombear();
        }
    }

    private static void Aplicativo(Estudio e)
    {
        SettingsWindow Configuracoes(int aba)
        {
            var hardware = Stub.Of<IHardwareInfoService>(s => s.On(nameof(IHardwareInfoService.Get), _ => new HardwareInfo
            {
                CpuName = "AMD Ryzen 7", LogicalProcessors = 16, TotalMemoryBytes = 32L << 30, AvailableMemoryBytes = 20L << 30,
                Gpus = [new GpuInfo("NVIDIA GeForce RTX", 8L << 30, true)], Disks = [new DiskInfo("Cache", "C:\\", 420L << 30, 1000L << 30)],
                HardwareEncoders = ["NVIDIA NVENC (GPU): H.264, H.265, AV1"], HardwareDecoding = true,
            }));
            var cache = Stub.Of<ICacheMaintenance>(s => s.On(nameof(ICacheMaintenance.Measure), _ => new List<CacheUsage>()));
            var paths = Stub.Of<IAppPaths>(s => s.Returns(nameof(IAppPaths.Cache), "C:\\cache").Returns(nameof(IAppPaths.AiModels), "C:\\ai-models"));
            var vm = new SettingsViewModel(new DialogsFakes.MemorySettings(new AppSettings
            {
                UserName = e.T("Maria", "Mary", "María", "Marie", "Maria", "Maria"), Language = e.Idioma,
                DefaultProjectsDirectory = "D:\\" + Translator.T("Projetos"), DefaultExportDirectory = "D:\\" + Translator.T("Exportações"),
            }), e.Dialogos, Stub.Of<IThemeService>(), hardware, cache, paths);
            var janela = new SettingsWindow(vm);
            janela.Opened += (_, _) => janela.FindControl<TabControl>("Abas")!.SelectedIndex = aba;
            return janela;
        }

        if (e.Quer("aplicativo-configuracoes", "aplicativo-desempenho", "aplicativo-atualizacao", "aplicativo-idiomas", "aplicativo-sobre"))
        {
            Viagem(e);
            e.IrPara(3);
        }
        if (e.Quer("aplicativo-configuracoes")) e.Dialogo(Configuracoes(0), "aplicativo-configuracoes");
        if (e.Quer("aplicativo-desempenho")) e.Dialogo(Configuracoes(1), "aplicativo-desempenho", 0.96, () => e.Bombear(20));
        if (e.Quer("aplicativo-atualizacao")) e.Dialogo(UpdateWindow.CreateUpToDate(), "aplicativo-atualizacao", 0.62);
        if (e.Quer("aplicativo-sobre")) e.Dialogo(new AboutWindow(new AboutViewModel()), "aplicativo-sobre");
        if (e.Quer("aplicativo-idiomas")) e.Dialogo(new LanguagePacksWindow(new LanguagePacksViewModel(e.Servicos.GetRequiredService<LanguagePackInstaller>())), "aplicativo-idiomas", 0.9, () => e.Bombear(20));

        if (e.Quer("aplicativo-claro", "aplicativo-local"))
        {
            var (praia, _, _, _) = Viagem(e);
            e.Secao(LibrarySection.Media);
            e.Selecionar(praia);
            e.Aba("AbaVideo");
            e.IrPara(5);
            e.Recorte("aplicativo-local", 0, 0, 1195);
            Avalonia.Application.Current!.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light;
            e.Bombear(20);
            e.IrPara(3);
            e.Tela("aplicativo-claro");
            Avalonia.Application.Current.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
            e.Bombear(20);
        }
    }
}
