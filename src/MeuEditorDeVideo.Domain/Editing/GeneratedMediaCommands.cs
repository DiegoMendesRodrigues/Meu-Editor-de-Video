// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using static MeuEditorDeVideo.Domain.Editing.TimelineOps;

namespace MeuEditorDeVideo.Domain.Editing;

/// <summary>
/// Insere na linha do tempo uma mídia gerada pela IA na nuvem (já importada na biblioteca, com <see cref="MediaAsset.Origin"/>).
/// Respeita trilhas bloqueadas e o cursor: sem trilha informada, usa a primeira trilha compatível, desbloqueada e livre no
/// intervalo, ou cria uma trilha nova ("IA (nuvem)"). Trilha informada e bloqueada, ou incompatível, rejeita a edição. Uma
/// única ação de desfazer.
/// </summary>
public sealed record PlaceGeneratedMediaCommand(
    Guid SequenceId, Guid AssetId, MediaTime At, MediaTime ImageDuration, Guid? VideoTrackId = null, Guid? AudioTrackId = null,
    string TrackName = "IA (nuvem)") : IEditCommand
{
    public string Description => "Inserir mídia gerada pela IA";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var asset = project.FindMedia(AssetId) ?? throw new EditRejectedException("Mídia não encontrada.");
        if (asset.Origin is null) throw new EditRejectedException("Esta mídia não foi gerada pela IA na nuvem.");

        var fr = project.Settings.FrameRate;
        var start = fr.SnapToFrame(MediaTime.Max(At, MediaTime.Zero));
        var source = asset.Kind == MediaKind.Image ? ImageDuration : asset.Duration;
        var end = start + Frames.Duration(fr, source);

        Guid? video = null;
        Guid? audio = null;
        if (asset.HasVideo) (seq, video) = Choose(seq, VideoTrackId, TrackKind.Video, start, end, TrackName + " (vídeo)");
        if (asset.HasAudio) (seq, audio) = Choose(seq, AudioTrackId, TrackKind.Audio, start, end, TrackName + " (áudio)");
        if (video is null && audio is null) throw new EditRejectedException($"Não há trilha compatível para \"{asset.Name}\".");

        return new AddMediaToTimelineCommand(SequenceId, AssetId, video, audio, start, ImageDuration) { Description = Description }
            .Apply(project.WithSequence(seq));
    }

    private static (Sequence, Guid?) Choose(Sequence seq, Guid? requested, TrackKind kind, MediaTime start, MediaTime end, string newName)
    {
        if (requested is { } id)
        {
            var track = RequireTrack(seq, id); // trilha escolhida: bloqueada ou incompatível rejeita (a regra é do comando de inserção)
            return (seq, track.Id);
        }
        var free = seq.Tracks.FirstOrDefault(t => t.Kind == kind && !t.IsLocked && !t.Clips.Any(c => c.Start < end && c.End > start));
        if (free is not null) return (seq, free.Id);
        var created = new Track { Id = Guid.NewGuid(), Kind = kind, Name = newName };
        return (seq with { Tracks = seq.Tracks.Insert(kind == TrackKind.Audio ? seq.Tracks.Count : 0, created) }, created.Id);
    }
}
