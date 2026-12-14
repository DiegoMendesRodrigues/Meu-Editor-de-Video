// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.AudioEngine;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.RenderingEngine;
using MeuEditorDeVideo.TimelineEngine;

namespace MeuEditorDeVideo.UnitTests.Domain;

/// <summary>Time Warp (curva de velocidade com interpolação suave) e Inverter clipe: mapa de tempo, comandos e preview = exportação.</summary>
public sealed class TimeWarpTests
{
    private static MediaTime S(double seconds) => MediaTime.FromSecondsApprox(seconds);

    private static MediaAsset Asset() => new()
    {
        Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "m", OriginalPath = @"C:\m\m", Duration = S(60), Width = 640, Height = 360,
    };

    private static Clip NewClip(MediaAsset asset, double start = 0, double duration = 10) => new()
    {
        Id = Guid.NewGuid(), MediaAssetId = asset.Id, Start = S(start), Duration = S(duration), SourceIn = S(5),
    };

    private static Project Setup(Clip clip, MediaAsset asset)
    {
        var p = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now) with { Media = [asset] };
        var seq = p.MainSequence;
        return p.WithSequence(seq with { Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { Clips = [clip] }) });
    }

    private static Clip ClipOf(Project p) => p.MainSequence.Tracks[0].Clips[0];

    private static ImmutableList<SpeedPoint> Preset(string name) => SpeedRamps.Presets.First(x => x.Name == name).Points;

    // ---------------------------------------------------------------- mapa de tempo

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Flat_curve_equals_constant_speed(bool smooth)
    {
        var flat = ImmutableList.Create(new SpeedPoint(0, 3), new SpeedPoint(0.4, 3), new SpeedPoint(1, 3));
        for (var f = 0.0; f <= 1.0001; f += 0.125)
            Assert.Equal(Math.Min(f, 1), SpeedRamps.Progress(flat, f, smooth), 12);
        var clip = NewClip(Asset()) with { SpeedRamp = flat, SpeedRampSmooth = smooth };
        var constant = NewClip(Asset());
        for (var t = 0.0; t <= 10; t += 0.5)
            Assert.InRange(Math.Abs(clip.SourceTimeAt(S(t)).Ticks - constant.SourceTimeAt(S(t)).Ticks), 0, 2);
    }

    [Theory]
    [InlineData("Lenta no meio")]
    [InlineData("Acelera no fim")]
    [InlineData("Pulso")]
    [InlineData("Montagem")]
    public void Warp_extremes_keep_clip_duration_and_source_range(string preset)
    {
        var smooth = SpeedRamps.Presets.First(x => x.Name == preset).Smooth;
        var clip = NewClip(Asset()) with { SpeedRamp = Preset(preset), SpeedRampSmooth = smooth };
        Assert.Equal(clip.SourceIn, clip.SourceTimeAt(clip.Start));
        Assert.InRange(clip.SourceOut.Ticks - clip.SourceTimeAt(clip.End).Ticks, 0, 2);
        var last = MediaTime.Zero;
        for (var t = 0.0; t <= 10; t += 0.05)
        {
            var s = clip.SourceTimeAt(S(t));
            Assert.True(s >= last);
            last = s;
        }
    }

    [Fact]
    public void Smooth_integral_matches_numeric_integration()
    {
        var points = Preset("Pulso");
        const int n = 200_000;
        double sum = 0, total = 0;
        var parts = new double[n + 1];
        for (var i = 0; i < n; i++) { total += SpeedRamps.Raw(points, (i + 0.5) / n, true) / n; }
        for (var i = 0; i < n; i++)
        {
            sum += SpeedRamps.Raw(points, (i + 0.5) / n, true) / n;
            parts[i + 1] = sum / total;
        }
        foreach (var f in new[] { 0.1, 0.33, 0.5, 0.77, 0.9 })
            Assert.Equal(parts[(int)(f * n)], SpeedRamps.Progress(points, f, true), 4);
    }

    [Fact]
    public void Smooth_slow_middle_is_slower_in_the_middle_and_continuous()
    {
        var clip = NewClip(Asset()) with { SpeedRamp = Preset("Lenta no meio"), SpeedRampSmooth = true };
        var edge = (clip.SourceTimeAt(S(1)) - clip.SourceTimeAt(S(0))).Ticks;
        var middle = (clip.SourceTimeAt(S(5.5)) - clip.SourceTimeAt(S(4.5))).Ticks;
        Assert.True(edge > middle * 3);
        Assert.True(clip.EffectiveSpeedAt(S(5)) < clip.EffectiveSpeedAt(S(0.5)));
        // A velocidade em S não tem salto: passos vizinhos de 10 ms diferem pouco.
        for (var t = 0.0; t < 9.99; t += 0.01)
        {
            var a = clip.EffectiveSpeedAt(S(t));
            var b = clip.EffectiveSpeedAt(S(t + 0.01));
            Assert.True(Math.Abs(a - b) < 0.05);
        }
    }

    // ---------------------------------------------------------------- inverter

    [Fact]
    public void Reverse_maps_time_backwards_and_respects_speed()
    {
        var clip = NewClip(Asset()) with { Reverse = true, Speed = new Rational(2, 1), Duration = S(4) }; // fonte [5, 13)
        Assert.Equal(clip.SourceOut - new MediaTime(1), clip.SourceTimeAt(clip.Start));
        Assert.Equal(S(13 - 2) - new MediaTime(1), clip.SourceTimeAt(S(1)));
        Assert.True(clip.SourceTimeAt(clip.End) <= clip.SourceIn + new MediaTime(1));
    }

    [Fact]
    public void Reverse_with_warp_is_monotonic_decreasing_inside_the_range()
    {
        var clip = NewClip(Asset()) with { Reverse = true, SpeedRamp = Preset("Pulso"), SpeedRampSmooth = true };
        var last = clip.SourceOut;
        for (var t = 0.0; t <= 10; t += 0.1)
        {
            var s = clip.SourceTimeAt(S(t));
            Assert.True(s <= last && s >= clip.SourceIn && s < clip.SourceOut);
            last = s;
        }
    }

    [Fact]
    public void Splitting_a_reversed_clip_keeps_both_halves_reversed_with_matching_source()
    {
        var clip = NewClip(Asset()) with { Reverse = true };
        var (left, right) = TimelineOps.Split(clip, S(3), Guid.NewGuid(), null)!.Value;
        Assert.True(left.Reverse && right.Reverse);
        Assert.Equal(clip.SourceOut, left.SourceOut);
        Assert.Equal(right.SourceIn, clip.SourceIn);
        Assert.Equal(left.SourceIn, right.SourceOut); // contíguos: a esquerda toca o trecho mais novo
        Assert.Equal(clip.SourceTimeAt(S(3) - new MediaTime(1)).Ticks, left.SourceTimeAt(S(3) - new MediaTime(1)).Ticks);
        Assert.Equal(clip.SourceTimeAt(S(3)).Ticks, right.SourceTimeAt(S(3)).Ticks);
    }

    [Fact]
    public void Join_merges_reversed_halves_back_and_refuses_mixed_directions()
    {
        var asset = Asset();
        var clip = NewClip(asset) with { Reverse = true };
        var (left, right) = TimelineOps.Split(clip, S(3), Guid.NewGuid(), null)!.Value;
        Assert.True(JoinClipsCommand.CanJoin(left, right));
        Assert.False(JoinClipsCommand.CanJoin(left, right with { Reverse = false }));
        var p = Setup(left, asset);
        var seq = p.MainSequence;
        p = p.WithSequence(seq with { Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { Clips = [left, right] }) });
        p = new JoinClipsCommand(p.MainSequence.Id, S(3)).Apply(p);
        var joined = ClipOf(p);
        Assert.Equal((clip.SourceIn, clip.SourceOut, clip.Duration), (joined.SourceIn, joined.SourceOut, joined.Duration));
        Assert.True(joined.Reverse);
    }

    [Fact]
    public void Splitting_a_warped_clip_returns_to_constant_speed_and_clears_the_smooth_flag()
    {
        var clip = NewClip(Asset()) with { SpeedRamp = Preset("Pulso"), SpeedRampSmooth = true };
        var (left, right) = TimelineOps.Split(clip, S(4), Guid.NewGuid(), null)!.Value;
        Assert.All(new[] { left, right }, c => { Assert.Empty(c.SpeedRamp); Assert.False(c.SpeedRampSmooth); });
    }

    [Fact]
    public void Reversed_audio_blocks_keep_length_and_invert_frames()
    {
        var block = new float[] { 1, 10, 2, 20, 3, 30, 4, 40 };
        ClipStream.ReverseFrames(block);
        Assert.Equal(new float[] { 4, 40, 3, 30, 2, 20, 1, 10 }, block);
        ClipStream.ReverseFrames(block);
        Assert.Equal(new float[] { 1, 10, 2, 20, 3, 30, 4, 40 }, block);
    }

    // ---------------------------------------------------------------- comandos

    [Fact]
    public void Speed_ramp_command_sets_smooth_and_undo_redo_restore()
    {
        var asset = Asset();
        var clip = NewClip(asset);
        var history = new EditHistory(Setup(clip, asset));
        var seq = history.Current.MainSequence.Id;
        history.Execute(new SetSpeedRampCommand(seq, clip.Id, Preset("Pulso"), "Pulso", Smooth: true));
        Assert.True(ClipOf(history.Current).SpeedRampSmooth);
        Assert.Equal(5, ClipOf(history.Current).SpeedRamp.Count);
        history.Undo();
        Assert.False(ClipOf(history.Current).SpeedRampSmooth);
        Assert.Empty(ClipOf(history.Current).SpeedRamp);
        history.Redo();
        Assert.True(ClipOf(history.Current).SpeedRampSmooth);
        history.Execute(new SetSpeedRampCommand(seq, clip.Id, []));
        Assert.False(ClipOf(history.Current).SpeedRampSmooth);
        Assert.Equal(clip.Duration, ClipOf(history.Current).Duration);
    }

    [Fact]
    public void Custom_curve_drags_share_a_merge_key_but_presets_do_not()
    {
        var id = Guid.NewGuid();
        var drag = new SetSpeedRampCommand(Guid.NewGuid(), id, Preset("Pulso"));
        Assert.NotNull(drag.MergeKey);
        Assert.Null(new SetSpeedRampCommand(Guid.NewGuid(), id, Preset("Pulso"), "Pulso").MergeKey);
    }

    [Fact]
    public void Reverse_command_rejects_frozen_clips_and_undoes()
    {
        var asset = Asset();
        var clip = NewClip(asset);
        var history = new EditHistory(Setup(clip, asset));
        var seq = history.Current.MainSequence.Id;
        history.Execute(new SetClipReverseCommand(seq, clip.Id, true));
        Assert.True(ClipOf(history.Current).Reverse);
        history.Undo();
        Assert.False(ClipOf(history.Current).Reverse);
        var frozen = Setup(clip with { FreezeAt = S(6) }, asset);
        var ex = Assert.Throws<EditRejectedException>(() => new SetClipReverseCommand(frozen.MainSequence.Id, clip.Id, true).Apply(frozen));
        Assert.Contains("congelado", ex.Message);
    }

    // ---------------------------------------------------------------- preview = exportação (fonte de quadros falsa)

    private sealed class Recorder : IVideoFrameSource
    {
        public List<MediaTime> Requested { get; } = [];

        public BgraImage? GetFrame(MediaAsset asset, string path, MediaTime sourceTime, int maxWidth, int maxHeight)
        {
            Requested.Add(sourceTime);
            return new BgraImage(maxWidth, maxHeight, new byte[maxWidth * maxHeight * 4]);
        }

        public void Trim(IReadOnlySet<Guid> inUse) { }
        public void Dispose() { }
    }

    [Fact]
    public void Renderer_asks_the_source_for_the_time_the_clip_maps_to()
    {
        var asset = Asset();
        var clip = NewClip(asset) with { Reverse = true, SpeedRamp = Preset("Lenta no meio"), SpeedRampSmooth = true };
        var p = Setup(clip, asset);
        var renderer = new FrameRenderer(new CpuCompositor());
        var paths = p.Media.ToDictionary(m => m.Id, _ => "x");
        foreach (var t in new[] { 0.0, 2.5, 5.0, 7.5, 9.9 })
        {
            using var video = new Recorder();
            renderer.Render(video, p, p.MainSequence, paths, S(t), 64, 36);
            Assert.Contains(clip.SourceTimeAt(S(t)), video.Requested);
        }
    }
}
