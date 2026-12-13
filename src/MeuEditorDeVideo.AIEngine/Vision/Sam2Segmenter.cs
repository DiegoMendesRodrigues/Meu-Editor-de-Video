// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Model;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// SAM 2.1 Hiera-Tiny em ONNX (exportação com módulos de vídeo): o codificador prepara o quadro (1024 × 1024) e o decodificador
/// devolve a máscara do objeto indicado por pontos. Aqui só se usam os dois grafos de imagem; os de memória (acompanhar em
/// vídeo) ficam para a etapa seguinte.
/// </summary>
public sealed class Sam2Segmenter(InferenceSession encoder, InferenceSession decoder)
{
    public const int Size = 1024;
    private static readonly float[] Mean = [0.485f, 0.456f, 0.406f], Std = [0.229f, 0.224f, 0.225f];

    /// <summary>Resultado do codificador para um quadro.</summary>
    public sealed record Features(float[] F0, float[] F1, float[] F2NoMemory, float[] F2, float[] PositionEmbedding);

    /// <summary>Saída do decodificador: máscara (logits 1024 × 1024), confiança, ponteiro do objeto e pontuação de presença (≤ 0: objeto ausente).</summary>
    public sealed record DecodeResult(float[] Mask, float Score, float[] ObjectPointer, float ObjectScore);

    /// <summary>Entrada do codificador: RGB normalizado, quadro esticado para 1024 × 1024 (as coordenadas dos pontos são normalizadas).</summary>
    public static float[] Preprocess(BgraImage frame)
    {
        using var bgra = new Mat(frame.Height, frame.Width, MatType.CV_8UC4);
        System.Runtime.InteropServices.Marshal.Copy(frame.Pixels, 0, bgra.Data, frame.Pixels.Length);
        using var bgr = new Mat();
        Cv2.CvtColor(bgra, bgr, ColorConversionCodes.BGRA2BGR);
        using var resized = new Mat();
        Cv2.Resize(bgr, resized, new Size(Size, Size), 0, 0, InterpolationFlags.Linear);
        var plane = Size * Size;
        var data = new float[3 * plane];
        var bytes = new byte[plane * 3];
        System.Runtime.InteropServices.Marshal.Copy(resized.Data, bytes, 0, bytes.Length);
        for (var i = 0; i < plane; i++)
            for (var c = 0; c < 3; c++) data[c * plane + i] = (bytes[i * 3 + (2 - c)] / 255f - Mean[c]) / Std[c];
        return data;
    }

    public Features Encode(BgraImage frame)
    {
        var input = new DenseTensor<float>(Preprocess(frame), [1, 3, Size, Size]);
        using var run = encoder.Run([NamedOnnxValue.CreateFromTensor("pixel_values", input)]);
        float[] Get(string name) => run.First(v => v.Name == name).AsTensor<float>().ToArray();
        return new Features(Get("feats0"), Get("feats1"), Get("feats2_no_mem"), Get("feats2"), Get("vision_pos_embed"));
    }

    /// <summary>Máscara de alta resolução (1024 × 1024, logits: positivo = objeto) e a confiança do modelo.</summary>
    public (float[] Mask, float Score) Decode(Features f, IReadOnlyList<SmartPrompt> prompts)
    {
        var r = DecodeFull(f.F0, f.F1, f.F2NoMemory, prompts);
        return (r.Mask, r.Score);
    }

    /// <summary>
    /// Decodificador com as características dadas (<paramref name="f2Cond"/> = características do quadro, com ou sem a atenção de
    /// memória) e pontos; sem pontos úteis, um único ponto de preenchimento (rótulo −1) como no acompanhamento em vídeo.
    /// </summary>
    public DecodeResult DecodeFull(float[] f0, float[] f1, float[] f2Cond, IReadOnlyList<SmartPrompt>? prompts)
    {
        var n = Math.Max(1, prompts?.Count ?? 0);
        var points = new float[n * 2];
        var labels = new int[n];
        if (prompts is { Count: > 0 })
            for (var i = 0; i < n; i++)
            {
                points[2 * i] = (float)(prompts[i].X * Size);
                points[2 * i + 1] = (float)(prompts[i].Y * Size);
                labels[i] = prompts[i].Positive ? 1 : 0;
            }
        else labels[0] = -1; // ponto de preenchimento: a máscara vem só da memória
        using var run = decoder.Run([
            NamedOnnxValue.CreateFromTensor("feats0", new DenseTensor<float>(f0, [1, 32, 256, 256])),
            NamedOnnxValue.CreateFromTensor("feats1", new DenseTensor<float>(f1, [1, 64, 128, 128])),
            NamedOnnxValue.CreateFromTensor("feats2_cond", new DenseTensor<float>(f2Cond, [1, 256, 64, 64])),
            NamedOnnxValue.CreateFromTensor("input_points", new DenseTensor<float>(points, [1, 1, n, 2])),
            NamedOnnxValue.CreateFromTensor("input_labels", new DenseTensor<int>(labels, [1, 1, n]))]);
        float[] Get(string name) => run.First(v => v.Name == name).AsTensor<float>().ToArray();
        var score = Get("iou");
        var obj = Get("object_score_logits");
        return new DecodeResult(Get("high_res_mask"), score.Length > 0 ? score[0] : 0, Get("object_pointer"), obj.Length > 0 ? obj[0] : 0);
    }
}

/// <summary>De máscara a contorno: maior região do objeto, simplificada para poucos pontos editáveis.</summary>
public static class MaskContour
{
    /// <summary>Quantidade máxima de pontos do contorno (cada ponto vira uma alça editável no monitor).</summary>
    public const int MaxPoints = 120;

    /// <summary>Menor área aceita (fração da imagem): abaixo disso é ruído.</summary>
    public const double MinArea = 0.0002;

    /// <summary>
    /// Maior contorno externo dos pixels positivos de <paramref name="logits"/> (<paramref name="size"/> × <paramref name="size"/>),
    /// reduzido a no máximo <see cref="MaxPoints"/> pontos normalizados (0…1) e orientado no sentido horário. Buracos são ignorados.
    /// </summary>
    public static SmartMaskOutline? FromLogits(float[] logits, int size, double score, int maxPoints = MaxPoints)
    {
        using var m = new Mat(size, size, MatType.CV_32FC1);
        System.Runtime.InteropServices.Marshal.Copy(logits, 0, m.Data, logits.Length);
        using var bin = new Mat();
        Cv2.Threshold(m, bin, 0, 255, ThresholdTypes.Binary);
        bin.ConvertTo(bin, MatType.CV_8UC1);
        Cv2.FindContours(bin, out var contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
        if (contours.Length == 0) return null;
        var best = contours.OrderByDescending(c => Cv2.ContourArea(c)).First();
        var area = Cv2.ContourArea(best) / ((double)size * size);
        if (area < MinArea || best.Length < 3) return null;

        // Epsilon crescente até caber no limite de pontos (preserva a forma: 0,15 % do perímetro já é bem fiel).
        var perimeter = Cv2.ArcLength(best, true);
        var epsilon = perimeter * 0.0015;
        Point[] poly;
        do
        {
            poly = Cv2.ApproxPolyDP(best, epsilon, true);
            epsilon *= 1.4;
        }
        while (poly.Length > maxPoints);
        if (poly.Length < 3) return null;
        if (SignedArea(poly) < 0) Array.Reverse(poly);
        var points = poly.Select(p => new MaskPoint(Math.Clamp((p.X + 0.5) / size, 0, 1), Math.Clamp((p.Y + 0.5) / size, 0, 1))).ToList();
        return new SmartMaskOutline(points, score, area);
    }

    private static double SignedArea(Point[] p)
    {
        double a = 0;
        for (var i = 0; i < p.Length; i++)
        {
            var q = p[(i + 1) % p.Length];
            a += (double)p[i].X * q.Y - (double)q.X * p[i].Y;
        }
        return a / 2;
    }

    /// <summary>
    /// Contorno (normalizado) preenchido numa imagem de logits <paramref name="size"/> × <paramref name="size"/>: +<paramref name="value"/>
    /// dentro e −<paramref name="value"/> fora. É a forma do usuário entregue ao codificador de memória do SAM 2.
    /// </summary>
    public static float[] Rasterize(IReadOnlyList<MaskPoint> outline, int size, float value = 10)
    {
        using var m = new Mat(size, size, MatType.CV_8UC1, Scalar.All(0));
        var poly = outline.Select(p => new Point((int)Math.Round(p.X * (size - 1)), (int)Math.Round(p.Y * (size - 1)))).ToArray();
        if (poly.Length >= 3) Cv2.FillPoly(m, [poly], Scalar.All(255));
        var bytes = new byte[size * size];
        System.Runtime.InteropServices.Marshal.Copy(m.Data, bytes, 0, bytes.Length);
        var result = new float[bytes.Length];
        for (var i = 0; i < bytes.Length; i++) result[i] = bytes[i] > 0 ? value : -value;
        return result;
    }

    /// <summary>
    /// Até <paramref name="count"/> pontos dentro do contorno, bem no interior (máximos da transformada de distância, cada um longe
    /// dos anteriores): indicam ao modelo "este é o objeto" no quadro semente.
    /// </summary>
    public static IReadOnlyList<SmartPrompt> InteriorPoints(IReadOnlyList<MaskPoint> outline, int count = 3)
    {
        const int size = 256;
        using var m = new Mat(size, size, MatType.CV_8UC1, Scalar.All(0));
        var poly = outline.Select(p => new Point((int)Math.Round(p.X * (size - 1)), (int)Math.Round(p.Y * (size - 1)))).ToArray();
        if (poly.Length < 3) return [];
        Cv2.FillPoly(m, [poly], Scalar.All(255));
        using var dist = new Mat();
        Cv2.DistanceTransform(m, dist, DistanceTypes.L2, DistanceTransformMasks.Mask5);
        var result = new List<SmartPrompt>();
        for (var k = 0; k < count; k++)
        {
            Cv2.MinMaxLoc(dist, out _, out var max, out _, out var at);
            if (max < 1.5) break;
            result.Add(new SmartPrompt((at.X + 0.5) / size, (at.Y + 0.5) / size, true));
            Cv2.Circle(dist, at, (int)Math.Max(6, max * 1.6), Scalar.All(0), -1); // o próximo ponto fica longe deste
        }
        return result;
    }
}
