// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.ImageEngine.Effects;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;

namespace MeuEditorDeVideo.UnitTests.Visual;

/// <summary>Correção automática de cor e paletas de um clique (aba IA Local › Cor).</summary>
public class AutoColorCorrectionTests
{
    /// <summary>Degradê horizontal com um intervalo por canal (R, G, B em 0…255).</summary>
    private static BgraImage Gradient((int Lo, int Hi) r, (int Lo, int Hi) g, (int Lo, int Hi) b)
    {
        var px = new byte[256 * 4];
        for (var i = 0; i < 256; i++)
        {
            px[i * 4] = (byte)(b.Lo + (b.Hi - b.Lo) * i / 255);
            px[i * 4 + 1] = (byte)(g.Lo + (g.Hi - g.Lo) * i / 255);
            px[i * 4 + 2] = (byte)(r.Lo + (r.Hi - r.Lo) * i / 255);
            px[i * 4 + 3] = 255;
        }
        return new BgraImage(256, 1, px);
    }

    private static BgraImage Gray(int lo, int hi) => Gradient((lo, hi), (lo, hi), (lo, hi));

    private static double V(EffectInstance e, string key) => EffectCatalog.Value(e, key);

    [Fact]
    public void Imagem_equilibrada_nao_e_alterada()
    {
        var effect = AutoColorCorrection.Analyze([Gray(8, 248)]);
        Assert.True(EffectCatalog.IsNeutral(effect));
    }

    [Fact]
    public void Sem_pixels_visiveis_nao_faz_nada()
    {
        var effect = AutoColorCorrection.Analyze([new BgraImage(4, 1, new byte[16])]);
        Assert.True(EffectCatalog.IsNeutral(effect));
        Assert.True(EffectCatalog.IsNeutral(AutoColorCorrection.Analyze([])));
    }

    [Fact]
    public void Imagem_escura_ganha_exposicao_e_chega_mais_perto_do_meio()
    {
        var dark = Gray(5, 90);
        var effect = AutoColorCorrection.Analyze([dark]);
        Assert.True(V(effect, "exposure") > 0.2);
        var before = AutoColorCorrection.Measure([dark]).Median;
        var after = AutoColorCorrection.Measure([EffectProcessor.Apply(dark, [effect], new EffectContext(1, 0)).Image]).Median;
        Assert.True(Math.Abs(after - 0.45) < Math.Abs(before - 0.45));
    }

    [Fact]
    public void Imagem_clara_demais_perde_exposicao()
    {
        Assert.True(V(AutoColorCorrection.Analyze([Gray(170, 255)]), "exposure") < -0.2);
    }

    [Fact]
    public void Imagem_lavada_ganha_contraste()
    {
        Assert.True(V(AutoColorCorrection.Analyze([Gray(90, 170)]), "contrast") > 5);
    }

    [Fact]
    public void Dominante_azul_pede_temperatura_mais_quente_e_se_aproxima_do_neutro()
    {
        var blue = Gradient((20, 180), (30, 190), (60, 240));
        var effect = AutoColorCorrection.Analyze([blue]);
        Assert.True(V(effect, "temperature") > 5); // positivo = mais quente (mais R, menos B)
        var before = AutoColorCorrection.Measure([blue]);
        var after = AutoColorCorrection.Measure([EffectProcessor.Apply(blue, [effect], new EffectContext(1, 0)).Image]);
        Assert.True(Math.Abs(after.MeanB - after.MeanR) < Math.Abs(before.MeanB - before.MeanR));
    }

    [Fact]
    public void Imagem_sem_cor_nao_ganha_saturacao()
    {
        Assert.Equal(0, V(AutoColorCorrection.Analyze([Gray(8, 248)]), "saturation"));
    }

    [Fact]
    public void Cores_apagadas_ganham_saturacao_e_cores_estouradas_perdem()
    {
        Assert.True(V(AutoColorCorrection.Analyze([Gradient((100, 160), (110, 150), (100, 140))]), "saturation") > 0);
        Assert.True(V(AutoColorCorrection.Analyze([Gradient((0, 255), (0, 20), (0, 20))]), "saturation") < 0);
    }

    [Fact]
    public void Todo_valor_calculado_fica_dentro_dos_limites_do_efeito()
    {
        foreach (var image in new[] { Gray(0, 20), Gray(235, 255), Gradient((0, 255), (0, 5), (200, 255)), Gradient((255, 255), (0, 0), (0, 0)) })
        {
            var effect = AutoColorCorrection.Analyze([image]);
            foreach (var p in EffectCatalog.Find(EffectCatalog.ColorAdjust)!.Parameters)
                Assert.InRange(V(effect, p.Key), p.Min, p.Max);
        }
    }

    [Fact]
    public void Paleta_aplicada_e_reconhecida_na_pilha_do_clipe()
    {
        var palette = ColorPresets.All.First(p => p.Id == "quente");
        var clip = new Clip { Id = Guid.NewGuid(), Start = MediaTime.Zero, Duration = MediaTime.FromSeconds(1), Effects = [.. palette.Build()] };
        Assert.NotNull(ColorPresets.FindApplied(clip, palette));
        Assert.Null(ColorPresets.FindApplied(clip, ColorPresets.All.First(p => p.Id == "frio")));
        Assert.Null(ColorPresets.FindApplied(clip with { Effects = [] }, palette));
    }

    // ---------- modelo da melhoria de imagem ----------

    private sealed class Registry(params (string Id, ModelCapability Capability)[] models) : IModelRegistry
    {
        public IReadOnlyList<InstalledModel> Installed { get; } = [.. models.Select(m => new InstalledModel(new ModelManifest
        {
            Id = m.Id, Name = m.Id, Version = "1", Source = "teste", File = m.Id + ".onnx", Capability = m.Capability, Purpose = "",
            Format = "onnx", License = "x", Sha256 = new string('0', 64),
        }, "x"))];
        public InstalledModel? Find(ModelCapability capability) => Installed.FirstOrDefault(m => m.Manifest.Capability == capability);
        public bool IsAvailable(ModelCapability capability) => Find(capability) is not null;
        public Task<InstalledModel> InstallAsync(string packagePath, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task RemoveAsync(string id, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<bool> VerifyAsync(string id, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public void Refresh() { }
        public event EventHandler? Changed { add { } remove { } }
    }

    [Fact]
    public void Melhoria_de_imagem_usa_o_swin2sr_e_na_falta_dele_o_realesrgan_completo()
    {
        Assert.Null(ImageEnhancerModels.Find(new Registry()));
        var all = new Registry(("apisr-grl-x4", ModelCapability.VideoUpscaling), ("realesr-general-x4v3", ModelCapability.VideoUpscaling),
            ("realesrgan-x4plus", ModelCapability.VideoUpscaling), ("swin2sr-x2", ModelCapability.ImageEnhancement));
        Assert.Equal("swin2sr-x2", ImageEnhancerModels.Find(all)!.Manifest.Id);
        var video = new Registry(("apisr-grl-x4", ModelCapability.VideoUpscaling), ("realesrgan-x4plus", ModelCapability.VideoUpscaling));
        var chosen = ImageEnhancerModels.Find(video)!;
        Assert.Equal("realesrgan-x4plus", chosen.Manifest.Id);
        Assert.True(ImageEnhancerModels.IsFourTimes(chosen));
        Assert.Equal("apisr-grl-x4", ImageEnhancerModels.Find(new Registry(("apisr-grl-x4", ModelCapability.VideoUpscaling)))!.Manifest.Id);
    }
}
