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
            var servico = new CentralDeIaServico(new CentralDeIaFonteDeTeste(), settings, new FakeDialogService(), jobs: jobs);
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
                Assert.False(tempo.IsEnabled); // com o projeto do editor fora da página, não há onde inserir
                Ui.Capture(window, "tarefas-visualizador");
            }
            finally
            {
                page.OnNavigatedFrom();
                window.Close();
            }
        });
    }
}
