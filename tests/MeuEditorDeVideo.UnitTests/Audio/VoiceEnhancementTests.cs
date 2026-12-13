// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.UnitTests.Audio;

/// <summary>"Aprimorar voz" e "Embelezar voz": efeitos de áudio em tempo real, na pilha do clipe.</summary>
public class VoiceEnhancementTests
{
    private static Clip NewClip() => new() { Id = Guid.NewGuid(), Start = MediaTime.Zero, Duration = MediaTime.FromSeconds(5) };

    [Fact]
    public void Com_os_controles_em_zero_os_efeitos_ficam_neutros_ou_sem_efeito()
    {
        var enhance = VoiceEnhancement.Enhance(0, 0);
        Assert.True(EffectCatalog.IsNeutral(enhance.Single(e => e.Type == EffectCatalog.Denoise)));
        Assert.True(EffectCatalog.IsNeutral(enhance.Single(e => e.Type == EffectCatalog.Equalizer)));
        Assert.Equal(1, EffectCatalog.Value(enhance.Single(e => e.Type == EffectCatalog.Compressor), "ratio"));
        Assert.All(VoiceEnhancement.Beautify(0), e => Assert.True(EffectCatalog.IsNeutral(e)));
    }

    [Fact]
    public void Com_os_controles_no_maximo_os_valores_cabem_nos_limites_do_catalogo()
    {
        foreach (var e in VoiceEnhancement.Enhance(100, 100).Concat(VoiceEnhancement.Beautify(100)).Concat(VoiceEnhancement.Enhance(150, -20)))
            foreach (var p in EffectCatalog.Find(e.Type)!.Parameters)
                Assert.InRange(EffectCatalog.Value(e, p.Key), p.Min, p.Max);
        Assert.False(EffectCatalog.IsNeutral(VoiceEnhancement.Enhance(100, 100).First(e => e.Type == EffectCatalog.Denoise)));
    }

    [Fact]
    public void Aplicar_de_novo_atualiza_os_mesmos_efeitos_sem_duplicar()
    {
        var once = VoiceEnhancement.WithEnhance(NewClip(), 60, 40);
        Assert.Equal(3, once.Effects.Count);
        var ids = once.Effects.Select(e => e.Id).ToList();
        var twice = VoiceEnhancement.WithEnhance(once, 90, 10);
        Assert.Equal(ids, twice.Effects.Select(e => e.Id).ToList());
        Assert.Equal(72, EffectCatalog.Value(twice.Effects.First(e => e.Type == EffectCatalog.Denoise), "amount"), 6);
    }

    [Fact]
    public void Os_controles_podem_ser_relidos_da_pilha()
    {
        var clip = VoiceEnhancement.WithBeauty(VoiceEnhancement.WithEnhance(NewClip(), 33, 77), 41);
        var (clarity, richness) = VoiceEnhancement.ReadEnhance(clip)!.Value;
        Assert.Equal(33, clarity);
        Assert.Equal(77, richness);
        Assert.Equal(41, VoiceEnhancement.ReadBeauty(clip));
        Assert.Null(VoiceEnhancement.ReadEnhance(NewClip()));
        Assert.Null(VoiceEnhancement.ReadBeauty(NewClip()));
    }

    [Fact]
    public void Remover_tira_so_os_efeitos_do_conjunto_e_preserva_os_do_usuario_e_a_ligacao()
    {
        var mine = EffectCatalog.Create(EffectCatalog.Equalizer); // equalizador do próprio usuário, sem etiqueta
        var clip = VoiceEnhancement.WithBeauty(VoiceEnhancement.WithEnhance(NewClip() with { Effects = [mine] }, 60, 40), 50);
        Assert.Equal(1 + 3 + 2, clip.Effects.Count);
        // O equalizador do usuário não é confundido com o do conjunto, nem alterado ao reaplicar.
        Assert.Equal(mine, VoiceEnhancement.WithEnhance(clip, 10, 10).Effects.First(e => e.Id == mine.Id));
        var removed = VoiceEnhancement.Remove(clip, VoiceEnhancement.EnhanceTag);
        Assert.False(VoiceEnhancement.HasEnhance(removed));
        Assert.True(VoiceEnhancement.HasBeauty(removed));
        Assert.Contains(removed.Effects, e => e.Id == mine.Id);
        // Um efeito desligado continua desligado quando os controles se mexem.
        var off = clip with { Effects = clip.Effects.Select(e => e.Resource == VoiceEnhancement.EnhanceTag ? e with { Enabled = false } : e).ToImmutableList() };
        Assert.All(VoiceEnhancement.WithEnhance(off, 80, 80).Effects.Where(e => e.Resource == VoiceEnhancement.EnhanceTag), e => Assert.False(e.Enabled));
    }

    [Fact]
    public void Cenarios_tem_ids_unicos_valores_validos_e_so_o_da_musica_equilibra_o_volume()
    {
        var scenarios = VoiceEnhancement.Scenarios;
        Assert.Equal(["vlog", "entrevista", "locucao", "musica"], scenarios.Select(x => x.Id));
        Assert.Equal(scenarios.Count, scenarios.Select(x => x.Id).Distinct().Count());
        Assert.Equal(["musica"], scenarios.Where(x => x.BalanceMusic).Select(x => x.Id));
        foreach (var scenario in scenarios)
        {
            Assert.InRange(scenario.Clarity, 0, 100);
            Assert.InRange(scenario.Richness, 0, 100);
            Assert.InRange(scenario.Beauty, 0, 100);
            Assert.False(string.IsNullOrWhiteSpace(scenario.Name));
            Assert.False(string.IsNullOrWhiteSpace(scenario.Description));
            // Todo cenário vira efeitos válidos na pilha, e os controles se leem de volta.
            var clip = VoiceEnhancement.WithEnhance(NewClip(), scenario.Clarity, scenario.Richness);
            var read = VoiceEnhancement.ReadEnhance(clip)!.Value;
            Assert.Equal(scenario.Clarity, read.Clarity);
            Assert.Equal(scenario.Richness, read.Richness);
        }
    }

    [Fact]
    public void Cenarios_tem_o_perfil_esperado()
    {
        var by = VoiceEnhancement.Scenarios.ToDictionary(x => x.Id);
        Assert.True(by["vlog"].Clarity > by["locucao"].Clarity);       // ambiente aberto pede mais redução de ruído
        Assert.True(by["locucao"].Richness > by["entrevista"].Richness); // locução é mais cheia e quente
        Assert.True(by["locucao"].Beauty > 0);                         // só a locução ganha reverberação
        Assert.All(new[] { "vlog", "entrevista", "musica" }, id => Assert.Equal(0, by[id].Beauty));
    }

    [Fact]
    public void Trocar_de_cenario_tira_o_embelezamento_quando_o_novo_nao_usa()
    {
        var clip = VoiceEnhancement.WithBeauty(VoiceEnhancement.WithEnhance(NewClip(), 40, 70), 60);
        Assert.True(VoiceEnhancement.HasBeauty(clip));
        var vlog = VoiceEnhancement.Scenarios.First(x => x.Id == "vlog");
        var next = VoiceEnhancement.Remove(VoiceEnhancement.WithEnhance(clip, vlog.Clarity, vlog.Richness), VoiceEnhancement.BeautyTag);
        Assert.False(VoiceEnhancement.HasBeauty(next));
        Assert.Equal(3, next.Effects.Count);
    }
}
