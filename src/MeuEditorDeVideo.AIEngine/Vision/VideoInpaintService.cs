// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Diagnostics;
using System.Globalization;
using MeuEditorDeVideo.AIEngine.Runtime;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Domain.Model;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Remoção de objeto do vídeo com o LaMa (preenchimento de imagem): o FFmpeg decodifica os quadros, em cada um a área do objeto é
/// preenchida pelo modelo (num recorte de 512 × 512 em volta do objeto, com a borda misturada ao resto do quadro) e o FFmpeg
/// codifica o resultado (H.264) com o áudio original. Os modelos têm entrada fixa de 512 × 512: o MI-GAN (preferido, 28 MB) roda na GPU
/// (DirectML) em cerca de 0,04 s por quadro; o LaMa, se estiver instalado, só roda na CPU (a conversão FFT dele não é aceita pelo
/// DirectML) em cerca de 1,6 s por quadro.
/// </summary>
public sealed class VideoInpaintService(IModelRegistry registry, OnnxSessionFactory sessions, IFfmpegCli ffmpeg) : IVideoInpaintService
{
    private const int Side = 512;

    private InstalledModel? Installed() => registry.Find(ModelCapability.Inpainting);

    public bool IsAvailable => ffmpeg.Path is not null && Installed() is not null;

    /// <summary>Tempo por quadro conforme o modelo instalado e o dispositivo (medido: MI-GAN 0,04 s na GPU e 0,45 s na CPU; LaMa 1,6 s na CPU).</summary>
    public double EstimatedSecondsPerFrame => Installed() is { } m && m.Manifest.Id.Contains("migan", StringComparison.OrdinalIgnoreCase)
        ? (m.Manifest.Gpu && sessions.Effective == AiDevice.Gpu ? 0.15 : 0.55)
        : 1.6;

    public Task InpaintAsync(InpaintJob job, IProgress<double>? progress = null, CancellationToken cancellationToken = default) =>
        Task.Run(() => Run(job, progress, cancellationToken), cancellationToken);

    private void Run(InpaintJob job, IProgress<double>? progress, CancellationToken ct)
    {
        var exe = ffmpeg.Path ?? throw new InvalidOperationException("O FFmpeg não foi encontrado.");
        var model = Installed() ?? throw new InvalidOperationException("O modelo de remoção de objetos não está instalado.");
        if (job.Width <= 0 || job.Height <= 0 || job.Fps <= 0) throw new InvalidOperationException("Não foi possível ler o tamanho do vídeo.");
        var inv = CultureInfo.InvariantCulture;
        var total = Math.Max(1, (long)Math.Round(job.DurationSeconds * job.Fps));

        using var session = sessions.Create(model);
        var range = new List<string>();
        if (job.StartSeconds > 0) range.AddRange(["-ss", job.StartSeconds.ToString("0.######", inv)]);
        var limit = new List<string>();
        if (job.DurationSeconds > 0) limit.AddRange(["-t", job.DurationSeconds.ToString("0.######", inv)]);

        using var decoder = Start(exe, [.. new[] { "-v", "error" }, .. range, "-i", job.InputPath, .. limit, "-an", "-f", "rawvideo", "-pix_fmt", "bgr24", "-"], redirectOut: true, redirectIn: false);
        using var encoder = Start(exe, [.. new[] { "-v", "error", "-y", "-f", "rawvideo", "-pix_fmt", "bgr24", "-s", $"{job.Width}x{job.Height}", "-framerate", job.Fps.ToString("0.#####", inv), "-i", "-" },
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
                var polygon = job.MaskAt(done / job.Fps);
                if (polygon is { Count: >= 3 }) Fill(session.Session, frame, polygon);
                System.Runtime.InteropServices.Marshal.Copy(frame.Data, buffer, 0, frameBytes);
                output.Write(buffer, 0, frameBytes);
                progress?.Report(Math.Min(0.99, ++done / (double)total));
            }
            output.Flush();
            encoder.StandardInput.Close();
            encoder.WaitForExit();
            if (done == 0) throw new InvalidOperationException("Nenhum quadro foi lido do vídeo.");
            if (encoder.ExitCode != 0 || !File.Exists(job.OutputPath))
                throw new InvalidOperationException("O FFmpeg não conseguiu gerar o vídeo: " + encoder.StandardError.ReadToEnd().Trim());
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

    /// <summary>Preenche, no próprio quadro (BGR), a área do polígono normalizado.</summary>
    public static void Fill(InferenceSession session, Mat frame, IReadOnlyList<MaskPoint> polygon)
    {
        int w = frame.Width, h = frame.Height;
        using var mask = new Mat(h, w, MatType.CV_8UC1, Scalar.All(0));
        var poly = polygon.Select(p => new Point((int)Math.Round(p.X * (w - 1)), (int)Math.Round(p.Y * (h - 1)))).ToArray();
        Cv2.FillPoly(mask, [poly], Scalar.All(255));
        // Cobre também a borda e a sombra do objeto: 1,5 % do lado maior.
        var grow = Math.Max(3, (int)(Math.Max(w, h) * 0.015)) | 1;
        using (var kernel = Cv2.GetStructuringElement(MorphShapes.Ellipse, new Size(grow * 2 + 1, grow * 2 + 1))) Cv2.Dilate(mask, mask, kernel);
        var box = Cv2.BoundingRect(mask);
        if (box.Width == 0 || box.Height == 0) return;

        // Recorte quadrado de contexto: o dobro do objeto (mínimo 256 px), dentro do quadro.
        var side = Math.Min(Math.Max(Math.Max(box.Width, box.Height) * 2, 256), Math.Min(w, h));
        var cx = Math.Clamp(box.X + box.Width / 2 - side / 2, 0, w - side);
        var cy = Math.Clamp(box.Y + box.Height / 2 - side / 2, 0, h - side);
        var crop = new Rect(cx, cy, side, side);
        using var image = new Mat(frame, crop);
        using var maskCrop = new Mat(mask, crop);
        using var small = new Mat();
        using var smallMask = new Mat();
        Cv2.Resize(image, small, new Size(Side, Side), 0, 0, InterpolationFlags.Area);
        Cv2.Resize(maskCrop, smallMask, new Size(Side, Side), 0, 0, InterpolationFlags.Nearest);

        using var filled = session.InputMetadata.Count == 1 ? RunMiGan(session, small, smallMask) : RunLama(session, small, smallMask);
        using var back = new Mat();
        Cv2.Resize(filled, back, new Size(side, side), 0, 0, InterpolationFlags.Cubic);

        // Mistura: o preenchido vale dentro da máscara, com a borda suavizada; fora dela o quadro original fica intocado.
        using var soft = new Mat();
        maskCrop.ConvertTo(soft, MatType.CV_32FC1, 1 / 255.0);
        Cv2.GaussianBlur(soft, soft, new Size(0, 0), Math.Max(1.5, grow / 3.0));
        for (var y = 0; y < side; y++)
            for (var xx = 0; xx < side; xx++)
            {
                var a = soft.At<float>(y, xx);
                if (a <= 0.001f) continue;
                var dst = image.At<Vec3b>(y, xx);
                var src = back.At<Vec3b>(y, xx);
                image.Set(y, xx, new Vec3b((byte)(dst.Item0 + (src.Item0 - dst.Item0) * a), (byte)(dst.Item1 + (src.Item1 - dst.Item1) * a), (byte)(dst.Item2 + (src.Item2 - dst.Item2) * a)));
            }
    }

    /// <summary>LaMa: entradas "image" (RGB 0…1) e "mask" (1 = buraco); a saída vem em 0…255.</summary>
    private static Mat RunLama(InferenceSession session, Mat small, Mat smallMask)
    {
        var x = new DenseTensor<float>([1, 3, Side, Side]);
        var m = new DenseTensor<float>([1, 1, Side, Side]);
        for (var y = 0; y < Side; y++)
            for (var xx = 0; xx < Side; xx++)
            {
                var p = small.At<Vec3b>(y, xx);
                x[0, 0, y, xx] = p.Item2 / 255f;
                x[0, 1, y, xx] = p.Item1 / 255f;
                x[0, 2, y, xx] = p.Item0 / 255f;
                m[0, 0, y, xx] = smallMask.At<byte>(y, xx) > 0 ? 1f : 0f;
            }
        using var run = session.Run([
            NamedOnnxValue.CreateFromTensor("image", x),
            NamedOnnxValue.CreateFromTensor("mask", m)]);
        var o = run.First().AsTensor<float>();
        var filled = new Mat(Side, Side, MatType.CV_8UC3);
        for (var y = 0; y < Side; y++)
            for (var xx = 0; xx < Side; xx++)
                filled.Set(y, xx, new Vec3b((byte)Math.Clamp(o[0, 2, y, xx], 0, 255), (byte)Math.Clamp(o[0, 1, y, xx], 0, 255), (byte)Math.Clamp(o[0, 0, y, xx], 0, 255)));
        return filled;
    }

    /// <summary>
    /// MI-GAN (gerador de 512 × 512): uma entrada de 4 canais, a máscara do que é conhecido menos 0,5 e a imagem em −1…1 com o
    /// buraco zerado; a saída vem em −1…1.
    /// </summary>
    private static Mat RunMiGan(InferenceSession session, Mat small, Mat smallMask)
    {
        var t = new DenseTensor<float>([1, 4, Side, Side]);
        for (var y = 0; y < Side; y++)
            for (var xx = 0; xx < Side; xx++)
            {
                var known = smallMask.At<byte>(y, xx) > 0 ? 0f : 1f;
                var p = small.At<Vec3b>(y, xx);
                t[0, 0, y, xx] = known - 0.5f;
                t[0, 1, y, xx] = (p.Item2 / 127.5f - 1f) * known;
                t[0, 2, y, xx] = (p.Item1 / 127.5f - 1f) * known;
                t[0, 3, y, xx] = (p.Item0 / 127.5f - 1f) * known;
            }
        using var run = session.Run([NamedOnnxValue.CreateFromTensor(session.InputMetadata.Keys.First(), t)]);
        var o = run.First().AsTensor<float>();
        var filled = new Mat(Side, Side, MatType.CV_8UC3);
        byte C(int k, int y, int xx) => (byte)Math.Clamp((o[0, k, y, xx] * 0.5f + 0.5f) * 255f, 0, 255);
        for (var y = 0; y < Side; y++)
            for (var xx = 0; xx < Side; xx++)
                filled.Set(y, xx, new Vec3b(C(2, y, xx), C(1, y, xx), C(0, y, xx)));
        return filled;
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
        try { p.PriorityClass = ProcessPriorityClass.BelowNormal; }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }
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
