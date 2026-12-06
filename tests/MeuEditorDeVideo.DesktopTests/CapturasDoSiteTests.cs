// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Controls;
using Avalonia.Threading;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Desktop.Views.AI;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;
using Microsoft.Extensions.DependencyInjection;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>
/// Capturas da Central de IAs Remotas e na Nuvem para o site, nos seis idiomas do site, com o catálogo real e dados de exemplo no consumo.
/// Só roda com <c>MED_GERAR_CAPTURAS_SITE=&lt;pasta assets/img do site&gt;</c> (liga o tradutor, que é estático); sem a variável, não faz nada.
/// </summary>
public class CapturasDoSiteTests
{
    private sealed class NoNavigation : INavigationService
    {
        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel { }
    }

    private sealed class MemorySecrets : ISecretStore
    {
        public bool IsAvailable => true;

        public void Save(SecretKey key, string secret) { }

        public string? Get(SecretKey key) => null;

        public bool Exists(SecretKey key) => true;

        public void Delete(SecretKey key) { }
    }

    private static string Repo()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Repositório não encontrado.");
    }

    [Fact]
    public void Gera_as_capturas_da_Central_de_IA_para_o_site()
    {
        var destino = Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_SITE");
        if (string.IsNullOrWhiteSpace(destino)) return;
        var i18n = Path.Combine(Repo(), "resources", "i18n");
        // idioma do programa => pasta de capturas do site ("" = português do Brasil, na raiz)
        (string Idioma, string Pasta, string Cultura)[] idiomas =
            [("en", "en", "en-US"), ("es", "es", "es-ES"), ("fr", "fr", "fr-FR"), ("de", "de", "de-DE"), ("pt-PT", "pt-PT", "pt-PT"), ("pt-BR", "", "pt-BR")];
        using var fixture = new TimelineFixture();
        try
        {
            foreach (var (idioma, pasta, cultura) in idiomas)
            {
                Translator.Reset();
                if (idioma != "pt-BR") Translator.Load(idioma, i18n);
                Ui.Run(() =>
                {
                    System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo(cultura);
                    System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.CurrentCulture;
                    MeuEditorDeVideo.Desktop.Localization.LocalizationHook.Install();
                    var fonte = fixture.Services.GetRequiredService<ICentralDeIaFonte>();
                    var providers = fonte.Catalog.Providers.Select(p => p.Id).ToArray();
                    var settings = new DialogsFakes.MemorySettings(new AppSettings
                    {
                        CloudAi = new CloudAiSettings { Enabled = true, EnabledProviders = providers, MonthlyLimit = 100m, BudgetCurrency = "USD", InfoNoticeDismissed = true },
                    });
                    var usage = new InMemoryCloudUsageStore();
                    var jobs = new InMemoryCloudJobStore();
                    Semear(fonte, usage, jobs);
                    var servico = new CentralDeIaServico(fonte, settings, new FakeDialogService(), new MemorySecrets(), usage, jobs);
                    var page = new CentralDeIaViewModel(servico, new NoNavigation());
                    var window = new Window { Width = 1500, Height = 900, Content = new CentralDeIaView { DataContext = page } };
                    window.Show();
                    try
                    {
                        Mostrar(window, page, page.Overview, 470);
                        Salvar(window, destino, pasta, "tela-central-ia.png");

                        page.Catalog.SelectedRow = page.Catalog.Rows.FirstOrDefault(r => r.Name.Contains("Seedance", StringComparison.OrdinalIgnoreCase)) ?? page.Catalog.Rows.First();
                        Mostrar(window, page, page.Catalog, 900);
                        Salvar(window, destino, pasta, "tela-catalogo-ia.png");

                        page.Simulator.Selected = page.Simulator.Options.FirstOrDefault(o => o.Model.Name.Contains("Seedance", StringComparison.OrdinalIgnoreCase)) ?? page.Simulator.Options[0];
                        Mostrar(window, page, page.Simulator, 430);
                        Salvar(window, destino, pasta, "tela-simulador-ia.png");

                        Mostrar(window, page, page.History, 620);
                        Salvar(window, destino, pasta, "tela-historico-ia.png");
                    }
                    finally
                    {
                        window.Close();
                    }
                });
            }
        }
        finally
        {
            Translator.Reset();
        }
    }

    private static void Mostrar(Window window, CentralDeIaViewModel page, SecaoCentralDeIaViewModel section, double altura)
    {
        window.Height = altura;
        page.Show(section);
        Dispatcher.UIThread.RunJobs();
        for (var i = 0; i < 4; i++)
        {
            Thread.Sleep(60);
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static void Salvar(Window window, string destino, string pasta, string arquivo)
    {
        var temporario = Ui.Capture(window, "site-" + Path.GetFileNameWithoutExtension(arquivo) + (pasta.Length > 0 ? "-" + pasta : ""));
        var pastaFinal = pasta.Length > 0 ? Path.Combine(destino, pasta) : destino;
        Directory.CreateDirectory(pastaFinal);
        File.Copy(temporario, Path.Combine(pastaFinal, arquivo), overwrite: true);
    }

    /// <summary>Consumo de exemplo (não é de uso real): algumas gerações no mês, de provedores e modelos do catálogo.</summary>
    private static void Semear(ICentralDeIaFonte fonte, InMemoryCloudUsageStore usage, InMemoryCloudJobStore jobs)
    {
        var agora = DateTimeOffset.Now;
        var acessos = fonte.Catalog.Accesses
            .Select(a => (Access: a, Model: fonte.Catalog.Models.First(m => m.Id == a.ModelId), Provider: fonte.Catalog.Providers.First(p => p.Id == a.ProviderId)))
            .GroupBy(x => x.Provider.Id)
            .Select(g => g.First())
            .Take(6)
            .ToList();
        var tipos = new[] { "Video", "Image", "Audio", "Video", "Image", "Image" };
        var valores = new[] { 1.03m, 0.04m, 0.0026m, 0.38m, 0.06m, 0.012m };
        var lista = new List<AiJobRecord>();
        for (var i = 0; i < acessos.Count; i++)
        {
            var (access, model, provider) = acessos[i];
            var quando = agora.AddHours(-6 - i * 9);
            var id = Guid.NewGuid();
            var extensao = tipos[i] == "Video" ? ".mp4" : tipos[i] == "Audio" ? ".mp3" : ".png";
            lista.Add(new AiJobRecord
            {
                Id = id, ProviderId = provider.Id, EndpointId = access.EndpointIds.FirstOrDefault(), ModelId = model.Id, CapabilityId = "text-to-image",
                Status = AiJobStatus.Completed, CreatedAt = quando, UpdatedAt = quando, ProviderTaskId = "exemplo", EstimatedCost = valores[i], ActualCost = i % 2 == 0 ? valores[i] : null,
                ResultFileName = $"{quando:dd-MM-yyyy HH-mm-ss} {model.Name} {tipos[i]} resultado{extensao}", ResultMediaKind = tipos[i],
            });
            usage.Append(new CloudUsageEntry(id, quando, provider.Id, model.Id, valores[i], i % 2 == 0 ? valores[i] : null, "USD"));
        }
        jobs.Save(lista);
    }
}
