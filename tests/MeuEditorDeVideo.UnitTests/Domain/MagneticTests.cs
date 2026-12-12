// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Editing;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.UnitTests.Domain;

/// <summary>Linha do tempo magnética: os clipes de vídeo e de imagem se encaixam, sem lacunas nem sobreposições.</summary>
public sealed class MagneticTests
{
    private static MediaTime S(long seconds) => MediaTime.FromSeconds(seconds);

    private static Clip C(long start, long duration, Guid? link = null) => new() { Id = Guid.NewGuid(), Start = S(start), Duration = S(duration), LinkId = link };

    private static Project With(int trackIndex, params Clip[] clips)
    {
        var project = Project.CreateNew("P", new ProjectSettings(), StorageMode.Linked, DateTimeOffset.Now);
        var seq = project.MainSequence;
        return project.WithSequence(seq with { Tracks = seq.Tracks.SetItem(trackIndex, seq.Tracks[trackIndex] with { Clips = [.. clips] }) });
    }

    private static Project Place(Project project, int trackIndex, params Clip[] clips)
    {
        var seq = project.MainSequence;
        return project.WithSequence(seq with { Tracks = seq.Tracks.SetItem(trackIndex, seq.Tracks[trackIndex] with { Clips = [.. clips] }) });
    }

    [Fact]
    public void Lacunas_da_trilha_de_video_sao_fechadas_e_o_primeiro_clipe_fica_onde_estava()
    {
        var a = C(2, 3);
        var b = C(10, 4);
        var c = C(20, 1);
        var result = new MagneticCommand(new NoOpEditCommand("x")).Apply(With(0, a, b, c));
        var clips = result.MainSequence.Tracks[0].Clips.OrderBy(k => k.Start).ToList();
        Assert.Equal([S(2), S(5), S(9)], clips.Select(k => k.Start));
    }

    [Fact]
    public void Sobreposicao_e_desfeita_pela_ordem_de_inicio()
    {
        var a = C(0, 5);
        var b = C(3, 4); // começa dentro de a
        var result = new MagneticCommand(new NoOpEditCommand("x")).Apply(With(0, a, b));
        var clips = result.MainSequence.Tracks[0].Clips.OrderBy(k => k.Start).ToList();
        Assert.Equal(a.Id, clips[0].Id);
        Assert.Equal(S(5), clips[1].Start);
    }

    [Fact]
    public void Trilhas_de_audio_e_de_texto_nao_se_encaixam()
    {
        var audio = With(2, C(1, 2), C(10, 2));
        var result = new MagneticCommand(new NoOpEditCommand("x")).Apply(audio);
        Assert.Equal([S(1), S(10)], result.MainSequence.Tracks[2].Clips.Select(k => k.Start));
    }

    [Fact]
    public void Trilha_bloqueada_nao_e_alterada()
    {
        var project = With(0, C(0, 2), C(10, 2));
        var seq = project.MainSequence;
        project = project.WithSequence(seq with { Tracks = seq.Tracks.SetItem(0, seq.Tracks[0] with { IsLocked = true }) });
        var result = new MagneticCommand(new NoOpEditCommand("x")).Apply(project);
        Assert.Equal([S(0), S(10)], result.MainSequence.Tracks[0].Clips.Select(k => k.Start));
    }

    [Fact]
    public void Clipe_ligado_acompanha_o_deslocamento_quando_nao_colide()
    {
        var link = Guid.NewGuid();
        var v1 = C(0, 2);
        var v2 = C(10, 4, link);
        var audio = C(10, 4, link);
        var project = Place(With(0, v1, v2), 2, audio);
        var result = new MagneticCommand(new NoOpEditCommand("x")).Apply(project);
        Assert.Equal(S(2), result.MainSequence.Tracks[0].Clips.Single(k => k.Id == v2.Id).Start);
        Assert.Equal(S(2), result.MainSequence.Tracks[2].Clips.Single(k => k.Id == audio.Id).Start);
    }

    [Fact]
    public void Clipe_ligado_que_colidiria_fica_no_lugar()
    {
        var link = Guid.NewGuid();
        var v1 = C(0, 2);
        var v2 = C(10, 4, link);
        var audio = C(10, 4, link);
        var outro = C(0, 5); // ocupa o destino do áudio
        var project = Place(With(0, v1, v2), 2, outro, audio);
        var result = new MagneticCommand(new NoOpEditCommand("x")).Apply(project);
        Assert.Equal(S(10), result.MainSequence.Tracks[2].Clips.Single(k => k.Id == audio.Id).Start);
    }

    [Fact]
    public void Ja_encaixado_devolve_o_mesmo_projeto_e_a_descricao_e_a_do_comando_interno()
    {
        var project = With(0, C(0, 2), C(2, 2));
        var command = new MagneticCommand(new NoOpEditCommand("Cortar"));
        Assert.Equal("Cortar", command.Description);
        Assert.Same(project, command.Apply(project));
    }
}
