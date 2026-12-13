// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.AIEngine.Runtime;
using MeuEditorDeVideo.AIEngine.Vision;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Model;
using OpenCvSharp;

namespace MeuEditorDeVideo.UnitTests.AI;

/// <summary>Pincel inteligente: do mapa de logits do SAM 2 ao contorno da máscara, e o segmentador com o modelo real.</summary>
public class SmartMaskTests
{
    private const int N = 256;

    /// <summary>Logits sintéticos: positivos dentro das elipses dadas (cx, cy, rx, ry em pixels), negativos fora.</summary>
    private static float[] Logits(params (int Cx, int Cy, int Rx, int Ry)[] blobs)
    {
        var d = new float[N * N];
        Array.Fill(d, -5f);
        foreach (var (cx, cy, rx, ry) in blobs)
            for (var y = 0; y < N; y++)
                for (var x = 0; x < N; x++)
                    if (Math.Pow((x - cx) / (double)rx, 2) + Math.Pow((y - cy) / (double)ry, 2) <= 1) d[y * N + x] = 5f;
        return d;
    }

    [Fact]
    public void Contorno_de_um_objeto_fica_normalizado_orientado_e_com_poucos_pontos()
    {
        var outline = MaskContour.FromLogits(Logits((128, 128, 60, 40)), N, 0.9)!;
        Assert.InRange(outline.Points.Count, 8, MaskContour.MaxPoints);
        Assert.All(outline.Points, p => { Assert.InRange(p.X, 0, 1); Assert.InRange(p.Y, 0, 1); });
        Assert.InRange(outline.AreaFraction, 0.95 * Math.PI * 60 * 40 / (N * N), 1.02 * Math.PI * 60 * 40 / (N * N)); // o contorno passa pelo centro dos pixels de borda
        Assert.Equal(0.9, outline.Score);
        // Caixa do contorno ≈ caixa da elipse (±2 px).
        Assert.Equal((128 - 60) / (double)N, outline.Points.Min(p => p.X), 1);
        Assert.Equal((128 + 60) / (double)N, outline.Points.Max(p => p.X), 1);
        // Sentido horário na tela (y para baixo): área com sinal positiva.
        double a = 0;
        for (var i = 0; i < outline.Points.Count; i++)
        {
            var p = outline.Points[i];
            var q = outline.Points[(i + 1) % outline.Points.Count];
            a += p.X * q.Y - q.X * p.Y;
        }
        Assert.True(a > 0);
    }

    [Fact]
    public void Com_duas_regioes_vale_a_maior_e_manchas_minusculas_ou_vazio_dao_null()
    {
        var outline = MaskContour.FromLogits(Logits((60, 60, 20, 20), (180, 170, 50, 50)), N, 0.8)!;
        Assert.True(outline.Points.Min(p => p.X) > 0.4); // a região grande, à direita
        Assert.Null(MaskContour.FromLogits(Logits((100, 100, 2, 2)), N, 0.8)); // área menor que o mínimo
        Assert.Null(MaskContour.FromLogits(Logits(), N, 0.8));
    }

    [Fact]
    public void Contorno_complexo_nunca_passa_do_limite_de_pontos()
    {
        var d = new float[N * N];
        Array.Fill(d, -5f);
        var rng = new Random(3);
        for (var i = 0; i < 400; i++) // estrela irregular cheia de reentrâncias
        {
            var ang = rng.NextDouble() * Math.PI * 2;
            var r = 40 + rng.NextDouble() * 70;
            for (var t = 0.0; t < r; t += 0.5)
                d[Math.Clamp((int)(128 + Math.Sin(ang) * t), 0, N - 1) * N + Math.Clamp((int)(128 + Math.Cos(ang) * t), 0, N - 1)] = 5f;
        }
        var outline = MaskContour.FromLogits(d, N, 0.7)!;
        Assert.InRange(outline.Points.Count, 3, MaskContour.MaxPoints);
    }

    /// <summary>Quadro sintético 480 × 360: fundo cinza, elipse branca à esquerda e retângulo azul à direita.</summary>
    private static BgraImage Scene()
    {
        using var m = new Mat(360, 480, MatType.CV_8UC4, new Scalar(120, 120, 120, 255));
        Cv2.Ellipse(m, new Point(120, 180), new Size(70, 90), 0, 0, 360, new Scalar(245, 245, 245, 255), -1);
        Cv2.Rectangle(m, new Rect(300, 90, 130, 180), new Scalar(200, 90, 30, 255), -1);
        var px = new byte[480 * 360 * 4];
        System.Runtime.InteropServices.Marshal.Copy(m.Data, px, 0, px.Length);
        return new BgraImage(480, 360, px);
    }

    [ModelFact("mask_decoder.onnx")]
    public void Sam2_seleciona_so_o_objeto_indicado()
    {
        var dec = TestModels.Require("mask_decoder.onnx");
        var enc = TestModels.Require("vision_encoder.onnx"); // os dois vêm juntos na instalação do SAM 2
        using var e = OnnxSessionFactory.CreateCpu(enc);
        using var d = OnnxSessionFactory.CreateCpu(dec);
        var sam = new Sam2Segmenter(e.Session, d.Session);
        var features = sam.Encode(Scene());

        var (mask, score) = sam.Decode(features, [new SmartPrompt(120 / 480.0, 180 / 360.0, true)]);
        var outline = MaskContour.FromLogits(mask, Sam2Segmenter.Size, score)!;
        Assert.True(score > 0.5);
        Assert.InRange(outline.Points.Min(p => p.X) * 480, 40, 70);   // elipse: x de 50 a 190
        Assert.InRange(outline.Points.Max(p => p.X) * 480, 170, 200);
        Assert.True(outline.Points.Max(p => p.X) < 0.5);             // o retângulo da direita ficou de fora

        // Mais um ponto positivo no retângulo: a seleção passa a cobrir os dois objetos (maior contorno ainda é um deles).
        var both = sam.Decode(features, [new SmartPrompt(120 / 480.0, 180 / 360.0, true), new SmartPrompt(365 / 480.0, 180 / 360.0, true)]);
        var count = both.Mask.Count(v => v > 0) / (double)both.Mask.Length;
        Assert.True(count > Math.PI * 70 * 90 / (480.0 * 360) + 0.05);
    }

    /// <summary>Quadro i de um vídeo sintético: fundo cinza com textura e um retângulo laranja que anda 18 px por quadro para a direita.</summary>
    private static BgraImage MovingFrame(int i)
    {
        var rng = new Random(11);
        using var m = new Mat(360, 480, MatType.CV_8UC4);
        for (var y = 0; y < 360; y++)
            for (var x = 0; x < 480; x++)
            {
                var v = (byte)(110 + rng.Next(0, 30) + (x / 12 + y / 12) % 2 * 20);
                m.Set(y, x, new Vec4b(v, v, v, 255));
            }
        Cv2.Rectangle(m, new Rect(60 + 18 * i, 120, 110, 140), new Scalar(40, 120, 230, 255), -1);
        Cv2.Rectangle(m, new Rect(60 + 18 * i + 20, 150, 30, 30), new Scalar(255, 255, 255, 255), -1);
        var px = new byte[480 * 360 * 4];
        System.Runtime.InteropServices.Marshal.Copy(m.Data, px, 0, px.Length);
        return new BgraImage(480, 360, px);
    }

    [ModelFact("memory_attention.onnx")]
    public void Sam2_acompanha_o_objeto_pelos_quadros_e_a_forma_segue_o_movimento()
    {
        var attention = TestModels.Require("memory_attention.onnx");
        var folder = Path.GetDirectoryName(attention)!;
        string F(string name) => TestModels.Require(name);
        using var enc = OnnxSessionFactory.CreateCpu(F("vision_encoder.onnx"));
        using var dec = OnnxSessionFactory.CreateCpu(F("mask_decoder.onnx"));
        using var menc = OnnxSessionFactory.CreateCpu(F("memory_encoder.onnx"));
        using var matt = OnnxSessionFactory.CreateCpu(attention);
        using var ptp = OnnxSessionFactory.CreateCpu(F("pointer_tpos.onnx"));
        // constants.json mora na mesma pasta do modelo instalado (ou ao lado dos grafos, em MED_MODELS_DIR).
        var constants = File.Exists(Path.Combine(folder, "constants.json")) ? Path.Combine(folder, "constants.json") : TestModels.Require("constants.json");
        var tracker = new Sam2VideoTracker(new Sam2Segmenter(enc.Session, dec.Session), menc.Session, matt.Session, ptp.Session, constants);

        double X(int px) => px / 480.0;
        double Y(int px) => px / 360.0;
        var seed = new List<MaskPoint> { new(X(60), Y(120)), new(X(170), Y(120)), new(X(170), Y(260)), new(X(60), Y(260)) };
        var frames = Enumerable.Range(0, 6).Select(MovingFrame).ToArray();
        var progress = new List<double>();
        var result = tracker.Track(new SmartTrackRequest(seed, 0, [1, 2, 3, 4, 5], i => frames[i]), new Progress<double>(progress.Add), CancellationToken.None);

        Assert.Equal(5, result.Count);
        for (var k = 0; k < result.Count; k++)
        {
            var r = result[k];
            Assert.True(r.Visible, $"quadro {r.Index} sem objeto");
            var left = r.Outline!.Min(p => p.X) * 480;
            var right = r.Outline!.Max(p => p.X) * 480;
            var expectedLeft = 60 + 18 * r.Index;
            Assert.InRange(left, expectedLeft - 12, expectedLeft + 12);
            Assert.InRange(right, expectedLeft + 110 - 12, expectedLeft + 110 + 12);
        }
        Assert.Equal(1.0, progress.Last(), 3);
    }
}
