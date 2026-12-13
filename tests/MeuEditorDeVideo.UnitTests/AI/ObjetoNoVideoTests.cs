// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.AIEngine.Runtime;
using MeuEditorDeVideo.AIEngine.Vision;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using OpenCvSharp;

namespace MeuEditorDeVideo.UnitTests.AI;

/// <summary>Uso do objeto no vídeo: contorno de qualquer máscara, cor só da região e remoção do objeto (LaMa).</summary>
public class ObjetoNoVideoTests
{
    [Fact]
    public void Poligono_da_mascara_vale_para_retangulo_elipse_e_contorno_livre()
    {
        var rect = new Mask { Id = Guid.NewGuid(), Kind = MaskKind.Rectangle, Points = [new(0.2, 0.3), new(0.6, 0.7)] };
        var ellipse = rect with { Kind = MaskKind.Ellipse };
        var path = rect with { Kind = MaskKind.Path, Points = [new(0, 0), new(1, 0), new(0.5, 1)] };

        var r = MaskMorph.PolygonAt(rect, MediaTime.Zero);
        Assert.Equal(4, r.Count);
        Assert.Equal((0.2, 0.6), (r.Min(p => p.X), r.Max(p => p.X)));
        var e = MaskMorph.PolygonAt(ellipse, MediaTime.Zero);
        Assert.Equal(48, e.Count);
        Assert.InRange(e.Average(p => p.X), 0.39, 0.41); // centro da elipse
        Assert.Equal(path.Points, MaskMorph.PolygonAt(path, MediaTime.Zero));
    }

    private sealed class Frames : IVideoFrameSourceFactory
    {
        public IVideoFrameSource Create(bool hardwareDecoding) => new Source();

        private sealed class Source : IVideoFrameSource
        {
            /// <summary>Esquerda azulada (dominante forte), direita cinza neutra.</summary>
            public BgraImage? GetFrame(MediaAsset asset, string path, MediaTime sourceTime, int maxWidth, int maxHeight)
            {
                const int w = 128, h = 72;
                var px = new byte[w * h * 4];
                for (var y = 0; y < h; y++)
                    for (var x = 0; x < w; x++)
                    {
                        var p = (y * w + x) * 4;
                        if (x < w / 2) { px[p] = 200; px[p + 1] = 110; px[p + 2] = 70; }
                        else { px[p] = px[p + 1] = px[p + 2] = 128; }
                        px[p + 3] = 255;
                    }
                return new BgraImage(w, h, px);
            }

            public void Trim(IReadOnlySet<Guid> inUse) { }

            public void Dispose() { }
        }
    }

    [Fact]
    public async Task Cor_da_regiao_mede_so_a_mascara()
    {
        var asset = new MediaAsset { Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "v.mp4", OriginalPath = "v.mp4", Duration = MediaTime.FromSeconds(10), Width = 128, Height = 72, FrameRate = FrameRate.Fps30, Info = new MediaTechnicalInfo { VideoCodec = "h264" } };
        var clip = new Clip { Id = Guid.NewGuid(), MediaAssetId = asset.Id, Start = MediaTime.Zero, Duration = MediaTime.FromSeconds(10), SourceIn = MediaTime.Zero };
        var project = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now) with { Media = [asset] };
        var paths = new Dictionary<Guid, string> { [asset.Id] = "v.mp4" };
        var service = new MediaAnalysisService(null!, null!, null!, new Frames());
        Mask Region(double x0, double x1) => new() { Id = Guid.NewGuid(), Kind = MaskKind.Rectangle, Points = [new(x0, 0), new(x1, 1)] };

        var blue = await service.AutoColorOfRegionAsync(project, clip, Region(0.05, 0.45), paths);
        var gray = await service.AutoColorOfRegionAsync(project, clip, Region(0.55, 0.95), paths);

        Assert.False(EffectCatalog.IsNeutral(blue));   // a região azulada precisa de correção
        Assert.True(EffectCatalog.IsNeutral(gray) || Math.Abs(Param(gray, "temperature")) < Math.Abs(Param(blue, "temperature")) / 4); // a cinza, não
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AutoColorOfRegionAsync(project, clip, new Mask { Id = Guid.NewGuid(), Kind = MaskKind.Path, Points = [] }, paths));
    }

    private static double Param(EffectInstance e, string key) => e.Parameters.TryGetValue(key, out var v) ? Convert.ToDouble(v, System.Globalization.CultureInfo.InvariantCulture) : 0;

    [ModelFact("lama_fp32.onnx")]
    public void Lama_preenche_a_area_da_mascara_com_o_fundo_e_deixa_o_resto_intocado() => PreencheAAreaDaMascara("lama_fp32.onnx");

    [ModelFact("migan-512-generator.onnx")]
    public void MiGan_preenche_a_area_da_mascara_com_o_fundo_e_deixa_o_resto_intocado() => PreencheAAreaDaMascara("migan-512-generator.onnx");

    private static void PreencheAAreaDaMascara(string modelFile)
    {
        var path = TestModels.Require(modelFile);
        using var session = OnnxSessionFactory.CreateCpu(path);
        // Fundo em degradê horizontal com um quadrado vermelho no meio: depois do preenchimento, o vermelho some.
        const int w = 640, h = 360;
        using var frame = new Mat(h, w, MatType.CV_8UC3);
        for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++) frame.Set(y, x, new Vec3b((byte)(40 + x * 150 / w), (byte)(90 + x * 100 / w), (byte)(140 + x * 80 / w)));
        for (var y = 140; y < 220; y++)
            for (var x = 280; x < 360; x++) frame.Set(y, x, new Vec3b(0, 0, 255));
        var before = frame.Clone();
        MaskPoint[] square = [new(280 / 640.0, 140 / 360.0), new(360 / 640.0, 140 / 360.0), new(360 / 640.0, 220 / 360.0), new(280 / 640.0, 220 / 360.0)];

        VideoInpaintService.Fill(session.Session, frame, square);

        var center = frame.At<Vec3b>(180, 320);
        Assert.True(center.Item2 > 60 && center.Item0 > 60, $"o centro ainda está vermelho: {center}"); // sem o vermelho puro (B,G ≈ 0)
        Assert.True(center.Item2 > center.Item0 - 60 || center.Item1 > 60);
        // Longe do objeto o quadro não muda.
        Assert.Equal(before.At<Vec3b>(20, 20), frame.At<Vec3b>(20, 20));
        Assert.Equal(before.At<Vec3b>(330, 600), frame.At<Vec3b>(330, 600));
    }
}
