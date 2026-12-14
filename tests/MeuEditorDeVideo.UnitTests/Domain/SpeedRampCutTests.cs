// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.UnitTests.Domain;

/// <summary>Dividir, aparar e juntar clipes com curva de velocidade: o tempo de origem de cada ponto não muda com o corte.</summary>
public sealed class SpeedRampCutTests
{
    private static MediaTime S(double seconds) => MediaTime.FromSecondsApprox(seconds);

    private static Clip NewClip(bool reverse, bool smooth, IEnumerable<SpeedPoint> points, double start = 3, double duration = 10) => new()
    {
        Id = Guid.NewGuid(), MediaAssetId = Guid.NewGuid(), Start = S(start), Duration = S(duration), SourceIn = S(5),
        Reverse = reverse, SpeedRamp = [.. points], SpeedRampSmooth = smooth,
    };

    private static IEnumerable<ImmutableList<SpeedPoint>> Curves()
    {
        yield return [new(0, 0.4), new(1, 2.5)];
        yield return [new(0, 1.6), new(0.5, 0.2), new(1, 1.6)];
        yield return [new(0, 1), new(0.3, 2.5), new(0.55, 0.3), new(1, 3)];
        yield return [new(0, 0.5), new(0.2, 2), new(0.4, 0.2), new(0.7, 4), new(0.85, 0.7)];
        yield return [new(0, 1.2), new(0.1, 0.3), new(0.35, 5), new(0.6, 0.15), new(0.8, 2.2), new(1, 1)];
    }

    public static IEnumerable<object[]> Cases() =>
        from curve in Curves()
        from smooth in new[] { false, true }
        from reverse in new[] { false, true }
        select new object[] { curve.Select(p => (p.Position, p.Speed)).ToArray(), smooth, reverse };

    private static ImmutableList<SpeedPoint> ToPoints((double Position, double Speed)[] raw) => [.. raw.Select(p => new SpeedPoint(p.Position, p.Speed))];

    /// <summary>O instante do clipe cortado tem que ter a mesma origem que tinha no clipe inteiro.</summary>
    private static void AssertSame(Clip original, Clip piece, int samples = 60)
    {
        for (var i = 0; i <= samples; i++)
        {
            var t = piece.Start + new MediaTime(piece.Duration.Ticks * i / samples);
            if (t >= piece.End) t = piece.End - new MediaTime(1);
            Assert.Equal(original.SourceTimeAt(t), piece.SourceTimeAt(t));
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Split_keeps_the_source_time_of_every_instant(( double, double)[] raw, bool smooth, bool reverse)
    {
        var original = NewClip(reverse, smooth, ToPoints(raw));
        var cuts = new[] { 0.001, 0.1, 0.2, 0.3, 0.55, 0.5, 0.7, 0.85, 0.999 }.Select(f => original.Start + new MediaTime((long)(original.Duration.Ticks * f)));
        // cortes exatamente nos pontos de controle
        cuts = cuts.Concat(original.SpeedRamp.Where(p => p.Position > 0 && p.Position < 1).Select(p => original.Start + new MediaTime((long)Math.Round(original.Duration.Ticks * p.Position))));
        foreach (var cut in cuts)
        {
            var (left, right) = TimelineOps.Split(original, cut, Guid.NewGuid(), null)!.Value;
            AssertSame(original, left);
            AssertSame(original, right);
            Assert.Equal(original.Duration, left.Duration + right.Duration);
            // A origem é contínua no corte e o trecho total não muda.
            if (reverse) { Assert.Equal(left.SourceIn, right.SourceOut); Assert.Equal(original.SourceIn, right.SourceIn); }
            else { Assert.Equal(left.SourceOut, right.SourceIn); Assert.Equal(original.SourceOut, right.SourceOut); }
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Split_twice_and_trim_keep_the_source_time(( double, double)[] raw, bool smooth, bool reverse)
    {
        var original = NewClip(reverse, smooth, ToPoints(raw));
        var (a, rest) = TimelineOps.Split(original, original.Start + S(2.5), Guid.NewGuid(), null)!.Value;
        var (b, c) = TimelineOps.Split(rest, original.Start + S(7.123), Guid.NewGuid(), null)!.Value;
        foreach (var piece in new[] { a, b, c }) AssertSame(original, piece);
        var trimmed = TimelineOps.TrimStartTo(TimelineOps.TrimEndTo(b, b.End - S(1)), b.Start + S(0.7));
        AssertSame(original, trimmed);
        Assert.Equal(b.Start + S(0.7), trimmed.Start);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Cuts_close_to_the_edges_are_exact(( double, double)[] raw, bool smooth, bool reverse)
    {
        var original = NewClip(reverse, smooth, ToPoints(raw));
        foreach (var ticks in new long[] { 1, 2, 705_600_000 / 30, original.Duration.Ticks - 1, original.Duration.Ticks - 23_520_000 })
        {
            var (l, r) = TimelineOps.Split(original, original.Start + new MediaTime(ticks), Guid.NewGuid(), null)!.Value;
            AssertSame(original, l, 20);
            AssertSame(original, r, 20);
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Join_of_the_pieces_restores_the_whole_clip(( double, double)[] raw, bool smooth, bool reverse)
    {
        var original = NewClip(reverse, smooth, ToPoints(raw));
        var (left, right) = TimelineOps.Split(original, original.Start + S(4.2), Guid.NewGuid(), null)!.Value;
        Assert.True(JoinClipsCommand.CanJoin(left, right));
        // Pedaços de curvas ou de posições diferentes não juntam.
        Assert.False(JoinClipsCommand.CanJoin(right, left with { Start = right.End }));
        Assert.False(JoinClipsCommand.CanJoin(left, right with { SpeedRampSmooth = !smooth }));
    }

    [Fact]
    public void Slice_is_null_for_whole_clips_and_set_after_a_cut()
    {
        var original = NewClip(false, false, Curves().First());
        Assert.Null(original.SpeedRampSlice);
        var (l, r) = TimelineOps.Split(original, original.Start + S(4), Guid.NewGuid(), null)!.Value;
        Assert.NotNull(l.SpeedRampSlice);
        Assert.NotNull(r.SpeedRampSlice);
        Assert.Equal(S(4), r.SpeedRampSlice!.Offset);
        Assert.Equal(original.SourceIn, l.SourceIn);
    }

    [Fact]
    public void Local_curve_of_a_piece_covers_its_own_window()
    {
        var original = NewClip(false, false, [new SpeedPoint(0, 1), new SpeedPoint(0.5, 3), new SpeedPoint(1, 1)]);
        var (_, right) = TimelineOps.Split(original, original.Start + S(2), Guid.NewGuid(), null)!.Value;
        var local = right.LocalSpeedRamp();
        Assert.Equal(0, local[0].Position);
        Assert.Equal(1, local[^1].Position);
        Assert.Equal(1.8, local[0].Speed, 9);
        Assert.Contains(local, p => Math.Abs(p.Position - 0.375) < 1e-9 && Math.Abs(p.Speed - 3) < 1e-9);
        Assert.Equal(original.SpeedRamp, original.LocalSpeedRamp());
    }

    [Fact]
    public void Trim_can_extend_a_piece_with_constant_speed_beyond_the_curve_ends()
    {
        var original = NewClip(false, false, [new SpeedPoint(0, 1), new SpeedPoint(1, 2)]);
        var extended = TimelineOps.TrimEndTo(original, original.End + S(2));
        Assert.Equal(S(12), extended.Duration);
        var inside = original.SourceTimeAt(original.Start + S(6));
        Assert.Equal(inside, extended.SourceTimeAt(original.Start + S(6)));
        Assert.True(extended.SourceTimeAt(extended.End) > original.SourceTimeAt(original.End));
        // Reaparar até o tamanho original volta à curva inteira.
        var back = TimelineOps.TrimEndTo(extended, original.End);
        Assert.Null(back.SpeedRampSlice);
        Assert.Equal(original.SourceIn, back.SourceIn);
    }

    [Fact]
    public void Moving_the_piece_does_not_change_its_source_times()
    {
        var original = NewClip(false, true, Curves().ElementAt(2));
        var (_, right) = TimelineOps.Split(original, original.Start + S(3.3), Guid.NewGuid(), null)!.Value;
        var moved = right with { Start = right.Start + S(20) };
        for (var i = 0; i <= 10; i++)
            Assert.Equal(right.SourceTimeAt(right.Start + S(i * 0.5)), moved.SourceTimeAt(moved.Start + S(i * 0.5)));
    }

    // ---------------------------------------------------------------- comandos

    private static (Project Project, MediaAsset Asset, Clip Clip) Setup(Clip clip)
    {
        var asset = new MediaAsset { Id = clip.MediaAssetId!.Value, Kind = MediaKind.Video, Name = "m", OriginalPath = @"C:\m\m", Duration = S(120), Width = 640, Height = 360 };
        var p = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now) with { Media = [asset] };
        var seq = p.MainSequence;
        return (p.WithSequence(seq with { Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { Clips = [clip] }) }), asset, clip);
    }

    private static List<Clip> Clips(Project p) => [.. p.MainSequence.Tracks[0].Clips.OrderBy(c => c.Start)];

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Split_command_then_join_command_restores_the_clip_and_undo_works(bool reverse)
    {
        var original = NewClip(reverse, true, Curves().ElementAt(2), start: 0);
        var (p0, _, _) = Setup(original);
        var seqId = p0.MainSequence.Id;
        var split = new SplitClipsCommand(seqId, S(4)).Apply(p0);
        var pieces = Clips(split);
        Assert.Equal(2, pieces.Count);
        Assert.All(pieces, c => Assert.Equal(4, c.SpeedRamp.Count));
        foreach (var piece in pieces) AssertSame(original, piece);

        var joined = new JoinClipsCommand(seqId, S(4)).Apply(split);
        var whole = Assert.Single(Clips(joined));
        Assert.Null(whole.SpeedRampSlice);
        Assert.Equal(original with { Id = whole.Id }, whole with { LinkId = original.LinkId });
        AssertSame(original, whole);

        var history = new EditHistory(p0);
        history.Execute(new SplitClipsCommand(seqId, S(4)));
        history.Undo();
        Assert.Equal(original, Assert.Single(Clips(history.Current)));
    }

    [Fact]
    public void Trim_command_keeps_the_curve_and_respects_the_media_length()
    {
        var original = NewClip(false, false, Curves().ElementAt(1), start: 0);
        var (p0, _, _) = Setup(original);
        var seqId = p0.MainSequence.Id;
        var trimmed = new TrimClipCommand(seqId, original.Id, ClipEdge.Start, S(3)).Apply(p0);
        var c = Assert.Single(Clips(trimmed));
        Assert.Equal(S(3), c.Start);
        AssertSame(original, c);
        // Estender o fim muito além da mídia é limitado pela duração do arquivo (120 s).
        var longer = new TrimClipCommand(seqId, original.Id, ClipEdge.End, S(10_000)).Apply(p0);
        var e = Assert.Single(Clips(longer));
        Assert.True(e.SourceOut <= S(120));
        Assert.True(e.Duration > original.Duration);
        AssertSame(original, e with { Duration = original.Duration }, 30);
        var shorter = new TrimClipCommand(seqId, original.Id, ClipEdge.End, S(6)).Apply(p0);
        var s = Assert.Single(Clips(shorter));
        Assert.Equal(S(6), s.Duration);
        AssertSame(original, s);
    }

    [Fact]
    public void Speed_command_on_a_piece_keeps_its_source_span()
    {
        var original = NewClip(false, true, Curves().ElementAt(2), start: 0);
        var (p0, _, _) = Setup(original);
        var seqId = p0.MainSequence.Id;
        var split = new SplitClipsCommand(seqId, S(4)).Apply(p0);
        var right = Clips(split)[1];
        var span = right.SourceOut - right.SourceIn;
        var faster = new SetClipSpeedCommand(seqId, right.Id, new Rational(2, 1)).Apply(split);
        var r2 = Clips(faster)[1];
        Assert.InRange(Math.Abs((r2.SourceOut - r2.SourceIn).Ticks - span.Ticks), 0, span.Ticks / 1000);
        Assert.Equal(right.SourceIn, r2.SourceIn);
        Assert.True(r2.Duration < right.Duration);
    }

    [Fact]
    public void Editing_the_curve_of_a_piece_keeps_its_source_range()
    {
        var original = NewClip(false, false, Curves().ElementAt(2), start: 0);
        var (p0, _, _) = Setup(original);
        var seqId = p0.MainSequence.Id;
        var split = new SplitClipsCommand(seqId, S(4)).Apply(p0);
        var right = Clips(split)[1];
        var edited = new SetSpeedRampCommand(seqId, right.Id, right.LocalSpeedRamp(), Smooth: true).Apply(split);
        var r2 = Clips(edited)[1];
        Assert.Equal(right.SourceIn, r2.SourceIn);
        Assert.InRange(Math.Abs(r2.SourceOut.Ticks - right.SourceOut.Ticks), 0, 2);
        Assert.True(r2.SpeedRampSmooth);
        // Sem curva: volta à velocidade constante.
        var cleared = new SetSpeedRampCommand(seqId, right.Id, []).Apply(split);
        Assert.Null(Clips(cleared)[1].SpeedRampSlice);
        Assert.Empty(Clips(cleared)[1].SpeedRamp);
    }
}
