// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Domain.Editing;

/// <summary>
/// Linha do tempo magnética: depois de qualquer edição, os clipes das trilhas de vídeo e de imagem se encaixam um no outro,
/// sem lacunas e sem sobreposições (a ordem é a do início de cada clipe). O primeiro clipe da trilha fica onde estava; os
/// clipes ligados a ele (mesmo <see cref="Clip.LinkId"/>, como o áudio do vídeo) acompanham o deslocamento quando isso não
/// os faz colidir com outro clipe da trilha deles.
/// </summary>
public static class MagneticOps
{
    /// <summary>Tipos de trilha que se encaixam. Texto, legenda e efeitos ficam livres, porque são presos ao tempo, não ao vizinho.</summary>
    public static bool IsMagnetic(Track track) => !track.IsLocked && track.Kind is TrackKind.Video or TrackKind.Image;

    public static Sequence Compact(Sequence sequence)
    {
        foreach (var trackId in sequence.Tracks.Where(IsMagnetic).Select(t => t.Id).ToList())
            sequence = CompactTrack(sequence, trackId);
        return sequence;
    }

    private static Sequence CompactTrack(Sequence sequence, Guid trackId)
    {
        var track = sequence.Tracks.Find(t => t.Id == trackId)!;
        var ordered = track.Clips.OrderBy(c => c.Start.Ticks).ThenBy(c => c.Id).ToList();
        if (ordered.Count < 2) return sequence;

        var cursor = ordered[0].Start;
        var moves = new List<(Clip Clip, MediaTime Delta)>();
        foreach (var clip in ordered)
        {
            var delta = cursor - clip.Start;
            if (delta.Ticks != 0) moves.Add((clip, delta));
            cursor += clip.Duration;
        }
        if (moves.Count == 0) return sequence;

        // Os clipes da própria trilha: novas posições em sequência.
        var newStarts = new Dictionary<Guid, MediaTime>();
        var position = ordered[0].Start;
        foreach (var clip in ordered) { newStarts[clip.Id] = position; position += clip.Duration; }
        var rebuilt = track with { Clips = [.. ordered.Select(c => c with { Start = newStarts[c.Id] })] };
        sequence = TimelineOps.ReplaceTrack(sequence, rebuilt);

        // Clipes ligados nas outras trilhas: acompanham o deslocamento se não colidirem.
        foreach (var (moved, delta) in moves)
        {
            if (moved.LinkId is not { } link) continue;
            for (var t = 0; t < sequence.Tracks.Count; t++)
            {
                var other = sequence.Tracks[t];
                if (other.Id == trackId || other.IsLocked) continue;
                var partner = other.Clips.Find(c => c.LinkId == link && c.Id != moved.Id);
                if (partner is null) continue;
                var shifted = partner with { Start = partner.Start + delta };
                if (shifted.Start < MediaTime.Zero) continue;
                if (other.Clips.Any(c => c.Id != partner.Id && c.Start < shifted.End && c.End > shifted.Start)) continue;
                sequence = TimelineOps.ReplaceTrack(sequence, TimelineOps.WithClips(other, other.Clips.Select(c => c.Id == partner.Id ? shifted : c)));
            }
        }
        return sequence;
    }
}

/// <summary>Executa o comando e, em seguida, encaixa os clipes (linha do tempo magnética); desfazer volta as duas coisas juntas.</summary>
public sealed class MagneticCommand(IEditCommand inner) : IEditCommand
{
    public string Description => inner.Description;

    public string? MergeKey => inner.MergeKey;

    public Project Apply(Project project)
    {
        var result = inner.Apply(project);
        var changed = false;
        var sequences = result.Sequences;
        for (var i = 0; i < sequences.Count; i++)
        {
            var compact = MagneticOps.Compact(sequences[i]);
            if (!ReferenceEquals(compact, sequences[i])) { sequences = sequences.SetItem(i, compact); changed = true; }
        }
        return changed ? result with { Sequences = sequences } : result;
    }
}

/// <summary>Comando sem efeito próprio: serve de base para o <see cref="MagneticCommand"/> quando só o encaixe importa.</summary>
public sealed class NoOpEditCommand(string description) : IEditCommand
{
    public string Description => description;

    public Project Apply(Project project) => project;
}
