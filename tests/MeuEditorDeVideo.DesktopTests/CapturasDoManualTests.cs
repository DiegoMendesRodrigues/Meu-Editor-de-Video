// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia.Controls;
using Avalonia.Threading;
using MeuEditorDeVideo.Application.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Desktop.Views;
using MeuEditorDeVideo.Desktop.Views.AI;
using MeuEditorDeVideo.Desktop.Views.Dialogs;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.Media;
using MeuEditorDeVideo.Presentation.Services;
using MeuEditorDeVideo.Presentation.ViewModels;
using MeuEditorDeVideo.Presentation.ViewModels.AI;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>
/// Capturas da Central de IAs Remotas e na Nuvem para os manuais do usuário, nos seis idiomas do programa, em
/// <c>documentation/imagens/&lt;idioma&gt;/central-*.jpg</c> (e a aba IA remota do editor). O catálogo é o real; Tarefas e Biblioteca
/// usam os resultados reais já gerados (vídeo e imagem do site, em <c>website/assets/ia-remota</c>); consumo, saldos e a tarefa em
/// andamento ou com falha são de exemplo. Nenhuma chave real e nenhuma rede. Só roda com
/// <c>MED_GERAR_CAPTURAS_MANUAL=&lt;pasta documentation/imagens&gt;</c> (liga o tradutor, que é estático); sem a variável, não faz nada. Com
/// <c>MED_GERAR_CAPTURAS_STORE=&lt;pasta installer/Store/capturas&gt;</c> também definida, gera no lugar as capturas da Microsoft Store (PNG 1938 × 1038).
/// </summary>
public class CapturasDoManualTests
{
    private const int LarguraMaxima = 1400;

    internal sealed class NoNavigation : INavigationService
    {
        public void NavigateTo<TViewModel>() where TViewModel : PageViewModel { }
    }

    internal sealed class MemorySecrets : ISecretStore
    {
        public bool IsAvailable => true;

        public void Save(SecretKey key, string secret) { }

        public string? Get(SecretKey key) => null;

        public bool Exists(SecretKey key) => true;

        public void Delete(SecretKey key) { }
    }

    /// <summary>Adaptador sem rede: usa o endereço do adaptador real, devolve "em andamento" e um saldo de exemplo.</summary>
    private sealed class AdaptadorDeExemplo(ICloudAiProvider real, ProviderBalance balance) : ICloudAiProvider, ICloudBalanceProvider
    {
        public string ProviderId => real.ProviderId;

        public string Host => real.Host;

        public Task<ProviderConnection> ValidateConnectionAsync(CancellationToken cancellationToken) =>
            Task.FromResult(new ProviderConnection(real.ProviderId, ProviderConnectionStatus.Connected, DateTimeOffset.Now));

        public Task<ProviderSubmitResult> SubmitAsync(AiJobRequest request, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<ProviderJobSnapshot> GetJobAsync(string providerTaskId, CancellationToken cancellationToken) =>
            Task.FromResult(new ProviderJobSnapshot(AiJobStatus.Running, 0.4, null, null));

        public Task<ProviderCancelResult> CancelAsync(string providerTaskId, CancellationToken cancellationToken) => Task.FromResult(new ProviderCancelResult(true));

        public Task<ProviderResult> DownloadResultAsync(string providerTaskId, string destinationDirectory, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<ProviderBalance?> GetBalanceAsync(CancellationToken cancellationToken) => Task.FromResult<ProviderBalance?>(balance);
    }

    private sealed class RegistroDeExemplo(ICloudProviderRegistry real) : ICloudProviderRegistry
    {
        // Saldos fictícios, só para a captura.
        private static readonly Dictionary<string, ProviderBalance> Saldos = new()
        {
            ["runware"] = new(18.73m, "USD"), ["wavespeed"] = new(9.52m, "USD"), ["fal-ai"] = new(25m, "USD"),
            ["kie-ai"] = new(3200m, ProviderBalance.Credits), ["elevenlabs"] = new(82000m, ProviderBalance.Credits),
        };

        private readonly Dictionary<string, ICloudAiProvider> _adaptadores = real.ProviderIds.ToDictionary(
            id => id, id => (ICloudAiProvider)new AdaptadorDeExemplo(real.Find(id)!, Saldos.GetValueOrDefault(id, new ProviderBalance(10m, "USD"))));

        public IReadOnlyList<string> ProviderIds => real.ProviderIds;

        public ICloudAiProvider? Find(string providerId) => _adaptadores.GetValueOrDefault(providerId);
    }

    internal sealed class FonteDeExemplo(ICentralDeIaFonte real) : ICentralDeIaFonte
    {
        public CloudCatalog Catalog => real.Catalog;

        public ICloudProviderRegistry Providers { get; } = new RegistroDeExemplo(real.Providers);

        public bool IsTestData => false;
    }

    /// <summary>Pasta de capturas da Store (installer/Store/capturas/&lt;pasta&gt;) de cada idioma do programa.</summary>
    private static string PastaDaStore(string idioma) => idioma switch
    {
        "en" => "en-US", "es" => "es-ES", "fr" => "fr-FR", "de" => "de-DE", _ => idioma,
    };

    private static string Repo()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Repositório não encontrado.");
    }

    [Fact]
    public void Gera_as_capturas_da_Central_de_IA_para_os_manuais()
    {
        var destino = Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_MANUAL");
        if (string.IsNullOrWhiteSpace(destino)) return;
        var repo = Repo();
        var i18n = Path.Combine(repo, "resources", "i18n");
        var video = Path.Combine(repo, "website", "assets", "ia-remota", "exemplo-video-ia.mp4");
        var imagem = Path.Combine(repo, "website", "assets", "ia-remota", "exemplo-imagem-ia.jpg");
        Assert.True(File.Exists(video) && File.Exists(imagem), "Faltam o vídeo e a imagem de exemplo em website/assets/ia-remota.");
        var filtro = Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_IDIOMAS")?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        // idioma do programa => pasta de capturas do manual, cultura
        (string Idioma, string Pasta, string Cultura)[] idiomas =
            [("en", "en", "en-US"), ("es", "es", "es-ES"), ("fr", "fr", "fr-FR"), ("de", "de", "de-DE"), ("pt-PT", "pt-PT", "pt-PT"), ("pt-BR", "pt-BR", "pt-BR")];
        using var fixture = new TimelineFixture();
        var temporario = Path.Combine(Path.GetTempPath(), "capturas-manual " + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            foreach (var (idioma, pasta, cultura) in idiomas)
            {
                if (filtro is { Length: > 0 } && !filtro.Contains(idioma)) continue;
                Translator.Reset();
                if (idioma != "pt-BR") Translator.Load(idioma, i18n);
                var pastaDoIdioma = Path.Combine(destino, pasta);
                Directory.CreateDirectory(pastaDoIdioma);
                Ui.Run(() =>
                {
                    System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo(cultura);
                    System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.CurrentCulture;
                    MeuEditorDeVideo.Desktop.Localization.LocalizationHook.Install();
                    var store = Environment.GetEnvironmentVariable("MED_GERAR_CAPTURAS_STORE");
                    if (string.IsNullOrWhiteSpace(store)) Capturar(fixture, Path.Combine(temporario, pasta), pastaDoIdioma, video, imagem);
                    else CapturarStore(fixture, Path.Combine(temporario, "store-" + pasta), Path.Combine(store, PastaDaStore(idioma)), video, imagem);
                });
            }
        }
        finally
        {
            Translator.Reset();
            if (Directory.Exists(temporario)) Directory.Delete(temporario, true);
        }
    }

    private static void Capturar(TimelineFixture fixture, string trabalho, string saida, string video, string imagem)
    {
        Directory.CreateDirectory(trabalho);
        var real = fixture.Services.GetRequiredService<ICentralDeIaFonte>();
        var fonte = new FonteDeExemplo(real);
        var catalogo = fonte.Catalog;
        var providers = fonte.Providers.ProviderIds.Where(id => catalogo.Providers.Any(p => p.Id == id)).ToArray();
        var settings = new DialogsFakes.MemorySettings(new AppSettings
        {
            CloudAi = new CloudAiSettings
            {
                Enabled = true, EnabledProviders = providers, PerJobLimit = 5m, DailyLimit = 20m, MonthlyLimit = 100m, BudgetCurrency = "USD", InfoNoticeDismissed = false,
            },
        });
        var usage = new InMemoryCloudUsageStore();
        var jobs = new InMemoryCloudJobStore();
        var library = new ResultLibrary(() => Path.Combine(trabalho, "projetos"));
        library.EnsureFolders(catalogo.Providers.Select(p => p.Name));
        Semear(fonte, library, usage, jobs, trabalho, video, imagem);

        var servico = new CentralDeIaServico(fonte, settings, new FakeDialogService(), new MemorySecrets(), usage, jobs, clock: null,
            importer: null, timeline: null, resultsRoot: Path.Combine(trabalho, "resultados"), pollInterval: TimeSpan.FromHours(1),
            projects: fixture.Projects, library: library, thumbnails: fixture.Services.GetRequiredService<IThumbnailProvider>());
        foreach (var id in providers) servico.TestConnectionAsync(id).GetAwaiter().GetResult(); // adaptadores de exemplo: "Conectado", sem rede
        var page = new CentralDeIaViewModel(servico, new NoNavigation(), fixture.Services);
        var window = new Window { Width = LarguraMaxima, Height = 600, Content = new CentralDeIaView { DataContext = page } };
        window.Show();
        page.OnNavigatedTo();
        try
        {
            Mostrar(window, page, page.Overview, 520);
            Salvar(window, saida, "central-visao-geral");

            Mostrar(window, page, page.Library, 660);
            Salvar(window, saida, "central-biblioteca");

            Mostrar(window, page, page.Providers, 880);
            Salvar(window, saida, "central-provedores");

            page.Catalog.SelectedRow = page.Catalog.Rows.FirstOrDefault(r => r.Name.Contains("Seedance 2.0 Mini", StringComparison.OrdinalIgnoreCase))
                ?? page.Catalog.Rows.FirstOrDefault(r => r.Name.Contains("Seedance", StringComparison.OrdinalIgnoreCase)) ?? page.Catalog.Rows.First();
            Mostrar(window, page, page.Catalog, 900);
            Salvar(window, saida, "central-catalogo");

            page.Comparer.SelectedCapability = page.Comparer.Capabilities.FirstOrDefault(c => c == "text-to-video") ?? page.Comparer.Capabilities.First();
            Mostrar(window, page, page.Comparer, 700);
            Salvar(window, saida, "central-comparador");

            page.Simulator.Selected = page.Simulator.Options.FirstOrDefault(o => o.Model.Name.Contains("Seedance 2.0 Mini", StringComparison.OrdinalIgnoreCase))
                ?? page.Simulator.Options.FirstOrDefault(o => o.Model.Name.Contains("Seedance", StringComparison.OrdinalIgnoreCase)) ?? page.Simulator.Options[0];
            Mostrar(window, page, page.Simulator, 520);
            Salvar(window, saida, "central-simulador");

            Mostrar(window, page, page.History, 640);
            Salvar(window, saida, "central-historico");

            Mostrar(window, page, page.Jobs, 900);
            Salvar(window, saida, "central-tarefas");

            Mostrar(window, page, page.Settings, 560);
            Salvar(window, saida, "central-configuracoes");
        }
        finally
        {
            page.OnNavigatedFrom();
            window.Close();
        }

        Consentimento(saida, fonte);
        EditorRemoto(saida, fonte, settings, usage, jobs, library, fixture);
    }

    /// <summary>Capturas da Microsoft Store (1938 × 1038): Catálogo de modelos, Tarefas e Biblioteca, no idioma da pasta.</summary>
    private static void CapturarStore(TimelineFixture fixture, string trabalho, string saidaStore, string video, string imagem)
    {
        Directory.CreateDirectory(trabalho);
        Directory.CreateDirectory(saidaStore);
        var fonte = new FonteDeExemplo(fixture.Services.GetRequiredService<ICentralDeIaFonte>());
        var providers = fonte.Providers.ProviderIds.Where(id => fonte.Catalog.Providers.Any(p => p.Id == id)).ToArray();
        var settings = new DialogsFakes.MemorySettings(new AppSettings
        {
            CloudAi = new CloudAiSettings
            {
                Enabled = true, EnabledProviders = providers, PerJobLimit = 5m, DailyLimit = 20m, MonthlyLimit = 100m, BudgetCurrency = "USD", InfoNoticeDismissed = true,
            },
        });
        var usage = new InMemoryCloudUsageStore();
        var jobs = new InMemoryCloudJobStore();
        var library = new ResultLibrary(() => Path.Combine(trabalho, "projetos"));
        library.EnsureFolders(fonte.Catalog.Providers.Select(p => p.Name));
        Semear(fonte, library, usage, jobs, trabalho, video, imagem, extras: true);
        var servico = new CentralDeIaServico(fonte, settings, new FakeDialogService(), new MemorySecrets(), usage, jobs, clock: null,
            importer: null, timeline: null, resultsRoot: Path.Combine(trabalho, "resultados"), pollInterval: TimeSpan.FromHours(1),
            projects: fixture.Projects, library: library, thumbnails: fixture.Services.GetRequiredService<IThumbnailProvider>());
        foreach (var id in providers) servico.TestConnectionAsync(id).GetAwaiter().GetResult();
        var page = new CentralDeIaViewModel(servico, new NoNavigation(), fixture.Services);
        var window = new Window { Width = 1938, Height = 1038, Content = new CentralDeIaView { DataContext = page } };
        window.Show();
        page.OnNavigatedTo();
        try
        {
            page.Catalog.SelectedRow = page.Catalog.Rows.FirstOrDefault(r => r.Name.Contains("Seedance 2.0 Mini", StringComparison.OrdinalIgnoreCase)) ?? page.Catalog.Rows.First();
            Mostrar(window, page, page.Catalog, 1038);
            SalvarPng(window, saidaStore, "7-central-de-ia");
            Mostrar(window, page, page.Jobs, 1038);
            SalvarPng(window, saidaStore, "8-ia-remota-tarefas");
            Mostrar(window, page, page.Library, 1038);
            SalvarPng(window, saidaStore, "9-biblioteca-ia");
        }
        finally
        {
            page.OnNavigatedFrom();
            window.Close();
        }
    }

    private static void SalvarPng(Window window, string pasta, string nome)
    {
        var png = Ui.Capture(window, "store-" + nome);
        using var origem = SKBitmap.Decode(png);
        Assert.Equal((1938, 1038), (origem.Width, origem.Height));
        File.Copy(png, Path.Combine(pasta, nome + ".png"), overwrite: true);
    }

    /// <summary>Janela de consentimento de um envio de exemplo do Seedance 2.0 Mini (Runware), com o custo estimado de verdade.</summary>
    private static void Consentimento(string saida, ICentralDeIaFonte fonte)
    {
        var provedor = fonte.Catalog.Providers.First(p => p.Id == "runware");
        var disclosure = new AiDataDisclosure
        {
            ProviderId = provedor.Id, ProviderName = provedor.Name, ModelName = "Seedance 2.0 Mini", DestinationHost = fonte.Providers.Find(provedor.Id)!.Host,
            Purpose = Translator.T("Criar vídeo"), SendsPrompt = true,
            RetentionNotice = Translator.T("Retenção e uso para treinamento: desconhecidos. Consulte a política de privacidade do provedor."),
            BillingNotice = Translator.T("A cobrança é feita pelo provedor, na sua conta de API."),
            Estimate = new CloudCostEstimate(0.3268m, 0.3268m, 0.3922m, "USD", true, [], DateTimeOffset.Now),
            PrivacyUrl = provedor.PrivacyUrl, TermsUrl = provedor.TermsUrl,
        };
        var window = new ConsentimentoIaWindow(disclosure);
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            Salvar(window, saida, "central-consentimento");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Aba IA do painel esquerdo do editor, com o Seedance 2.0 Mini escolhido e o prompt do exemplo.</summary>
    private static void EditorRemoto(string saida, ICentralDeIaFonte fonte, ISettingsService settings, ICloudUsageStore usage, ICloudJobStore jobs,
        ResultLibrary library, TimelineFixture fixtureDaCentral)
    {
        _ = fixtureDaCentral;
        using var fx = new EditorFixture();
        var servico = new CentralDeIaServico(fonte, settings, new FakeDialogService(), new MemorySecrets(), usage, jobs, clock: null,
            importer: null, timeline: null, resultsRoot: null, pollInterval: TimeSpan.FromHours(1),
            projects: fx.Services.GetService<MeuEditorDeVideo.Application.Projects.IProjectService>(), library: library);
        fx.Editor.IaRemota?.Dispose();
        var vm = new IaRemotaEditorViewModel(servico, fx.Editor.Timeline!, fx.Editor.Library!, new NoNavigation(), fx.Services);
        fx.Editor.IaRemota = vm;
        vm.SelectedModel = vm.Models.FirstOrDefault(m => m.ToString()!.Contains("Seedance 2.0 Mini", StringComparison.OrdinalIgnoreCase)) ?? vm.Models.First();
        vm.SelectedAccess = vm.SelectedModel!.Accesses.FirstOrDefault(a => a.ProviderName.Contains("Runware", StringComparison.OrdinalIgnoreCase)) ?? vm.SelectedAccess;
        var prompt = vm.Form?.Fields.FirstOrDefault(f => f.Name is "prompt" or "positivePrompt");
        if (prompt is not null) prompt.Value = Translator.T("Duas pessoas andando na praia ao entardecer");
        var view = new EditorView { Services = fx.Services, DataContext = fx.Editor };
        var window = new Window { Width = 1600, Height = 900, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        view.MostrarPropriedades(true);
        Dispatcher.UIThread.RunJobs(); // o painel acabou de aparecer: aplica a aba inicial antes da escolha
        view.FindControl<TabControl>("AbasPropriedades")!.SelectedItem = view.FindControl<TabItem>("AbaIaRemota");
        Dispatcher.UIThread.RunJobs();
        try
        {
            fx.Editor.Preview!.Image = new DisplayFrame(QuadroDoVideoDeExemplo());
            Dispatcher.UIThread.RunJobs();
            Salvar(window, saida, "ia-remota-editor");
        }
        finally
        {
            window.Close();
            vm.Dispose();
        }
    }

    /// <summary>Quadro do vídeo de exemplo gerado pela IA remota (duas pessoas andando na praia), para o monitor do editor.</summary>
    private static BgraImage QuadroDoVideoDeExemplo()
    {
        var arquivo = Path.Combine(Repo(), "website", "assets", "ia-remota", "exemplo-video-ia.jpg");
        using var origem = SKBitmap.Decode(arquivo) ?? throw new FileNotFoundException("Falta o quadro do vídeo de exemplo.", arquivo);
        using var bgra = origem.Copy(SKColorType.Bgra8888);
        return new BgraImage(bgra.Width, bgra.Height, bgra.GetPixelSpan().ToArray());
    }

    /// <summary>Tarefas e arquivos reais (vídeo e imagem de exemplo), uma tarefa em andamento, uma com falha e consumo de exemplo.</summary>
    internal static void Semear(ICentralDeIaFonte fonte, ResultLibrary library, InMemoryCloudUsageStore usage, InMemoryCloudJobStore jobs,
        string trabalho, string video, string imagem, bool extras = false)
    {
        var agora = DateTimeOffset.Now;
        var catalogo = fonte.Catalog;
        string Endpoint(string provider, string model) => catalogo.Accesses.First(a => a.ProviderId == provider && a.ModelId == model).EndpointIds.First();
        string NomeDoModelo(string model) => catalogo.Models.First(m => m.Id == model).Name;
        string NomeDoProvedor(string provider) => catalogo.Providers.First(p => p.Id == provider).Name;
        var lista = new List<AiJobRecord>();

        AiJobRecord Concluida(string arquivo, string nomeDaApi, string tipo, string capability, string provider, string model, DateTimeOffset quando, decimal estimado, decimal? real)
        {
            var id = Guid.NewGuid();
            var copia = Path.Combine(trabalho, nomeDaApi);
            File.Copy(arquivo, copia, overwrite: true);
            var entrada = library.Add(copia, tipo, quando, provider, NomeDoProvedor(provider), model, NomeDoModelo(model), id, capability, Endpoint(provider, model));
            usage.Append(new CloudUsageEntry(id, quando, provider, model, estimado, real, "USD"));
            return new AiJobRecord
            {
                Id = id, ProviderId = provider, EndpointId = Endpoint(provider, model), ModelId = model, CapabilityId = capability, Status = AiJobStatus.Completed,
                CreatedAt = quando.AddMinutes(-2), UpdatedAt = quando, ProviderTaskId = "exemplo", EstimatedCost = estimado, ActualCost = real,
                ResultFileName = Path.GetFileName(library.FullPath(entrada)), ResultMediaKind = tipo,
            };
        }

        lista.Add(Concluida(video, "5c3e8d1a-seedance.mp4", "Video", "text-to-video", "runware", "seedance-2-0-mini", agora.AddMinutes(-35), 0.3268m, 0.327375m));
        lista.Add(Concluida(imagem, "b7f2a9c4-nano-banana-2.jpg", "Image", "text-to-image", "wavespeed", "nano-banana-2", agora.AddHours(-3), 0.07m, null));

        if (extras)
        {
            // Mais resultados do mesmo tipo (os mesmos arquivos de exemplo, em outras datas) para a lista da Biblioteca encher a captura da Store.
            lista.Add(Concluida(imagem, "c1d84e07-nano-banana-2.jpg", "Image", "text-to-image", "wavespeed", "nano-banana-2", agora.AddHours(-9), 0.07m, null));
            lista.Add(Concluida(video, "9a41b7f2-seedance.mp4", "Video", "text-to-video", "runware", "seedance-2-0-mini", agora.AddDays(-1), 0.3268m, 0.327375m));
            lista.Add(Concluida(imagem, "e3f60a1b-nano-banana-2.jpg", "Image", "text-to-image", "wavespeed", "nano-banana-2", agora.AddDays(-1).AddHours(-2), 0.07m, null));
            lista.Add(Concluida(imagem, "7d25c9e8-nano-banana-2.jpg", "Image", "text-to-image", "wavespeed", "nano-banana-2", agora.AddDays(-2), 0.07m, null));
            lista.Add(Concluida(video, "2b8e5f34-seedance.mp4", "Video", "text-to-video", "runware", "seedance-2-0-mini", agora.AddDays(-2).AddHours(-3), 0.3268m, 0.327375m));
        }

        // Em andamento
        var emAndamento = Guid.NewGuid();
        lista.Add(new AiJobRecord
        {
            Id = emAndamento, ProviderId = "wavespeed", EndpointId = Endpoint("wavespeed", "seedance-2-0"), ModelId = "seedance-2-0", CapabilityId = "text-to-video",
            Status = AiJobStatus.Running, CreatedAt = agora.AddMinutes(-4), UpdatedAt = agora.AddMinutes(-1), ProviderTaskId = "exemplo-andamento", EstimatedCost = 0.96m,
        });
        usage.Append(new CloudUsageEntry(emAndamento, agora.AddMinutes(-4), "wavespeed", "seedance-2-0", 0.96m, null, "USD"));

        // Com falha (cobrança recusada)
        var falha = Guid.NewGuid();
        lista.Add(new AiJobRecord
        {
            Id = falha, ProviderId = "fal-ai", EndpointId = Endpoint("fal-ai", "seedance-2-0-mini"), ModelId = "seedance-2-0-mini", CapabilityId = "text-to-video",
            Status = AiJobStatus.Failed, CreatedAt = agora.AddHours(-5), UpdatedAt = agora.AddHours(-5), SafeErrorCode = "billing", ProviderMessage = "Insufficient balance",
        });

        // Consumo do mês de outros provedores (só no Histórico)
        var outros = new (string Provider, decimal Valor, int Horas)[] { ("kie-ai", 0.38m, 20), ("elevenlabs", 0.12m, 30), ("fal-ai", 0.54m, 48) };
        foreach (var (provider, valor, horas) in outros)
        {
            var acesso = catalogo.Accesses.First(a => a.ProviderId == provider);
            usage.Append(new CloudUsageEntry(Guid.NewGuid(), agora.AddHours(-horas), provider, acesso.ModelId, valor, valor, "USD"));
        }
        jobs.Save(lista);
    }

    internal static void Mostrar(Window window, CentralDeIaViewModel page, SecaoCentralDeIaViewModel section, double altura)
    {
        window.Height = altura;
        page.Show(section);
        Dispatcher.UIThread.RunJobs();
        for (var i = 0; i < 6; i++)
        {
            Thread.Sleep(60);
            Dispatcher.UIThread.RunJobs();
        }
    }

    /// <summary>Captura a janela (PNG do teste) e grava um JPG de até 1400 px de largura, como as demais imagens dos manuais.</summary>
    private static void Salvar(Window window, string pasta, string nome)
    {
        var png = Ui.Capture(window, "manual-" + nome);
        using var origem = SKBitmap.Decode(png);
        var largura = Math.Min(origem.Width, LarguraMaxima);
        var altura = (int)Math.Round(origem.Height * (largura / (double)origem.Width));
        using var imagem = largura == origem.Width ? origem.Copy() : origem.Resize(new SKImageInfo(largura, altura), SKSamplingOptions.Default);
        using var final = SKImage.FromBitmap(imagem);
        using var dados = final.Encode(SKEncodedImageFormat.Jpeg, 85);
        File.WriteAllBytes(Path.Combine(pasta, nome + ".jpg"), dados.ToArray());
    }
}
