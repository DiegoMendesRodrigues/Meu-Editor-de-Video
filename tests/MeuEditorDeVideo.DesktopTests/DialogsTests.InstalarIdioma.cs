// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Avalonia.Controls;
using Avalonia.Threading;
using MeuEditorDeVideo.Application.Languages;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Languages;
using MeuEditorDeVideo.Desktop.Views.Dialogs;
using MeuEditorDeVideo.DesktopTests.Support;
using MeuEditorDeVideo.Presentation.ViewModels;

namespace MeuEditorDeVideo.DesktopTests;

/// <summary>Ao clicar em Instalar: só a mensagem "Aguarde a instalação…", que fecha sozinha, e depois a janela de idiomas fecha.</summary>
public partial class DialogsTests
{
    /// <summary>Copia um zip pronto, devagar, como se baixasse.</summary>
    private sealed class DownloaderLento(string zip) : IModelDownloader
    {
        public async Task DownloadAsync(Uri url, string destination, long expectedBytes, string sha256, IProgress<long>? progress = null,
            CancellationToken cancellationToken = default)
        {
            await Task.Delay(600, cancellationToken);
            File.Copy(zip, destination, overwrite: true);
        }
    }

    private sealed class UmIdioma(LanguagePackInfo pack) : ILanguageCatalog
    {
        public Task<IReadOnlyList<LanguagePackInfo>> FetchAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LanguagePackInfo>>([pack]);
    }

    [Fact]
    public void Instalar_mostra_a_mensagem_de_espera_que_fecha_sozinha_e_depois_fecha_a_janela_sem_perguntar_nada()
    {
        var root = Path.Combine(Path.GetTempPath(), "med-teste-instalar-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            // Pacote mínimo válido: manifest.json + strings.tsv.
            var tsv = Encoding.UTF8.GetBytes("00000001\tCiao\n");
            var hash = Convert.ToHexStringLower(SHA256.HashData(tsv));
            var zip = Path.Combine(root, "pacote.zip");
            using (var archive = ZipFile.Open(zip, ZipArchiveMode.Create))
            {
                using (var m = archive.CreateEntry("manifest.json").Open())
                    m.Write(Encoding.UTF8.GetBytes(
                        "{\"format\":1,\"code\":\"xx-YY\",\"name\":\"Teste\",\"version\":\"1.0.0\",\"files\":{\"strings.tsv\":\"" + hash + "\"}}"));
                using var t = archive.CreateEntry("strings.tsv").Open();
                t.Write(tsv);
            }
            var info = new LanguagePackInfo("xx-YY", "Teste", "Test", "1.0.0", "1.4.1", "teste.zip", new FileInfo(zip).Length,
                Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(zip))), 100);
            var vm = new LanguagePacksViewModel(new LanguagePackInstaller(new IdiomasPaths(root), new UmIdioma(info), new DownloaderLento(zip)));

            Ui.Run(() =>
            {
                var window = new LanguagePacksWindow(vm);
                var closed = false;
                window.Closed += (_, _) => closed = true;
                window.Show();
                Pump(() => vm.Available.Count == 1);
                Assert.Single(vm.Available);

                var command = vm.InstallCommand.ExecuteAsync(vm.Available[0]);
                Pump(() => command.IsCompleted && closed);

                Assert.True(command.IsCompleted);
                Assert.Equal("xx-YY", vm.InstalledCode);
                Assert.False(vm.IsInstalling);
                Assert.True(closed, "A janela de idiomas deveria ter fechado sozinha ao terminar a instalação.");
                Assert.Equal("Aguarde a instalação…", window.LastWaitMessage); // só a mensagem; fechou sozinha (a instalação terminou)
            });
        }
        finally
        {
            LanguagePackStore.Register(Path.Combine(root, "nenhum"));
            try { Directory.Delete(root, recursive: true); }
            catch (IOException) { }
        }
    }

    /// <summary>Roda a fila da interface até a condição valer (no máximo 20 s).</summary>
    private static void Pump(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(20);
        while (DateTime.UtcNow < deadline && !condition())
        {
            Dispatcher.UIThread.RunJobs();
            Task.Delay(15).GetAwaiter().GetResult();
        }
        Dispatcher.UIThread.RunJobs();
    }
}
