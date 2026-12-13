// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.MediaEngine.Recording;
using MeuEditorDeVideo.Testing;

namespace MeuEditorDeVideo.MediaTests;

/// <summary>
/// Gravação real da tela no Windows com o zoom do atalho (captura GDI + canal local + ffmpeg). Só roda com
/// <c>MED_TESTE_TELA=1</c>, porque grava a tela do computador por alguns segundos e liga/desliga o zoom.
/// </summary>
public class WindowsScreenFeedTests
{
    [FFmpegFact]
    public async Task Grava_a_tela_com_zoom_ligado_e_desligado_em_um_mp4_valido()
    {
        if (!OperatingSystem.IsWindows() || Environment.GetEnvironmentVariable("MED_TESTE_TELA") != "1") return;
        var recorder = new WindowsScreenRecorder();
        var path = Path.Combine(Path.GetTempPath(), "med-zoom-" + Guid.NewGuid().ToString("N") + ".mp4");
        try
        {
            var screen = recorder.Screens()[0];
            await using var recording = await recorder.StartAsync(new ScreenRecordingOptions(path, true, null, null, FrameRate: 15, Area: screen));
            Assert.True(recording.SupportsZoom);
            await Task.Delay(1000);
            Assert.True(recording.ToggleZoom());
            await Task.Delay(1500);
            Assert.True(recording.IsZoomOn);
            Assert.False(recording.ToggleZoom());
            await Task.Delay(1000);
            var file = await recording.StopAsync();
            Assert.True(new FileInfo(file).Length > 10_000);
            // O vídeo tem a duração gravada (cerca de 3,5 s) e o tamanho da tela.
            var ffprobe = Path.Combine(Path.GetDirectoryName(FFmpegLocator.Find()!)!, "ffprobe.exe");
            if (File.Exists(ffprobe))
            {
                var psi = new System.Diagnostics.ProcessStartInfo(ffprobe, $"-v error -select_streams v:0 -show_entries stream=width,height,duration -of csv=p=0 \"{file}\"") { RedirectStandardOutput = true, UseShellExecute = false };
                using var p = System.Diagnostics.Process.Start(psi)!;
                var output = await p.StandardOutput.ReadToEndAsync();
                await p.WaitForExitAsync();
                var fields = output.Trim().Split(',');
                Assert.Equal([screen.Width.ToString(), screen.Height.ToString()], fields[..2]);
                var seconds = double.Parse(fields[2], System.Globalization.CultureInfo.InvariantCulture);
                Assert.InRange(seconds, 2.5, 6.5);
            }
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
