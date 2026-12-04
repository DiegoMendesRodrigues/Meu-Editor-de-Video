// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.Application.Languages;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.Languages;
using MeuEditorDeVideo.Desktop.Views.Dialogs;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.ViewModels;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Configurações › "Instalar um novo idioma" e a janela de idiomas do site.</summary>
public partial class DialogsTests
{
    private sealed class IdiomasPaths(string root) : IAppPaths
    {
        public string RoamingData => Path.Combine(root, "roaming");
        public string LocalData => Path.Combine(root, "local");
        public string Logs => Path.Combine(LocalData, "logs");
        public string Cache => Path.Combine(LocalData, "cache");
        public string Autosave => Path.Combine(LocalData, "autosave");
        public string AiModels => Path.Combine(LocalData, "ai-models");
        public string Backups => Path.Combine(LocalData, "backups");
        public string SettingsFile => Path.Combine(RoamingData, "settings.json");
    }

    private sealed class IdiomasDoSite : ILanguageCatalog
    {
        public Task<IReadOnlyList<LanguagePackInfo>> FetchAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LanguagePackInfo>>(
            [
                new("id", "Bahasa Indonesia", "Indonesian", "1.0.0", "1.4.1", "id.zip", 2_700_000, new string('a', 64), 100),
                new("it-IT", "Italiano", "Italian", "1.0.0", "1.4.1", "it.zip", 80_171, new string('b', 64), 100),
                new("nl", "Nederlands", "Dutch", "1.0.0", "1.4.1", "nl.zip", 2_900_000, new string('c', 64), 100),
                new("ru-RU", "Русский", "Russian", "1.0.0", "1.4.1", "ru.zip", 2_900_000, new string('d', 64), 100),
            ]);
    }

    private static LanguagePacksViewModel IdiomasVm() => new(new LanguagePackInstaller(
        new IdiomasPaths(Path.Combine(Path.GetTempPath(), "med-teste-idiomas")), new IdiomasDoSite(), Stub.Of<IModelDownloader>()));

    [Fact]
    public void Configuracoes_tem_o_botao_que_abre_a_janela_de_idiomas_e_ela_lista_os_pacotes_do_site()
    {
        Ui.Run(() =>
        {
            var settings = new SettingsWindow(SettingsVm());
            settings.Show();
            Dispatcher.UIThread.RunJobs();
            var button = settings.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Instalar um novo idioma");
            Assert.True(button.IsVisible);
            Assert.NotNull(button.Command); // o clique abre a janela de pacotes (precisa do aplicativo iniciado; coberto à parte)
            Ui.Capture(settings, "configuracoes-instalar-idioma");
            settings.Close();

            var window = new LanguagePacksWindow(IdiomasVm());
            window.Show();
            Dispatcher.UIThread.RunJobs();
            Task.Delay(200).GetAwaiter().GetResult();
            Dispatcher.UIThread.RunJobs();
            var vm = window.ViewModel!;
            Assert.Equal(4, vm.Available.Count);
            Assert.True(vm.HasNoInstalled);
            var installButtons = window.GetVisualDescendants().OfType<Button>().Where(b => b.Content as string == "Instalar").ToList();
            Assert.Equal(4, installButtons.Count);
            Assert.All(installButtons, b => Assert.True(b.IsEffectivelyEnabled));
            Ui.Capture(window, "dialogo-idiomas");
            window.Close();
        });
    }
}
