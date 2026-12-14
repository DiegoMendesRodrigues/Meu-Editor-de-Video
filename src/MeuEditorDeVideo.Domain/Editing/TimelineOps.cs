// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Effects;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Domain.Editing;

/// <summary>Posição de um clipe na sequência.</summary>
public readonly record struct ClipRef(int TrackIndex, Track Track, Clip Clip);

/// <summary>
/// Operações puras sobre sequências usadas pelos comandos da timeline.
/// Regras: clipes de uma trilha nunca se sobrepõem; tempos ficam alinhados à grade de quadros do projeto.
/// </summary>
public static class TimelineOps
{
    public static ClipRef? Find(Sequence sequence, Guid clipId)
    {
        for (var t = 0; t < sequence.Tracks.Count; t++)
        {
            var track = sequence.Tracks[t];
            var clip = track.Clips.Find(c => c.Id == clipId);
            if (clip is not null) return new ClipRef(t, track, clip);
        }
        return null;
    }

    public static ClipRef Require(Sequence sequence, Guid clipId) =>
        Find(sequence, clipId) ?? throw new EditRejectedException("Clipe não encontrado.");

    public static Sequence RequireSequence(Project project, Guid sequenceId) =>
        project.Sequences.Find(s => s.Id == sequenceId) ?? throw new EditRejectedException("Sequência não encontrada.");

    public static Track RequireTrack(Sequence sequence, Guid trackId) =>
        sequence.Tracks.Find(t => t.Id == trackId) ?? throw new EditRejectedException("Trilha não encontrada.");

    public static void EnsureUnlocked(Track track)
    {
        if (track.IsLocked) throw new EditRejectedException($"A trilha \"{track.Name}\" está bloqueada.");
    }

    public static Sequence ReplaceTrack(Sequence sequence, Track track)
    {
        var index = sequence.Tracks.FindIndex(t => t.Id == track.Id);
        return sequence with { Tracks = sequence.Tracks.SetItem(index, TransitionOps.Normalize(track)) };
    }

    public static Track WithClips(Track track, IEnumerable<Clip> clips) =>
        track with { Clips = [.. clips.OrderBy(c => c.Start.Ticks)] };

    /// <summary>
    /// Inclui na seleção os clipes ligados (mesmo LinkId) e do mesmo grupo (GroupId),
    /// para que operações preservem sincronização e agrupamento (RF052, RF064).
    /// </summary>
    public static IReadOnlySet<Guid> Expand(Sequence sequence, IEnumerable<Guid> clipIds, bool linked = true, bool groups = true)
    {
        var all = sequence.Tracks.SelectMany(t => t.Clips).ToList();
        var result = clipIds.ToHashSet();
        bool changed;
        do
        {
            changed = false;
            var selected = all.Where(c => result.Contains(c.Id)).ToList();
            var links = linked ? selected.Select(c => c.LinkId).OfType<Guid>().ToHashSet() : [];
            var groupIds = groups ? selected.Select(c => c.GroupId).OfType<Guid>().ToHashSet() : [];
            foreach (var c in all)
            {
                if (result.Contains(c.Id)) continue;
                if ((c.LinkId is { } l && links.Contains(l)) || (c.GroupId is { } g && groupIds.Contains(g)))
                {
                    result.Add(c.Id);
                    changed = true;
                }
            }
        } while (changed);
        return result;
    }

    /// <summary>
    /// Libera o intervalo [start, end) da trilha: remove, apara ou divide os clipes sobrepostos
    /// (modo "sobrescrever", padrão de editores profissionais).
    /// </summary>
    public static Track ClearRange(Track track, MediaTime start, MediaTime end, IReadOnlySet<Guid>? keep = null)
    {
        if (end <= start) return track;
        var result = new List<Clip>(track.Clips.Count + 1);
        foreach (var c in track.Clips)
        {
            if ((keep is not null && keep.Contains(c.Id)) || c.End <= start || c.Start >= end)
            {
                result.Add(c);
                continue;
            }

            if (c.Start < start) result.Add(TrimEndTo(c, start));
            if (c.End > end)
            {
                var right = TrimStartTo(c, end);
                result.Add(c.Start < start ? right with { Id = Guid.NewGuid(), LinkId = null } : right);
            }
        }
        return WithClips(track, result);
    }

    /// <summary>Encurta o clipe para terminar em <paramref name="end"/> (início e origem inalterados).</summary>
    /// <remarks>Ao contrário, o fim do clipe mostra o começo do trecho: encurtar o fim avança o ponto de origem.</remarks>
    public static Clip TrimEndTo(Clip c, MediaTime end)
    {
        // Com curva de velocidade, o clipe aparado fica com o pedaço certo da curva (mesmo mapa de tempo de antes).
        if (c.SpeedRamp.Count >= 2) return RampRetime(c, c.Start, end, out _);
        if (c.SpeedRamp.Count > 0) c = c with { SpeedRamp = [], SpeedRampSmooth = false };
        if (!c.Reverse) return c with { Duration = end - c.Start };
        var delta = c.End - end;
        var sourceDelta = c.Speed.SourceDurationOf(delta.Ticks >= 0 ? delta : -delta);
        return c with
        {
            Duration = end - c.Start,
            SourceIn = delta.Ticks >= 0 ? c.SourceIn + sourceDelta : MediaTime.Max(MediaTime.Zero, c.SourceIn - sourceDelta),
        };
    }

    /// <summary>
    /// Recorta um clipe com curva de velocidade para [<paramref name="newStart"/>, <paramref name="newEnd"/>) mantendo o mapa de
    /// tempo: o pedaço guarda onde está dentro da curva original (<see cref="SpeedRampSlice"/>) e a origem inicial é recalculada.
    /// <paramref name="inSource"/> é falso se o recorte pediria mídia antes do zero.
    /// </summary>
    public static Clip RampRetime(Clip c, MediaTime newStart, MediaTime newEnd, out bool inSource)
    {
        var b = c.SpeedRampSlice ?? new SpeedRampSlice(c.SourceIn, c.Speed.SourceDurationOf(c.Duration), c.Duration, MediaTime.Zero);
        var offset = b.Offset + (newStart - c.Start);
        var duration = newEnd - newStart;
        var raw = Clip.RampSourceIn(b, offset, duration, c.SpeedRamp, c.SpeedRampSmooth, c.Reverse);
        inSource = raw >= MediaTime.Zero;
        var whole = offset == MediaTime.Zero && duration == b.BaseDuration && c.Speed.SourceDurationOf(duration) == b.BaseSpan;
        return c with
        {
            Start = newStart,
            Duration = duration,
            SourceIn = MediaTime.Max(MediaTime.Zero, raw),
            SpeedRampSlice = whole ? null : b with { Offset = offset },
        };
    }

    /// <summary>Move o início do clipe para <paramref name="start"/> mantendo o fim; avança/recua o ponto de origem.</summary>
    public static Clip TrimStartTo(Clip c, MediaTime start)
    {
        var delta = start - c.Start;
        if (c.SpeedRamp.Count >= 2)
            return RampRetime(c, start, c.End, out _) with { Keyframes = ShiftKeyframes(c, delta), Effects = ShiftEffects(c, delta) };
        if (c.SpeedRamp.Count > 0) c = c with { SpeedRamp = [], SpeedRampSmooth = false };
        var sourceDelta = c.Speed.SourceDurationOf(delta.Ticks >= 0 ? delta : -delta);
        // Ao contrário, o início mostra o fim do trecho: o ponto de origem não muda, só o SourceOut (pela duração).
        if (c.Reverse)
            return c with { Start = start, Duration = c.End - start, Keyframes = ShiftKeyframes(c, delta), Effects = ShiftEffects(c, delta) };
        return c with
        {
            Start = start,
            Duration = c.End - start,
            SourceIn = delta.Ticks >= 0 ? c.SourceIn + sourceDelta : MediaTime.Max(MediaTime.Zero, c.SourceIn - sourceDelta),
            Keyframes = ShiftKeyframes(c, delta),
            Effects = ShiftEffects(c, delta),
        };
    }

    /// <summary>
    /// Mantém a animação presa ao conteúdo quando o início do clipe muda: os offsets recuam <paramref name="delta"/>;
    /// keyframes que ficariam antes do novo início são trocados por um keyframe no início com o valor daquele instante.
    /// </summary>
    private static System.Collections.Immutable.ImmutableDictionary<string, System.Collections.Immutable.ImmutableList<Keyframe>> ShiftKeyframes(Clip c, MediaTime delta)
    {
        if (c.Keyframes.IsEmpty || delta == MediaTime.Zero) return c.Keyframes;
        var result = c.Keyframes;
        foreach (var (property, keys) in c.Keyframes)
        {
            var shifted = keys.Select(k => k with { Offset = k.Offset - delta }).ToList();
            if (shifted.Exists(k => k.Offset < MediaTime.Zero))
            {
                var valueAtStart = ClipAnimation.Evaluate(keys, delta, ClipAnimation.BaseValue(c, property));
                var easing = keys.FindLast(k => k.Offset <= delta)?.Easing ?? Easing.EaseInOut;
                shifted = [new Keyframe(MediaTime.Zero, valueAtStart, easing), .. shifted.Where(k => k.Offset > MediaTime.Zero)];
            }
            result = result.SetItem(property, [.. shifted]);
        }
        return result;
    }

    /// <summary>A animação dos parâmetros dos efeitos acompanha o conteúdo, como a animação do clipe (<see cref="EffectAnimation.ShiftStart"/>).</summary>
    private static System.Collections.Immutable.ImmutableList<EffectInstance> ShiftEffects(Clip c, MediaTime delta) =>
        delta == MediaTime.Zero || !c.Effects.Exists(e => !e.Keyframes.IsEmpty)
            ? c.Effects
            : [.. c.Effects.Select(e => EffectAnimation.ShiftStart(e, delta))];

    /// <summary>Coloca o clipe na trilha sobrescrevendo o que estiver no intervalo.</summary>
    public static Track Place(Track track, Clip clip)
    {
        var cleared = ClearRange(track, clip.Start, clip.End);
        return WithClips(cleared, cleared.Clips.Add(clip));
    }

    /// <summary>Divide o clipe em <paramref name="at"/>; retorna (esquerda, direita) ou null se o ponto não estiver dentro.</summary>
    public static (Clip Left, Clip Right)? Split(Clip c, MediaTime at, Guid rightId, Guid? rightLinkId)
    {
        if (at <= c.Start || at >= c.End) return null;
        var left = TrimEndTo(c, at);
        var right = TrimStartTo(c, at) with { Id = rightId, LinkId = rightLinkId };
        return (left, right);
    }

    /// <summary>
    /// Trilha para "Adicionar à linha do tempo" de uma imagem ou de um áudio no cursor: imagem vai para uma trilha de
    /// Imagem livre no trecho, senão para uma trilha de vídeo vazia, senão para qualquer trilha visual livre; áudio vai
    /// para uma trilha de áudio livre no trecho (ocupada ou vazia). Nulo = nenhuma serve (criar uma trilha nova).
    /// </summary>
    public static Guid? PlacementTrack(Sequence sequence, MediaAsset asset, MediaTime at, MediaTime duration)
    {
        var end = at + duration;
        bool Free(Track t) => !t.IsLocked && !t.Clips.Any(c => c.Start < end && c.End > at);
        var tracks = sequence.Tracks;
        if (asset.Kind == MediaKind.Image)
            return (tracks.FirstOrDefault(t => t.Kind == TrackKind.Image && Free(t))
                    ?? tracks.FirstOrDefault(t => t.Kind == TrackKind.Video && !t.IsLocked && t.Clips.IsEmpty)
                    ?? tracks.FirstOrDefault(t => t.Kind is TrackKind.Video or TrackKind.Image && Free(t)))?.Id;
        return tracks.FirstOrDefault(t => t.Kind == TrackKind.Audio && Free(t))?.Id;
    }

    /// <summary>A trilha aceita conteúdo desta mídia? (vídeo/imagem em trilhas visuais, áudio em trilhas de áudio).</summary>
    public static bool Accepts(TrackKind track, MediaAsset asset) => track switch
    {
        TrackKind.Audio => asset.HasAudio,
        TrackKind.Video or TrackKind.Image => asset.HasVideo,
        _ => false,
    };

    /// <summary>Trilhas compatíveis para mover um clipe de uma trilha para outra.</summary>
    public static bool Compatible(TrackKind from, TrackKind to) =>
        from == to
        || (from is TrackKind.Video or TrackKind.Image && to is TrackKind.Video or TrackKind.Image);

    /// <summary>Duração máxima de origem disponível para o clipe (null = ilimitada: imagens, textos).</summary>
    public static MediaTime? SourceLimit(Project project, Clip clip)
    {
        if (clip.IsCompound) return project.Sequences.Find(s => s.Id == clip.NestedSequenceId)?.Duration;
        if (clip.MediaAssetId is not { } id || project.FindMedia(id) is not { } asset) return null;
        return asset.Kind is MediaKind.Image ? null : asset.Duration;
    }

    public static Project Commit(Project project, Sequence sequence) => project.WithSequence(sequence);
}
