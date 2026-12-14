// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.AudioEngine;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.TimelineEngine;

namespace MeuEditorDeVideo.UnitTests.Audio;

/// <summary>Som de clipes compostos com velocidade, curva de velocidade, inversão e combinações (áudio da sequência aninhada fechado em blocos).</summary>
public sealed class NestedCompoundAudioTests
{
    private const int Ch = AudioFormat.Channels;
    private const int Rate = AudioFormat.SampleRate;

    private static MediaTime T(double seconds) => MediaTime.FromSecondsApprox(seconds);

    private sealed class SineSource(double hz) : IAudioSampleSource
    {
        public int Reads { get; private set; }

        public int Read(MediaAsset asset, string path, MediaTime sourceTime, Span<float> destination)
        {
            Reads++;
            var first = sourceTime.ToSamples(Rate);
            for (var f = 0; f < destination.Length / Ch; f++)
            {
                var v = (float)Math.Sin(2 * Math.PI * hz * (first + f) / Rate);
                for (var c = 0; c < Ch; c++) destination[f * Ch + c] = v;
            }
            return destination.Length / Ch;
        }

        public void Trim(IReadOnlySet<Guid> inUse) { }
        public void Dispose() { }
    }

    /// <summary>Rampa: cada amostra vale 1e-6 × o índice do quadro na origem (mostra de onde o áudio veio).</summary>
    private sealed class RampSource : IAudioSampleSource
    {
        public int Read(MediaAsset asset, string path, MediaTime sourceTime, Span<float> destination)
        {
            var first = sourceTime.ToSamples(Rate);
            for (var f = 0; f < destination.Length / Ch; f++)
                for (var c = 0; c < Ch; c++) destination[f * Ch + c] = (first + f) * 1e-6f;
            return destination.Length / Ch;
        }

        public void Trim(IReadOnlySet<Guid> inUse) { }
        public void Dispose() { }
    }

    private sealed class ConstSource(float value) : IAudioSampleSource
    {
        public int Read(MediaAsset asset, string path, MediaTime sourceTime, Span<float> destination)
        {
            destination.Fill(value);
            return destination.Length / Ch;
        }

        public void Trim(IReadOnlySet<Guid> inUse) { }
        public void Dispose() { }
    }

    private static readonly MediaAsset Media = new()
    {
        Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "v.mp4", OriginalPath = @"C:\m\v.mp4", Duration = T(60),
        Info = new MediaTechnicalInfo { AudioCodec = "aac" },
    };

    private static readonly IReadOnlyDictionary<Guid, string> Paths = new Dictionary<Guid, string> { [Media.Id] = Media.OriginalPath };

    private static Clip AudioClip(double start, double duration, double sourceIn = 0, double volume = 1) => new()
    {
        Id = Guid.NewGuid(), MediaAssetId = Media.Id, Start = T(start), Duration = T(duration), SourceIn = T(sourceIn), Volume = volume,
    };

    private static Sequence InnerSequence(params Clip[] audio) => new()
    {
        Id = Guid.NewGuid(), Name = "Interna",
        Tracks = [new Track { Id = Guid.NewGuid(), Kind = TrackKind.Audio, Name = "A1", Clips = [.. audio] }],
    };

    private static Clip Compound(Sequence nested, double start, double duration, double sourceIn = 0) => new()
    {
        Id = Guid.NewGuid(), NestedSequenceId = nested.Id, Start = T(start), Duration = T(duration), SourceIn = T(sourceIn), PreservePitch = false,
    };

    /// <summary>Projeto com as sequências aninhadas e o composto na primeira trilha visual da principal.</summary>
    private static Project Build(Clip compound, params Sequence[] nested)
    {
        var p = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now) with { Media = [Media] };
        var main = p.MainSequence;
        var track = main.Tracks[0] with { Clips = [compound] };
        return p with { Sequences = p.Sequences.SetItem(0, main with { Tracks = main.Tracks.SetItem(0, track) }).AddRange(nested) };
    }

    private static Project WithNested(Project p, Sequence replacement) =>
        p with { Sequences = p.Sequences.Select(s => s.Id == replacement.Id ? replacement : s).ToImmutableList() };

    private static float[] Render(AudioMixer mixer, Project project, double seconds, int[]? blocks = null, long fromFrame = 0)
    {
        var total = (int)Math.Round(seconds * Rate);
        var result = new float[total * Ch];
        var sizes = blocks ?? [1024];
        var done = 0;
        for (var i = 0; done < total; i++)
        {
            var n = Math.Min(sizes[i % sizes.Length], total - done);
            mixer.Mix(project, project.MainSequence, Paths, fromFrame + done, result.AsSpan(done * Ch, n * Ch));
            done += n;
        }
        return result;
    }

    private static int RisingCrossings(float[] s, int fromFrame, int toFrame)
    {
        var count = 0;
        for (var f = fromFrame + 1; f < toFrame; f++)
            if (s[(f - 1) * Ch] < 0 && s[f * Ch] >= 0) count++;
        return count;
    }

    [Fact]
    public void Compound_at_2x_has_half_the_length_and_double_the_frequency()
    {
        var inner = InnerSequence(AudioClip(0, 10));
        var p = Build(Compound(inner, 0, 2) with { Speed = new Rational(2, 1) }, inner);
        var buffer = Render(new AudioMixer(new SineSource(440), 4096), p, 3);

        // 2 s na linha do tempo = 4 s da interna; frequência 880 Hz.
        Assert.InRange(RisingCrossings(buffer, 0, Rate), 878, 882);
        Assert.InRange(RisingCrossings(buffer, Rate, 2 * Rate), 878, 882);
        for (var f = 2 * Rate; f < 3 * Rate; f++) Assert.Equal(0f, buffer[f * Ch]); // comprimento exato: silêncio depois do clipe
        Assert.NotEqual(0f, buffer[(2 * Rate - 3) * Ch] + buffer[(2 * Rate - 2) * Ch] + buffer[(2 * Rate - 1) * Ch]);
    }

    [Fact]
    public void Compound_at_normal_speed_keeps_the_original_fast_path()
    {
        var inner = InnerSequence(AudioClip(0, 10));
        var p = Build(Compound(inner, 0, 2), inner);
        var seg = Assert.Single(TimelineEvaluator.AudioIn(p, p.MainSequence, T(0), T(1)));
        Assert.Null(seg.Nested);
        Assert.Equal(Media.Id, seg.Asset.Id);
    }

    [Fact]
    public void Compound_with_constant_curve_equals_constant_speed()
    {
        var inner = InnerSequence(AudioClip(0, 20));
        var fast = Compound(inner, 0, 3) with { Speed = new Rational(2, 1) };
        var ramp = Compound(inner, 0, 3) with { Speed = new Rational(2, 1), SpeedRamp = [new SpeedPoint(0, 1), new SpeedPoint(1, 1)] }; // a curva é relativa (normalizada)
        var a = Render(new AudioMixer(new SineSource(100), 4096), Build(fast, inner), 3.5);
        var b = Render(new AudioMixer(new SineSource(100), 4096), Build(ramp, inner), 3.5);
        Assert.Equal(a.Length, b.Length);
        var worst = 0.0;
        for (var i = 0; i < a.Length; i++) worst = Math.Max(worst, Math.Abs(a[i] - b[i]));
        Assert.True(worst < 0.01, $"diferença máxima {worst}");
    }

    [Fact]
    public void Compound_with_curve_has_exact_length_and_sound()
    {
        var inner = InnerSequence(AudioClip(0, 20));
        var clip = Compound(inner, 0, 2) with { SpeedRamp = [new SpeedPoint(0, 1), new SpeedPoint(1, 3)], SpeedRampSmooth = true };
        var buffer = Render(new AudioMixer(new SineSource(300), 4096), Build(clip, inner), 3);
        Assert.Contains(buffer.Take(Rate * Ch), v => Math.Abs(v) > 0.5f);
        for (var f = 2 * Rate + 1; f < 3 * Rate; f++) Assert.Equal(0f, buffer[f * Ch]);
    }

    [Fact]
    public void Reversed_compound_plays_the_inner_audio_backwards()
    {
        var inner = InnerSequence(AudioClip(0, 10));
        var p = Build(Compound(inner, 0, 1, sourceIn: 2) with { Reverse = true }, inner);
        var buffer = Render(new AudioMixer(new RampSource(), 4096), p, 1);
        var end = 3 * Rate; // SourceOut
        for (var f = 0; f < Rate; f += 997)
            Assert.Equal((end - 1 - f) * 1e-6f, buffer[f * Ch], 2e-6);
        Assert.True(buffer[0] > buffer[(Rate - 1) * Ch]);
    }

    [Fact]
    public void Compound_volume_and_fade_are_applied()
    {
        var inner = InnerSequence(AudioClip(0, 10));
        var clip = Compound(inner, 0, 2) with { Speed = new Rational(2, 1), Volume = 0.5, FadeIn = T(1) };
        var buffer = Render(new AudioMixer(new ConstSource(0.8f), 4096), Build(clip, inner), 2);
        Assert.Equal(0f, buffer[0], 1e-3);
        Assert.Equal(0.8f * (float)ClipAnimation.GainAt(clip, T(0.5)), buffer[(Rate / 2) * Ch], 5e-3); // fade e volume do composto
        Assert.Equal(0.4f, buffer[(Rate + Rate / 2) * Ch], 1e-3);
    }

    [Fact]
    public void Compound_inside_compound_multiplies_the_speeds()
    {
        var deepest = InnerSequence(AudioClip(0, 30));
        var middle = InnerSequence();
        middle = middle with
        {
            Tracks = [new Track { Id = Guid.NewGuid(), Kind = TrackKind.Video, Name = "V", Clips = [Compound(deepest, 0, 8) with { Speed = new Rational(2, 1) }] }],
        };
        var p = Build(Compound(middle, 0, 2) with { Speed = new Rational(2, 1) }, middle, deepest);
        var buffer = Render(new AudioMixer(new SineSource(100), 4096), p, 2.5);
        Assert.InRange(RisingCrossings(buffer, 0, Rate), 398, 402); // 100 Hz × 2 × 2
        for (var f = 2 * Rate + 1; f < 2 * Rate + 1000; f++) Assert.Equal(0f, buffer[f * Ch]);
    }

    [Fact]
    public void Self_referencing_nested_sequences_do_not_recurse_forever()
    {
        var a = InnerSequence();
        var b = InnerSequence();
        a = a with { Tracks = [new Track { Id = Guid.NewGuid(), Kind = TrackKind.Video, Name = "V", Clips = [Compound(b, 0, 4) with { Speed = new Rational(2, 1) }] }] };
        b = b with { Tracks = [new Track { Id = Guid.NewGuid(), Kind = TrackKind.Video, Name = "V", Clips = [Compound(a, 0, 4) with { Speed = new Rational(2, 1) }] }] };
        var p = Build(Compound(a, 0, 2) with { Speed = new Rational(2, 1) }, a, b);
        var buffer = Render(new AudioMixer(new SineSource(100), 4096), p, 1);
        Assert.All(buffer, v => Assert.Equal(0f, v));
    }

    [Fact]
    public void Editing_the_nested_sequence_invalidates_the_cached_blocks()
    {
        var inner = InnerSequence(AudioClip(0, 10));
        var p = Build(Compound(inner, 0, 2) with { Speed = new Rational(2, 1) }, inner);
        var mixer = new AudioMixer(new ConstSource(0.4f), 4096);
        var before = Render(mixer, p, 0.5);
        Assert.Equal(0.4f, before[100 * Ch], 1e-4);

        var edited = WithNested(p, inner with { Tracks = [inner.Tracks[0] with { Clips = [inner.Tracks[0].Clips[0] with { Volume = 0.5 }] }] });
        var after = Render(mixer, edited, 0.5); // mesmo mixer, mesma posição
        Assert.Equal(0.2f, after[100 * Ch], 1e-4);

        var silent = WithNested(edited, inner with { Tracks = [inner.Tracks[0] with { IsMuted = true }] });
        Assert.All(Render(mixer, silent, 0.5), v => Assert.Equal(0f, v));
        Assert.Equal(0.4f, Render(mixer, p, 0.5)[100 * Ch], 1e-4); // voltar ao original também vale
    }

    [Fact]
    public void Editing_elsewhere_in_the_project_keeps_the_cached_blocks()
    {
        var inner = InnerSequence(AudioClip(0, 10));
        var source = new SineSource(220);
        var p = Build(Compound(inner, 0, 3) with { Speed = new Rational(2, 1) }, inner);
        var mixer = new AudioMixer(source, 48000);
        var before = Render(mixer, p, 0.5);
        var reads = source.Reads;

        // Edição fora do composto: outra sequência do projeto ganha um clipe e o nome do projeto muda.
        var other = InnerSequence(AudioClip(0, 5));
        var edited = (p with { Name = "Outro nome" }) with { Sequences = p.Sequences.Add(other) };
        Assert.NotSame(p, edited);
        var after = Render(mixer, edited, 0.5); // mesma posição, mesmo mixer

        Assert.Equal(before, after);
        Assert.Equal(reads, source.Reads); // nenhum bloco foi refeito
    }

    [Fact]
    public void Editing_media_used_by_the_compound_still_invalidates_the_blocks()
    {
        var inner = InnerSequence(AudioClip(0, 10));
        var p = Build(Compound(inner, 0, 3) with { Speed = new Rational(2, 1) }, inner);
        var source = new SineSource(220);
        var mixer = new AudioMixer(source, 48000);
        Render(mixer, p, 0.5);
        var reads = source.Reads;

        var edited = p with { Media = [Media with { Name = "renomeado.mp4" }] };
        Render(mixer, edited, 0.5);

        Assert.True(source.Reads > reads); // a mídia do composto mudou: o som é gerado de novo
    }

    [Fact]
    public void Nested_blocks_have_no_jumps_at_the_seams_and_do_not_depend_on_request_sizes()
    {
        var inner = InnerSequence(AudioClip(0, 30));
        var p = Build(Compound(inner, 0, 4) with { Speed = new Rational(3, 2) }, inner);

        var a = Render(new AudioMixer(new SineSource(440), 4096), p, 4, [1024]);
        var b = Render(new AudioMixer(new SineSource(440), 4096), p, 4, [777, 4096, 333, 10000]);
        var c = Render(new AudioMixer(new SineSource(440), 20000), p, 4, [2048]);

        // 440 Hz × 1,5: passo máximo entre amostras vizinhas ≈ 2π·660/48000 ≈ 0,086.
        for (var f = 1; f < 4 * Rate; f++)
            Assert.True(Math.Abs(a[f * Ch] - a[(f - 1) * Ch]) < 0.1, $"salto no quadro {f}");
        for (var i = 0; i < a.Length; i++)
        {
            Assert.True(Math.Abs(a[i] - b[i]) < 1e-5, $"pedidos diferentes divergem em {i}");
            Assert.True(Math.Abs(a[i] - c[i]) < 1e-3, $"blocos diferentes divergem em {i}");
        }
    }

    [Fact]
    public void Only_a_few_blocks_are_rendered_for_a_long_compound()
    {
        var inner = InnerSequence(AudioClip(0, 600));
        var source = new SineSource(220);
        var p = Build(Compound(inner, 0, 300) with { Speed = new Rational(2, 1) }, inner);
        var mixer = new AudioMixer(source, 48000);
        Render(mixer, p, 2); // 2 s a 2× = 4 s da interna = 4 blocos de 1 s
        Assert.InRange(source.Reads, 1, 12);
    }
}
