// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using static MeuEditorDeVideo.Domain.Editing.TimelineOps;

namespace MeuEditorDeVideo.Domain.Editing;

public enum ClipEdge
{
    Start,
    End,
}

/// <summary>Novo destino de um clipe ao mover.</summary>
public sealed record ClipMove(Guid ClipId, Guid TrackId, MediaTime Start);

/// <summary>Clipe copiado com a trilha de origem (área de transferência interna).</summary>
public sealed record ClipboardItem(Guid TrackId, Clip Clip);

internal static class Frames
{
    public static MediaTime Floor(FrameRate fr, MediaTime t) => fr.FrameToTime(fr.TimeToFrame(t));

    public static MediaTime Ceil(FrameRate fr, MediaTime t)
    {
        var f = Floor(fr, t);
        return f == t ? f : fr.FrameToTime(fr.TimeToFrame(t) + 1);
    }

    /// <summary>Duração alinhada a quadros inteiros (para baixo), mínimo 1 quadro.</summary>
    public static MediaTime Duration(FrameRate fr, MediaTime d) =>
        MediaTime.Max(fr.FrameDuration, Floor(fr, d));
}

/// <summary>Adiciona uma mídia à timeline (RF044). Vídeo com áudio gera dois clipes ligados.</summary>
public sealed record AddMediaToTimelineCommand(
    Guid SequenceId, Guid AssetId, Guid? VideoTrackId, Guid? AudioTrackId, MediaTime At, MediaTime ImageDuration) : IEditCommand
{
    public Guid VideoClipId { get; init; } = Guid.NewGuid();
    public Guid AudioClipId { get; init; } = Guid.NewGuid();

    public string Description { get; init; } = "Adicionar à linha do tempo";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var asset = project.FindMedia(AssetId) ?? throw new EditRejectedException("Mídia não encontrada.");
        var fr = project.Settings.FrameRate;
        var at = fr.SnapToFrame(MediaTime.Max(At, MediaTime.Zero));
        var source = asset.Kind == MediaKind.Image ? ImageDuration : asset.Duration;
        var duration = Frames.Duration(fr, source);

        var video = VideoTrackId is { } vt && asset.HasVideo ? RequireTrack(seq, vt) : null;
        var audio = AudioTrackId is { } at2 && asset.HasAudio ? RequireTrack(seq, at2) : null;
        if (video is null && audio is null)
            throw new EditRejectedException($"Não há trilha compatível para \"{asset.Name}\".");

        var link = video is not null && audio is not null ? Guid.NewGuid() : (Guid?)null;
        foreach (var track in new[] { video, audio }.OfType<Track>())
        {
            EnsureUnlocked(track);
            if (!Accepts(track.Kind, asset))
                throw new EditRejectedException($"A trilha \"{track.Name}\" não aceita \"{asset.Name}\".");
            var clip = new Clip
            {
                Id = track == video ? VideoClipId : AudioClipId,
                MediaAssetId = asset.Id,
                Start = at,
                Duration = duration,
                LinkId = link,
            };
            seq = ReplaceTrack(seq, Place(track, clip));
        }

        return Commit(project, seq);
    }
}

/// <summary>Move clipes no tempo e entre trilhas compatíveis (RF045, RF062). Sobrescreve o destino.</summary>
public sealed record MoveClipsCommand(Guid SequenceId, IReadOnlyList<ClipMove> Moves) : IEditCommand
{
    public string Description => Moves.Count == 1 ? "Mover clipe" : $"Mover {Moves.Count} clipes";

    public Project Apply(Project project)
    {
        if (Moves.Count == 0) return project;
        var seq = RequireSequence(project, SequenceId);
        var fr = project.Settings.FrameRate;

        var items = Moves.Select(m =>
        {
            var r = Require(seq, m.ClipId);
            var target = RequireTrack(seq, m.TrackId);
            EnsureUnlocked(r.Track);
            EnsureUnlocked(target);
            if (!Compatible(r.Track.Kind, target.Kind))
                throw new EditRejectedException($"O clipe não pode ser colocado na trilha \"{target.Name}\".");
            if (m.Start < MediaTime.Zero) throw new EditRejectedException("O clipe não pode começar antes do início da linha do tempo.");
            return (Ref: r, Target: target.Id, Start: fr.SnapToFrame(m.Start));
        }).ToList();

        if (items.All(i => i.Start == i.Ref.Clip.Start && i.Target == i.Ref.Track.Id)) return project;

        // Retira todos os clipes movidos antes de recolocá-los (permite trocar posições entre si).
        var moving = items.Select(i => i.Ref.Clip.Id).ToHashSet();
        seq = seq with { Tracks = [.. seq.Tracks.Select(t => WithClips(t, t.Clips.Where(c => !moving.Contains(c.Id))))] };

        foreach (var (r, target, start) in items)
            seq = ReplaceTrack(seq, Place(RequireTrack(seq, target), r.Clip with { Start = start }));

        return Commit(project, seq);
    }
}

/// <summary>
/// Apara o início ou o fim de um clipe (RF050). O tempo pedido é limitado pela mídia de origem,
/// pelo clipe vizinho (sem ripple) e por um quadro mínimo. Clipes ligados acompanham.
/// Com ripple, os clipes seguintes da trilha se deslocam para fechar/abrir espaço.
/// </summary>
public sealed record TrimClipCommand(Guid SequenceId, Guid ClipId, ClipEdge Edge, MediaTime Time, bool Ripple = false) : IEditCommand
{
    public string Description => Edge == ClipEdge.Start ? "Aparar início do clipe" : "Aparar fim do clipe";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var fr = project.Settings.FrameRate;
        var main = Require(seq, ClipId);

        // Clipes ligados com a mesma borda alinhada são aparados juntos.
        var affected = new List<ClipRef> { main };
        if (main.Clip.LinkId is { } link)
        {
            affected.AddRange(seq.Tracks.SelectMany((t, i) => t.Clips
                .Where(c => c.Id != main.Clip.Id && c.LinkId == link
                            && (Edge == ClipEdge.Start ? c.Start == main.Clip.Start : c.End == main.Clip.End))
                .Select(c => new ClipRef(i, t, c))));
        }
        foreach (var a in affected) EnsureUnlocked(a.Track);

        var edgeTime = Edge == ClipEdge.Start ? main.Clip.Start : main.Clip.End;
        var delta = fr.SnapToFrame(Time) - edgeTime;

        // Limites (o delta é ajustado para o intervalo permitido por todos os clipes afetados).
        var min = MediaTime.MinValue;
        var max = MediaTime.MaxValue;
        foreach (var (_, track, c) in affected)
        {
            var limit = SourceLimit(project, c);
            if (c.SpeedRamp.Count >= 2)
            {
                // Com curva de velocidade o limite vem do mapa de tempo (busca binária: a origem cresce com a duração).
                var (rampMin, rampMax) = RampTrimBounds(c, track, fr, limit);
                min = MediaTime.Max(min, rampMin);
                max = MediaTime.Min(max, rampMax);
                continue;
            }
            if (Edge == ClipEdge.End)
            {
                min = MediaTime.Max(min, c.Start + fr.FrameDuration - c.End);
                if (limit is { } l)
                    max = MediaTime.Min(max, Frames.Floor(fr, c.Start + c.Speed.TimelineDurationOf(l - c.SourceIn)) - c.End);
                if (!Ripple && track.Clips.Where(o => o.Start >= c.End && o.Id != c.Id).Select(o => o.Start).DefaultIfEmpty(MediaTime.MaxValue).Min() is var next && next != MediaTime.MaxValue)
                    max = MediaTime.Min(max, next - c.End);
            }
            else
            {
                max = MediaTime.Min(max, c.End - fr.FrameDuration - c.Start);
                if (limit is not null)
                    min = MediaTime.Max(min, -Frames.Floor(fr, c.Speed.TimelineDurationOf(c.SourceIn)));
                if (!Ripple)
                {
                    min = MediaTime.Max(min, -c.Start);
                    var prev = track.Clips.Where(o => o.End <= c.Start && o.Id != c.Id).Select(o => o.End).DefaultIfEmpty(MediaTime.Zero).Max();
                    min = MediaTime.Max(min, prev - c.Start);
                }
            }
        }

        if (min > max) return project;
        delta = MediaTime.Max(min, MediaTime.Min(max, delta));
        if (delta == MediaTime.Zero) return project;

        foreach (var (_, trackRef, c) in affected)
        {
            var track = RequireTrack(seq, trackRef.Id);
            var clips = track.Clips.ToList();
            var index = clips.FindIndex(x => x.Id == c.Id);

            if (Edge == ClipEdge.End)
            {
                clips[index] = c.SpeedRamp.Count >= 2 ? TrimEndTo(c, c.End + delta) : c with { Duration = c.Duration + delta };
                if (Ripple) Shift(clips, c.End, delta, c.Id);
            }
            else if (!Ripple)
            {
                clips[index] = TrimStartTo(c, c.Start + delta);
            }
            else
            {
                // Ripple no início: o clipe permanece no lugar, o conteúdo muda e os seguintes se deslocam.
                var trimmed = TrimStartTo(c, c.Start + delta);
                clips[index] = trimmed with { Start = c.Start };
                Shift(clips, c.End, -delta, c.Id);
            }

            seq = ReplaceTrack(seq, WithClips(track, clips));
        }

        return Commit(project, seq);
    }

    /// <summary>Menor e maior delta permitidos para aparar a borda de um clipe com curva de velocidade (limites de quadro, vizinhos e mídia).</summary>
    private (MediaTime Min, MediaTime Max) RampTrimBounds(Clip c, Track track, FrameRate fr, MediaTime? limit)
    {
        bool Fits(MediaTime delta)
        {
            var t = Edge == ClipEdge.End ? RampRetime(c, c.Start, c.End + delta, out var okEnd) : RampRetime(c, c.Start + delta, c.End, out okEnd);
            return okEnd && (limit is not { } l || t.SourceOut <= l);
        }

        // Limites estruturais (iguais aos do clipe sem curva, sem a parte da mídia).
        MediaTime min, max;
        if (Edge == ClipEdge.End)
        {
            min = c.Start + fr.FrameDuration - c.End;
            max = !Ripple && track.Clips.Where(o => o.Start >= c.End && o.Id != c.Id).Select(o => o.Start).DefaultIfEmpty(MediaTime.MaxValue).Min() is var next && next != MediaTime.MaxValue
                ? next - c.End : MediaTime.FromSeconds(3600 * 24);
        }
        else
        {
            max = c.End - fr.FrameDuration - c.Start;
            min = -MediaTime.FromSeconds(3600 * 24);
            if (!Ripple)
            {
                min = MediaTime.Max(min, -c.Start);
                var prev = track.Clips.Where(o => o.End <= c.Start && o.Id != c.Id).Select(o => o.End).DefaultIfEmpty(MediaTime.Zero).Max();
                min = MediaTime.Max(min, prev - c.Start);
            }
        }

        // Estender só vale enquanto couber na mídia: procura o maior (ou menor) delta que ainda cabe.
        var grows = Edge == ClipEdge.End ? max : min;
        if (!Fits(grows))
        {
            long lo = 0, hi = grows.Ticks; // Fits(0) é verdadeiro; Fits(grows) é falso
            while (Math.Abs(hi - lo) > 1)
            {
                var mid = lo + (hi - lo) / 2;
                if (Fits(new MediaTime(mid))) lo = mid; else hi = mid;
            }
            var fitted = lo >= 0 ? Frames.Floor(fr, new MediaTime(lo)) : -Frames.Floor(fr, new MediaTime(-lo));
            if (Edge == ClipEdge.End) max = fitted; else min = fitted;
        }
        return (min, max);
    }

    internal static void Shift(List<Clip> clips, MediaTime from, MediaTime delta, Guid except)
    {
        for (var i = 0; i < clips.Count; i++)
            if (clips[i].Id != except && clips[i].Start >= from)
                clips[i] = clips[i] with { Start = MediaTime.Max(MediaTime.Zero, clips[i].Start + delta) };
    }
}

/// <summary>Divide clipes no instante informado (RF049, RF051). Sem lista, divide tudo que cruza o instante nas trilhas desbloqueadas.</summary>
public sealed record SplitClipsCommand(Guid SequenceId, MediaTime At, IReadOnlyList<Guid>? ClipIds = null) : IEditCommand
{
    public string Description => "Dividir clipe";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var at = project.Settings.FrameRate.SnapToFrame(At);

        var targets = ClipIds is null
            ? seq.Tracks.Where(t => !t.IsLocked).SelectMany(t => t.Clips).Where(c => c.Start < at && c.End > at).Select(c => c.Id).ToHashSet()
            : Expand(seq, ClipIds, linked: true, groups: false).ToHashSet();

        var newLinks = new Dictionary<Guid, Guid>();
        var count = 0;
        foreach (var track in seq.Tracks)
        {
            var hits = track.Clips.Where(c => targets.Contains(c.Id) && c.Start < at && c.End > at).ToList();
            if (hits.Count == 0) continue;
            EnsureUnlocked(track);
            var clips = track.Clips.ToList();
            foreach (var c in hits)
            {
                Guid? link = c.LinkId is { } l ? newLinks.TryGetValue(l, out var nl) ? nl : newLinks[l] = Guid.NewGuid() : null;
                var (left, right) = Split(c, at, Guid.NewGuid(), link)!.Value;
                var i = clips.FindIndex(x => x.Id == c.Id);
                clips[i] = left;
                clips.Insert(i + 1, right);
                count++;
            }
            seq = ReplaceTrack(seq, WithClips(track, clips));
        }

        if (count == 0) throw new EditRejectedException("Nenhum clipe sob o cursor para dividir.");
        return Commit(project, seq);
    }
}

/// <summary>
/// Juntar os cortes: desfaz uma divisão, unindo dois clipes vizinhos na mesma trilha que continuam a mesma mídia
/// (o segundo começa na origem exatamente onde o primeiro termina e tem os mesmos ajustes). Sem lista, junta todos
/// os cortes no instante nas trilhas desbloqueadas; com lista, só os que tocam esses clipes (e os vinculados).
/// </summary>
public sealed record JoinClipsCommand(Guid SequenceId, MediaTime At, IReadOnlyList<Guid>? ClipIds = null) : IEditCommand
{
    public string Description => "Juntar os cortes";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var targets = ClipIds is null ? null : Expand(seq, ClipIds, linked: true, groups: false);
        var count = 0;
        foreach (var track in seq.Tracks)
        {
            if (track.IsLocked) continue;
            var pairs = JoinablePairs(track, At)
                .Where(p => targets is null || targets.Contains(p.Left.Id) || targets.Contains(p.Right.Id)).ToList();
            if (pairs.Count == 0) continue;
            var clips = track.Clips.ToList();
            foreach (var (left, right) in pairs)
            {
                clips.RemoveAll(c => c.Id == right.Id);
                var joined = left with { Duration = left.Duration + right.Duration, FadeOut = right.FadeOut, SourceIn = left.Reverse ? right.SourceIn : left.SourceIn };
                // Pedaços da mesma curva de velocidade: ao juntar tudo de novo, a curva volta a cobrir o clipe inteiro.
                if (joined.SpeedRampSlice is { } sl && sl.Offset == MediaTime.Zero && joined.Duration == sl.BaseDuration && joined.Speed.SourceDurationOf(joined.Duration) == sl.BaseSpan)
                    joined = joined with { SpeedRampSlice = null };
                clips[clips.FindIndex(c => c.Id == left.Id)] = joined;
                count++;
            }
            seq = ReplaceTrack(seq, WithClips(track, clips));
        }
        if (count == 0) throw new EditRejectedException("Não há um corte para juntar neste ponto.");
        return Commit(project, seq);
    }

    /// <summary>Instante de um corte que pode ser juntado a até <paramref name="tolerance"/> de <paramref name="at"/> (o mais próximo).</summary>
    public static MediaTime? FindCut(Sequence sequence, MediaTime at, MediaTime tolerance)
    {
        MediaTime? best = null;
        foreach (var track in sequence.Tracks)
        {
            if (track.IsLocked) continue;
            var ordered = track.Clips.OrderBy(c => c.Start).ToList();
            for (var i = 1; i < ordered.Count; i++)
            {
                var cut = ordered[i].Start;
                var d = cut > at ? cut - at : at - cut;
                if (d > tolerance || !CanJoin(ordered[i - 1], ordered[i])) continue;
                if (best is not { } b || d < (b > at ? b - at : at - b)) best = cut;
            }
        }
        return best;
    }

    private static IEnumerable<(Clip Left, Clip Right)> JoinablePairs(Track track, MediaTime at)
    {
        var left = track.Clips.FirstOrDefault(c => c.End == at);
        var right = track.Clips.FirstOrDefault(c => c.Start == at);
        if (left is not null && right is not null && CanJoin(left, right)) yield return (left, right);
    }

    /// <summary>O segundo clipe é a continuação do primeiro (mesma mídia, origem contínua e mesmos ajustes)?</summary>
    public static bool CanJoin(Clip left, Clip right) =>
        left.End == right.Start
        && (left.Reverse ? right.SourceOut == left.SourceIn : right.SourceIn == left.SourceOut)
        && left.FreezeAt is null && right.FreezeAt is null
        && left.FadeOut == MediaTime.Zero && right.FadeIn == MediaTime.Zero
        && RampContinues(left, right)
        && (right with
        {
            Id = left.Id, Start = left.Start, Duration = left.Duration, SourceIn = left.SourceIn, LinkId = left.LinkId,
            Keyframes = left.Keyframes, FadeOut = left.FadeOut, SpeedRampSlice = left.SpeedRampSlice,
        }) == left;

    /// <summary>Com curva de velocidade, os dois têm que ser pedaços contíguos da mesma curva (mesma base, um logo após o outro).</summary>
    private static bool RampContinues(Clip left, Clip right)
    {
        if (left.SpeedRamp.Count < 2 && right.SpeedRamp.Count < 2) return true;
        return left.SpeedRampSlice is { } l && right.SpeedRampSlice is { } r
            && l.BaseIn == r.BaseIn && l.BaseSpan == r.BaseSpan && l.BaseDuration == r.BaseDuration
            && r.Offset == l.Offset + left.Duration;
    }
}

/// <summary>Remove clipes (RF048). Com ripple, fecha o espaço deixado em cada trilha afetada.</summary>
/// <summary>
/// Exclui clipes. <paramref name="Ripple"/>: fecha o espaço puxando os clipes seguintes da mesma trilha.
/// <paramref name="AllTracks"/> ("Excluir e juntar"): fecha o espaço em todas as trilhas destravadas, mantendo a
/// sincronia; é recusado se isso fizer clipes de outra trilha se sobreporem.
/// </summary>
public sealed record RemoveClipsCommand(Guid SequenceId, IReadOnlyList<Guid> ClipIds, bool Ripple = false, bool AllTracks = false) : IEditCommand
{
    public string Description => AllTracks ? "Excluir e juntar" : Ripple ? "Excluir e fechar espaço" : ClipIds.Count == 1 ? "Excluir clipe" : "Excluir clipes";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var ids = Expand(seq, ClipIds);
        if (ids.Count == 0) return project;
        if (AllTracks) return Commit(project, RemoveAndJoin(seq, ids));

        foreach (var track in seq.Tracks)
        {
            var removed = track.Clips.Where(c => ids.Contains(c.Id)).ToList();
            if (removed.Count == 0) continue;
            EnsureUnlocked(track);

            var kept = track.Clips.Where(c => !ids.Contains(c.Id)).ToList();
            if (Ripple)
            {
                kept = [.. kept.Select(c =>
                {
                    var shift = removed.Where(r => r.End <= c.Start).Aggregate(MediaTime.Zero, (s, r) => s + r.Duration);
                    return c with { Start = c.Start - shift };
                })];
            }
            seq = ReplaceTrack(seq, WithClips(track, kept));
        }

        return Commit(project, seq);
    }

    private static Sequence RemoveAndJoin(Sequence seq, IReadOnlySet<Guid> ids)
    {
        // Trechos removidos (união dos intervalos de todos os clipes excluídos).
        var gaps = new List<(MediaTime Start, MediaTime End)>();
        foreach (var c in seq.Tracks.SelectMany(t => t.Clips).Where(c => ids.Contains(c.Id)).OrderBy(c => c.Start))
        {
            if (gaps.Count > 0 && c.Start <= gaps[^1].End)
                gaps[^1] = (gaps[^1].Start, c.End > gaps[^1].End ? c.End : gaps[^1].End);
            else
                gaps.Add((c.Start, c.End));
        }

        foreach (var track in seq.Tracks)
        {
            var hasRemoved = track.Clips.Any(c => ids.Contains(c.Id));
            if (hasRemoved) EnsureUnlocked(track);
            else if (track.IsLocked) continue; // trilhas travadas não se movem

            var kept = track.Clips.Where(c => !ids.Contains(c.Id)).Select(c =>
            {
                // Anda o tanto de trecho removido que fica antes do início do clipe (quem começa dentro de um trecho
                // removido vai para o início dele).
                var shift = gaps.Where(g => g.Start < c.Start)
                    .Aggregate(MediaTime.Zero, (s, g) => s + ((g.End < c.Start ? g.End : c.Start) - g.Start));
                return c with { Start = c.Start - shift };
            }).OrderBy(c => c.Start).ToList();
            for (var i = 1; i < kept.Count; i++)
            {
                if (kept[i].Start < kept[i - 1].End)
                    throw new EditRejectedException(
                        $"Não foi possível excluir e juntar: na trilha \"{track.Name}\", um clipe ocupa parte do trecho removido. Use \"Excluir e fechar o espaço\".");
            }
            seq = ReplaceTrack(seq, WithClips(track, kept));
        }
        return seq;
    }
}

/// <summary>
/// Cola clipes copiados (RF046) a partir de <paramref name="At"/>, mantendo as posições relativas e as trilhas de origem.
/// Use <see cref="Create"/> para gerar novos identificadores. Também usado para duplicar (RF047).
/// </summary>
public sealed record PasteClipsCommand(Guid SequenceId, IReadOnlyList<ClipboardItem> Items, MediaTime At, string Description = "Colar") : IEditCommand
{
    /// <summary>Prepara cópias com novos IDs (e novos vínculos/grupos, preservando a estrutura entre as cópias).</summary>
    public static PasteClipsCommand Create(Guid sequenceId, IEnumerable<ClipboardItem> items, MediaTime at, string description = "Colar")
    {
        var links = new Dictionary<Guid, Guid>();
        var groups = new Dictionary<Guid, Guid>();
        Guid? Map(Guid? id, Dictionary<Guid, Guid> map) =>
            id is { } v ? map.TryGetValue(v, out var n) ? n : map[v] = Guid.NewGuid() : null;

        var copies = items.Select(i => i with
        {
            Clip = i.Clip with { Id = Guid.NewGuid(), LinkId = Map(i.Clip.LinkId, links), GroupId = Map(i.Clip.GroupId, groups) },
        }).ToList();
        return new PasteClipsCommand(sequenceId, copies, at, description);
    }

    /// <summary>Duplica a seleção logo após o fim dela (RF047).</summary>
    public static PasteClipsCommand Duplicate(Sequence sequence, IEnumerable<Guid> clipIds)
    {
        var ids = Expand(sequence, clipIds);
        var items = sequence.Tracks.SelectMany(t => t.Clips.Where(c => ids.Contains(c.Id)).Select(c => new ClipboardItem(t.Id, c))).ToList();
        if (items.Count == 0) throw new EditRejectedException("Selecione ao menos um clipe.");
        var end = items.Max(i => i.Clip.End);
        return Create(sequence.Id, items, end, items.Count == 1 ? "Duplicar clipe" : "Duplicar clipes");
    }

    public IEnumerable<Guid> NewClipIds => Items.Select(i => i.Clip.Id);

    public Project Apply(Project project)
    {
        if (Items.Count == 0) return project;
        var seq = RequireSequence(project, SequenceId);
        var fr = project.Settings.FrameRate;
        var origin = Items.Min(i => i.Clip.Start);
        var at = fr.SnapToFrame(MediaTime.Max(At, MediaTime.Zero));

        foreach (var item in Items)
        {
            var track = seq.Tracks.Find(t => t.Id == item.TrackId)
                ?? throw new EditRejectedException("A trilha de origem dos clipes copiados não existe mais.");
            EnsureUnlocked(track);
            if (item.Clip.MediaAssetId is { } m && project.FindMedia(m) is null)
                throw new EditRejectedException("A mídia dos clipes copiados não faz mais parte do projeto.");
            var clip = item.Clip with { Start = at + (item.Clip.Start - origin) };
            seq = ReplaceTrack(seq, Place(track, clip));
        }

        return Commit(project, seq);
    }
}

/// <summary>
/// Altera a velocidade (RF061): a duração na timeline muda e o trecho de origem é mantido.
/// Ao aumentar a duração, os clipes seguintes da trilha se deslocam para não serem sobrescritos.
/// </summary>
public sealed record SetClipSpeedCommand(Guid SequenceId, Guid ClipId, Rational Speed) : IEditCommand
{
    public static readonly Rational Min = new(1, 10);
    public static readonly Rational Max = new(16, 1);

    public string Description => $"Velocidade {Speed.Value.ToString("0.##", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))}×";

    public Project Apply(Project project)
    {
        if (Speed.Value < Min.Value || Speed.Value > Max.Value)
            throw new EditRejectedException("A velocidade deve ficar entre 0,1× e 16×.");

        var seq = RequireSequence(project, SequenceId);
        var fr = project.Settings.FrameRate;
        var ids = Expand(seq, [ClipId], linked: true, groups: false);
        var changed = false;

        foreach (var track in seq.Tracks)
        {
            var hits = track.Clips.Where(c => ids.Contains(c.Id)).ToList();
            if (hits.Count == 0) continue;
            EnsureUnlocked(track);
            var clips = track.Clips.ToList();
            foreach (var c in hits)
            {
                if (c.Speed == Speed) continue;
                var source = c.SpeedRampSlice is null ? c.Speed.SourceDurationOf(c.Duration) : c.SourceOut - c.SourceIn;
                var duration = Frames.Duration(fr, Speed.TimelineDurationOf(source));
                var delta = duration - c.Duration;
                var changedClip = c with { Speed = Speed, Duration = duration };
                if (c.SpeedRampSlice is { } sl && c.Duration.Ticks > 0)
                {
                    // O pedaço de curva acompanha a nova duração: toda a escala de tempo da curva muda na mesma proporção.
                    var ratio = (double)duration.Ticks / c.Duration.Ticks;
                    changedClip = changedClip with { SpeedRampSlice = sl with { BaseDuration = new MediaTime((long)Math.Round(sl.BaseDuration.Ticks * ratio)), Offset = new MediaTime((long)Math.Round(sl.Offset.Ticks * ratio)) } };
                }
                clips[clips.FindIndex(x => x.Id == c.Id)] = changedClip;
                if (delta > MediaTime.Zero) TrimClipCommand.Shift(clips, c.End, delta, c.Id);
                changed = true;
            }
            seq = ReplaceTrack(seq, WithClips(track, clips));
        }

        return changed ? Commit(project, seq) : project;
    }
}

/// <summary>Reproduzir ao contrário: liga ou desliga a inversão do clipe e dos clipes vinculados (o áudio do vídeo).</summary>
public sealed record SetClipReverseCommand(Guid SequenceId, Guid ClipId, bool Reverse) : IEditCommand
{
    public string Description => Reverse ? "Reproduzir ao contrário" : "Reproduzir normalmente";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var ids = Expand(seq, [ClipId], linked: true, groups: false);
        var changed = false;
        foreach (var track in seq.Tracks)
        {
            var hits = track.Clips.Where(c => ids.Contains(c.Id) && c.Reverse != Reverse && c.MediaAssetId is not null).ToList();
            if (hits.Count == 0) continue;
            EnsureUnlocked(track);
            var clips = track.Clips.ToList();
            foreach (var c in hits)
            {
                if (c.FreezeAt is not null)
                    throw new EditRejectedException("Um quadro congelado não pode ser reproduzido ao contrário.");
                clips[clips.FindIndex(x => x.Id == c.Id)] = c with { Reverse = Reverse };
                changed = true;
            }
            seq = ReplaceTrack(seq, WithClips(track, clips));
        }
        return changed ? Commit(project, seq) : project;
    }
}

/// <summary>
/// Curva de velocidade (speed ramping / Time Warp) no clipe e nos vinculados; lista vazia volta à velocidade constante.
/// <c>Smooth</c> usa interpolação suave (em S) entre os pontos. A duração do clipe e o trecho de origem não mudam. Os pontos
/// são os do clipe como ele aparece (<see cref="Clip.LocalSpeedRamp"/>).
/// </summary>
public sealed record SetSpeedRampCommand(Guid SequenceId, Guid ClipId, IReadOnlyList<SpeedPoint> Points, string? Name = null, bool Smooth = false) : IEditCommand
{
    /// <summary>Arrastes de um mesmo ponto da curva (sem predefinição) viram um único passo no histórico.</summary>
    public string? MergeKey => Name is null && Points.Count >= 2 ? $"curva-velocidade:{ClipId}" : null;

    public string Description => Points.Count < 2 ? "Remover curva de velocidade"
        : Name is null ? "Curva de velocidade" : $"Curva de velocidade: {Name}";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var ramp = Points.Count < 2 ? [] : SpeedRamps.Normalize(Points);
        var ids = Expand(seq, [ClipId], linked: true, groups: false);
        var changed = false;
        foreach (var track in seq.Tracks)
        {
            var hits = track.Clips.Where(c => ids.Contains(c.Id) && c.MediaAssetId is not null).ToList();
            if (hits.Count == 0) continue;
            EnsureUnlocked(track);
            var clips = track.Clips.ToList();
            foreach (var c in hits)
            {
                if (c.FreezeAt is not null && ramp.Count > 0)
                    throw new EditRejectedException("Um quadro congelado não tem curva de velocidade.");
                // Os pontos valem para o clipe como ele está. Num pedaço de curva maior, a nova curva passa a ser só dele e
                // mantém o trecho de origem que ele já usa (a origem não muda, só o ritmo).
                var edited = c with { SpeedRamp = ramp, SpeedRampSmooth = ramp.Count > 0 && Smooth, SpeedRampSlice = null };
                if (c.SpeedRampSlice is not null && ramp.Count >= 2)
                {
                    var span = c.SourceOut - c.SourceIn;
                    if (span != c.Speed.SourceDurationOf(c.Duration))
                        edited = edited with { SpeedRampSlice = new SpeedRampSlice(c.SourceIn, span, c.Duration, MediaTime.Zero) };
                }
                clips[clips.FindIndex(x => x.Id == c.Id)] = edited;
                changed = true;
            }
            seq = ReplaceTrack(seq, WithClips(track, clips));
        }
        return changed ? Commit(project, seq) : project;
    }
}

/// <summary>Agrupa (RF052) ou desagrupa (RF053) clipes.</summary>
public sealed record GroupClipsCommand(Guid SequenceId, IReadOnlyList<Guid> ClipIds, bool Group) : IEditCommand
{
    public string Description => Group ? "Agrupar" : "Desagrupar";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var ids = Group ? Expand(seq, ClipIds, linked: true, groups: true) : Expand(seq, ClipIds, linked: false, groups: true);
        if (Group && ids.Count < 2) throw new EditRejectedException("Selecione ao menos dois clipes para agrupar.");

        var groupId = Group ? Guid.NewGuid() : (Guid?)null;
        var changed = false;
        foreach (var track in seq.Tracks)
        {
            if (!track.Clips.Any(c => ids.Contains(c.Id))) continue;
            EnsureUnlocked(track);
            seq = ReplaceTrack(seq, WithClips(track, track.Clips.Select(c =>
            {
                if (!ids.Contains(c.Id) || c.GroupId == groupId) return c;
                changed = true;
                return c with { GroupId = groupId };
            })));
        }
        return changed ? Commit(project, seq) : project;
    }
}

/// <summary>Liga clipes (mantém sincronizados) ou desfaz a ligação, ex.: para mover o áudio separadamente (RF059, RF064).</summary>
public sealed record LinkClipsCommand(Guid SequenceId, IReadOnlyList<Guid> ClipIds, bool Link) : IEditCommand
{
    public string Description => Link ? "Vincular áudio e vídeo" : "Desvincular áudio e vídeo";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var ids = Link ? ClipIds.ToHashSet() : Expand(seq, ClipIds, linked: true, groups: false);
        if (Link && ids.Count < 2) throw new EditRejectedException("Selecione ao menos dois clipes para vincular.");

        var linkId = Link ? Guid.NewGuid() : (Guid?)null;
        var changed = false;
        foreach (var track in seq.Tracks)
        {
            if (!track.Clips.Any(c => ids.Contains(c.Id))) continue;
            seq = ReplaceTrack(seq, WithClips(track, track.Clips.Select(c =>
            {
                if (!ids.Contains(c.Id) || c.LinkId == linkId) return c;
                changed = true;
                return c with { LinkId = linkId };
            })));
        }
        return changed ? Commit(project, seq) : project;
    }
}

/// <summary>Move ou renomeia um marcador (RF060).</summary>
public sealed record UpdateMarkerCommand(Guid SequenceId, Guid MarkerId, MediaTime? Time = null, string? Name = null) : IEditCommand
{
    public string Description => Time is not null ? "Mover marcador" : "Renomear marcador";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var marker = seq.Markers.Find(m => m.Id == MarkerId) ?? throw new EditRejectedException("Marcador não encontrado.");
        var updated = marker with
        {
            Time = Time is { } t ? project.Settings.FrameRate.SnapToFrame(MediaTime.Max(t, MediaTime.Zero)) : marker.Time,
            Name = Name?.Trim() ?? marker.Name,
        };
        if (updated == marker) return project;
        var markers = seq.Markers.Replace(marker, updated).Sort((a, b) => a.Time.CompareTo(b.Time));
        return Commit(project, seq with { Markers = markers });
    }
}
