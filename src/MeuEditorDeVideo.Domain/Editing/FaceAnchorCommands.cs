// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;
using static MeuEditorDeVideo.Domain.Editing.TimelineOps;

namespace MeuEditorDeVideo.Domain.Editing;

/// <summary>
/// Ancora um elemento visual (texto, imagem, forma, figurinha, legenda) a um ponto do rosto de um clipe de vídeo de uma
/// trilha inferior. <paramref name="Track"/> traz a medida do rosto (nova análise); nula mantém a que o clipe de origem já tem,
/// e então ajustar ponto, deslocamento ou suavização é só um comando (as mudanças em sequência com a mesma
/// <see cref="MergeKey"/> viram uma entrada do histórico).
/// </summary>
public sealed record AnchorToFaceCommand(Guid SequenceId, Guid OverlayClipId, FaceLink Link, FaceTrack? Track = null, string? Merge = null) : IEditCommand
{
    public string Description => "Ancorar ao rosto";

    public string? MergeKey => Merge is null ? null : $"face:{OverlayClipId}:{Merge}";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var overlay = Require(seq, OverlayClipId);
        var source = Find(seq, Link.ClipId) ?? throw new EditRejectedException("O clipe com o rosto não foi encontrado.");
        if (overlay.Clip.Id == source.Clip.Id) throw new EditRejectedException("Um clipe não pode ser ancorado ao próprio rosto.");
        if (!overlay.Track.IsVisual || overlay.Clip.IsAdjustment) throw new EditRejectedException("Só texto, imagem, forma ou figurinha podem ser ancorados ao rosto.");
        if (source.Clip.MediaAssetId is not { } id || project.FindMedia(id) is not { HasVideo: true })
            throw new EditRejectedException("O rosto precisa estar num clipe de vídeo ou imagem.");
        // Trilhas de cima têm índice menor: o elemento fica sobre o vídeo.
        if (overlay.TrackIndex >= source.TrackIndex) throw new EditRejectedException("Coloque o elemento numa trilha acima do vídeo com o rosto.");
        if (Link.Smoothing is < 0 or > 1 || double.IsNaN(Link.Smoothing)) throw new EditRejectedException("A suavização vai de 0 a 1.");
        if (!double.IsFinite(Link.OffsetX) || !double.IsFinite(Link.OffsetY)) throw new EditRejectedException("Deslocamento inválido.");
        EnsureUnlocked(overlay.Track);

        var result = ReplaceClip(project, SequenceId, overlay.Clip.Id, c => c with { FaceLink = Link, MotionLink = null });
        if (Track is not null)
        {
            if (Track.Samples.Count == 0) throw new EditRejectedException("A análise do rosto não encontrou quadros.");
            result = ReplaceClip(result, SequenceId, source.Clip.Id, c => c with { FaceTrack = Track });
        }
        return result;
    }

    internal static Project ReplaceClip(Project project, Guid sequenceId, Guid clipId, Func<Clip, Clip> change)
    {
        var seq = RequireSequence(project, sequenceId);
        var r = Require(seq, clipId);
        var updated = change(r.Clip);
        return updated == r.Clip ? project : project.WithSequence(ReplaceTrack(seq, r.Track with { Clips = r.Track.Clips.Replace(r.Clip, updated) }));
    }
}

/// <summary>
/// Solta o elemento do rosto. Com <paramref name="ClearTrack"/>, apaga também a medida do rosto do clipe de origem se nenhum
/// outro elemento da sequência ainda usa essa análise (limpa o projeto para refazer do zero).
/// </summary>
public sealed record ClearFaceAnchorCommand(Guid SequenceId, Guid OverlayClipId, bool ClearTrack = false) : IEditCommand
{
    public string Description => "Soltar do rosto";

    public Project Apply(Project project)
    {
        var seq = RequireSequence(project, SequenceId);
        var overlay = Require(seq, OverlayClipId);
        if (overlay.Clip.FaceLink is not { } link) return project;
        EnsureUnlocked(overlay.Track);
        var result = AnchorToFaceCommand.ReplaceClip(project, SequenceId, OverlayClipId, c => c with { FaceLink = null });
        if (ClearTrack)
        {
            var after = RequireSequence(result, SequenceId);
            var stillUsed = after.Tracks.SelectMany(t => t.Clips).Any(c => c.FaceLink?.ClipId == link.ClipId);
            if (!stillUsed && Find(after, link.ClipId) is not null)
                result = AnchorToFaceCommand.ReplaceClip(result, SequenceId, link.ClipId, c => c with { FaceTrack = null });
        }
        return result;
    }
}
