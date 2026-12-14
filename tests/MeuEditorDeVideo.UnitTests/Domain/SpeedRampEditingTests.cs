// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using System.Globalization;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.Presentation.Media;

namespace MeuEditorDeVideo.UnitTests.Domain;

/// <summary>Lógica do editor da curva de velocidade: conversões, busca do ponto e edição dos pontos.</summary>
public sealed class SpeedRampEditingTests
{
    private const double W = 200;
    private const double H = 100;

    private static readonly ImmutableList<SpeedPoint> Curve = [new(0, 1), new(0.25, 2), new(0.5, 0.5), new(1, 1)];

    [Fact]
    public void One_x_is_in_the_middle_and_the_limits_are_the_edges()
    {
        Assert.Equal(0.5, SpeedRampEditing.SpeedToUnit(1), 9);
        Assert.Equal(0, SpeedRampEditing.SpeedToUnit(SpeedRamps.MinSpeed), 9);
        Assert.Equal(1, SpeedRampEditing.SpeedToUnit(SpeedRamps.MaxSpeed), 9);
        // 0,5× e 2× ficam à mesma distância de 1×.
        Assert.Equal(SpeedRampEditing.SpeedToUnit(2) - 0.5, 0.5 - SpeedRampEditing.SpeedToUnit(0.5), 9);
        Assert.Equal(0, SpeedRampEditing.SpeedToUnit(0.001), 9);
        Assert.Equal(1, SpeedRampEditing.SpeedToUnit(1000), 9);
    }

    [Theory]
    [InlineData(0, 0.1)]
    [InlineData(0.37, 0.8)]
    [InlineData(0.5, 1)]
    [InlineData(1, 10)]
    [InlineData(0.9, 3.3)]
    public void Pixel_conversion_round_trips(double position, double speed)
    {
        var px = SpeedRampEditing.ToPixel(new SpeedPoint(position, speed), W, H);
        var back = SpeedRampEditing.FromPixel(px.X, px.Y, W, H);
        Assert.Equal(position, back.Position, 9);
        Assert.Equal(speed, back.Speed, 6);
    }

    [Fact]
    public void Pixels_outside_the_area_are_clamped()
    {
        var p = SpeedRampEditing.FromPixel(-50, 500, W, H);
        Assert.Equal(0, p.Position);
        Assert.Equal(SpeedRamps.MinSpeed, p.Speed, 9);
        var q = SpeedRampEditing.FromPixel(900, -40, W, H);
        Assert.Equal(1, q.Position);
        Assert.Equal(SpeedRamps.MaxSpeed, q.Speed, 9);
        var degenerate = SpeedRampEditing.FromPixel(5, 5, 0, 0);
        Assert.Equal(0, degenerate.Position);
    }

    [Fact]
    public void Hit_test_finds_the_nearest_point_inside_the_radius()
    {
        var target = SpeedRampEditing.ToPixel(Curve[2], W, H);
        Assert.Equal(2, SpeedRampEditing.HitTest(Curve, target.X + 3, target.Y - 4, W, H, 8));
        Assert.Equal(-1, SpeedRampEditing.HitTest(Curve, target.X + 20, target.Y, W, H, 8));
        Assert.Equal(-1, SpeedRampEditing.HitTest([], 10, 10, W, H, 8));
        // Dois pontos dentro do raio: vence o mais perto.
        var close = ImmutableList.Create(new SpeedPoint(0.5, 1), new SpeedPoint(0.52, 1));
        var near = SpeedRampEditing.ToPixel(close[1], W, H);
        Assert.Equal(1, SpeedRampEditing.HitTest(close, near.X + 1, near.Y, W, H, 12));
    }

    [Fact]
    public void Move_locks_the_ends_in_x_and_limits_inner_points_between_neighbours()
    {
        var first = SpeedRampEditing.Move(Curve, 0, 0.4, 3);
        Assert.Equal(new SpeedPoint(0, 3), first[0]);
        var last = SpeedRampEditing.Move(Curve, 3, 0.2, 0.2);
        Assert.Equal(new SpeedPoint(1, 0.2), last[3]);
        var inner = SpeedRampEditing.Move(Curve, 1, 0.9, 5);
        Assert.Equal(0.5 - SpeedRampEditing.MinGap, inner[1].Position, 9);
        Assert.Equal(5, inner[1].Speed);
        Assert.Equal(SpeedRampEditing.MinGap, SpeedRampEditing.Move(Curve, 1, -1, 5)[1].Position, 9);
        Assert.Equal(SpeedRamps.MaxSpeed, SpeedRampEditing.Move(Curve, 2, 0.4, 99)[2].Speed);
        Assert.Equal(SpeedRamps.MinSpeed, SpeedRampEditing.Move(Curve, 2, 0.4, 0)[2].Speed);
        Assert.Equal(Curve.Count, SpeedRampEditing.Move(Curve, 2, 0.4, 2).Count);
        Assert.Equal(Curve, SpeedRampEditing.Move(Curve, 9, 0.4, 2));
    }

    [Fact]
    public void Insert_keeps_the_order_and_refuses_a_point_on_top_of_another()
    {
        var (list, index) = SpeedRampEditing.Insert(Curve, 0.4, 1.5);
        Assert.Equal(2, index);
        Assert.Equal(5, list.Count);
        Assert.True(list.Zip(list.Skip(1)).All(p => p.First.Position < p.Second.Position));
        var (same, none) = SpeedRampEditing.Insert(Curve, 0.5 + SpeedRampEditing.MinGap / 2, 1.5);
        Assert.Equal(-1, none);
        Assert.Equal(Curve, same);
    }

    [Fact]
    public void Remove_keeps_at_least_two_points_and_never_removes_the_ends()
    {
        Assert.Equal(3, SpeedRampEditing.Remove(Curve, 1).Count);
        Assert.Equal(Curve, SpeedRampEditing.Remove(Curve, 0));
        Assert.Equal(Curve, SpeedRampEditing.Remove(Curve, 3));
        ImmutableList<SpeedPoint> two = [new(0, 1), new(1, 2)];
        Assert.Equal(two, SpeedRampEditing.Remove(two, 1));
        var one = SpeedRampEditing.Remove(SpeedRampEditing.Remove(Curve, 1), 1);
        Assert.Equal(2, one.Count);
    }

    [Fact]
    public void Nudge_moves_position_and_scales_the_speed()
    {
        var moved = SpeedRampEditing.Nudge(Curve, 1, 0.01, 1.25);
        Assert.Equal(0.26, moved[1].Position, 9);
        Assert.Equal(2.5, moved[1].Speed, 9);
        Assert.Equal(Curve[0].Position, SpeedRampEditing.Nudge(Curve, 0, 0.1, 1)[0].Position);
    }

    [Fact]
    public void Readout_uses_the_given_culture()
    {
        var text = SpeedRampEditing.Describe(Curve, 1, CultureInfo.GetCultureInfo("pt-BR"));
        Assert.Contains("2", text);
        Assert.Contains("25", text);
        Assert.Contains("2 de 4", text);
        Assert.Equal("", SpeedRampEditing.Describe(Curve, 7, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void Edited_points_drive_the_command_and_a_drag_is_one_history_step()
    {
        var asset = new MediaAsset { Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "m", OriginalPath = @"C:\m\m", Duration = MediaTime.FromSeconds(60), Width = 640, Height = 360 };
        var clip = new Clip { Id = Guid.NewGuid(), MediaAssetId = asset.Id, Start = MediaTime.Zero, Duration = MediaTime.FromSeconds(10), SourceIn = MediaTime.FromSeconds(2) };
        var p = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now) with { Media = [asset] };
        var seq = p.MainSequence;
        p = p.WithSequence(seq with { Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { Clips = [clip] }) });
        var history = new EditHistory(p);
        var points = SpeedRampEditing.Insert([new SpeedPoint(0, 1), new SpeedPoint(1, 1)], 0.5, 1).Points;
        for (var i = 1; i <= 5; i++)
        {
            points = SpeedRampEditing.Move(points, 1, 0.5, 1 + i * 0.3);
            history.Execute(new SetSpeedRampCommand(seq.Id, clip.Id, points));
        }
        var edited = history.Current.MainSequence.Tracks[0].Clips[0];
        Assert.Equal(3, edited.SpeedRamp.Count);
        Assert.Equal(2.5, edited.SpeedRamp[1].Speed, 9);
        history.Undo();
        Assert.Empty(history.Current.MainSequence.Tracks[0].Clips[0].SpeedRamp);
        Assert.False(history.CanUndo);
    }
}
