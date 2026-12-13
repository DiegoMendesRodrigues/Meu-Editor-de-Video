// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MeuEditorDeVideo.CloudAIEngine;
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Desktop.Views.AI;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Gerenciador de Regiões do Provedor na aba Provedores da Central de IA, com o catálogo e os adaptadores reais (sem rede).</summary>
public class GerenciadorDeRegioesViewTests
{
    private sealed class Paths : IAppPaths, IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "med-regioes-" + Guid.NewGuid().ToString("N"));
        public Paths() => Directory.CreateDirectory(Root);
        public string RoamingData => Path.Combine(Root, "roaming");
        public string LocalData => Path.Combine(Root, "local");
        public string Logs => Path.Combine(Root, "logs");
        public string Cache => Path.Combine(Root, "cache");
        public string Autosave => Path.Combine(Root, "autosave");
        public string AiModels => Path.Combine(Root, "models");
        public string Backups => Path.Combine(Root, "backups");
        public string SettingsFile => Path.Combine(Root, "settings.json");

        public void Dispose()
        {
            try { Directory.Delete(Root, recursive: true); } catch (IOException) { /* temporário */ }
        }
    }

    private sealed class MemorySecrets : ISecretStore
    {
        private readonly Dictionary<SecretKey, string> _values = [];
        public bool IsAvailable => true;
        public void Save(SecretKey key, string secret) => _values[key] = secret;
        public string? Get(SecretKey key) => _values.GetValueOrDefault(key);
        public bool Exists(SecretKey key) => _values.ContainsKey(key);
        public void Delete(SecretKey key) => _values.Remove(key);
    }

    private sealed class NoNavigation : INavigationService
    {
        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel { }
    }

    private static Button ButtonNamed(Control root, string name) =>
        root.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == name);

    [Fact]
    public void Cartao_do_alibaba_mostra_o_gerenciador_de_regioes_e_os_outros_provedores_o_campo_unico_de_chave()
    {
        using var paths = new Paths();
        Ui.Run(() =>
        {
            var services = new ServiceCollection().AddSingleton<IAppPaths>(paths).AddSingleton<ISecretStore>(new MemorySecrets()).AddCloudAiEngine().BuildServiceProvider();
            var fonte = new CentralDeIaFonteReal(services.GetRequiredService<ICloudCatalogService>(), services.GetRequiredService<ICloudProviderRegistry>());
            var settings = new DialogsFakes.MemorySettings(new AppSettings());
            var page = new CentralDeIaViewModel(new CentralDeIaServico(fonte, settings, new FakeDialogService(), new MemorySecrets()), new NoNavigation());
            var window = new Window { Width = 1900, Height = 1400, Content = new CentralDeIaView { DataContext = page } };
            page.OnNavigatedTo();
            window.Show();
            page.Show(page.Providers);
            Dispatcher.UIThread.RunJobs();
            try
            {
                var cards = page.Providers.Cards;
                Assert.Contains(cards, c => c.Id == "byteplus");
                Assert.Contains(cards, c => c.Id == "vidu");
                var alibaba = cards.Single(c => c.Id == "alibaba");
                Assert.True(alibaba.IsRegional);

                // o gerenciador aparece com região, Workspace, chave por região e os botões de ajuda
                Assert.True(ButtonNamed(window, "Guardar a região e validar a conexão").IsEffectivelyVisible);
                Assert.True(window.GetVisualDescendants().OfType<ComboBox>().First(c => AutomationProperties.GetName(c) == "Região do provedor").IsEffectivelyVisible);
                Assert.True(window.GetVisualDescendants().OfType<TextBox>().First(t => AutomationProperties.GetName(t) == "Workspace ID").IsEffectivelyVisible);
                Assert.True(window.GetVisualDescendants().OfType<TextBox>().First(t => AutomationProperties.GetName(t) == "Chave de API da região").IsEffectivelyVisible);
                foreach (var name in new[] { "Ajuda da região", "Ajuda do Workspace ID", "Ajuda da chave de API" })
                    Assert.True(ButtonNamed(window, name).IsEffectivelyVisible, name);

                // o campo único de chave só aparece nos provedores que não são regionais
                var singleKeyBoxes = window.GetVisualDescendants().OfType<TextBox>().Where(t => AutomationProperties.GetName(t) == "Chave de API" && t.IsEffectivelyVisible).ToList();
                Assert.Equal(cards.Count - cards.Count(c => c.IsRegional), singleKeyBoxes.Count);

                // o "?" abre a explicação dos identificadores (código de cada região)
                var help = ButtonNamed(window, "Ajuda da região");
                help.Command!.Execute(null);
                Dispatcher.UIThread.RunJobs();
                Assert.True(alibaba.Regional!.ShowRegionHelp);
                Assert.Contains("ap-southeast-1", alibaba.Regional.RegionHelpText, StringComparison.Ordinal);
                var popup = window.GetVisualDescendants().OfType<Popup>().First(p => p.PlacementTarget == help);
                Assert.True(popup.IsOpen);
            }
            finally
            {
                page.OnNavigatedFrom();
                window.Close();
            }
        });
    }
}
