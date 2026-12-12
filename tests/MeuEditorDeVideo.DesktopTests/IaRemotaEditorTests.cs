// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Desktop.Views;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Aba IA do painel esquerdo do editor: modelos dos provedores habilitados, entradas do projeto, envio pela Central e resultado no monitor.</summary>
public class IaRemotaEditorTests
{
    private sealed class MemorySecrets : ISecretStore
    {
        private readonly HashSet<SecretKey> _keys = [];

        public bool IsAvailable => true;

        public void Save(SecretKey key, string secret) => _keys.Add(key);

        public string? Get(SecretKey key) => null;

        public bool Exists(SecretKey key) => _keys.Contains(key);

        public void Delete(SecretKey key) => _keys.Remove(key);
    }

    private sealed class NoNavigation : INavigationService
    {
        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel { }
    }

    private static CentralDeIaServico Servico(bool key, EditorFixture fx)
    {
        var settings = new DialogsFakes.MemorySettings(new AppSettings
        {
            CloudAi = new CloudAiSettings { Enabled = true, EnabledProviders = ["prov-alfa", "prov-beta"] },
        });
        var secrets = new MemorySecrets();
        if (key) secrets.Save(new SecretKey("prov-alfa"), "chave-de-teste-1234567890");
        return new CentralDeIaServico(new CentralDeIaFonteDeTeste(), settings, new FakeDialogService { ConsentAnswer = true }, secrets,
            projects: fx.Services.GetService(typeof(MeuEditorDeVideo.Application.Projects.IProjectService)) as MeuEditorDeVideo.Application.Projects.IProjectService,
            pollInterval: TimeSpan.FromMilliseconds(30));
    }

    /// <summary>Põe uma imagem real em disco no projeto e na linha do tempo, e a seleciona.</summary>
    private static (string Path, Guid Clip) SelectImageClip(EditorFixture fx)
    {
        var path = Path.Combine(Path.GetTempPath(), "ia-remota-" + Guid.NewGuid().ToString("N")[..8] + ".png");
        File.WriteAllBytes(path, [137, 80, 78, 71, 13, 10, 26, 10]);
        var timeline = fx.Editor.Timeline!;
        var id = Guid.NewGuid();
        timeline.Execute(new AddMediaAssetsCommand([new MediaAsset { Id = id, Kind = MediaKind.Image, Name = "foto.png", OriginalPath = path, Width = 1024, Height = 1024 }]));
        var seq = timeline.Sequence!;
        var video = seq.Tracks.First(t => t.Kind == TrackKind.Video);
        var add = new AddMediaToTimelineCommand(seq.Id, id, video.Id, null, MediaTime.FromSeconds(20), MediaTime.FromSeconds(5));
        timeline.Execute(add);
        timeline.Select(add.VideoClipId, false);
        return (path, add.VideoClipId);
    }

    [Fact]
    public void Sem_chave_a_aba_orienta_a_cadastrar_e_com_chave_lista_os_modelos_habilitados()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var semChave = new IaRemotaEditorViewModel(Servico(false, fx), fx.Editor.Timeline!, fx.Editor.Library!, new NoNavigation(), fx.Services);
            Assert.False(semChave.HasModels);
            semChave.Dispose();

            var vm = new IaRemotaEditorViewModel(Servico(true, fx), fx.Editor.Timeline!, fx.Editor.Library!, new NoNavigation(), fx.Services);
            Assert.True(vm.HasModels);
            Assert.All(vm.Models, m => Assert.All(m.Accesses, a => Assert.True(a.CanUse)));
            Assert.DoesNotContain(vm.Models, m => m.Accesses.All(a => a.ProviderName.Contains("Beta"))); // provedor sem chave não aparece
            vm.Dispose();
        });
    }

    [Fact]
    public void Modelo_so_fica_ativo_depois_do_filtro_e_lista_apenas_os_modelos_da_acao_escolhida()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var vm = new IaRemotaEditorViewModel(Servico(true, fx), fx.Editor.Timeline!, fx.Editor.Library!, new NoNavigation(), fx.Services);
            Assert.False(vm.CanChooseModel);
            Assert.Empty(vm.FilteredModels);

            var capacidade = vm.Models.First(m => m.ModelId == "modelo-video").Accesses.SelectMany(a => a.Info.DeclaredCapabilities).First();
            vm.SelectedCategory = vm.Categories.First(c => c.CapabilityId == capacidade);
            Assert.True(vm.CanChooseModel);
            Assert.Contains(vm.FilteredModels, m => m.ModelId == "modelo-video");
            Assert.All(vm.FilteredModels, m => Assert.True(m.Has(capacidade)));
            Assert.False(vm.NoModelsForCategory);

            // Uma ação que nenhum modelo habilitado oferece: lista vazia, aviso, e a escolha anterior se desfaz.
            vm.SelectedModel = vm.FilteredModels.First();
            vm.SelectedCategory = vm.Categories.First(c => !vm.Models.Any(m => m.Has(c.CapabilityId)));
            Assert.Empty(vm.FilteredModels);
            Assert.True(vm.NoModelsForCategory);
            Assert.Null(vm.SelectedModel);
            vm.Dispose();
        });
    }

    /// <summary>Espera a tarefa na thread da interface, processando o que ela agenda (o serviço continua na mesma thread).</summary>
    private static void Pump(Func<bool> done)
    {
        var until = DateTime.UtcNow.AddSeconds(20);
        while (!done() && DateTime.UtcNow < until)
        {
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(20);
        }
        Dispatcher.UIThread.RunJobs();
        Assert.True(done());
    }

    [Fact]
    public void Clipe_selecionado_entra_como_entrada_o_envio_vai_para_a_central_e_o_andamento_aparece_na_aba()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _) = SelectImageClip(fx);
            try
            {
                var servico = Servico(true, fx);
                using var vm = new IaRemotaEditorViewModel(servico, fx.Editor.Timeline!, fx.Editor.Library!, new NoNavigation(), fx.Services);
                vm.SelectedModel = vm.Models.First(m => m.ModelId == "modelo-video");
                Assert.NotNull(vm.Form);

                // o clipe selecionado (arquivo inteiro) foi para o campo de imagem
                var campo = vm.Form!.Fields.First(f => f.Name == "imagem");
                Assert.Contains(path, EntradasDeArquivo.Paths(campo.Value));
                Assert.Contains("foto.png", vm.SelectionText);

                // enviar: a tarefa aparece na Central (mesmo serviço) e na lista da aba
                var send = vm.Form.SubmitCommand.ExecuteAsync(null);
                Pump(() => send.IsCompleted);
                var job = Assert.Single(servico.Jobs);
                Assert.Equal(job.Id, Assert.Single(vm.Runs).Job.Id);

                // o acompanhamento da Central leva a tarefa a "Concluída" e a aba mostra
                Pump(() => !servico.HasRunningJobs);
                Assert.Equal(AiJobStatus.Completed, Assert.Single(servico.Jobs).Status);
                Assert.Equal(AiJobStatus.Completed, Assert.Single(vm.Runs).Job.Status);
            }
            finally
            {
                File.Delete(path);
            }
        });
    }

    [Fact]
    public void Editor_mostra_o_painel_da_aba_IA_e_o_resultado_no_monitor()
    {
        Ui.Run(() =>
        {
            using var fx = new EditorFixture();
            var (path, _) = SelectImageClip(fx);
            try
            {
                var vm = new IaRemotaEditorViewModel(Servico(true, fx), fx.Editor.Timeline!, fx.Editor.Library!, new NoNavigation(), fx.Services);
                fx.Editor.IaRemota?.Dispose();
                fx.Editor.IaRemota = vm;
                vm.SelectedModel = vm.Models.First(m => m.ModelId == "modelo-video");
                var view = new EditorView { Services = fx.Services, DataContext = fx.Editor };
                var window = new Window { Width = 1600, Height = 900, Content = view };
                window.Show();
                Dispatcher.UIThread.RunJobs();
                view.MostrarPropriedades(true);
                Dispatcher.UIThread.RunJobs(); // o painel acabou de aparecer: aplica a aba inicial antes da escolha
                view.FindControl<TabControl>("AbasPropriedades")!.SelectedItem = view.FindControl<TabItem>("AbaIaRemota");
                Dispatcher.UIThread.RunJobs();
                var texts = window.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text).ToList();
                Assert.Contains("IA remota", texts);
                Assert.Contains("Entradas", texts);
                Assert.DoesNotContain("Inteligência artificial local", texts);
                Assert.Contains(window.GetVisualDescendants().OfType<Button>(), b => AutomationProperties.GetName(b) == "Usar o clipe selecionado como entrada" && b.IsEnabled);
                Ui.Capture(window, "editor-aba-ia-remota");

                // resultado no monitor: a sobreposição aparece com o título e os botões, e some ao voltar
                Assert.DoesNotContain("Voltar à linha do tempo", window.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text));
                vm.ReviewTitle = "Resultado da IA: Vídeo Exemplo 1";
                vm.ReviewViewer = new VisualizadorDeTestes(fx.Services);
                Dispatcher.UIThread.RunJobs();
                var botoes = window.GetVisualDescendants().OfType<Button>().Where(b => b.IsEffectivelyVisible).Select(b => AutomationProperties.GetName(b)).ToList();
                Assert.Contains("Voltar à linha do tempo", botoes);
                Assert.Contains("Inserir o resultado revisto na linha do tempo", botoes);
                Assert.Contains("Resultado da IA: Vídeo Exemplo 1", window.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text));
                Ui.Capture(window, "editor-resultado-ia-no-monitor");
                vm.CloseReviewCommand.Execute(null);
                Dispatcher.UIThread.RunJobs();
                Assert.False(vm.IsReviewing);
                window.Close();
                vm.Dispose();
            }
            finally
            {
                File.Delete(path);
            }
        });
    }
}
