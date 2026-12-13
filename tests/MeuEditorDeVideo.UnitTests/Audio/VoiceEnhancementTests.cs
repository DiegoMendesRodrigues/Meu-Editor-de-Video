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
}
