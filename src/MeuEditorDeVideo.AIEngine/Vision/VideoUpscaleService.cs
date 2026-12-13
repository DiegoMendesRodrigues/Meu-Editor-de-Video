// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Diagnostics;
using System.Globalization;
using MeuEditorDeVideo.AIEngine.Runtime;
using MeuEditorDeVideo.Core.Abstractions;
using MeuEditorDeVideo.Core.AI;
using OpenCvSharp;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Ampliação de vídeo 4× por IA: o FFmpeg decodifica os quadros, o modelo escolhido os amplia por blocos e o FFmpeg
/// codifica o resultado (H.264) com o áudio original. Roda inteiramente neste computador.
/// </summary>
public sealed class VideoUpscaleService(IModelRegistry registry, OnnxSessionFactory sessions, IHardwareInfoService hardware, IFfmpegCli ffmpeg) : IVideoUpscaleService
{
    private InstalledModel? Installed(string id) =>
        registry.Installed.FirstOrDefault(m => m.Manifest.Capability == ModelCapability.VideoUpscaling && m.Manifest.Id == id);

    public bool IsAvailable => ffmpeg.Path is not null
        && registry.Installed.Any(m => m.Manifest.Capability == ModelCapability.VideoUpscaling);

    private GpuInfo? GpuInUse() => sessions.Effective == AiDevice.Gpu ? hardware.Get().BestGpu : null;

    public UpscaleHardware Hardware
    {
        get
        {
            var hw = hardware.Get();
            var gpu = hw.BestGpu;
            return new UpscaleHardware(gpu?.Name ?? "", gpu is null ? 0 : gpu.VideoMemoryBytes / 1073741824.0, gpu?.Dedicated ?? false,
                GpuInUse() is not null, hw.TotalMemoryBytes / 1073741824.0);
        }
    }

    public IReadOnlyList<UpscaleOption> Describe(int width, int height, double fps, double seconds)
    {
        var gpu = GpuInUse();
        var recommended = UpscaleAdvisor.Recommend(hardware.Get(), gpu is not null);
        var frames = Math.Max(1, seconds * fps);
        return UpscaleAdvisor.Profiles.Select(p => new UpscaleOption(p.Id, p.Name, p.WhenToUse, Installed(p.Id) is not null, p.Id == recommended,
            width > 0 && height > 0 ? UpscaleAdvisor.EstimateSeconds(p, width, height, frames, gpu) : 0)).ToList();
    }

    public (int Width, int Height) OutputSize(int width, int height, bool fit4K) => UpscaleAdvisor.OutputSize(width, height, fit4K);

    public Task UpscaleAsync(UpscaleJob job, IProgress<double>? progress = null, CancellationToken cancellationToken = default) =>
        Task.Run(() => Run(job, progress, cancellationToken), cancellationToken);

    private void Run(UpscaleJob job, IProgress<double>? progress, CancellationToken ct)
    {
        var exe = ffmpeg.Path ?? throw new InvalidOperationException("O FFmpeg não foi encontrado.");
        var profile = UpscaleAdvisor.Profiles.FirstOrDefault(p => p.Id == job.ModelId)
            ?? throw new InvalidOperationException("Modelo de ampliação desconhecido.");
        var model = Installed(job.ModelId) ?? throw new InvalidOperationException("O modelo de ampliação escolhido não está instalado.");
        if (job.Width <= 0 || job.Height <= 0 || job.Fps <= 0) throw new InvalidOperationException("Não foi possível ler o tamanho do vídeo.");
        var (ow, oh) = OutputSize(job.Width, job.Height, job.Fit4K);
        var total = Math.Max(1, (long)Math.Round(job.DurationSeconds * job.Fps));
        var inv = CultureInfo.InvariantCulture;

        using var session = sessions.Create(model);
        var upscaler = new TileUpscaler(session.Session, profile.Tile);

        var range = new List<string>();
        if (job.StartSeconds > 0) range.AddRange(["-ss", job.StartSeconds.ToString("0.######", inv)]);
        var limit = new List<string>();
        if (job.DurationSeconds > 0) limit.AddRange(["-t", job.DurationSeconds.ToString("0.######", inv)]);

        using var decoder = Start(exe, [.. new[] { "-v", "error" }, .. range, "-i", job.InputPath, .. limit, "-an", "-f", "rawvideo", "-pix_fmt", "bgr24", "-"], redirectOut: true, redirectIn: false);
        using var encoder = Start(exe, [.. new[] { "-v", "error", "-y", "-f", "rawvideo", "-pix_fmt", "bgr24", "-s", $"{ow}x{oh}", "-framerate", job.Fps.ToString("0.#####", inv), "-i", "-" },
            .. range, "-i", job.InputPath, .. limit,
            "-map", "0:v:0", "-map", "1:a:0?", "-c:v", "libx264", "-preset", "medium", "-crf", "18", "-pix_fmt", "yuv420p",
            "-c:a", "aac", "-b:a", "192k", "-movflags", "+faststart", job.OutputPath], redirectOut: false, redirectIn: true);

        var finished = false;
        try
        {
            var input = decoder.StandardOutput.BaseStream;
            var output = encoder.StandardInput.BaseStream;
            var frameBytes = job.Width * job.Height * 3;
            var buffer = new byte[frameBytes];
            long done = 0;
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                if (!ReadFully(input, buffer)) break;
                using var frame = new Mat(job.Height, job.Width, MatType.CV_8UC3);
                System.Runtime.InteropServices.Marshal.Copy(buffer, 0, frame.Data, frameBytes);
                using var up = upscaler.Upscale(frame, null, ct);
                Mat shown = up;
                Mat? resized = null;
                if (up.Width != ow || up.Height != oh)
                {
                    resized = new Mat();
                    Cv2.Resize(up, resized, new Size(ow, oh), 0, 0, InterpolationFlags.Area);
                    shown = resized;
                }
                try
                {
                    var data = new byte[ow * oh * 3];
                    System.Runtime.InteropServices.Marshal.Copy(shown.Data, data, 0, data.Length);
                    output.Write(data, 0, data.Length);
                }
                finally { resized?.Dispose(); }
                progress?.Report(Math.Min(0.99, ++done / (double)total));
            }
            output.Flush();
            encoder.StandardInput.Close();
            encoder.WaitForExit();
            if (done == 0) throw new InvalidOperationException("Nenhum quadro foi lido do vídeo.");
            if (encoder.ExitCode != 0 || !File.Exists(job.OutputPath))
                throw new InvalidOperationException("O FFmpeg não conseguiu gerar o vídeo ampliado: " + encoder.StandardError.ReadToEnd().Trim());
            finished = true;
            progress?.Report(1);
        }
        finally
        {
            Kill(decoder);
            Kill(encoder);
            if (!finished) TryDelete(job.OutputPath);
        }
    }

    private static Process Start(string exe, IEnumerable<string> args, bool redirectOut, bool redirectIn)
    {
        var info = new ProcessStartInfo(exe)
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = redirectOut, RedirectStandardInput = redirectIn,
            RedirectStandardError = true,
        };
        foreach (var a in args) info.ArgumentList.Add(a);
        var p = Process.Start(info) ?? throw new InvalidOperationException("Não foi possível iniciar o FFmpeg.");
        // Prioridade baixa: a interface (animações, progresso) continua fluida mesmo com todos os núcleos ocupados.
        try { p.PriorityClass = ProcessPriorityClass.BelowNormal; }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }
        // O erro padrão é lido só no fim; descarta o excesso para o FFmpeg não travar com o pipe cheio.
        p.ErrorDataReceived += (_, _) => { };
        return p;
    }

    private static bool ReadFully(Stream s, byte[] buffer)
    {
        var read = 0;
        while (read < buffer.Length)
        {
            var n = s.Read(buffer, read, buffer.Length - read);
            if (n <= 0) return false;
            read += n;
        }
        return true;
    }

    private static void Kill(Process p)
    {
        try { if (!p.HasExited) p.Kill(true); }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
