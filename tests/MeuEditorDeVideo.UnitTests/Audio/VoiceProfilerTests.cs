// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.AudioEngine.Dsp;
using MeuEditorDeVideo.Domain.Effects;

namespace MeuEditorDeVideo.UnitTests.Audio;

/// <summary>Medição do áudio de voz e calibração dos cenários.</summary>
public class VoiceProfilerTests
{
    private const int Rate = 48000;

    /// <summary>
    /// Fala sintética de 12 s: a cada 1,2 s uma "palavra" de 0,5 s (soma de senos em <paramref name="freqs"/>, −20 dBFS) e, entre
    /// elas, ruído de fundo (<paramref name="noiseDb"/> dBFS, filtrado em <paramref name="noiseLowPassHz"/>). Depois da palavra o som
    /// cai com constante de tempo <paramref name="decaySeconds"/> (sala que ecoa) em vez de cortar.
    /// </summary>
    private static float[] Speech(double[] freqs, double noiseDb, double noiseLowPassHz = 20000, double decaySeconds = 0.01, double level = 0.1)
    {
        const int seconds = 12;
        var stereo = new float[seconds * Rate * 2];
        var rng = new Random(7);
        var noiseAmp = Math.Pow(10, noiseDb / 20) * Math.Sqrt(3);
        var lp = Biquad.LowPass(noiseLowPassHz, 0.707, Rate);
        var noiseScale = Math.Sqrt(20000 / noiseLowPassHz); // mantém a energia total do ruído filtrado
        for (var i = 0; i < seconds * Rate; i++)
        {
            var t = (double)i / Rate;
            var phase = t % 1.2;
            double voice = 0;
            if (phase < 0.5) voice = freqs.Sum(f => Math.Sin(2 * Math.PI * f * t)) / freqs.Length * level * Math.Sqrt(2);
            else
            {
                // cauda: e^(−Δt/τ), partindo do último valor da palavra
                voice = freqs.Sum(f => Math.Sin(2 * Math.PI * f * t)) / freqs.Length * level * Math.Sqrt(2) * Math.Exp(-(phase - 0.5) / decaySeconds);
            }
            var noise = lp.ProcessMono((rng.NextDouble() * 2 - 1) * noiseAmp) * noiseScale;
            stereo[2 * i] = stereo[2 * i + 1] = (float)(voice + noise);
        }
        return stereo;
    }

    private static VoiceProfile Measure(float[] stereo)
    {
        var profiler = new VoiceProfiler();
        for (var i = 0; i < stereo.Length; i += 16384) profiler.Add(stereo.AsSpan(i, Math.Min(16384, stereo.Length - i)));
        return profiler.Result();
    }

    [Fact]
    public void Fala_limpa_tem_boa_relacao_sinal_ruido_e_fala_com_ruido_tem_ma()
    {
        var clean = Measure(Speech([300, 700, 2500], noiseDb: -70));
        var noisy = Measure(Speech([300, 700, 2500], noiseDb: -35));
        Assert.True(clean.HasSpeech);
        Assert.True(noisy.HasSpeech);
        Assert.True(clean.SnrDb > noisy.SnrDb + 20, $"{clean.SnrDb} x {noisy.SnrDb}");
        Assert.InRange(clean.SpeechLevelDb, -30, -10);
    }

    [Fact]
    public void Ruido_de_graves_aparece_como_rumor_e_ruido_branco_nao()
    {
        var wind = Measure(Speech([300, 700, 2500], noiseDb: -40, noiseLowPassHz: 80));
        var hiss = Measure(Speech([300, 700, 2500], noiseDb: -40));
        Assert.True(wind.RumbleShare > 0.5, $"vento {wind.RumbleShare}");
        Assert.True(hiss.RumbleShare < 0.2, $"chiado {hiss.RumbleShare}");
    }

    [Fact]
    public void Voz_fina_tem_tom_mais_alto_que_voz_abafada()
    {
        var thin = Measure(Speech([3000, 3500], noiseDb: -70));
        var boomy = Measure(Speech([200, 400], noiseDb: -70));
        Assert.True(thin.ToneDb > boomy.ToneDb + 15, $"{thin.ToneDb} x {boomy.ToneDb}");
    }

    [Fact]
    public void Sala_que_ecoa_tem_mais_reverberacao_que_sala_seca()
    {
        var dry = Measure(Speech([300, 700, 2500], noiseDb: -70, decaySeconds: 0.01));
        var live = Measure(Speech([300, 700, 2500], noiseDb: -70, decaySeconds: 0.25));
        Assert.True(live.Reverberance > dry.Reverberance + 0.3, $"{live.Reverberance} x {dry.Reverberance}");
    }

    [Fact]
    public void Silencio_ou_audio_curto_nao_tem_fala_clara()
    {
        Assert.False(Measure(new float[Rate * 2 * 5]).HasSpeech);
        Assert.False(Measure(Speech([300], noiseDb: -70).AsSpan(0, Rate).ToArray()).HasSpeech);
    }

    // ---------- calibração ----------

    private static VoiceProfile Profile(double snr = 18, double rumble = 0, double tone = -10, double dynamic = 10, double rev = 0.3) =>
        new(NoiseFloorDb: -50 - snr, SpeechLevelDb: -50, RumbleShare: rumble, ToneDb: tone, DynamicRangeDb: dynamic, Reverberance: rev, HasSpeech: true);

    [Fact]
    public void Sem_perfil_ou_sem_fala_clara_usa_os_valores_do_cenario()
    {
        foreach (var scenario in VoiceEnhancement.Scenarios)
        {
            var expected = new VoiceSettings(scenario.Clarity, scenario.Richness, scenario.Beauty);
            Assert.Equal(expected, VoiceEnhancement.Calibrate(scenario, null));
            Assert.Equal(expected, VoiceEnhancement.Calibrate(scenario, Profile() with { HasSpeech = false }));
        }
    }

    [Fact]
    public void Perfil_neutro_mantem_os_valores_base_e_ruido_pede_mais_clareza()
    {
        var vlog = VoiceEnhancement.Scenarios.First(s => s.Id == "vlog");
        var neutral = VoiceEnhancement.Calibrate(vlog, Profile());
        Assert.Equal(vlog.Clarity, neutral.Clarity);
        Assert.Equal(vlog.Richness, neutral.Richness);
        Assert.True(VoiceEnhancement.Calibrate(vlog, Profile(snr: 8)).Clarity > neutral.Clarity);
        Assert.True(VoiceEnhancement.Calibrate(vlog, Profile(snr: 40)).Clarity < neutral.Clarity);
        // O rumor de graves pede mais corte de graves (clareza), mais no vlog do que nos outros cenários.
        var calm = VoiceEnhancement.Scenarios.First(s => s.Id == "locucao");
        var vlogGain = VoiceEnhancement.Calibrate(vlog, Profile(rumble: 0.6)).Clarity - vlog.Clarity;
        var otherGain = VoiceEnhancement.Calibrate(calm, Profile(rumble: 0.6)).Clarity - calm.Clarity;
        Assert.True(vlogGain > otherGain);
    }

    [Fact]
    public void Voz_fina_ganha_riqueza_voz_abafada_perde_e_sala_que_ecoa_reduz_o_embelezamento()
    {
        var locucao = VoiceEnhancement.Scenarios.First(s => s.Id == "locucao");
        Assert.True(VoiceEnhancement.Calibrate(locucao, Profile(tone: -3)).Richness > locucao.Richness);
        Assert.True(VoiceEnhancement.Calibrate(locucao, Profile(tone: -18)).Richness < locucao.Richness);
        Assert.True(VoiceEnhancement.Calibrate(locucao, Profile(rev: 0.9)).Beauty < locucao.Beauty);
        Assert.True(VoiceEnhancement.Calibrate(locucao, Profile(rev: 0)).Beauty > locucao.Beauty);
        // Sem embelezamento no cenário, a calibração não cria embelezamento.
        Assert.Equal(0, VoiceEnhancement.Calibrate(VoiceEnhancement.Scenarios.First(s => s.Id == "vlog"), Profile(rev: 0)).Beauty);
    }

    [Fact]
    public void Entrevista_com_volumes_muito_diferentes_pede_mais_compressao_e_tudo_fica_entre_0_e_100()
    {
        var talk = VoiceEnhancement.Scenarios.First(s => s.Id == "entrevista");
        Assert.True(VoiceEnhancement.Calibrate(talk, Profile(dynamic: 25)).Clarity > VoiceEnhancement.Calibrate(talk, Profile(dynamic: 10)).Clarity);
        foreach (var scenario in VoiceEnhancement.Scenarios)
            foreach (var p in new[] { Profile(snr: -10, rumble: 1, tone: 20, dynamic: 40, rev: 0), Profile(snr: 80, rumble: 0, tone: -40, dynamic: 0, rev: 1) })
            {
                var s = VoiceEnhancement.Calibrate(scenario, p);
                Assert.InRange(s.Clarity, 0, 100);
                Assert.InRange(s.Richness, 0, 100);
                Assert.InRange(s.Beauty, 0, 100);
            }
    }

    // ---------- redução de ruído por IA já feita ----------

    [Fact]
    public void Com_o_ruido_ja_tratado_pela_ia_a_reducao_classica_sai_do_conjunto_e_os_controles_continuam_legiveis()
    {
        var clip = new MeuEditorDeVideo.Domain.Model.Clip
        {
            Id = Guid.NewGuid(), Start = MeuEditorDeVideo.Domain.Time.MediaTime.Zero, Duration = MeuEditorDeVideo.Domain.Time.MediaTime.FromSeconds(5),
        };
        var ai = VoiceEnhancement.WithEnhance(clip, 70, 30, denoise: false);
        Assert.DoesNotContain(ai.Effects, e => e.Type == EffectCatalog.Denoise);
        Assert.Equal((70, 30), VoiceEnhancement.ReadEnhance(ai)!.Value);
        // Mexer nos controles depois mantém o conjunto sem a redução clássica.
        Assert.DoesNotContain(VoiceEnhancement.WithEnhance(ai, 90, 10).Effects, e => e.Type == EffectCatalog.Denoise);
        // E o conjunto normal continua com ela.
        Assert.Contains(VoiceEnhancement.WithEnhance(clip, 70, 30).Effects, e => e.Type == EffectCatalog.Denoise);
    }
}
