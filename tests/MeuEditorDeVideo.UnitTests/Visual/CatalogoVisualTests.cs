// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.ImageEngine.Effects;
using MeuEditorDeVideo.Presentation.ViewModels.Inspector;

namespace MeuEditorDeVideo.UnitTests.Visual;

/// <summary>Catálogo visual ampliado (famílias de EffectFamilies): definições, neutros, determinismo e sanidade das imagens.</summary>
public sealed class CatalogoVisualTests
{
    private static readonly string[] NovosFx =
        [EffectCatalog.Duotone, EffectCatalog.ColorIsolate, EffectCatalog.TiltShift, EffectCatalog.SoftFocus];

    private static readonly string[] NovosVfx =
        [VideoEffects.Cinema, VideoEffects.Lighting, VideoEffects.Digital, VideoEffects.Ambient, VideoEffects.Camera, VideoEffects.Compose, VideoEffects.Artistic];

    private static IEnumerable<string> Novos => NovosFx.Concat(NovosVfx);

    /// <summary>Cena com céu em degradê, sol, blocos de cores puras, detalhe fino e um ponto de luz forte.</summary>
    private static BgraImage Cena(int w = 128, int h = 72)
    {
        var px = new byte[w * h * 4];
        for (var y = 0; y < h; y++)
        {
            for (var x = 0; x < w; x++)
            {
                var i = (y * w + x) * 4;
                double fx = (double)x / w, fy = (double)y / h;
                double r = 60 + 120 * fy, g = 110 + 100 * fy, b = 220 - 60 * fy;
                if (fy > 0.6) { r = 200; g = 170; b = 120; }
                if (fx is > 0.1 and < 0.3 && fy is > 0.3 and < 0.7) { r = 220; g = 30; b = 30; }
                if (fx is > 0.35 and < 0.55 && fy is > 0.35 and < 0.75) { r = 30; g = 180; b = 60; }
                if (fx is > 0.6 and < 0.8 && fy is > 0.3 and < 0.7) { r = 30; g = 60; b = 220; }
                if ((x / 3 + y / 3) % 2 == 0 && fx > 0.85) { r = g = b = 235; }
                var sun = Math.Sqrt((fx - 0.85) * (fx - 0.85) + (fy - 0.15) * (fy - 0.15) * 0.6);
                if (sun < 0.07) { r = g = b = 255; }
                px[i] = (byte)Math.Clamp(b, 0, 255);
                px[i + 1] = (byte)Math.Clamp(g, 0, 255);
                px[i + 2] = (byte)Math.Clamp(r, 0, 255);
                px[i + 3] = 255;
            }
        }
        return new BgraImage(w, h, px);
    }

    private static EffectInstance Fx(string type, int style, params (string Key, double Value)[] values) =>
        values.Aggregate(EffectCatalog.WithValue(EffectCatalog.Create(type), "style", style), (e, v) => EffectCatalog.WithValue(e, v.Key, v.Value));

    private static BgraImage Run(BgraImage src, EffectInstance e, double t = 1.3) =>
        EffectProcessor.Apply(src, [e], new EffectContext(0.12, (long)(t * 30), t, 5)).Image;

    private static double MeanLuma(BgraImage img)
    {
        double sum = 0;
        for (var i = 0; i < img.Pixels.Length; i += 4) sum += 0.0722 * img.Pixels[i] + 0.7152 * img.Pixels[i + 1] + 0.2126 * img.Pixels[i + 2];
        return sum / (img.Pixels.Length / 4) / 255;
    }

    private static int StyleCount(string type) => EffectCatalog.Find(type)!.Parameters.Any(p => p.Key == "style")
        ? (int)EffectCatalog.Find(type)!.Parameters.Single(p => p.Key == "style").Max + 1
        : 1;

    [Fact]
    public void Novos_efeitos_tem_nome_descricao_familia_e_parametros_validos()
    {
        foreach (var type in Novos)
        {
            var d = EffectCatalog.Find(type);
            Assert.NotNull(d);
            Assert.False(string.IsNullOrWhiteSpace(d.Name));
            Assert.True(d.Description.Length is > 10 and < 220, type);
            Assert.Contains(d.Family, EffectFamilies.All);
            Assert.NotEmpty(d.Parameters);
            Assert.Equal(d.Parameters.Count, d.Parameters.Select(p => p.Key).Distinct().Count());
            foreach (var p in d.Parameters.Where(p => p.Kind is ParameterKind.Slider or ParameterKind.Choice))
            {
                Assert.True(p.Min <= p.Default && p.Default <= p.Max, $"{type}.{p.Key}");
                Assert.False(string.IsNullOrWhiteSpace(p.Label));
                if (p.Kind == ParameterKind.Choice) Assert.Equal(p.Max + 1, p.Options!.Count);
            }
        }
    }

    [Fact]
    public void Ids_do_catalogo_sao_unicos_e_cada_familia_tem_efeitos()
    {
        var all = EffectCatalog.All;
        Assert.Equal(all.Count, all.Select(d => d.Type).Distinct().Count());
        Assert.Equal(Novos.Count(), Novos.Select(t => EffectCatalog.Find(t)!.Name).Distinct().Count());
        foreach (var family in EffectFamilies.All)
        {
            Assert.Contains(all, d => d.Family == family);
            Assert.Contains(VideoEffectPresets.All, p => p.Category == family);
        }
        Assert.All(Novos, t => Assert.StartsWith(t.StartsWith("vfx.", StringComparison.Ordinal) ? "vfx." : "fx.", t, StringComparison.Ordinal));
    }

    [Fact]
    public void Efeitos_aleatorios_ou_animados_guardam_a_semente()
    {
        foreach (var type in new[] { VideoEffects.Cinema, VideoEffects.Lighting, VideoEffects.Digital, VideoEffects.Ambient, VideoEffects.Camera })
        {
            var seed = EffectCatalog.Find(type)!.Parameters.Single(p => p.Key == "seed");
            Assert.Equal(ParameterKind.Slider, seed.Kind);
            Assert.Equal(0, seed.Default);
        }
    }

    [Fact]
    public void Com_intensidade_zero_os_efeitos_sao_neutros_e_nao_mudam_a_imagem()
    {
        var src = Cena();
        foreach (var type in Novos)
        {
            var key = type is EffectCatalog.TiltShift ? "blur" : "amount";
            var e = EffectCatalog.WithValue(EffectCatalog.Create(type), key, 0);
            Assert.True(EffectCatalog.IsNeutral(e), type);
            Assert.Equal(src.Pixels, EffectProcessor.Apply(src, [e], new EffectContext(0.12, 0, 1, 5)).Image.Pixels);
            Assert.False(EffectCatalog.IsNeutral(EffectCatalog.Create(type)), type + " com os valores padrão deve agir");
        }
    }

    [Fact]
    public void Todo_estilo_de_cada_efeito_altera_o_quadro_sem_estragar_a_imagem()
    {
        var src = Cena();
        foreach (var type in Novos)
        {
            for (var style = 0; style < StyleCount(type); style++)
            {
                var changed = false;
                foreach (var t in new[] { 0.35, 1.3, 2.6 })
                {
                    var e = type.StartsWith("vfx.", StringComparison.Ordinal) ? Fx(type, style, ("amount", 85)) : EffectCatalog.Create(type);
                    var img = Run(src, e, t);
                    Assert.Equal(src.Width, img.Width);
                    Assert.Equal(src.Height, img.Height);
                    Assert.Equal(src.Pixels.Length, img.Pixels.Length);
                    if (!img.Pixels.AsSpan().SequenceEqual(src.Pixels)) changed = true;
                    // Sem imagem toda preta ou toda branca (estouro) e sem perder o alfa opaco (exceto cantos arredondados).
                    var luma = MeanLuma(img);
                    Assert.InRange(luma, 0.02, 0.985);
                    if (!(type == VideoEffects.Compose && style == 0))
                        for (var i = 3; i < img.Pixels.Length; i += 4) Assert.Equal(255, img.Pixels[i]);
                }
                Assert.True(changed, $"{type} estilo {style} não alterou o quadro");
            }
        }
    }

    [Fact]
    public void Mesma_semente_e_mesmo_instante_dao_exatamente_o_mesmo_quadro_e_outra_semente_muda()
    {
        var src = Cena();
        var sorteados = new (string Type, int Style)[]
        {
            (VideoEffects.Cinema, 0), (VideoEffects.Cinema, 1), (VideoEffects.Cinema, 3), (VideoEffects.Lighting, 2), (VideoEffects.Digital, 0),
            (VideoEffects.Digital, 1), (VideoEffects.Digital, 3), (VideoEffects.Ambient, 0), (VideoEffects.Ambient, 3), (VideoEffects.Ambient, 4),
            (VideoEffects.Ambient, 5), (VideoEffects.Ambient, 6), (VideoEffects.Camera, 3), (VideoEffects.Camera, 5),
        };
        foreach (var (type, style) in sorteados)
        {
            var a1 = Run(src, Fx(type, style, ("amount", 90), ("seed", 7)), 2.2);
            var a2 = Run(src, Fx(type, style, ("amount", 90), ("seed", 7)), 2.2);
            Assert.Equal(a1.Pixels, a2.Pixels);
            var other = Run(src, Fx(type, style, ("amount", 90), ("seed", 612)), 2.2);
            Assert.False(a1.Pixels.AsSpan().SequenceEqual(other.Pixels), $"{type} estilo {style}: a semente não muda o resultado");
        }
    }

    [Fact]
    public void Efeitos_animados_dependem_do_tempo_do_clipe()
    {
        var src = Cena();
        foreach (var (type, style) in new (string, int)[] { (VideoEffects.Cinema, 0), (VideoEffects.Lighting, 1), (VideoEffects.Digital, 1), (VideoEffects.Ambient, 1), (VideoEffects.Camera, 3), (VideoEffects.Artistic, 6) })
        {
            var e = Fx(type, style, ("amount", 90));
            Assert.False(Run(src, e, 0.4).Pixels.AsSpan().SequenceEqual(Run(src, e, 1.7).Pixels), $"{type} estilo {style}");
        }
    }

    [Fact]
    public void Cantos_arredondados_deixam_os_cantos_transparentes_e_o_centro_opaco()
    {
        var src = Cena();
        var (img, alpha) = EffectProcessor.Apply(src, [Fx(VideoEffects.Compose, 0, ("amount", 80))], new EffectContext(0.12, 0, 1, 5));
        Assert.True(alpha);
        Assert.Equal(0, img.Pixels[3]);
        Assert.Equal(255, img.Pixels[(img.Height / 2 * img.Width + img.Width / 2) * 4 + 3]);
        // Os outros estilos não criam transparência.
        Assert.False(EffectProcessor.Apply(src, [Fx(VideoEffects.Compose, 2)], new EffectContext(0.12, 0, 1, 5)).AlphaChanged);
    }

    [Fact]
    public void Duotone_so_usa_as_duas_cores_e_isolar_cor_mantem_a_faixa()
    {
        var src = Cena();
        var duo = Run(src, EffectCatalog.WithColor(EffectCatalog.WithColor(EffectCatalog.Create(EffectCatalog.Duotone), "shadow", 0, 0, 0), "light", 1, 0, 0));
        // Vermelho puro nos realces e preto nas sombras: G e B ficam zerados.
        for (var i = 0; i < duo.Pixels.Length; i += 4)
        {
            Assert.True(duo.Pixels[i] <= 1 && duo.Pixels[i + 1] <= 1);
        }
        // Isolar o vermelho: o bloco vermelho continua vermelho e o verde vira cinza.
        var iso = Run(src, EffectCatalog.WithValue(EffectCatalog.Create(EffectCatalog.ColorIsolate), "hue", 0));
        int Px(BgraImage img, double fx, double fy) => ((int)(fy * img.Height) * img.Width + (int)(fx * img.Width)) * 4;
        var red = Px(iso, 0.2, 0.5);
        Assert.True(iso.Pixels[red + 2] > 150 && iso.Pixels[red] < 80);
        var green = Px(iso, 0.45, 0.55);
        Assert.True(Math.Abs(iso.Pixels[green] - iso.Pixels[green + 1]) < 4 && Math.Abs(iso.Pixels[green + 2] - iso.Pixels[green + 1]) < 4);
    }

    [Fact]
    public void Tilt_shift_mantem_a_faixa_central_nitida_e_desfoca_as_bordas()
    {
        var src = Cena(160, 90);
        var img = Run(src, EffectCatalog.WithValue(EffectCatalog.WithValue(EffectCatalog.Create(EffectCatalog.TiltShift), "blur", 30), "saturation", 0));
        double Diff(int y0, int y1)
        {
            double sum = 0;
            for (var y = y0; y < y1; y++)
                for (var x = 0; x < img.Width; x++)
                    sum += Math.Abs(img.Pixels[(y * img.Width + x) * 4 + 1] - src.Pixels[(y * img.Width + x) * 4 + 1]);
            return sum / ((y1 - y0) * img.Width);
        }
        Assert.True(Diff(0, 12) > Diff(40, 50), "as bordas devem mudar mais que a faixa central");
    }

    [Fact]
    public void Aberracao_cromatica_separa_vermelho_e_azul_nas_bordas_e_preserva_o_centro()
    {
        var src = Cena();
        var img = Run(src, Fx(VideoEffects.Cinema, 4, ("amount", 100)));
        var centro = ((src.Height / 2) * src.Width + src.Width / 2) * 4;
        Assert.Equal(src.Pixels[centro], img.Pixels[centro]);
        Assert.Equal(src.Pixels[centro + 2], img.Pixels[centro + 2]);
        var borda = (10 * src.Width + src.Width - 4) * 4;
        Assert.False(src.Pixels.AsSpan(borda, 3).SequenceEqual(img.Pixels.AsSpan(borda, 3)));
    }

    [Fact]
    public void Predefinicoes_novas_geram_efeitos_validos_e_alteram_a_imagem()
    {
        var src = Cena();
        foreach (var p in VideoEffectPresets.All.Where(p => EffectFamilies.All.Contains(p.Category)))
        {
            var effects = p.Build();
            Assert.All(effects, e => Assert.NotNull(EffectCatalog.Find(e.Type)));
            var img = EffectProcessor.Apply(src, effects, new EffectContext(0.12, 30, p.PreviewTime, VideoEffectPresets.PreviewDuration)).Image;
            Assert.False(img.Pixels.AsSpan().SequenceEqual(src.Pixels), p.Key);
        }
    }
}
