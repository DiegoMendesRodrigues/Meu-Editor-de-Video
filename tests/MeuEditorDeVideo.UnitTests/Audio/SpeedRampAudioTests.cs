// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.AudioEngine;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.TimelineEngine;

namespace MeuEditorDeVideo.UnitTests.Audio;

/// <summary>Áudio de clipes com curva de velocidade (Time Warp): lê a origem pelo mesmo mapa de tempo do vídeo.</summary>
public sealed class SpeedRampAudioTests
{
    private const int Ch = AudioFormat.Channels;
    private const double TicksPerFrame = MediaTime.TicksPerSecond / (double)AudioFormat.SampleRate;

    private static MediaTime T(double seconds) => MediaTime.FromSecondsApprox(seconds);

    /// <summary>Cada amostra vale o índice (fracionário não, absoluto) do quadro na origem: mostra de onde o áudio foi lido.</summary>
    private sealed class PositionSource : IAudioSampleSource
    {
        public int Read(MediaAsset asset, string path, MediaTime sourceTime, Span<float> destination)
        {
            var first = sourceTime.ToSamples(AudioFormat.SampleRate);
            for (var f = 0; f < destination.Length / Ch; f++)
                for (var c = 0; c < Ch; c++) destination[f * Ch + c] = first + f;
            return destination.Length / Ch;
        }

        public void Trim(IReadOnlySet<Guid> inUse) { }
        public void Dispose() { }
    }

    /// <summary>Senoide de <c>Hz</c> na origem.</summary>
    private sealed class SineSource(double hz) : IAudioSampleSource
    {
        public int Read(MediaAsset asset, string path, MediaTime sourceTime, Span<float> destination)
        {
            var first = sourceTime.ToSamples(AudioFormat.SampleRate);
            for (var f = 0; f < destination.Length / Ch; f++)
            {
                var v = (float)Math.Sin(2 * Math.PI * hz * (first + f) / AudioFormat.SampleRate);
                for (var c = 0; c < Ch; c++) destination[f * Ch + c] = v;
            }
            return destination.Length / Ch;
        }

        public void Trim(IReadOnlySet<Guid> inUse) { }
        public void Dispose() { }
    }

    private static MediaAsset Asset() => new()
    {
        Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "v.mp4", OriginalPath = @"C:\m\v.mp4", Duration = T(60),
        Info = new MediaTechnicalInfo { AudioCodec = "aac" },
    };

    private static Clip NewClip(MediaAsset asset, IEnumerable<SpeedPoint> points, bool smooth = false, bool reverse = false, double duration = 4, double sourceIn = 10) => new()
    {
        Id = Guid.NewGuid(), MediaAssetId = asset.Id, Start = T(1), Duration = T(duration), SourceIn = T(sourceIn),
        SpeedRamp = [.. points], SpeedRampSmooth = smooth, Reverse = reverse, PreservePitch = true,
    };

    /// <summary>Renderiza o clipe inteiro em blocos de tamanhos variados (os pedidos são contíguos).</summary>
    private static float[] RenderAll(Clip clip, MediaAsset asset, IAudioSampleSource source, int[]? blocks = null)
    {
        var stream = new ClipStream(source) { ApplyGainEnvelope = false };
        var total = (int)(AudioFormat.ToFrames(clip.End) - AudioFormat.ToFrames(clip.Start));
        var result = new float[total * Ch];
        var sizes = blocks ?? [1024];
        long frame = AudioFormat.ToFrames(clip.Start);
        var done = 0;
        for (var i = 0; done < total; i++)
        {
            var n = Math.Min(sizes[i % sizes.Length], total - done);
            stream.Render(clip, asset, asset.OriginalPath, frame, result.AsSpan(done * Ch, n * Ch));
            frame += n;
            done += n;
        }
        return result;
    }

    private static readonly ImmutableList<SpeedPoint> Pulse = [new(0, 1), new(0.25, 2.5), new(0.5, 0.3), new(0.75, 2.5), new(1, 1)];

    public static IEnumerable<object[]> Shapes() =>
        from smooth in new[] { false, true }
        from reverse in new[] { false, true }
        select new object[] { smooth, reverse };

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Output_has_the_exact_length_and_reads_the_source_through_the_video_time_map(bool smooth, bool reverse)
    {
        var asset = Asset();
        var clip = NewClip(asset, Pulse, smooth, reverse);
        var buffer = RenderAll(clip, asset, new PositionSource());
        Assert.Equal((int)(AudioFormat.ToFrames(clip.End) - AudioFormat.ToFrames(clip.Start)) * Ch, buffer.Length);
        var worst = 0.0;
        for (var k = 0; k < buffer.Length / Ch; k++)
        {
            var expected = clip.SourceTicksAtOffset(k * TicksPerFrame) / TicksPerFrame;
            worst = Math.Max(worst, Math.Abs(buffer[k * Ch] - expected));
            Assert.Equal(buffer[k * Ch], buffer[k * Ch + 1]);
        }
        Assert.True(worst < 0.2, $"desvio máximo {worst} quadros");
        // O mesmo mapa que o vídeo usa (SourceTimeAt, em ticks arredondados).
        for (var k = 0; k < buffer.Length / Ch; k += 997)
        {
            var videoFrames = clip.SourceTimeAt(clip.Start + new MediaTime((long)(k * TicksPerFrame))).Ticks / TicksPerFrame;
            Assert.InRange(Math.Abs(buffer[k * Ch] - videoFrames), 0, reverse ? 1.2 : 0.2);
        }
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Block_size_does_not_change_the_result_and_there_are_no_jumps(bool smooth, bool reverse)
    {
        var asset = Asset();
        var clip = NewClip(asset, Pulse, smooth, reverse);
        var one = RenderAll(clip, asset, new PositionSource(), [1024]);
        var other = RenderAll(clip, asset, new PositionSource(), [333, 4096, 7, 1500]);
        Assert.Equal(one.Length, other.Length);
        for (var i = 0; i < one.Length; i++) Assert.Equal(one[i], other[i]);
        // Continuidade: a posição lida é contínua e a velocidade (diferença) não salta além do que a curva pede.
        var maxJump = 0.0;
        for (var k = 2; k < one.Length / Ch; k++)
            maxJump = Math.Max(maxJump, Math.Abs(one[k * Ch] - 2 * one[(k - 1) * Ch] + one[(k - 2) * Ch]));
        Assert.True(maxJump < 0.3, $"salto de velocidade {maxJump}");
    }

    [Fact]
    public void Flat_curve_sounds_like_the_constant_speed_without_pitch_preservation()
    {
        var asset = Asset();
        var flat = NewClip(asset, [new SpeedPoint(0, 3), new SpeedPoint(1, 3)]) with { Speed = new Rational(3, 2) };
        var constant = NewClip(asset, []) with { Speed = new Rational(3, 2), PreservePitch = false, SpeedRamp = [] };
        var a = RenderAll(flat, asset, new PositionSource());
        var b = RenderAll(constant, asset, new PositionSource());
        Assert.Equal(b.Length, a.Length);
        for (var i = 0; i < a.Length; i += Ch) Assert.InRange(Math.Abs(a[i] - b[i]), 0, 0.5);
    }

    [Theory]
    [InlineData(0.1, 10)]
    [InlineData(10, 0.1)]
    public void Extreme_speeds_stay_finite_and_follow_the_map(double from, double to)
    {
        var asset = Asset();
        var clip = NewClip(asset, [new SpeedPoint(0, from), new SpeedPoint(0.5, to), new SpeedPoint(1, from)], smooth: true, duration: 3);
        var buffer = RenderAll(clip, asset, new PositionSource());
        Assert.All(buffer, v => Assert.False(float.IsNaN(v) || float.IsInfinity(v)));
        for (var k = 0; k < buffer.Length / Ch; k += 311)
            Assert.InRange(Math.Abs(buffer[k * Ch] - clip.SourceTicksAtOffset(k * TicksPerFrame) / TicksPerFrame), 0, 0.5);
    }

    [Fact]
    public void Instantaneous_frequency_follows_the_local_speed()
    {
        var asset = Asset();
        // Duas velocidades quase constantes: 0,4545× (primeiros 40%) e 1,3636× (depois), pela normalização da curva.
        var clip = NewClip(asset, [new SpeedPoint(0, 1), new SpeedPoint(0.4, 1), new SpeedPoint(0.4005, 3), new SpeedPoint(1, 3)], duration: 6);
        var buffer = RenderAll(clip, asset, new SineSource(1000));
        double Hz(double fromSeconds, double toSeconds)
        {
            var a = (int)(fromSeconds * AudioFormat.SampleRate);
            var b = (int)(toSeconds * AudioFormat.SampleRate);
            var crossings = 0;
            for (var k = a + 1; k < b; k++)
                if (buffer[(k - 1) * Ch] < 0 && buffer[k * Ch] >= 0) crossings++;
            return crossings / (toSeconds - fromSeconds);
        }
        var slow = clip.EffectiveSpeedAt(clip.Start + T(1));
        var fast = clip.EffectiveSpeedAt(clip.Start + T(4.5));
        Assert.InRange(slow, 0.44, 0.47);
        Assert.InRange(fast, 1.3, 1.4);
        Assert.InRange(Hz(0.5, 1.9), 1000 * slow * 0.98, 1000 * slow * 1.02);
        Assert.InRange(Hz(3.0, 5.5), 1000 * fast * 0.98, 1000 * fast * 1.02);
    }

    [Fact]
    public void A_piece_of_a_split_clip_sounds_exactly_like_the_same_part_of_the_whole_clip()
    {
        var asset = Asset();
        var whole = NewClip(asset, Pulse, smooth: true);
        var (left, right) = TimelineOps.Split(whole, whole.Start + T(1.7), Guid.NewGuid(), null)!.Value;
        var a = RenderAll(whole, asset, new PositionSource());
        var offset = (int)(AudioFormat.ToFrames(right.Start) - AudioFormat.ToFrames(whole.Start));
        var r = RenderAll(right, asset, new PositionSource());
        for (var k = 0; k < Math.Min(r.Length / Ch, 20000); k += 13)
            Assert.InRange(Math.Abs(r[k * Ch] - a[(offset + k) * Ch]), 0, 0.5);
        Assert.NotEmpty(left.SpeedRamp);
    }

    [Fact]
    public void Mixer_includes_clips_with_a_speed_ramp()
    {
        var asset = Asset();
        var clip = NewClip(asset, Pulse, smooth: true);
        var project = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now) with { Media = [asset] };
        var seq = project.MainSequence;
        project = project.WithSequence(seq with { Tracks = seq.Tracks.SetItem(2, seq.Tracks[2] with { Clips = [clip] }) });
        Assert.NotEmpty(TimelineEvaluator.AudioIn(project, project.MainSequence, T(1), T(2)));
        var mixer = new AudioMixer(new PositionSource());
        var buffer = new float[4800 * Ch];
        mixer.Mix(project, project.MainSequence, new Dictionary<Guid, string> { [asset.Id] = asset.OriginalPath }, AudioFormat.ToFrames(T(2)), buffer);
        Assert.Contains(buffer, v => Math.Abs(v) > 0);
    }
}
