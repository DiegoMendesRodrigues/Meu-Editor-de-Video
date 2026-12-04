// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MeuEditorDeVideo.Application.Languages;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.Languages;
using MeuEditorDeVideo.ModelDownloads;
using MeuEditorDeVideo.Presentation.Localization;
using MeuEditorDeVideo.Presentation.ViewModels;

namespace MeuEditorDeVideo.UnitTests.Application;

/// <summary>Pacotes de idioma instaláveis: índice do site, validação do .zip, instalação, tradução e manual do idioma instalado.</summary>
[Collection("Translator")]
public sealed class LanguagePackTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "med-idiomas-" + Guid.NewGuid().ToString("N"));
    private readonly FakePaths _paths;

    public LanguagePackTests()
    {
        Directory.CreateDirectory(_root);
        _paths = new FakePaths(_root);
    }

    public void Dispose()
    {
        LanguagePackStore.Register(Path.Combine(_root, "nenhum"));
        Translator.Reset();
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
    }

    private sealed class FakePaths(string root) : IAppPaths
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

    private sealed class FakeCatalog(IReadOnlyList<LanguagePackInfo> packs) : ILanguageCatalog
    {
        public Task<IReadOnlyList<LanguagePackInfo>> FetchAsync(CancellationToken cancellationToken = default) => Task.FromResult(packs);
    }

    /// <summary>"Baixa" copiando um zip pronto e confere o tamanho e o SHA-256, como o downloader de verdade.</summary>
    private sealed class FakeDownloader(string zip) : IModelDownloader
    {
        public Uri? Requested { get; private set; }

        public Task DownloadAsync(Uri url, string destination, long expectedBytes, string sha256, IProgress<long>? progress = null,
            CancellationToken cancellationToken = default)
        {
            Requested = url;
            File.Copy(zip, destination, overwrite: true);
            if (new FileInfo(destination).Length != expectedBytes || Hash(File.ReadAllBytes(destination)) != sha256)
                throw new InvalidDataException("Download incompleto.");
            return Task.CompletedTask;
        }
    }

    private static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    private const string Tsv = "00000001\tCiao\n";

    /// <summary>Monta um pacote como o scripts/build-language-pack.py: manifest.json com o SHA-256 de cada arquivo.</summary>
    private string BuildZip(string code = "it-IT", Action<Dictionary<string, byte[]>>? changeFiles = null, Action<Dictionary<string, object?>>? changeManifest = null,
        IEnumerable<(string Name, byte[] Data)>? extraEntries = null)
    {
        var files = new Dictionary<string, byte[]>
        {
            ["strings.tsv"] = Encoding.UTF8.GetBytes(Tsv),
            ["manual/MANUAL_DO_USUARIO.md"] = Encoding.UTF8.GetBytes("# Manuale utente\n\nTesto.\n"),
        };
        changeFiles?.Invoke(files);
        var manifest = new Dictionary<string, object?>
        {
            ["format"] = 1, ["code"] = code, ["name"] = "Italiano", ["englishName"] = "Italian", ["version"] = "1.0.0", ["appVersion"] = "1.4.1",
            ["files"] = files.ToDictionary(f => f.Key, f => Hash(f.Value)),
        };
        changeManifest?.Invoke(manifest);
        var path = Path.Combine(_root, $"pacote-{Guid.NewGuid():N}.zip");
        using (var zip = ZipFile.Open(path, ZipArchiveMode.Create))
        {
            void Add(string name, byte[] data)
            {
                using var s = zip.CreateEntry(name).Open();
                s.Write(data);
            }
            Add("manifest.json", JsonSerializer.SerializeToUtf8Bytes(manifest));
            foreach (var (name, data) in files) Add(name, data);
            foreach (var (name, data) in extraEntries ?? []) Add(name, data);
        }
        return path;
    }

    private LanguagePackInstaller Installer(string zip, out FakeDownloader downloader, IReadOnlyList<LanguagePackInfo>? packs = null)
    {
        downloader = new FakeDownloader(zip);
        return new LanguagePackInstaller(_paths, new FakeCatalog(packs ?? []), downloader);
    }

    private static LanguagePackInfo InfoOf(string zip, string code = "it-IT", string version = "1.0.0") =>
        new(code, "Italiano", "Italian", version, "1.4.1", "meu-editor-de-videos-idioma-it-IT-1.0.0.zip",
            new FileInfo(zip).Length, Hash(File.ReadAllBytes(zip)), 100);

    // ------------------------------------------------------------------ índice do site

    [Fact]
    public void Indice_do_site_e_lido_e_entradas_invalidas_sao_ignoradas()
    {
        var sha = new string('a', 64);
        var json = $$"""
            {"format":1,"packs":[
              {"code":"it-IT","name":"Italiano","englishName":"Italian","version":"1.0.0","appVersion":"1.4.1","file":"it.zip","size":1000,"sha256":"{{sha}}","coverage":100},
              {"code":"../x","name":"Mau","englishName":"Bad","version":"1","file":"x.zip","size":10,"sha256":"{{sha}}"},
              {"code":"nl","name":"Nederlands","englishName":"Dutch","version":"1.0.0","file":"sub/nl.zip","size":10,"sha256":"{{sha}}"},
              {"code":"fr-CA","name":"Français (Canada)","englishName":"French (Canada)","version":"1.0.0","file":"fr.zip","size":10,"sha256":"curto"},
              {"code":"ja-JP","name":"日本語","englishName":"Japanese","version":"1.0.0","file":"ja.zip","size":2048,"sha256":"{{sha}}","coverage":97}
            ]}
            """;

        var packs = HttpLanguageCatalog.Parse(Encoding.UTF8.GetBytes(json));

        Assert.Equal(["it-IT", "ja-JP"], packs.Select(p => p.Code).ToArray());
        Assert.Equal("Italiano", packs[0].Name);
        Assert.Equal(97, packs[1].Coverage);
        Assert.Equal(new Uri("https://meueditordevideos.aplicativoia.online/languages/it.zip"), LanguageEndpoints.PackUrl(packs[0].File));
    }

    [Fact]
    public void Indice_com_formato_novo_ou_texto_invalido_vira_erro_de_E_S()
    {
        Assert.Throws<IOException>(() => HttpLanguageCatalog.Parse("""{"format":2,"packs":[]}"""u8));
        Assert.Throws<IOException>(() => HttpLanguageCatalog.Parse("nao e json"u8));
        Assert.Empty(HttpLanguageCatalog.Parse("""{"format":1}"""u8));
    }

    [Theory]
    [InlineData("it-IT", true)]
    [InlineData("nl", true)]
    [InlineData("zh-Hans-CN", true)]
    [InlineData("", false)]
    [InlineData("../it", false)]
    [InlineData("it IT", false)]
    [InlineData("i", false)]
    public void Codigo_de_idioma_valido(string code, bool valid) => Assert.Equal(valid, LanguageEndpoints.IsValidCode(code));

    // ------------------------------------------------------------------ instalação

    [Fact]
    public async Task Instalar_extrai_registra_o_idioma_e_baixa_do_endereco_do_site()
    {
        var zip = BuildZip();
        var installer = Installer(zip, out var downloader);
        var progress = new List<double>();

        var language = await installer.InstallAsync(InfoOf(zip), new Progress<double>(progress.Add));

        Assert.Equal("it-IT", language.Code);
        Assert.Equal("Italiano", language.Name);
        Assert.Equal(new Uri("https://meueditordevideos.aplicativoia.online/languages/meu-editor-de-videos-idioma-it-IT-1.0.0.zip"), downloader.Requested);
        Assert.True(File.Exists(Path.Combine(language.Folder, "strings.tsv")));
        Assert.True(SupportedLanguages.IsSupported("it-IT"));
        Assert.Contains(("it-IT", "Italiano"), SupportedLanguages.All);
        Assert.Equal("it-IT", SupportedLanguages.FromCulture("it-IT"));
        Assert.Equal("it-IT", SupportedLanguages.FromCulture("it-CH")); // vizinho do mesmo idioma
        Assert.Equal(LanguagePackStore.ManualPath("it-IT"), Path.Combine(language.Folder, "manual", "MANUAL_DO_USUARIO.md"));
        Assert.Empty(Directory.GetFileSystemEntries(Path.Combine(_paths.LocalData, "downloads-idiomas"))); // o .zip baixado é apagado
        Assert.DoesNotContain(Directory.GetDirectories(installer.Folder), d => Path.GetFileName(d).StartsWith('.'));
    }

    [Fact]
    public void Idiomas_instalados_sao_encontrados_ao_abrir_o_programa_e_o_tradutor_usa_o_strings_do_pacote()
    {
        var zip = BuildZip();
        Installer(zip, out _).Install(zip, "it-IT");
        LanguagePackStore.Register(Path.Combine(_root, "nenhum"));
        Assert.False(SupportedLanguages.IsSupported("it-IT"));

        LanguagePackStore.Register(LanguagePackStore.FolderFor(_paths));

        Assert.True(SupportedLanguages.IsSupported("it-IT"));
        var strings = LanguagePackStore.StringsPath("it-IT");
        Assert.NotNull(strings);
        // O origem.json é o da pasta i18n do repositório; o texto traduzido vem do strings.tsv do pacote.
        var i18n = Path.Combine(FindRepository(), "resources", "i18n");
        var id = Translator.IdOf("Salvar");
        var custom = Path.Combine(_root, "strings-teste.tsv");
        File.WriteAllText(custom, id + "\tSalva\n");
        Translator.Load("it-IT", i18n, custom);
        Assert.Equal("Salva", Translator.T("Salvar"));
        Assert.Equal("it-IT", Translator.Language);
    }

    [Fact]
    public void Reinstalar_substitui_o_idioma_e_remover_apaga_a_pasta()
    {
        var first = BuildZip();
        var installer = Installer(first, out _);
        installer.Install(first, "it-IT");
        var second = BuildZip(changeFiles: f => f["strings.tsv"] = Encoding.UTF8.GetBytes("00000002\tCome stai\n"));

        installer.Install(second, "it-IT");

        Assert.Equal("00000002\tCome stai\n", File.ReadAllText(LanguagePackStore.StringsPath("it-IT")!));
        Assert.False(Directory.Exists(Path.Combine(installer.Folder, "it-IT.anterior")));

        installer.Remove("it-IT");

        Assert.Null(LanguagePackStore.Find("it-IT"));
        Assert.False(SupportedLanguages.IsSupported("it-IT"));
        Assert.False(Directory.Exists(Path.Combine(installer.Folder, "it-IT")));
    }

    [Fact]
    public void Pacote_invalido_e_recusado_sem_mexer_no_idioma_instalado()
    {
        var good = BuildZip();
        var installer = Installer(good, out _);
        installer.Install(good, "it-IT");

        void Recusa(string zip, string code = "it-IT")
        {
            Assert.Throws<InvalidDataException>(() => installer.Install(zip, code));
            Assert.Equal(Tsv, File.ReadAllText(LanguagePackStore.StringsPath("it-IT")!)); // continua o de antes
            Assert.DoesNotContain(Directory.GetDirectories(installer.Folder), d => Path.GetFileName(d).StartsWith('.'));
        }

        // SHA-256 que não confere
        Recusa(BuildZip(changeManifest: m => m["files"] = new Dictionary<string, string> { ["strings.tsv"] = new string('0', 64), ["manual/MANUAL_DO_USUARIO.md"] = new string('0', 64) }));
        // código diferente do esperado
        Recusa(BuildZip(code: "nl"));
        // formato novo
        Recusa(BuildZip(changeManifest: m => m["format"] = 2));
        // arquivo fora do manifesto
        Recusa(BuildZip(extraEntries: [("manual/extra.md", "x"u8.ToArray())]));
        // arquivos não permitidos e caminhos perigosos
        Recusa(BuildZip(extraEntries: [("programa.exe", "MZ"u8.ToArray())]));
        Recusa(BuildZip(extraEntries: [("manual/../../fora.md", "x"u8.ToArray())]));
        Recusa(BuildZip(extraEntries: [("/raiz.md", "x"u8.ToArray())]));
        // sem strings.tsv
        Recusa(BuildZip(changeFiles: f => f.Remove("strings.tsv"), changeManifest: m => m["files"] = new Dictionary<string, string>()));
    }

    [Fact]
    public void Idiomas_de_fabrica_nao_podem_ser_trocados_por_pacote()
    {
        var zip = BuildZip(code: "en");
        var installer = Installer(zip, out _);

        Assert.Throws<InvalidDataException>(() => installer.Install(zip, "en"));
        Assert.Throws<InvalidDataException>(() => installer.Install(zip, "../en"));
    }

    [Fact]
    public async Task Download_com_hash_diferente_do_indice_nao_instala()
    {
        var zip = BuildZip();
        var installer = Installer(zip, out _);
        var pack = InfoOf(zip) with { Sha256 = new string('b', 64) };

        await Assert.ThrowsAsync<InvalidDataException>(() => installer.InstallAsync(pack));

        Assert.Null(LanguagePackStore.Find("it-IT"));
    }

    // ------------------------------------------------------------------ janela de instalação

    [Fact]
    public async Task Janela_lista_o_que_falta_instala_e_avisa_para_aplicar_o_idioma()
    {
        var zip = BuildZip();
        var packs = new[] { InfoOf(zip), InfoOf(zip, "nl") with { Name = "Nederlands", EnglishName = "Dutch" }, InfoOf(zip, "en") };
        var installer = Installer(zip, out _, packs);
        var vm = new LanguagePacksViewModel(installer);
        string? applied = null;
        vm.LanguageInstalled += (_, code) => applied = code;

        await vm.RefreshAsync();

        Assert.True(vm.HasNoInstalled);
        Assert.Equal(["Italiano", "Nederlands"], vm.Available.Select(a => a.Name).ToArray()); // "en" é de fábrica: não aparece
        Assert.Contains("1.0.0", vm.Available[0].Details);
        Assert.Contains("100%", vm.Available[0].Details);

        await vm.InstallCommand.ExecuteAsync(vm.Available[0]);

        Assert.Equal("it-IT", applied);
        Assert.Equal("it-IT", vm.InstalledCode);
        Assert.Single(vm.Installed);
        Assert.False(vm.IsBusy);

        // Com o idioma instalado, o site só o oferece de novo se tiver versão mais nova.
        await vm.RefreshAsync();
        Assert.Equal(["Nederlands"], vm.Available.Select(a => a.Name).ToArray());
        Assert.False(vm.HasNoInstalled);
    }

    [Fact]
    public async Task Janela_mostra_o_erro_quando_o_site_nao_responde()
    {
        var installer = new LanguagePackInstaller(_paths, new ThrowingCatalog(), new FakeDownloader("nenhum"));
        var vm = new LanguagePacksViewModel(installer);

        await vm.RefreshAsync();

        Assert.Equal("O site ainda não publicou nenhum pacote de idioma.", vm.Status);
        Assert.False(vm.HasNoAvailable); // com erro só a mensagem aparece, sem "nenhum idioma novo"
        Assert.False(vm.IsBusy);
    }

    private sealed class ThrowingCatalog : ILanguageCatalog
    {
        public Task<IReadOnlyList<LanguagePackInfo>> FetchAsync(CancellationToken cancellationToken = default) =>
            throw new IOException("O site ainda não publicou nenhum pacote de idioma.");
    }

    [Theory]
    [InlineData("1.1.0", "1.0.0", true)]
    [InlineData("1.0.0", "1.0.0", false)]
    [InlineData("1.0.0", "1.2.0", false)]
    [InlineData("2", "1.9", true)]
    public void Versao_do_site_so_vale_se_for_mais_nova(string site, string installed, bool newer) =>
        Assert.Equal(newer, LanguagePacksViewModel.IsNewer(site, installed));

    // ------------------------------------------------------------------ pacote gerado pelo script, pelo pipeline real (servidor simulado)

    /// <summary>Serve o index.json e o .zip de uma pasta como se fossem o site (sem rede).</summary>
    private sealed class SiteSimulado(string folder) : HttpMessageHandler
    {
        public List<Uri> Pedidos { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Pedidos.Add(request.RequestUri!);
            var file = Path.Combine(folder, Path.GetFileName(request.RequestUri!.AbsolutePath));
            if (request.RequestUri.Host != LanguageEndpoints.Host || !File.Exists(file))
                return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.NotFound));
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new ByteArrayContent(File.ReadAllBytes(file)) });
        }
    }

    /// <summary>
    /// Com <c>MED_PACOTES_IDIOMA</c> apontando para a pasta de saída de <c>scripts/build-language-pack.py</c> (index.json e .zip), instala
    /// cada pacote pelo catálogo, pelo downloader e pelo instalador de verdade, com o site simulado.
    /// </summary>
    [Fact]
    public async Task Pacotes_gerados_pelo_script_instalam_pelo_pipeline_real()
    {
        var folder = Environment.GetEnvironmentVariable("MED_PACOTES_IDIOMA");
        if (string.IsNullOrEmpty(folder)) return;
        var site = new SiteSimulado(folder);
        using var catalog = new HttpLanguageCatalog(handler: site);
        using var downloader = new HttpModelDownloader([LanguageEndpoints.Host], handler: site);
        var installer = new LanguagePackInstaller(_paths, catalog, downloader);

        var packs = await installer.ListAvailableAsync();

        Assert.NotEmpty(packs);
        foreach (var pack in packs)
        {
            var language = await installer.InstallAsync(pack);
            Assert.Equal(pack.Code, language.Code);
            Assert.Equal(pack.Name, language.Name);
            Assert.True(File.Exists(Path.Combine(language.Folder, "strings.tsv")));
            Assert.NotNull(LanguagePackStore.ManualPath(pack.Code));
            // O idioma carrega no tradutor com o origem.json do programa e traduz de verdade.
            Translator.Load(pack.Code, Path.Combine(FindRepository(), "resources", "i18n"), LanguagePackStore.StringsPath(pack.Code));
            Assert.True(Translator.IsActive);
            Assert.NotEqual("Salvar", Translator.T("Salvar"));
            Assert.NotEqual("Exportar", Translator.T("Exportar"));
        }
        Assert.All(site.Pedidos, u => Assert.Equal(LanguageEndpoints.Host, u.Host));
    }

    // ------------------------------------------------------------------ pacote do italiano do repositório

    /// <summary>O pacote de resources/languages/it-IT (o que o site recebe) aponta só para textos de origem, com os mesmos marcadores, e o manual tem a estrutura do original.</summary>
    [Fact]
    public void Pacote_do_italiano_do_repositorio_e_consistente()
    {
        var root = FindRepository();
        var folder = Path.Combine(root, "resources", "languages", "it-IT");
        var sources = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(Path.Combine(root, "resources", "i18n", "origem.json")))!;
        var byId = sources.GroupBy(Translator.IdOf).ToDictionary(g => g.Key, g => g.First());
        var lines = File.ReadAllLines(Path.Combine(folder, "strings.tsv"));

        Assert.True(lines.Length >= byId.Count - 5, $"Só {lines.Length} de {byId.Count} textos traduzidos.");
        foreach (var line in lines)
        {
            var tab = line.IndexOf('\t');
            Assert.Equal(8, tab);
            Assert.True(byId.TryGetValue(line[..tab], out var source), $"Id sem origem: {line}");
            Assert.Equal(Markers(source!), Markers(line[(tab + 1)..]));
        }

        var original = File.ReadAllLines(Path.Combine(root, "documentation", "MANUAL_DO_USUARIO.md"));
        var manual = File.ReadAllLines(Path.Combine(folder, "MANUAL_DO_USUARIO.md"));
        Assert.Equal(original.Count(l => l.StartsWith('#')), manual.Count(l => l.StartsWith('#')));
        Assert.DoesNotContain(manual, l => l.Contains("imagens/pt-BR"));
        var info = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(folder, "language.json")));
        Assert.Equal("it-IT", info.GetProperty("code").GetString());
    }

    private static string Markers(string text) =>
        string.Join(",", System.Text.RegularExpressions.Regex.Matches(text, @"\{\d+\}").Select(m => m.Value).Order());

    private static string FindRepository()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "MeuEditorDeVideo.sln"))) return dir.FullName;
        throw new DirectoryNotFoundException("Raiz do repositório não encontrada.");
    }
}
