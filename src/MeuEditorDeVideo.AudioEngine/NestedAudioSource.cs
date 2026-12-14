// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;
using MeuEditorDeVideo.TimelineEngine;

namespace MeuEditorDeVideo.AudioEngine;

/// <summary>
/// Fonte de amostras de um clipe composto com velocidade, curva ou inversão: o áudio mixado da sequência aninhada, gerado sob
/// demanda em blocos de tamanho fixo alinhados ao quadro 0 da sequência (por padrão 1 s). Só poucos blocos ficam na memória
/// (<see cref="MaxBlocks"/>), então o composto pode ser longo. Os blocos saem de um <see cref="AudioMixer"/> próprio; pedidos
/// contíguos (reprodução e exportação) mantêm o estado dos fluxos internos, de modo que as emendas não têm salto. O conteúdo
/// só depende da posição pedida (não do tamanho dos pedidos), logo prévia e exportação dão o mesmo áudio.
/// </summary>
internal sealed class NestedBlockSource
{
    private const int Ch = AudioFormat.Channels;
    public const int MaxBlocks = 3;

    private readonly AudioMixer _mixer;
    private readonly int _blockFrames;
    private readonly Dictionary<long, (float[] Data, long Use)> _blocks = [];
    private long _use;

    public NestedBlockSource(AudioMixer mixer, NestedAudio nested, IReadOnlyDictionary<Guid, string> paths, int blockFrames)
    {
        _mixer = mixer;
        Nested = nested;
        Paths = paths;
        _blockFrames = blockFrames;
    }

    /// <summary>Projeto e sequência aninhada mais recentes (o conteúdo sonoro é o mesmo enquanto a assinatura não muda).</summary>
    public NestedAudio Nested { get; set; }

    /// <summary>Do que o som do composto depende (veja <see cref="NestedAudioRouter.SignatureOf"/>).</summary>
    public IReadOnlyList<object> Signature { get; set; } = [];

    /// <summary>Caminhos das mídias (o último informado pelo mixer externo).</summary>
    public IReadOnlyDictionary<Guid, string> Paths { get; set; }

    /// <summary>Blocos gerados desde a criação (diagnóstico e testes).</summary>
    public int BlocksRendered { get; private set; }

    public int Read(long position, Span<float> destination)
    {
        destination.Clear();
        var frames = destination.Length / Ch;
        var done = 0;
        if (position < 0)
        {
            done = (int)Math.Min(-position, frames);
            position += done;
        }
        while (done < frames)
        {
            var index = position / _blockFrames;
            var inBlock = (int)(position - index * _blockFrames);
            var n = Math.Min(frames - done, _blockFrames - inBlock);
            var data = Block(index);
            data.AsSpan(inBlock * Ch, n * Ch).CopyTo(destination.Slice(done * Ch, n * Ch));
            done += n;
            position += n;
        }
        return frames;
    }

    private float[] Block(long index)
    {
        if (_blocks.TryGetValue(index, out var hit))
        {
            _blocks[index] = (hit.Data, ++_use);
            return hit.Data;
        }
        float[] data;
        if (_blocks.Count >= MaxBlocks)
        {
            var oldest = _blocks.MinBy(b => b.Value.Use).Key;
            data = _blocks[oldest].Data; // reaproveita o buffer do bloco mais antigo
            _blocks.Remove(oldest);
        }
        else data = new float[_blockFrames * Ch];
        _mixer.Mix(Nested.Project, Nested.Sequence, Paths, index * _blockFrames, data);
        BlocksRendered++;
        _blocks[index] = (data, ++_use);
        return data;
    }
}

/// <summary>
/// Encaminha as leituras do <see cref="ClipStream"/>: mídia comum vai à fonte real; o marcador de um clipe composto
/// (<see cref="AudioSegment.Nested"/>) vai ao <see cref="NestedBlockSource"/> da sequência aninhada.
/// </summary>
internal sealed class NestedAudioRouter(IAudioSampleSource real) : IAudioSampleSource
{
    private readonly Dictionary<Guid, NestedBlockSource> _nested = [];

    public int Count => _nested.Count;

    public int Read(MediaAsset asset, string path, MediaTime sourceTime, Span<float> destination) =>
        _nested.TryGetValue(asset.Id, out var n)
            ? n.Read(AudioFormat.ToFrames(sourceTime), destination)
            : real.Read(asset, path, sourceTime, destination);

    /// <summary>
    /// Do que o som de um composto depende: a sequência aninhada, as sequências dos compostos dentro dela (e assim por diante) e as
    /// mídias que os clipes de som usam. Os registros do modelo são imutáveis, então comparar as referências basta: uma edição em
    /// outro lugar do projeto (outro clipe, texto, propriedade de outra trilha) não muda nenhuma delas.
    /// </summary>
    internal static IReadOnlyList<object> SignatureOf(NestedAudio nested)
    {
        var result = new List<object>();
        var seen = new HashSet<Guid>();
        var pending = new Stack<Sequence>([nested.Sequence]);
        while (pending.TryPop(out var sequence))
        {
            if (!seen.Add(sequence.Id) || seen.Count > 64) continue;
            result.Add(sequence);
            foreach (var clip in sequence.Tracks.SelectMany(t => t.Clips))
            {
                if (clip.NestedSequenceId is { } inner && nested.Project.Sequences.Find(x => x.Id == inner) is { } other) pending.Push(other);
                else if (clip.MediaAssetId is { } id && nested.Project.FindMedia(id) is { } media) result.Add(media);
            }
        }
        return result;
    }

    private static bool SameSignature(IReadOnlyList<object> a, IReadOnlyList<object> b)
    {
        if (a.Count != b.Count) return false;
        for (var i = 0; i < a.Count; i++)
            if (!ReferenceEquals(a[i], b[i])) return false;
        return true;
    }

    /// <summary>
    /// Garante a fonte do composto. Se o projeto mudou, compara só aquilo de que o som depende (<see cref="SignatureOf"/>): sem
    /// mudança ali, os blocos e o fluxo continuam; com mudança, descarta os blocos antigos e devolve verdadeiro para o mixer
    /// reiniciar o fluxo do clipe.
    /// </summary>
    public bool Ensure(Guid clipId, NestedAudio nested, IReadOnlyDictionary<Guid, string> paths, int depth, int blockFrames, out NestedBlockSource source)
    {
        if (_nested.TryGetValue(clipId, out source!))
        {
            if (ReferenceEquals(source.Nested.Project, nested.Project) && ReferenceEquals(source.Nested.Sequence, nested.Sequence))
            {
                source.Paths = paths;
                return false;
            }
            var signature = SignatureOf(nested);
            if (SameSignature(source.Signature, signature))
            {
                source.Nested = nested;
                source.Paths = paths;
                return false;
            }
        }
        _nested[clipId] = source = new NestedBlockSource(new AudioMixer(real, blockFrames, depth + 1), nested, paths, blockFrames)
        {
            Signature = SignatureOf(nested),
        };
        return true;
    }

    public void Prune(HashSet<Guid> used)
    {
        if (_nested.Count == 0) return;
        foreach (var id in _nested.Keys.Where(k => !used.Contains(k)).ToList()) _nested.Remove(id);
    }

    public void Clear() => _nested.Clear();

    public void Trim(IReadOnlySet<Guid> inUse) => real.Trim(inUse);

    public void Dispose() { } // a fonte real pertence a quem criou o mixer
}
