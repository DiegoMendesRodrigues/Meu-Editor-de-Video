// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Text.Json;
using MeuEditorDeVideo.Core.AI;
using MeuEditorDeVideo.Domain.Model;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace MeuEditorDeVideo.AIEngine.Vision;

/// <summary>
/// Acompanhamento de objeto do SAM 2.1 Tiny com banco de memória (exportação ONNX com módulos de vídeo). O quadro semente recebe
/// a forma aceita pelo usuário; a cada quadro seguinte: codificador → atenção de memória (7 blocos de 4096 tokens: o quadro
/// condicionante e até 6 recentes, mais 16 ponteiros do objeto) → decodificador → codificador de memória, que alimenta o banco.
/// A disposição do banco e das codificações temporais segue o cartão do modelo e foi validada contra a referência em PyTorch.
/// </summary>
public sealed class Sam2VideoTracker
{
    private const int Tokens = 4096, MemDim = 64, MemoryBlocks = 7, MaxRecent = 6, MaxPointers = 16, FeatureDim = 256;
    private const int MemoryTokens = MemoryBlocks * Tokens + MaxPointers * 4; // 28736

    private readonly Sam2Segmenter _segmenter;
    private readonly InferenceSession _memoryEncoder, _memoryAttention, _pointerTpos;
    private readonly float[] _temporalPe; // [7, 64]

    public Sam2VideoTracker(Sam2Segmenter segmenter, InferenceSession memoryEncoder, InferenceSession memoryAttention,
        InferenceSession pointerTpos, string constantsPath)
    {
        _segmenter = segmenter;
        _memoryEncoder = memoryEncoder;
        _memoryAttention = memoryAttention;
        _pointerTpos = pointerTpos;
        var pe = new List<float>();
        void Flat(JsonElement e)
        {
            if (e.ValueKind == JsonValueKind.Array) foreach (var x in e.EnumerateArray()) Flat(x);
            else pe.Add(e.GetSingle());
        }
        using var doc = JsonDocument.Parse(File.ReadAllText(constantsPath));
        Flat(doc.RootElement.GetProperty("memory_temporal_positional_encoding"));
        if (pe.Count != MemoryBlocks * MemDim) throw new InvalidDataException("constants.json do SAM 2 inválido.");
        _temporalPe = [.. pe];
    }

    private sealed record Memory(int Position, float[] Tokens, float[] Pos, float[] Pointer);

    public IReadOnlyList<SmartTrackedFrame> Track(SmartTrackRequest request, IProgress<double>? progress, CancellationToken ct)
    {
        var seedFrame = request.GetFrame(request.SeedIndex) ?? throw new InvalidOperationException("Não foi possível ler o quadro do clipe.");
        var seed = _segmenter.Encode(seedFrame);
        var interior = MaskContour.InteriorPoints(request.SeedOutline);
        if (interior.Count == 0) throw new InvalidOperationException("O contorno da máscara é pequeno demais para acompanhar.");
        // O ponteiro do objeto vem do decodificador com pontos dentro da forma; a memória, da forma exata que o usuário aceitou.
        var seedDecode = _segmenter.DecodeFull(seed.F0, seed.F1, seed.F2NoMemory, interior);
        var seedMask = MaskContour.Rasterize(request.SeedOutline, Sam2Segmenter.Size);
        var (seedTokens, seedPos) = EncodeMemory(seed.F2, seedMask, seedDecode.ObjectScore, binarize: true);
        var conditioning = new Memory(0, seedTokens, seedPos, seedDecode.ObjectPointer);

        var recent = new List<Memory>();
        var previousShot = SceneCutDetector.Signature(seedFrame);
        var results = new List<SmartTrackedFrame>(request.Indices.Count);
        var total = Math.Min(request.Indices.Count + 1, MaxPointers);
        for (var step = 0; step < request.Indices.Count; step++)
        {
            ct.ThrowIfCancellationRequested();
            var index = request.Indices[step];
            var frame = request.GetFrame(index);
            if (frame is null)
            {
                results.Add(new SmartTrackedFrame(index, null, false, 0));
                progress?.Report((step + 1.0) / request.Indices.Count);
                continue;
            }
            var shot = SceneCutDetector.Signature(frame);
            if (SceneCutDetector.IsCut(previousShot, shot)) break; // outro plano: o objeto não continua aqui, e seguir só arrastaria a máscara para outra coisa
            previousShot = shot;
            var position = step + 1; // distância ao quadro semente em quadros processados (o modelo espera quadros consecutivos)
            var f = _segmenter.Encode(frame);
            var conditioned = Attend(f, conditioning, recent, position, total);
            var d = _segmenter.DecodeFull(f.F0, f.F1, conditioned, null);
            var outline = d.ObjectScore > 0 ? MaskContour.FromLogits(d.Mask, Sam2Segmenter.Size, d.Score, maxPoints: 240) : null;
            if (outline is null)
            {
                results.Add(new SmartTrackedFrame(index, null, false, d.Score)); // objeto ausente: a memória não aprende com este quadro
            }
            else
            {
                results.Add(new SmartTrackedFrame(index, outline.Points, true, d.Score));
                var (tokens, pos) = EncodeMemory(f.F2, d.Mask, d.ObjectScore, binarize: false);
                recent.Add(new Memory(position, tokens, pos, d.ObjectPointer));
                if (recent.Count > MaxPointers) recent.RemoveAt(0);
            }
            progress?.Report((step + 1.0) / request.Indices.Count);
        }
        return results;
    }

    private (float[] Tokens, float[] Pos) EncodeMemory(float[] feats2, float[] highResMask, float objectScore, bool binarize)
    {
        using var run = _memoryEncoder.Run([
            NamedOnnxValue.CreateFromTensor("feats2", new DenseTensor<float>(feats2, [1, FeatureDim, 64, 64])),
            NamedOnnxValue.CreateFromTensor("high_res_mask", new DenseTensor<float>(highResMask, [1, 1, Sam2Segmenter.Size, Sam2Segmenter.Size])),
            NamedOnnxValue.CreateFromTensor("object_score_logits", new DenseTensor<float>(new[] { objectScore }, new[] { 1, 1 })),
            NamedOnnxValue.CreateFromTensor("binarize", new DenseTensor<float>(new[] { binarize ? 1f : 0f }, new int[0]))]);
        return (run.First(v => v.Name == "memory_tokens").AsTensor<float>().ToArray(), run.First(v => v.Name == "memory_pos").AsTensor<float>().ToArray());
    }

    /// <summary>Características do quadro condicionadas pelo banco de memória.</summary>
    private float[] Attend(Sam2Segmenter.Features f, Memory conditioning, List<Memory> recent, int position, int totalFrames)
    {
        // 7 blocos: o condicionante (linha 6 da codificação temporal) e os recentes, do mais novo ao mais velho (linha 6 − distância);
        // o que faltar repete o mais novo.
        var blocks = new List<(float[] Tokens, float[] Pos, int Row)> { (conditioning.Tokens, conditioning.Pos, MemoryBlocks - 1) };
        var newest = recent.AsEnumerable().Reverse().Take(MaxRecent).ToList();
        foreach (var m in newest) blocks.Add((m.Tokens, m.Pos, Math.Clamp(MemoryBlocks - 1 - (position - m.Position), 0, MemoryBlocks - 1)));
        while (blocks.Count < MemoryBlocks) blocks.Add(newest.Count > 0 ? blocks[1] : blocks[0]);

        var memory = new float[MemoryTokens * MemDim];
        var memoryPos = new float[MemoryTokens * MemDim];
        for (var b = 0; b < MemoryBlocks; b++)
        {
            Array.Copy(blocks[b].Tokens, 0, memory, b * Tokens * MemDim, Tokens * MemDim);
            var row = blocks[b].Row * MemDim;
            for (var t = 0; t < Tokens; t++)
                for (var c = 0; c < MemDim; c++)
                    memoryPos[(b * Tokens + t) * MemDim + c] = blocks[b].Pos[t * MemDim + c] + _temporalPe[row + c];
        }

        // Ponteiros do objeto (até 16): o condicionante e os recentes; cada um vira 4 tokens de 64 com a codificação do seu afastamento.
        var pointers = new List<(float[] Pointer, int Position)> { (conditioning.Pointer, conditioning.Position) };
        pointers.AddRange(newest.Select(m => (m.Pointer, m.Position)));
        pointers = [.. pointers.Take(MaxPointers)];
        while (pointers.Count < MaxPointers) pointers.Add(pointers[^1]);
        var normalizer = Math.Max(1, Math.Min(totalFrames, MaxPointers) - 1);
        var diffs = pointers.Select(p => (float)(position - p.Position) / normalizer).ToArray();
        using var tp = _pointerTpos.Run([NamedOnnxValue.CreateFromTensor(_pointerTpos.InputMetadata.Keys.First(), new DenseTensor<float>(diffs, [diffs.Length]))]);
        var pointerPos = tp.First().AsTensor<float>().ToArray();
        for (var p = 0; p < MaxPointers; p++)
            for (var k = 0; k < 4; k++)
            {
                var token = MemoryBlocks * Tokens + p * 4 + k;
                Array.Copy(pointers[p].Pointer, k * MemDim, memory, token * MemDim, MemDim);
                Array.Copy(pointerPos, p * MemDim, memoryPos, token * MemDim, MemDim);
            }

        using var run = _memoryAttention.Run([
            NamedOnnxValue.CreateFromTensor("current_vision_features", new DenseTensor<float>(ToSequence(f.F2), [Tokens, 1, FeatureDim])),
            NamedOnnxValue.CreateFromTensor("current_vision_position_embeddings", new DenseTensor<float>(ToSequence(f.PositionEmbedding), [Tokens, 1, FeatureDim])),
            NamedOnnxValue.CreateFromTensor("memory", new DenseTensor<float>(memory, [MemoryTokens, 1, MemDim])),
            NamedOnnxValue.CreateFromTensor("memory_pos", new DenseTensor<float>(memoryPos, [MemoryTokens, 1, MemDim]))]);
        return run.First().AsTensor<float>().ToArray();
    }

    /// <summary>[1, 256, 64, 64] → [4096, 1, 256]: um token por posição da grade.</summary>
    private static float[] ToSequence(float[] chw)
    {
        var o = new float[Tokens * FeatureDim];
        for (var c = 0; c < FeatureDim; c++)
            for (var s = 0; s < Tokens; s++) o[s * FeatureDim + c] = chw[c * Tokens + s];
        return o;
    }
}
