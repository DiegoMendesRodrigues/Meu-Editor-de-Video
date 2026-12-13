// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Microsoft.ML.OnnxRuntime;
using OpenCvSharp;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Super-resolução por blocos para redes convolucionais de ampliação fixa (Real-ESRGAN, APISR): entrada RGB [1,3,H,W] em 0…1,
/// saída [1,3,S·H,S·W]. Os blocos se sobrepõem e são misturados com uma rampa para não deixar emendas.
/// </summary>
public sealed class TileUpscaler(InferenceSession session, int tile, int scale = 4)
{
    private const int Overlap = 16, Window = 8;
    private readonly string _input = session.InputMetadata.Keys.First();
    private readonly string _output = session.OutputMetadata.Keys.First();

    public int Scale { get; } = scale;

    /// <summary>Amplia uma imagem BGR de 8 bits (3 canais).</summary>
    public Mat Upscale(Mat bgr, IProgress<double>? progress, CancellationToken ct)
    {
        int w = bgr.Width, h = bgr.Height, s = Scale;
        using var acc = new Mat(h * s, w * s, MatType.CV_32FC3, Scalar.All(0));
        using var weight = new Mat(h * s, w * s, MatType.CV_32FC1, Scalar.All(0));
        var step = tile - 2 * Overlap;
        var xs = Starts(w, step);
        var ys = Starts(h, step);
        var done = 0;
        foreach (var y0 in ys)
        foreach (var x0 in xs)
        {
            ct.ThrowIfCancellationRequested();
            var rect = new Rect(x0, y0, Math.Min(tile, w - x0), Math.Min(tile, h - y0));
            using var part = new Mat(bgr, rect);
            using var up = Run(part);
            var target = new Rect(rect.X * s, rect.Y * s, rect.Width * s, rect.Height * s);
            using var mask = Feather(rect.Width * s, rect.Height * s, Overlap * s, x0 > 0, y0 > 0, x0 + rect.Width < w, y0 + rect.Height < h);
            using var mask3 = new Mat();
            Cv2.Merge([mask, mask, mask], mask3);
            using var weighted = up.Mul(mask3);
            using (var accRoi = new Mat(acc, target)) Cv2.Add(accRoi, weighted, accRoi);
            using (var wRoi = new Mat(weight, target)) Cv2.Add(wRoi, mask, wRoi);
            progress?.Report(++done / (double)(xs.Count * ys.Count));
        }
        using var w3 = new Mat();
        Cv2.Merge([weight, weight, weight], w3);
        using var normalized = new Mat();
        Cv2.Divide(acc, w3, normalized);
        var result = new Mat();
        normalized.ConvertTo(result, MatType.CV_8UC3, 255);
        return result;
    }

    private List<int> Starts(int size, int step)
    {
        if (size <= tile) return [0];
        var list = new List<int>();
        for (var p = 0; ; p += step)
        {
            if (p + tile >= size)
            {
                list.Add(size - tile);
                break;
            }
            list.Add(p);
        }
        return list;
    }

    /// <summary>Peso com rampa linear nas bordas internas (mistura suave entre blocos).</summary>
    private static Mat Feather(int w, int h, int ramp, bool left, bool top, bool right, bool bottom)
    {
        var data = new float[w * h];
        for (var y = 0; y < h; y++)
        for (var x = 0; x < w; x++)
        {
            float v = 1;
            if (left) v = Math.Min(v, (x + 1f) / ramp);
            if (top) v = Math.Min(v, (y + 1f) / ramp);
            if (right) v = Math.Min(v, (w - x) / (float)ramp);
            if (bottom) v = Math.Min(v, (h - y) / (float)ramp);
            data[y * w + x] = Math.Clamp(v, 1e-3f, 1);
        }
        var m = new Mat(h, w, MatType.CV_32FC1);
        System.Runtime.InteropServices.Marshal.Copy(data, 0, m.Data, data.Length);
        return m;
    }

    /// <summary>Executa a rede num bloco BGR de 8 bits; devolve BGR float 0…1 com S vezes o tamanho.</summary>
    private Mat Run(Mat part)
    {
        int w = part.Width, h = part.Height;
        var pw = (w + Window - 1) / Window * Window;
        var ph = (h + Window - 1) / Window * Window;
        using var padded = new Mat();
        Cv2.CopyMakeBorder(part, padded, 0, ph - h, 0, pw - w, BorderTypes.Reflect101);
        using var cont = padded.Clone();
        var plane = pw * ph;
        var data = new float[3 * plane];
        var bytes = new byte[plane * 3];
        System.Runtime.InteropServices.Marshal.Copy(cont.Data, bytes, 0, bytes.Length);
        for (var i = 0; i < plane; i++)
        {
            data[i] = bytes[i * 3 + 2] / 255f;
            data[plane + i] = bytes[i * 3 + 1] / 255f;
            data[2 * plane + i] = bytes[i * 3] / 255f;
        }
        using var input = OrtValue.CreateTensorValueFromMemory(data, [1, 3, ph, pw]);
        using var runOptions = new RunOptions();
        using var outputs = session.Run(runOptions, [_input], [input], [_output]);
        var shape = outputs[0].GetTensorTypeAndShape().Shape;
        int oh = (int)shape[2], ow = (int)shape[3];
        var o = outputs[0].GetTensorDataAsSpan<float>();
        var oplane = ow * oh;
        var bgr = new float[oplane * 3];
        for (var i = 0; i < oplane; i++)
        {
            bgr[i * 3] = Math.Clamp(o[2 * oplane + i], 0, 1);
            bgr[i * 3 + 1] = Math.Clamp(o[oplane + i], 0, 1);
            bgr[i * 3 + 2] = Math.Clamp(o[i], 0, 1);
        }
        using var full = new Mat(oh, ow, MatType.CV_32FC3);
        System.Runtime.InteropServices.Marshal.Copy(bgr, 0, full.Data, bgr.Length);
        return new Mat(full, new Rect(0, 0, w * Scale, h * Scale)).Clone();
    }
}
