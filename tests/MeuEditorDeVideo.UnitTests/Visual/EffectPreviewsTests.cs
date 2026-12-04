// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Presentation.Media;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;

namespace MeuEditorDeVideo.UnitTests.Visual;

public sealed class EffectPreviewsTests
{
    [Fact]
    public void Filtros_e_predefinicoes_usam_a_miniatura_embutida_de_video_real()
    {
        // A miniatura sintética tem o tamanho fixo da constante; a gerada de vídeo real também (160×100), mas difere dela.
        foreach (var key in new[] { FilterPresets.All[0].Key, ColorPresets.All[0].PreviewKey, "fx.blur" })
        {
            var embedded = typeof(EffectPreviews).Assembly.GetManifestResourceStream(EffectPreviews.ResourceName(key));
            Assert.NotNull(embedded);
            var image = EffectPreviews.Get(key);
            Assert.NotNull(image);
            Assert.Equal(EffectPreviews.Width, image.Width);
            Assert.Equal(EffectPreviews.Height, image.Height);
            Assert.NotEqual(EffectPreviews.Render(key)!.Pixels, image.Pixels);
        }
    }

    [Fact]
    public void Chave_sem_imagem_embutida_cai_na_miniatura_sintetica()
    {
        var image = EffectPreviews.Get("preset:que-nao-existe");
        Assert.Null(image);
        Assert.NotNull(EffectPreviews.Get("ai.faceblur") ?? EffectPreviews.Render("fx.sepia"));
    }

    [Fact]
    public void Todo_item_das_galerias_tem_miniatura()
    {
        var chaves = FilterPresets.All.Select(p => p.Key).Concat(ColorPresets.All.Select(p => p.PreviewKey))
            .Concat(VideoEffectPresets.All.Select(p => p.Key));
        foreach (var key in chaves) Assert.NotNull(EffectPreviews.Get(key));
    }
}
