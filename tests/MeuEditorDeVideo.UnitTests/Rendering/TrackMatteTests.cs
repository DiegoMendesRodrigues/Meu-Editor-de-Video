// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.ProjectEngine.Format;
using MeuEditorDeVideo.RenderingEngine;
using MeuEditorDeVideo.TimelineEngine;

namespace MeuEditorDeVideo.UnitTests.Rendering;

/// <summary>Track Matte: outra trilha serve de fonte fosca (máscara) de um clipe, por alfa ou por luminância, com inversão.</summary>
public sealed class TrackMatteTests
{
    private static MediaTime S(double seconds) => MediaTime.FromSecondsApprox(seconds);

    private static MediaAsset Asset() => new()
    {
        Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "m", OriginalPath = @"C:\m\" + Guid.NewGuid(), Duration = S(10), Width = 1920, Height = 1080,
    };

    private static Clip NewClip(MediaAsset asset, Transform? transform = null, TrackMatte? matte = null) => new()
    {
        Id = Guid.NewGuid(), MediaAssetId = asset.Id, Start = S(0), Duration = S(10), Transform = transform ?? Transform.Identity, Matte = matte,
    };

    /// <summary>Fonte com uma cor por mídia (pela ordem de cadastro): vermelho, verde, azul.</summary>
    private sealed class ColorVideo(Project project) : IVideoFrameSource
    {
        private static readonly (byte R, byte G, byte B)[] Colors = [(255, 0, 0), (0, 255, 0), (0, 0, 255)];

        public BgraImage? GetFrame(MediaAsset asset, string path, MediaTime sourceTime, int maxWidth, int maxHeight)
        {
            var (r, g, b) = Colors[project.Media.FindIndex(m => m.Id == asset.Id) % Colors.Length];
            var px = new byte[maxWidth * maxHeight * 4];
            for (var i = 0; i < px.Length; i += 4) { px[i] = b; px[i + 1] = g; px[i + 2] = r; px[i + 3] = 255; }
            return new BgraImage(maxWidth, maxHeight, px);
        }

        public void Trim(IReadOnlySet<Guid> inUse) { }
        public void Dispose() { }
    }

    /// <summary>Vídeo 1 (em cima): clipe vermelho com Track Matte; Vídeo 2: fonte fosca (clipe verde ou azul) reduzida à metade, no centro.</summary>
    private static Project Setup(TrackMatteMode mode, bool invert, bool greenSource, bool withSourceClip = true)
    {
        var red = Asset();
        var green = Asset();
        var blue = Asset();
        var project = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now) with { Media = [red, green, blue] };
        var seq = project.MainSequence;
        var sourceTrack = seq.Tracks[1];
        var small = Transform.Identity with { ScaleX = 0.5, ScaleY = 0.5 };
        var target = NewClip(red, matte: new TrackMatte { SourceTrackId = sourceTrack.Id, Mode = mode, Invert = invert });
        var sourceClips = withSourceClip ? new[] { NewClip(greenSource ? green : blue, small) } : [];
        seq = seq with
        {
            Tracks = seq.Tracks
                .SetItem(0, seq.Tracks[0] with { Clips = [target] })
                .SetItem(1, sourceTrack with { Clips = [.. sourceClips] }),
        };
        return project.WithSequence(seq);
    }

    private static BgraImage Render(Project p) =>
        new FrameRenderer(new CpuCompositor()).Render(new ColorVideo(p), p, p.MainSequence, p.Media.ToDictionary(m => m.Id, m => "x"), S(1), 160, 90);

    private static (int R, int G, int B) Pixel(BgraImage img, int x, int y)
    {
        var i = (y * img.Width + x) * 4;
        return (img.Pixels[i + 2], img.Pixels[i + 1], img.Pixels[i]);
    }

    [Fact]
    public void Alpha_matte_mostra_o_clipe_so_onde_a_fonte_cobre_e_a_fonte_nao_aparece_sozinha()
    {
        var image = Render(Setup(TrackMatteMode.Alpha, invert: false, greenSource: false));
        Assert.Equal((255, 0, 0), Pixel(image, 80, 45)); // dentro da fonte: vermelho do clipe, não o azul da fonte
        Assert.Equal((0, 0, 0), Pixel(image, 4, 4));     // fora: some
    }

    [Fact]
    public void Inverter_mostra_o_clipe_onde_a_fonte_nao_cobre()
    {
        var image = Render(Setup(TrackMatteMode.Alpha, invert: true, greenSource: false));
        Assert.Equal((0, 0, 0), Pixel(image, 80, 45));
        Assert.Equal((255, 0, 0), Pixel(image, 4, 4));
    }

    [Fact]
    public void Luma_matte_usa_a_luminancia_da_fonte_verde_clara_deixa_passar_mais_que_azul_escuro()
    {
        var green = Pixel(Render(Setup(TrackMatteMode.Luma, invert: false, greenSource: true)), 80, 45);
        var blue = Pixel(Render(Setup(TrackMatteMode.Luma, invert: false, greenSource: false)), 80, 45);
        Assert.InRange(green.R, 170, 195); // luminância do verde ≈ 0,7152
        Assert.InRange(blue.R, 10, 30);    // luminância do azul ≈ 0,0722
    }

    [Fact]
    public void Sem_clipe_na_fonte_a_mascara_e_vazia_e_com_inversao_tudo_aparece()
    {
        Assert.Equal((0, 0, 0), Pixel(Render(Setup(TrackMatteMode.Alpha, invert: false, greenSource: true, withSourceClip: false)), 80, 45));
        Assert.Equal((255, 0, 0), Pixel(Render(Setup(TrackMatteMode.Alpha, invert: true, greenSource: true, withSourceClip: false)), 80, 45));
    }

    [Fact]
    public void Avaliador_esconde_a_trilha_fonte_e_anexa_a_fonte_ao_clipe()
    {
        var p = Setup(TrackMatteMode.Alpha, invert: false, greenSource: true);
        var graph = TimelineEvaluator.Evaluate(p, p.MainSequence, S(1));
        var layer = Assert.Single(graph.Layers);
        Assert.NotNull(layer.Matte?.Source);
        Assert.Equal(TrackMatteMode.Alpha, layer.Matte!.Mode);
    }

    [Fact]
    public void Fonte_que_e_a_propria_trilha_ou_nao_existe_e_ignorada()
    {
        var p = Setup(TrackMatteMode.Alpha, invert: false, greenSource: true);
        var seq = p.MainSequence;
        var clip = seq.Tracks[0].Clips[0] with { Matte = new TrackMatte { SourceTrackId = Guid.NewGuid() } };
        p = p.WithSequence(seq with { Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { Clips = [clip] }) });
        Assert.Equal((255, 0, 0), Pixel(Render(p), 4, 4)); // sem trilha-fonte: o clipe aparece normalmente
    }

    [Fact]
    public void Matte_do_clipe_sobrevive_a_salvar_e_abrir_o_projeto()
    {
        var p = Setup(TrackMatteMode.Luma, invert: true, greenSource: true);
        var json = new DomainJson();
        var back = json.Deserialize<Project>(json.Serialize(p))!;
        var matte = back.MainSequence.Tracks[0].Clips[0].Matte;
        Assert.NotNull(matte);
        Assert.Equal(TrackMatteMode.Luma, matte!.Mode);
        Assert.True(matte.Invert);
        Assert.Equal(p.MainSequence.Tracks[1].Id, matte.SourceTrackId);
    }

    [Fact]
    public void Matematica_da_mascara_multiplica_o_alfa_pelo_alfa_ou_pela_luminancia()
    {
        var target = new BgraImage(1, 1, [10, 20, 30, 200]);
        var white = new BgraImage(1, 1, [255, 255, 255, 128]);
        Assert.Equal(100, TrackMatteMath.Apply(target, white, TrackMatteMode.Alpha, false).Pixels[3]);
        Assert.Equal(100, TrackMatteMath.Apply(target, white, TrackMatteMode.Luma, false).Pixels[3]); // branco: luminância 1 × alfa 0,5
        Assert.Equal(100, TrackMatteMath.Apply(target, white, TrackMatteMode.Alpha, true).Pixels[3]);
        Assert.Equal(0, TrackMatteMath.Apply(target, null, TrackMatteMode.Alpha, false).Pixels[3]);
        Assert.Equal(target.Pixels.Take(3), TrackMatteMath.Apply(target, white, TrackMatteMode.Alpha, false).Pixels.Take(3));
    }
}
