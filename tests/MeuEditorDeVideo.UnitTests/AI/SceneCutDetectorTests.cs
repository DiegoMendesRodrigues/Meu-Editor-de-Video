// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.AIEngine.Vision;
using MeuEditorDeVideo.Core.Media;

namespace MeuEditorDeVideo.UnitTests.AI;

public class SceneCutDetectorTests
{
    /// <summary>Fundo em degradê com um retângulo claro em (x, 40).</summary>
    private static BgraImage Scene(int x, byte background = 60, bool invert = false)
    {
        const int w = 200, h = 120;
        var px = new byte[w * h * 4];
        for (var y = 0; y < h; y++)
            for (var i = 0; i < w; i++)
            {
                var v = (byte)(background + i * 40 / w);
                if (i >= x && i < x + 40 && y >= 40 && y < 80) v = 230;
                if (invert) v = (byte)(255 - v);
                var p = (y * w + i) * 4;
                px[p] = px[p + 1] = px[p + 2] = v;
                px[p + 3] = 255;
            }
        return new BgraImage(w, h, px);
    }

    [Fact]
    public void Quadros_iguais_ou_com_objeto_se_movendo_nao_sao_corte()
    {
        var a = SceneCutDetector.Signature(Scene(40));
        Assert.False(SceneCutDetector.IsCut(a, SceneCutDetector.Signature(Scene(40))));
        Assert.False(SceneCutDetector.IsCut(a, SceneCutDetector.Signature(Scene(55))));
    }

    [Fact]
    public void Outro_plano_e_corte()
    {
        var a = SceneCutDetector.Signature(Scene(40));
        Assert.True(SceneCutDetector.IsCut(a, SceneCutDetector.Signature(Scene(40, invert: true))));
    }
}
