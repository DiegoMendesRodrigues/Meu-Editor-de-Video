// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Desktop.Views.AI;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.DesktopTests;

public partial class CapturasDasPaginasDoSiteTests
{
    /// <summary>Central de IA (catálogo real; contas, tarefas e consumo de exemplo, sem rede) e a aba IA Remota do editor.</summary>
    private static void Central(Estudio e)
    {
        if (!e.Quer("central-visao-geral", "central-provedores", "central-chave", "central-catalogo", "central-modelo", "central-provedores-lista", "central-comparador", "central-historico",
                "geracao-catalogo", "geracao-modelos", "geracao-imagem", "geracao-video", "geracao-referencia", "geracao-parametros", "geracao-tarefas", "geracao-biblioteca",
                "animacao-editor", "animacao-modelos", "animacao-imagem", "animacao-prompt", "animacao-camera", "animacao-saida", "animacao-tarefas", "animacao-linha-do-tempo",
                "simulador", "audio-catalogo", "aplicativo-dados")) return;

        var ia = Path.Combine(Repo(), "website", "assets", "ia-remota");
        var (video, imagem) = (Path.Combine(ia, "exemplo-video-ia.mp4"), Path.Combine(ia, "exemplo-imagem-ia.jpg"));
        var fonte = new CapturasDoManualTests.FonteDeExemplo(e.Servicos.GetRequiredService<ICentralDeIaFonte>());
        var provedores = fonte.Providers.ProviderIds.Where(id => fonte.Catalog.Providers.Any(p => p.Id == id)).ToArray();
        var configuracoes = new DialogsFakes.MemorySettings(new AppSettings
        {
            CloudAi = new CloudAiSettings { Enabled = true, EnabledProviders = provedores, PerJobLimit = 5m, DailyLimit = 20m, MonthlyLimit = 100m, BudgetCurrency = "USD", InfoNoticeDismissed = true },
        });
        var consumo = new InMemoryCloudUsageStore();
        var tarefas = new InMemoryCloudJobStore();
        var biblioteca = new ResultLibrary(() => Path.Combine(e.Raiz, "projetos"));
        biblioteca.EnsureFolders(fonte.Catalog.Providers.Select(p => p.Name));
        Directory.CreateDirectory(Path.Combine(e.Raiz, "trabalho"));
        CapturasDoManualTests.Semear(fonte, biblioteca, consumo, tarefas, Path.Combine(e.Raiz, "trabalho"), video, imagem, extras: true);
        tarefas.Save([.. tarefas.Load().Where(t => t.Status != AiJobStatus.Failed)]);
        var servico = new CentralDeIaServico(fonte, configuracoes, e.Dialogos, new CapturasDoManualTests.MemorySecrets(), consumo, tarefas, clock: null,
            importer: null, timeline: null, resultsRoot: Path.Combine(e.Raiz, "resultados"), pollInterval: TimeSpan.FromHours(1),
            projects: e.Projetos, library: biblioteca, thumbnails: e.Servicos.GetRequiredService<IThumbnailProvider>());
        foreach (var id in provedores) e.Esperar(servico.TestConnectionAsync(id));

        var pagina = new CentralDeIaViewModel(servico, new CapturasDoManualTests.NoNavigation(), e.Servicos);
        var janela = new Window { Width = 1500, Height = 844, Content = new CentralDeIaView { DataContext = pagina } };
        janela.SetRenderScaling(Escala);
        janela.Show();
        pagina.OnNavigatedTo();

        void Mostrar(SecaoCentralDeIaViewModel secao)
        {
            pagina.Show(secao);
            e.Bombear(20);
        }
        void Foto(string nome, double x = 0, double y = 0, double largura = 1500) => e.Outra(janela, nome, new Rect(x, y, largura, largura * 844 / 1500));
        void Filtrar(string? capacidade = null, string? categoria = null, string? modelo = null)
        {
            foreach (var f in pagina.Catalog.CapabilityFilters) f.IsChecked = f.Key == capacidade;
            foreach (var f in pagina.Catalog.CategoryFilters) f.IsChecked = f.Key == categoria;
            e.Bombear();
            pagina.Catalog.SelectedRow = (modelo is null ? null : pagina.Catalog.Rows.FirstOrDefault(r => r.Name.Contains(modelo, StringComparison.OrdinalIgnoreCase))) ?? pagina.Catalog.Rows.First();
            e.Bombear();
            if (pagina.Catalog.Detail is { } detalhe) detalhe.SelectedAccess = detalhe.OrderedAccesses.FirstOrDefault(x => x.Info.Price is not null) ?? detalhe.SelectedAccess;
            e.Bombear(20);
        }
        void Escrever(string texto)
        {
            var campo = janela.GetVisualDescendants().OfType<TextBox>().FirstOrDefault(t => t.IsEffectivelyVisible && t.AcceptsReturn);
            if (campo is not null) campo.Text = texto;
            e.Bombear();
        }
        // Formulário do modelo: a coluna da direita do catálogo.
        void Formulario(string nome, double rolar = 0)
        {
            if (rolar > 0 && janela.GetVisualDescendants().OfType<ScrollViewer>().Where(s => s.IsEffectivelyVisible && s.Extent.Height > s.Viewport.Height + 40)
                    .OrderByDescending(s => s.TranslatePoint(default, janela)?.X ?? 0).FirstOrDefault() is { } rolagem)
            {
                rolagem.Offset = new Vector(0, Math.Min(rolar, rolagem.Extent.Height - rolagem.Viewport.Height));
                e.Bombear();
            }
            Foto(nome, 600, 90, 900);
        }

        var andando = e.T("Duas pessoas andando na praia ao entardecer, luz dourada, câmera acompanhando de lado", "Two people walking on the beach at sunset, golden light, camera tracking from the side",
            "Dos personas caminando por la playa al atardecer, luz dorada, cámara siguiéndolas de lado", "Deux personnes marchant sur la plage au coucher du soleil, lumière dorée, caméra qui les suit de côté",
            "Zwei Personen gehen bei Sonnenuntergang am Strand, goldenes Licht, Kamera begleitet sie von der Seite", "Duas pessoas a caminhar na praia ao entardecer, luz dourada, câmara a acompanhar de lado");
        var retrato = e.T("Retrato de uma jovem em uma trilha na floresta, luz natural, fotografia realista", "Portrait of a young woman on a forest trail, natural light, realistic photograph",
            "Retrato de una joven en un sendero del bosque, luz natural, fotografía realista", "Portrait d’une jeune femme sur un sentier en forêt, lumière naturelle, photographie réaliste",
            "Porträt einer jungen Frau auf einem Waldweg, natürliches Licht, realistisches Foto", "Retrato de uma jovem num trilho na floresta, luz natural, fotografia realista");
        var movimento = e.T("As folhas e os cabelos balançam com o vento, e a câmera se aproxima devagar", "The leaves and her hair sway in the wind, and the camera slowly moves in",
            "Las hojas y el cabello se mueven con el viento y la cámara se acerca despacio", "Les feuilles et les cheveux bougent au vent, et la caméra se rapproche lentement",
            "Die Blätter und das Haar bewegen sich im Wind, und die Kamera fährt langsam heran", "As folhas e o cabelo balançam com o vento, e a câmara aproxima-se devagar");
        try
        {
            Mostrar(pagina.Overview);
            Foto("central-visao-geral");
            Mostrar(pagina.Providers);
            Foto("central-provedores");
            Foto("central-chave", 0, 120, 800);
            if (janela.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault(s => s.IsEffectivelyVisible && s.Extent.Height > s.Viewport.Height + 40) is { } lista)
            {
                lista.Offset = new Vector(0, 560);
                e.Bombear();
            }
            Foto("central-provedores-lista", 0, 0, 1200);
            Mostrar(pagina.Catalog);
            Filtrar(modelo: "Seedance 2.0 Mini");
            Foto("central-catalogo");
            Formulario("central-modelo");
            Filtrar(categoria: pagina.Catalog.CategoryFilters.FirstOrDefault(c => c.Key.Contains("video", StringComparison.OrdinalIgnoreCase))?.Key, modelo: "Seedance 2.0 Mini");
            Escrever(andando);
            Foto("geracao-catalogo");
            Foto("geracao-modelos", 0, 60, 900);
            Formulario("geracao-video");
            Formulario("geracao-parametros", 420);
            Filtrar("text-to-image", modelo: "Nano Banana 2");
            Escrever(retrato);
            Formulario("geracao-imagem");
            Filtrar("image-to-video", modelo: "Seedance 2.0 Mini");
            Escrever(movimento);
            Foto("animacao-modelos", 0, 60, 900);
            Formulario("animacao-camera");
            Formulario("geracao-referencia", 170);
            Filtrar(categoria: pagina.Catalog.CategoryFilters.FirstOrDefault(c => c.Key.Contains("audio", StringComparison.OrdinalIgnoreCase))?.Key);
            Foto("audio-catalogo", 0, 60, 1100);
            Filtrar();
            pagina.Comparer.SelectedCapability = pagina.Comparer.Capabilities.FirstOrDefault(c => c == "text-to-video") ?? pagina.Comparer.Capabilities[0];
            Mostrar(pagina.Comparer);
            Foto("central-comparador");
            pagina.Simulator.Selected = pagina.Simulator.Options.FirstOrDefault(o => o.Model.Name.Contains("Seedance 2.0 Mini", StringComparison.OrdinalIgnoreCase)) ?? pagina.Simulator.Options[0];
            Mostrar(pagina.Simulator);
            Foto("simulador", 0, 0, 1100);
            Foto("animacao-saida", 0, 60, 760);
            Mostrar(pagina.History);
            Foto("central-historico");
            Mostrar(pagina.Jobs);
            Foto("geracao-tarefas");
            Foto("animacao-tarefas", 0, 80, 900);
            Mostrar(pagina.Library);
            Foto("geracao-biblioteca");
            Mostrar(pagina.Settings);
            Foto("aplicativo-dados", 0, 0, 1060);
        }
        finally
        {
            pagina.OnNavigatedFrom();
            janela.Close();
            e.Bombear();
        }

        if (!e.Quer("animacao-editor", "animacao-imagem", "animacao-prompt", "animacao-linha-do-tempo")) return;

        // No editor: a imagem gerada na linha do tempo e o cartão "Animar esta imagem".
        e.LimparLinhaDoTempo();
        var nomeDaImagem = e.T("Retrato na floresta.jpg", "Forest portrait.jpg", "Retrato en el bosque.jpg", "Portrait en forêt.jpg", "Porträt im Wald.jpg", "Retrato na floresta.jpg");
        File.Copy(imagem, Path.Combine(e.Raiz, nomeDaImagem), true);
        var foto = e.Importar(nomeDaImagem, e.Raiz);
        var trilha = e.Seq.Tracks.First(t => t.Kind == TrackKind.Video).Id;
        e.Executar(new AddMediaToTimelineCommand(e.Seq.Id, foto.Id, trilha, null, S(0), S(5)));
        var clipe = e.Seq.Tracks.SelectMany(t => t.Clips).First().Id;
        var zoom = Math.Max(1, 1920.0 / foto.Width * foto.Height / 1080.0);
        e.Mudar(clipe, c => c with { Transform = c.Transform with { ScaleX = zoom, ScaleY = zoom } });
        e.Editor.IaRemota?.Dispose();
        using var vm = new IaRemotaEditorViewModel(servico, e.Editor.Timeline!, e.Editor.Library!, new CapturasDoManualTests.NoNavigation(), e.Servicos);
        e.Editor.IaRemota = vm;
        e.Editor.Timeline!.SetZoom(120, 0);
        e.Secao(LibrarySection.Media);
        e.Selecionar(clipe);
        e.Aba("AbaIaRemota");
        vm.Animar.SelectedOption = vm.Animar.Options.FirstOrDefault(o => o.ToString().Contains("Seedance 2.0 Mini", StringComparison.OrdinalIgnoreCase)) ?? vm.Animar.Options.FirstOrDefault();
        vm.Animar.Prompt = movimento;
        e.IrPara(2);
        e.Tela("animacao-editor");
        e.Recorte("animacao-imagem", 0, 40, 1195);
        e.Recorte("animacao-prompt", 820, 60, 780);

        var nomeDoVideo = e.T("Passeio na praia.mp4", "Walk on the beach.mp4", "Paseo por la playa.mp4", "Promenade sur la plage.mp4", "Strandspaziergang.mp4", "Passeio na praia.mp4");
        File.Copy(video, Path.Combine(e.Raiz, nomeDoVideo), true);
        var gerado = e.Importar(nomeDoVideo, e.Raiz);
        e.Executar(new AddMediaToTimelineCommand(e.Seq.Id, gerado.Id, trilha, gerado.Info?.AudioCodec is null ? null : e.Seq.Tracks.First(t => t.Kind == TrackKind.Audio).Id, S(5), S(5)));
        e.AlturaDaLinhaDoTempo(330);
        e.Editor.Timeline.SetZoom(90, 0);
        e.IrPara(6.5);
        e.Recorte("animacao-linha-do-tempo", 0, 228, 1195);
        e.AlturaDaLinhaDoTempo(300);
        e.Editor.IaRemota = null;
        e.Bombear();
    }
}
