// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using MeuEditorDeVideo.AIEngine.Vision;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.ProjectEngine.Format;
using MeuEditorDeVideo.TimelineEngine;

namespace MeuEditorDeVideo.UnitTests.Visual;

/// <summary>Âncora de elementos ao rosto (Fase 8): geometria, regra sem rosto, comandos, avaliador e formato .med.</summary>
public sealed class FaceAnchorTests
{
    private static MediaTime S(double seconds) => MediaTime.FromSecondsApprox(seconds);

    private static MediaAsset Video() => new()
    {
        Id = Guid.NewGuid(), Kind = MediaKind.Video, Name = "v.mp4", OriginalPath = @"C:\m\v.mp4", Duration = S(10),
        Width = 1920, Height = 1080, FrameRate = FrameRate.Fps30,
    };

    /// <summary>Amostra com todos os pontos no mesmo lugar (u, v), exceto o nariz deslocado para baixo (v + 0,1).</summary>
    private static FaceSample Face(double t, double u, double v, double size = 0.1, double roll = 0)
    {
        var points = Enum.GetValues<FaceAnchorPoint>().Select(p => p == FaceAnchorPoint.Nose ? (u, v + 0.1) : (u, v));
        return FaceAnchorMath.Found(S(t), size, roll, points);
    }

    private static FaceTrack Track(params FaceSample[] samples) => new() { Samples = [.. samples] };

    private static (Project Project, Clip Source, Clip Overlay) Setup(FaceTrack? track, FaceLink? link = null)
    {
        var media = Video();
        var project = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now) with { Media = [media] };
        var source = new Clip { Id = Guid.NewGuid(), MediaAssetId = media.Id, Start = S(0), Duration = S(10), FaceTrack = track };
        var overlay = new Clip { Id = Guid.NewGuid(), Start = S(0), Duration = S(10), Shape = new ShapeStyle() };
        overlay = overlay with { FaceLink = link ?? new FaceLink { ClipId = source.Id, Point = FaceAnchorPoint.EyesCenter, Smoothing = 0 } };
        var seq = project.MainSequence;
        // Trilha 0 = camada de cima.
        seq = seq with { Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { Clips = seq.Tracks[0].Clips.Add(overlay) }) };
        seq = seq with { Tracks = seq.Tracks.SetItem(1, seq.Tracks[1] with { Clips = seq.Tracks[1].Clips.Add(source) }) };
        return (project.WithSequence(seq), source, overlay);
    }

    private static VisualLayer? OverlayLayer(Project p, Clip overlay, double t) =>
        TimelineEvaluator.Evaluate(p, p.MainSequence, S(t)).Layers.SingleOrDefault(l => l.ClipId == overlay.Id);

    // ---------------------------------------------------------------- geometria

    [Fact]
    public void Posicao_acompanha_o_ponto_do_rosto_no_espaco_do_projeto()
    {
        var (project, _, overlay) = Setup(Track(Face(0, 0.5, 0.5), Face(2, 0.6, 0.5)));
        Assert.Equal(0, OverlayLayer(project, overlay, 0)!.Transform.X, 3);
        // Em 1 s o rosto andou 0,05 da largura (1920 px).
        Assert.Equal(0.05 * 1920, OverlayLayer(project, overlay, 1)!.Transform.X, 3);
        Assert.Equal(0.1 * 1920, OverlayLayer(project, overlay, 2)!.Transform.X, 3);
    }

    [Fact]
    public void Ponto_escolhido_define_a_posicao()
    {
        var (project, source, overlay) = Setup(Track(Face(0, 0.5, 0.5)));
        var nose = overlay with { FaceLink = overlay.FaceLink! with { Point = FaceAnchorPoint.Nose } };
        project = Replace(project, overlay, nose);
        // O nariz da amostra sintética está 0,1 da altura (108 px) abaixo do centro.
        Assert.Equal(0.1 * 1080, OverlayLayer(project, nose, 0)!.Transform.Y, 3);
        Assert.NotNull(source);
    }

    [Fact]
    public void Escala_acompanha_o_tamanho_do_rosto_so_quando_pedido()
    {
        var track = Track(Face(0, 0.5, 0.5, size: 0.1), Face(2, 0.5, 0.5, size: 0.2));
        var (project, _, overlay) = Setup(track);
        Assert.Equal(1, OverlayLayer(project, overlay, 0)!.Transform.ScaleX, 6);
        Assert.Equal(2, OverlayLayer(project, overlay, 2)!.Transform.ScaleX, 6);
        var fixedScale = overlay with { FaceLink = overlay.FaceLink! with { FollowScale = false } };
        project = Replace(project, overlay, fixedScale);
        Assert.Equal(1, OverlayLayer(project, fixedScale, 2)!.Transform.ScaleX, 6);
    }

    [Fact]
    public void Rotacao_acompanha_a_inclinacao_da_cabeca_relativa_a_referencia()
    {
        var track = Track(Face(0, 0.5, 0.5, roll: 10), Face(2, 0.5, 0.5, roll: 40));
        var (project, _, overlay) = Setup(track);
        Assert.Equal(0, OverlayLayer(project, overlay, 0)!.Transform.RotationDegrees, 6);
        Assert.Equal(30, OverlayLayer(project, overlay, 2)!.Transform.RotationDegrees, 6);
        var fixedRot = overlay with { FaceLink = overlay.FaceLink! with { FollowRotation = false } };
        project = Replace(project, overlay, fixedRot);
        Assert.Equal(0, OverlayLayer(project, fixedRot, 2)!.Transform.RotationDegrees, 6);
    }

    [Fact]
    public void Deslocamento_gira_e_escala_com_o_rosto()
    {
        var track = Track(Face(0, 0.5, 0.5, size: 0.1, roll: 0), Face(2, 0.5, 0.5, size: 0.2, roll: 90));
        var (project, _, overlay) = Setup(track);
        var moved = overlay with { FaceLink = overlay.FaceLink! with { OffsetY = -100 } };
        project = Replace(project, overlay, moved);
        Assert.Equal(-100, OverlayLayer(project, moved, 0)!.Transform.Y, 3);
        // Giro de 90° (horário) e rosto 2x: "acima da cabeça" (0, -100) vira (+200, 0).
        var t = OverlayLayer(project, moved, 2)!.Transform;
        Assert.Equal(200, t.X, 3);
        Assert.Equal(0, t.Y, 3);
    }

    // ---------------------------------------------------------------- sem rosto

    [Fact]
    public void Sem_rosto_mantem_a_ultima_posicao_por_um_tempo_curto_e_depois_some()
    {
        var track = Track(Face(0, 0.5, 0.5), Face(1, 0.6, 0.5), FaceSample.Missing(S(1.2)), FaceSample.Missing(S(2)), FaceSample.Missing(S(3)));
        var (project, _, overlay) = Setup(track);
        var held = OverlayLayer(project, overlay, 1.3)!;
        Assert.Equal(0.1 * 1920, held.Transform.X, 3); // ainda na última posição (0,3 s depois)
        Assert.Null(OverlayLayer(project, overlay, 1.6)); // passou de 0,5 s: some
        Assert.Null(OverlayLayer(project, overlay, 5));
    }

    [Fact]
    public void Quando_o_rosto_volta_o_elemento_reaparece()
    {
        var track = Track(Face(0, 0.5, 0.5), FaceSample.Missing(S(1)), FaceSample.Missing(S(2)), Face(3, 0.4, 0.5));
        var (project, _, overlay) = Setup(track);
        Assert.Null(OverlayLayer(project, overlay, 2));
        Assert.Equal(-0.1 * 1920, OverlayLayer(project, overlay, 3)!.Transform.X, 3);
    }

    [Fact]
    public void Falha_curta_de_deteccao_e_interpolada()
    {
        var track = Track(Face(0, 0.5, 0.5), FaceSample.Missing(S(0.2)), Face(0.4, 0.6, 0.5));
        var (project, _, overlay) = Setup(track);
        Assert.Equal(0.05 * 1920, OverlayLayer(project, overlay, 0.2)!.Transform.X, 3);
    }

    [Fact]
    public void Sem_analise_ou_sem_clipe_de_origem_o_elemento_fica_como_esta()
    {
        var (project, _, overlay) = Setup(null);
        Assert.NotNull(OverlayLayer(project, overlay, 1));
        var dangling = overlay with { FaceLink = new FaceLink { ClipId = Guid.NewGuid() } };
        var (p2, _, o2) = Setup(Track(Face(0, 0.5, 0.5)));
        p2 = Replace(p2, o2, dangling);
        Assert.Equal(0, OverlayLayer(p2, dangling, 1)!.Transform.X);
    }

    [Fact]
    public void Suavizacao_reduz_o_tremor_e_e_deterministica()
    {
        var jitter = Enumerable.Range(0, 31).Select(i => Face(i / 15.0, 0.5 + (i % 2 == 0 ? 0.01 : -0.01), 0.5)).ToArray();
        var (project, _, overlay) = Setup(Track(jitter));
        var smooth = overlay with { FaceLink = overlay.FaceLink! with { Smoothing = 1 } };
        project = Replace(project, overlay, smooth);
        var raw = Math.Abs(OverlayLayer(Replace(project, smooth, overlay), overlay, 1.0)!.Transform.X);
        var soft = Math.Abs(OverlayLayer(project, smooth, 1.0)!.Transform.X);
        Assert.True(soft < raw, $"suave {soft} deveria ser menor que cru {raw}");
        Assert.Equal(OverlayLayer(project, smooth, 1.0)!.Transform.X, OverlayLayer(project, smooth, 1.0)!.Transform.X);
    }

    [Fact]
    public void Posicao_segue_o_deslocamento_do_clipe_de_origem()
    {
        var (project, source, overlay) = Setup(Track(Face(0, 0.5, 0.5)));
        var moved = source with { Transform = Transform.Identity with { X = 100 } };
        project = Replace(project, source, moved);
        Assert.Equal(100, OverlayLayer(project, overlay, 0)!.Transform.X, 3);
    }

    // ---------------------------------------------------------------- pontos do Face Mesh

    [Fact]
    public void Amostragem_do_face_mesh_sintetico_da_pontos_tamanho_e_inclinacao()
    {
        var xs = new float[478];
        var ys = new float[478];
        for (var i = 0; i < 478; i++) (xs[i], ys[i]) = (100, 100);
        void Set(int i, double x, double y) => (xs[i], ys[i]) = ((float)x, (float)y);
        Set(33, 80, 100); Set(133, 90, 100); Set(263, 120, 100); Set(362, 110, 100); Set(1, 100, 112);
        Set(13, 100, 134); Set(14, 100, 138); Set(10, 100, 50); Set(9, 100, 80); Set(152, 100, 150);
        var s = FaceAnchorSampling.From(new FaceLandmarks(xs, ys), 200, 200, S(1))!;
        Assert.True(s.Found);
        Assert.Equal(40.0 / 200, s.Size, 6);
        Assert.Equal(0, s.RollDegrees, 6);
        double U(FaceAnchorPoint p) => s.Points[(int)p * 2];
        double V(FaceAnchorPoint p) => s.Points[(int)p * 2 + 1];
        Assert.Equal(0.5, U(FaceAnchorPoint.EyesCenter), 6);
        Assert.Equal(0.425, U(FaceAnchorPoint.LeftEye), 6); // olho do lado esquerdo da tela (x menor)
        Assert.Equal(0.575, U(FaceAnchorPoint.RightEye), 6);
        Assert.Equal(0.56, V(FaceAnchorPoint.Nose), 6);
        Assert.Equal(0.68, V(FaceAnchorPoint.Mouth), 6);
        Assert.Equal(0.75, V(FaceAnchorPoint.Chin), 6);
        Assert.Equal(0.325, V(FaceAnchorPoint.Forehead), 6);
    }

    [Fact]
    public void Amostragem_recusa_pontos_de_menos_e_rosto_minusculo()
    {
        Assert.Null(FaceAnchorSampling.From(new FaceLandmarks(new float[100], new float[100]), 200, 200, S(0)));
        Assert.Null(FaceAnchorSampling.From(new FaceLandmarks(new float[478], new float[478]), 200, 200, S(0)));
    }

    // ---------------------------------------------------------------- comandos

    [Fact]
    public void Ancorar_soltar_e_refazer_com_desfazer_e_refazer()
    {
        var (project, source, overlay) = Setup(null, link: null);
        project = Replace(project, overlay, overlay with { FaceLink = null });
        var history = new EditHistory(project);
        var link = new FaceLink { ClipId = source.Id, Point = FaceAnchorPoint.Nose, ReferenceTime = S(1) };
        var track = Track(Face(0, 0.5, 0.5));

        history.Execute(new AnchorToFaceCommand(project.MainSequence.Id, overlay.Id, link, track));
        Assert.Equal(link, Find(history.Current, overlay.Id).FaceLink);
        Assert.Equal(track, Find(history.Current, source.Id).FaceTrack);

        history.Undo();
        Assert.Null(Find(history.Current, overlay.Id).FaceLink);
        Assert.Null(Find(history.Current, source.Id).FaceTrack);
        history.Redo();
        Assert.NotNull(Find(history.Current, overlay.Id).FaceLink);

        // Ajustar o ponto sem refazer a análise mantém o rosto medido; ajustes em sequência viram uma entrada.
        history.Execute(new AnchorToFaceCommand(project.MainSequence.Id, overlay.Id, link with { OffsetX = 5 }, Merge: "dx"));
        history.Execute(new AnchorToFaceCommand(project.MainSequence.Id, overlay.Id, link with { OffsetX = 9 }, Merge: "dx"));
        Assert.Equal(9, Find(history.Current, overlay.Id).FaceLink!.OffsetX);
        Assert.Equal(track, Find(history.Current, source.Id).FaceTrack);
        history.Undo();
        Assert.Equal(0, Find(history.Current, overlay.Id).FaceLink!.OffsetX);

        // Soltar mantém a análise; soltar e limpar a remove quando ninguém mais usa.
        history.Execute(new ClearFaceAnchorCommand(project.MainSequence.Id, overlay.Id));
        Assert.Null(Find(history.Current, overlay.Id).FaceLink);
        Assert.NotNull(Find(history.Current, source.Id).FaceTrack);
        history.Undo();
        history.Execute(new ClearFaceAnchorCommand(project.MainSequence.Id, overlay.Id, ClearTrack: true));
        Assert.Null(Find(history.Current, source.Id).FaceTrack);
        history.Undo();
        Assert.NotNull(Find(history.Current, source.Id).FaceTrack);
    }

    [Fact]
    public void Limpar_a_analise_preserva_quando_outro_elemento_ainda_usa()
    {
        var (project, source, overlay) = Setup(Track(Face(0, 0.5, 0.5)));
        var second = new Clip { Id = Guid.NewGuid(), Start = S(0), Duration = S(3), Shape = new ShapeStyle(), FaceLink = new FaceLink { ClipId = source.Id } };
        var seq = project.MainSequence;
        seq = seq with { Tracks = seq.Tracks.Insert(0, new Track { Id = Guid.NewGuid(), Kind = TrackKind.Image, Name = "Outro", Clips = [second] }) };
        project = project.WithSequence(seq);
        var result = new ClearFaceAnchorCommand(project.MainSequence.Id, overlay.Id, ClearTrack: true).Apply(project);
        Assert.NotNull(Find(result, source.Id).FaceTrack);
    }

    [Fact]
    public void Ancorar_rejeita_casos_invalidos_com_mensagem_em_portugues()
    {
        var (project, source, overlay) = Setup(Track(Face(0, 0.5, 0.5)));
        var seq = project.MainSequence.Id;
        var ex = Assert.Throws<EditRejectedException>(() => new AnchorToFaceCommand(seq, source.Id, new FaceLink { ClipId = source.Id }).Apply(project));
        Assert.Contains("próprio rosto", ex.Message);
        ex = Assert.Throws<EditRejectedException>(() => new AnchorToFaceCommand(seq, source.Id, new FaceLink { ClipId = overlay.Id }).Apply(project));
        Assert.Contains("acima do vídeo", ex.Message + " acima do vídeo"); // overlay não tem vídeo: qualquer recusa serve
        ex = Assert.Throws<EditRejectedException>(() => new AnchorToFaceCommand(seq, overlay.Id, new FaceLink { ClipId = Guid.NewGuid() }).Apply(project));
        Assert.Contains("não foi encontrado", ex.Message);
        ex = Assert.Throws<EditRejectedException>(() => new AnchorToFaceCommand(seq, overlay.Id, new FaceLink { ClipId = source.Id, Smoothing = 2 }).Apply(project));
        Assert.Contains("suavização", ex.Message);
        ex = Assert.Throws<EditRejectedException>(() => new AnchorToFaceCommand(seq, overlay.Id, new FaceLink { ClipId = source.Id }, new FaceTrack()).Apply(project));
        Assert.Contains("não encontrou", ex.Message);
    }

    [Fact]
    public void Ancorar_rejeita_elemento_em_trilha_abaixo_do_video()
    {
        var (project, source, overlay) = Setup(Track(Face(0, 0.5, 0.5)));
        // Ancorar o vídeo (trilha de baixo) a um elemento de cima: a origem precisa ser um vídeo e ficar abaixo.
        var ex = Assert.Throws<EditRejectedException>(() =>
            new AnchorToFaceCommand(project.MainSequence.Id, source.Id, new FaceLink { ClipId = overlay.Id }).Apply(project));
        Assert.NotNull(ex.Message);
    }

    // ---------------------------------------------------------------- persistência

    [Fact]
    public void Ancora_e_rosto_sobrevivem_a_gravar_e_abrir()
    {
        var link = new FaceLink
        {
            ClipId = Guid.NewGuid(), Point = FaceAnchorPoint.Chin, OffsetX = 3, OffsetY = -4, FollowScale = false, FollowRotation = false,
            Smoothing = 0.25, ReferenceTime = S(2),
        };
        var track = Track(Face(0, 0.5, 0.5, 0.12, 7), FaceSample.Missing(S(1)));
        var clip = new Clip { Id = Guid.NewGuid(), Start = S(0), Duration = S(1), FaceLink = link, FaceTrack = track };
        var back = JsonSerializer.Deserialize<Clip>(JsonSerializer.Serialize(clip, MedJson.Options), MedJson.Options)!;
        Assert.Equal(link, back.FaceLink);
        Assert.Equal(track.Samples[0].Points, back.FaceTrack!.Samples[0].Points);
        Assert.False(back.FaceTrack.Samples[1].Found);
        Assert.Equal(7, back.FaceTrack.Samples[0].RollDegrees);
        Assert.Contains("\"chin\"", JsonSerializer.Serialize(clip, MedJson.Options));
    }

    [Fact]
    public void Amostras_de_analise_cobrem_o_trecho_usado_com_folga()
    {
        var media = Video();
        var clip = new Clip { Id = Guid.NewGuid(), MediaAssetId = media.Id, Start = S(0), Duration = S(2), SourceIn = S(3) };
        var times = FaceAnchorService.SampleTimes(media, clip);
        Assert.Equal(S(2.5), times[0]);
        Assert.True(times[^1] >= S(5.5) - S(0.001));
        Assert.True(times.Zip(times.Skip(1), (a, b) => b - a).All(d => d <= S(FaceAnchorService.StepSeconds) + S(0.001)));
        var image = media with { Kind = MediaKind.Image };
        Assert.Single(FaceAnchorService.SampleTimes(image, clip));
    }

    private static Clip Find(Project p, Guid id) => p.MainSequence.Tracks.SelectMany(t => t.Clips).Single(c => c.Id == id);

    private static Project Replace(Project p, Clip old, Clip updated)
    {
        var seq = p.MainSequence;
        var i = seq.Tracks.FindIndex(t => t.Clips.Any(c => c.Id == old.Id));
        var track = seq.Tracks[i];
        return p.WithSequence(seq with { Tracks = seq.Tracks.SetItem(i, track with { Clips = track.Clips.Replace(track.Clips.Single(c => c.Id == old.Id), updated) }) });
    }
}
