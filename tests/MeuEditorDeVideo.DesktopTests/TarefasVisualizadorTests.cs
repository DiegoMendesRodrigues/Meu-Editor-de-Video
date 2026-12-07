// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Desktop.Views.AI;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Página Tarefas: cartão da tarefa (tipo e nome do arquivo, botões na ordem pedida) e visualizador de testes com linha de tarefas.</summary>
public class TarefasVisualizadorTests
{
    private sealed class NoNavigation : INavigationService
    {
        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel { }
    }

    private static Button ButtonNamed(Control root, string name) =>
        root.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == name);

    [Fact]
    public void Tarefa_mostra_arquivo_gerado_botoes_alinhados_e_o_visualizador()
    {
        using var fixture = new TimelineFixture();
        Ui.Run(() =>
        {
            var now = DateTimeOffset.UtcNow;
            var jobs = new InMemoryCloudJobStore();
            jobs.Save([new AiJobRecord
            {
                Id = Guid.NewGuid(), ProviderId = "prov-alfa", ModelId = "modelo-video", CapabilityId = "text-to-video", Status = AiJobStatus.Completed,
                CreatedAt = now, UpdatedAt = now, ProviderTaskId = "t1", EstimatedCost = 0.0026m, ResultFileName = "farol-ao-amanhecer.mp4", ResultMediaKind = "Video",
            }]);
            var settings = new DialogsFakes.MemorySettings(new AppSettings { CloudAi = new CloudAiSettings { Enabled = true, EnabledProviders = ["prov-alfa"] } });
            var servico = new CentralDeIaServico(new CentralDeIaFonteDeTeste(), settings, new FakeDialogService(), jobs: jobs, projects: fixture.Projects);
            var page = new CentralDeIaViewModel(servico, new NoNavigation(), fixture.Services);
            var window = new Window { Width = 1600, Height = 950, Content = new CentralDeIaView { DataContext = page } };
            page.OnNavigatedTo();
            page.Show(page.Jobs);
            window.Show();
            Dispatcher.UIThread.RunJobs();
            try
            {
                var texts = window.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text).ToList();
                Assert.Contains("Vídeo · farol-ao-amanhecer.mp4", texts);
                Assert.Contains("Visualizador de testes", texts);
                Assert.Contains("Linha de tarefas", texts);

                var cancelar = ButtonNamed(window, "Cancelar tarefa");
                var excluir = ButtonNamed(window, "Excluir tarefa do histórico");
                var tarefas = ButtonNamed(window, "Inserir o resultado na linha de tarefas do visualizador");
                var tempo = ButtonNamed(window, "Inserir o resultado na linha do tempo");
                Assert.Equal(cancelar.Bounds.Width, excluir.Bounds.Width, 1);
                Assert.True(cancelar.TranslatePoint(new Point(0, 0), window)!.Value.X < excluir.TranslatePoint(new Point(0, 0), window)!.Value.X); // Cancelar à esquerda
                var yExcluir = excluir.TranslatePoint(new Point(0, 0), window)!.Value.Y;
                var yTarefas = tarefas.TranslatePoint(new Point(0, 0), window)!.Value.Y;
                var yTempo = tempo.TranslatePoint(new Point(0, 0), window)!.Value.Y;
                Assert.True(yExcluir < yTarefas && yTarefas < yTempo); // ordem de cima para baixo
                Assert.True(tarefas.IsEnabled);
                Assert.True(tempo.IsEnabled);
                Ui.Capture(window, "tarefas-visualizador");
            }
            finally
            {
                page.OnNavigatedFrom();
                window.Close();
            }
        });
    }

    [Fact]
    public void Biblioteca_lista_os_resultados_com_botoes_e_mostra_o_visualizador()
    {
        using var fixture = new TimelineFixture();
        var root = Path.Combine(Path.GetTempPath(), "biblioteca-tela " + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            Directory.CreateDirectory(root);
            var library = new ResultLibrary(() => root);
            var file = Path.Combine(root, "runware-6a7768eb.mp4");
            File.WriteAllBytes(file, [1, 2, 3]);
            library.Add(file, "Video", DateTimeOffset.Now, "prov-alfa", "Provedor Alfa (fictício)", "modelo-video", "Vídeo Exemplo 1", Guid.NewGuid(), "text-to-video", null);
            Ui.Run(() =>
            {
                var settings = new DialogsFakes.MemorySettings(new AppSettings());
                var servico = new CentralDeIaServico(new CentralDeIaFonteDeTeste(), settings, new FakeDialogService(), projects: fixture.Projects, library: library);
                var page = new CentralDeIaViewModel(servico, new NoNavigation(), fixture.Services);
                var window = new Window { Width = 1600, Height = 950, Content = new CentralDeIaView { DataContext = page } };
                page.OnNavigatedTo();
                page.Show(page.Library);
                window.Show();
                Dispatcher.UIThread.RunJobs();
                try
                {
                    Assert.Equal(["Visão geral", "Biblioteca", "Provedores", "Catálogo de modelos", "Comparador", "Simulador de custos", "Histórico de consumo", "Tarefas", "Configurações de IA"],
                        page.Sections.Select(s => s.Title));
                    var texts = window.GetVisualDescendants().OfType<TextBlock>().Where(x => x.IsEffectivelyVisible).Select(x => x.Text).ToList();
                    Assert.Contains("Biblioteca de resultados das IAs", texts);
                    Assert.Contains("Vídeo Exemplo 1 - Provedor Alfa (fictício) - Vídeo - runware-6a7768eb.mp4", texts);
                    Assert.Contains("Visualizador de testes", texts);
                    Assert.Equal(["(1) Todos os tipos", "(1) Vídeo", "(0) Áudio", "(0) Imagem", "(0) GIF animado", "(0) Texto"], page.Library.KindOptions.Select(o => o.ToString()));
                    // "(quantidade)": 2 pt menor que o nome e azul escuro
                    var combo = window.GetVisualDescendants().OfType<ComboBox>().First(c => AutomationProperties.GetName(c) == "Filtrar a biblioteca por tipo");
                    var count = combo.GetVisualDescendants().OfType<TextBlock>().First(x => x.Text == "(1)");
                    var name = combo.GetVisualDescendants().OfType<TextBlock>().First(x => x.Text == "Todos os tipos");
                    Assert.Equal(name.FontSize - 2, count.FontSize);
                    Assert.NotNull(count.Foreground);

                    // escolher um tipo mantém a escolha visível na caixa (a lista de opções não é refeita)
                    var video = page.Library.KindOptions[1];
                    combo.SelectedItem = video;
                    Dispatcher.UIThread.RunJobs();
                    Assert.Same(video, page.Library.SelectedKind);
                    Assert.Same(video, combo.SelectedItem);
                    Assert.Contains(combo.GetVisualDescendants().OfType<TextBlock>(), x => x.Text == "Vídeo" && x.IsEffectivelyVisible);
                    Assert.Single(page.Library.Items);
                    var audio = page.Library.KindOptions[2];
                    combo.SelectedItem = audio;
                    Dispatcher.UIThread.RunJobs();
                    Assert.Same(audio, combo.SelectedItem);
                    Assert.Empty(page.Library.Items);
                    combo.SelectedItem = page.Library.KindOptions[0];
                    Dispatcher.UIThread.RunJobs();
                    ButtonNamed(window, "Excluir da biblioteca");
                    Assert.True(ButtonNamed(window, "Inserir o resultado na linha da biblioteca").IsEnabled);
                    Assert.True(ButtonNamed(window, "Inserir o resultado na linha do tempo").IsEnabled);
                    Ui.Capture(window, "biblioteca-de-resultados");
                }
                finally
                {
                    page.OnNavigatedFrom();
                    window.Close();
                }
            });
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [Fact]
    public void Tarefas_e_Biblioteca_tem_cada_uma_a_sua_linha_de_tarefas()
    {
        using var fixture = new TimelineFixture();
        Ui.Run(() =>
        {
            var settings = new DialogsFakes.MemorySettings(new AppSettings());
            var servico = new CentralDeIaServico(new CentralDeIaFonteDeTeste(), settings, new FakeDialogService(), projects: fixture.Projects);
            var page = new CentralDeIaViewModel(servico, new NoNavigation(), fixture.Services);
            var window = new Window { Width = 1600, Height = 950, Content = new CentralDeIaView { DataContext = page } };
            page.OnNavigatedTo();
            var viewer = page.Jobs.Viewer!;
            Assert.NotSame(viewer, page.Library.Viewer);
            Assert.NotSame(viewer.Timeline, page.Library.Viewer!.Timeline);
            window.Show();
            page.Show(page.Library);
            Dispatcher.UIThread.RunJobs();
            var id = Guid.NewGuid();
            viewer.Timeline.Execute(new MeuEditorDeVideo.Domain.Editing.AddMediaAssetsCommand([new MeuEditorDeVideo.Domain.Model.MediaAsset
            {
                Id = id, Kind = MeuEditorDeVideo.Domain.Model.MediaKind.Video, Name = "gerado.mp4", OriginalPath = "C:/Videos/gerado.mp4",
                Duration = MeuEditorDeVideo.Domain.Time.MediaTime.FromSeconds(6), Width = 1280, Height = 720, FrameRate = MeuEditorDeVideo.Domain.Time.FrameRate.Fps30,
            }]));
            var seq = viewer.Timeline.Sequence!;
            var video = seq.Tracks.First(x => x.Kind == MeuEditorDeVideo.Domain.Model.TrackKind.Video);
            viewer.Timeline.Execute(new MeuEditorDeVideo.Domain.Editing.AddMediaToTimelineCommand(seq.Id, id, video.Id, null, MeuEditorDeVideo.Domain.Time.MediaTime.Zero, MeuEditorDeVideo.Domain.Time.MediaTime.FromSeconds(6)));
            Dispatcher.UIThread.RunJobs();
            // o clipe entrou só na linha da aba Tarefas; a da Biblioteca continua vazia
            Assert.Single(viewer.Timeline.Sequence!.Tracks.SelectMany(x => x.Clips));
            Assert.Empty(page.Library.Viewer!.Timeline.Sequence!.Tracks.SelectMany(x => x.Clips));
            try
            {
                Ui.Capture(window, "linha-tarefas-na-aba-biblioteca-antes");
                page.Show(page.Jobs);
                Dispatcher.UIThread.RunJobs();
                Ui.Capture(window, "linha-tarefas-na-aba-tarefas");
                page.Show(page.Library);
                Dispatcher.UIThread.RunJobs();
                Ui.Capture(window, "linha-tarefas-na-aba-biblioteca");
            }
            finally
            {
                page.OnNavigatedFrom();
                window.Close();
            }
        });
    }
}
