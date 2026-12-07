// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Application.Media;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.Application.AI;

/// <summary>Arquivo recebido de um provedor que não passou na validação. A mensagem é segura para mostrar ao usuário.</summary>
public sealed class GeneratedMediaRejectedException(string message) : Exception(message);

/// <summary>
/// Valida um arquivo baixado de um provedor (conteúdo não confiável): precisa estar DENTRO da pasta de destino (sem fuga por
/// caminho), ter extensão permitida, o tipo real (bytes iniciais) coerente com a extensão e com o tipo declarado, e tamanho dentro do limite.
/// Nada é executado.
/// </summary>
public static class GeneratedMediaValidator
{
    public const long MaxImageBytes = 100L * 1024 * 1024;
    public const long MaxAudioBytes = 200L * 1024 * 1024;
    public const long MaxVideoBytes = 4L * 1024 * 1024 * 1024;

    private enum Sig { Png, Jpeg, Webp, Gif, Mp4, Webm, Mp3, Wav, Ogg, Flac, Unknown }

    private static readonly Dictionary<string, (Sig Signature, MediaKind Kind)> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        [".png"] = (Sig.Png, MediaKind.Image),
        [".jpg"] = (Sig.Jpeg, MediaKind.Image),
        [".jpeg"] = (Sig.Jpeg, MediaKind.Image),
        [".webp"] = (Sig.Webp, MediaKind.Image),
        [".gif"] = (Sig.Gif, MediaKind.AnimatedGif),
        [".mp4"] = (Sig.Mp4, MediaKind.Video),
        [".mov"] = (Sig.Mp4, MediaKind.Video),
        [".m4a"] = (Sig.Mp4, MediaKind.Audio),
        [".webm"] = (Sig.Webm, MediaKind.Video),
        [".mp3"] = (Sig.Mp3, MediaKind.Audio),
        [".wav"] = (Sig.Wav, MediaKind.Audio),
        [".ogg"] = (Sig.Ogg, MediaKind.Audio),
        [".flac"] = (Sig.Flac, MediaKind.Audio),
    };

    private static readonly Dictionary<string, string[]> MimeExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/png"] = [".png"], ["image/jpeg"] = [".jpg", ".jpeg"], ["image/webp"] = [".webp"], ["image/gif"] = [".gif"],
        ["video/mp4"] = [".mp4", ".mov"], ["video/quicktime"] = [".mov", ".mp4"], ["video/webm"] = [".webm"],
        ["audio/mpeg"] = [".mp3"], ["audio/mp3"] = [".mp3"], ["audio/wav"] = [".wav"], ["audio/x-wav"] = [".wav"], ["audio/wave"] = [".wav"],
        ["audio/ogg"] = [".ogg"], ["audio/flac"] = [".flac"], ["audio/mp4"] = [".m4a"], ["audio/x-m4a"] = [".m4a"],
    };

    /// <summary>Confere que o arquivo está DENTRO da pasta de destino, sem atalhos, e que existe. Devolve o caminho completo.</summary>
    private static string ResolveInside(ProviderResult result, string destinationDirectory)
    {
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(destinationDirectory)) + Path.DirectorySeparatorChar;
        string full;
        try { full = Path.GetFullPath(result.LocalPath); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            throw new GeneratedMediaRejectedException("O caminho do arquivo recebido é inválido.");
        }
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!full.StartsWith(root, comparison)) throw new GeneratedMediaRejectedException("O arquivo recebido está fora da pasta de resultados e foi recusado.");
        if (new FileInfo(full).LinkTarget is not null) throw new GeneratedMediaRejectedException("O arquivo recebido é um atalho e foi recusado.");
        // As pastas entre a raiz de resultados e o arquivo também não podem ser atalhos ou junções: o caminho "dentro da pasta" apontaria para fora.
        for (var dir = new DirectoryInfo(Path.GetDirectoryName(full)!); dir is not null && dir.FullName.Length + 1 > root.Length; dir = dir.Parent)
            if (dir.LinkTarget is not null || dir.Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new GeneratedMediaRejectedException("O arquivo recebido está dentro de um atalho de pasta e foi recusado.");
        if (!File.Exists(full)) throw new GeneratedMediaRejectedException("O arquivo recebido não foi encontrado.");

        return full;
    }

    /// <summary>Valida e devolve o caminho completo e o tipo de mídia esperado. Lança <see cref="GeneratedMediaRejectedException"/>.</summary>
    public static (string FullPath, MediaKind Kind) Validate(ProviderResult result, string destinationDirectory)
    {
        var full = ResolveInside(result, destinationDirectory);
        var extension = Path.GetExtension(full);
        if (!Allowed.TryGetValue(extension, out var expected)) throw new GeneratedMediaRejectedException($"O tipo de arquivo \"{extension}\" não é aceito.");

        var size = new FileInfo(full).Length;
        if (size == 0) throw new GeneratedMediaRejectedException("O arquivo recebido está vazio.");
        var limit = expected.Kind switch { MediaKind.Video => MaxVideoBytes, MediaKind.Audio => MaxAudioBytes, _ => MaxImageBytes };
        if (size > limit) throw new GeneratedMediaRejectedException("O arquivo recebido é maior do que o limite permitido.");
        if (result.SizeBytes > 0 && result.SizeBytes != size) throw new GeneratedMediaRejectedException("O download ficou incompleto: o tamanho não confere.");

        var header = new byte[16];
        int read;
        using (var fs = File.OpenRead(full)) read = fs.Read(header, 0, header.Length);
        if (Detect(header.AsSpan(0, read)) != expected.Signature)
            throw new GeneratedMediaRejectedException("O conteúdo do arquivo não corresponde ao tipo indicado pela extensão.");

        if (!string.IsNullOrWhiteSpace(result.DeclaredMediaType))
        {
            var mime = result.DeclaredMediaType.Split(';')[0].Trim();
            if (MimeExtensions.TryGetValue(mime, out var extensions) && !extensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                throw new GeneratedMediaRejectedException("O tipo declarado pelo provedor não corresponde ao arquivo.");
        }
        return (full, expected.Kind);
    }

    /// <summary>Nome do tipo de um resultado de texto (um roteiro, uma legenda): não é mídia, fica na biblioteca como arquivo .txt.</summary>
    public const string TextKind = "Texto";

    /// <summary>Limite de um resultado de texto: bem acima de qualquer resposta de modelo (máximo de 8.192 tokens).</summary>
    public const long MaxTextBytes = 1024 * 1024;

    /// <summary>O arquivo é um resultado de texto (extensão .txt)?</summary>
    public static bool IsText(string? path) => string.Equals(Path.GetExtension(path ?? ""), ".txt", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Valida um resultado de mídia ou de texto e devolve o caminho e o nome do tipo (<see cref="MediaKind"/> ou <see cref="TextKind"/>).
    /// Texto: dentro da pasta, sem atalhos, não vazio, até <see cref="MaxTextBytes"/> e UTF-8 válido, sem caracteres de controle (exceto quebras e tabulação).
    /// </summary>
    public static (string FullPath, string Kind) ValidateAny(ProviderResult result, string destinationDirectory)
    {
        if (!IsText(result.LocalPath))
        {
            var (path, kind) = Validate(result, destinationDirectory);
            return (path, kind.ToString());
        }
        var full = ResolveInside(result, destinationDirectory);
        var size = new FileInfo(full).Length;
        if (size == 0) throw new GeneratedMediaRejectedException("O arquivo recebido está vazio.");
        if (size > MaxTextBytes) throw new GeneratedMediaRejectedException("O arquivo recebido é maior do que o limite permitido.");
        if (result.SizeBytes > 0 && result.SizeBytes != size) throw new GeneratedMediaRejectedException("O download ficou incompleto: o tamanho não confere.");
        ReadText(full);
        return (full, TextKind);
    }

    /// <summary>Lê um resultado de texto já validado (UTF-8 estrito). Lança <see cref="GeneratedMediaRejectedException"/> se não for texto.</summary>
    public static string ReadText(string path)
    {
        string text;
        try { text = new System.Text.UTF8Encoding(false, true).GetString(File.ReadAllBytes(path)); }
        catch (System.Text.DecoderFallbackException) { throw new GeneratedMediaRejectedException("O conteúdo do arquivo não é um texto válido."); }
        if (text.Any(c => char.IsControl(c) && c is not ('\n' or '\r' or '\t')))
            throw new GeneratedMediaRejectedException("O conteúdo do arquivo não é um texto válido.");
        return text;
    }

    private static Sig Detect(ReadOnlySpan<byte> h)
    {
        static bool Starts(ReadOnlySpan<byte> data, params byte[] prefix) => data.Length >= prefix.Length && data[..prefix.Length].SequenceEqual(prefix);
        if (Starts(h, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A)) return Sig.Png;
        if (Starts(h, 0xFF, 0xD8, 0xFF)) return Sig.Jpeg;
        if (Starts(h, (byte)'G', (byte)'I', (byte)'F', (byte)'8')) return Sig.Gif;
        if (Starts(h, (byte)'R', (byte)'I', (byte)'F', (byte)'F') && h.Length >= 12)
        {
            var kind = h.Slice(8, 4);
            if (kind.SequenceEqual("WEBP"u8)) return Sig.Webp;
            if (kind.SequenceEqual("WAVE"u8)) return Sig.Wav;
        }
        if (h.Length >= 12 && h.Slice(4, 4).SequenceEqual("ftyp"u8)) return Sig.Mp4;
        if (Starts(h, 0x1A, 0x45, 0xDF, 0xA3)) return Sig.Webm;
        if (Starts(h, (byte)'I', (byte)'D', (byte)'3') || (h.Length >= 2 && h[0] == 0xFF && (h[1] & 0xE0) == 0xE0)) return Sig.Mp3;
        if (Starts(h, (byte)'O', (byte)'g', (byte)'g', (byte)'S')) return Sig.Ogg;
        if (Starts(h, (byte)'f', (byte)'L', (byte)'a', (byte)'C')) return Sig.Flac;
        return Sig.Unknown;
    }
}

/// <summary>
/// Leva o resultado baixado de um provedor para a biblioteca do projeto: valida o arquivo, importa pela infraestrutura de mídia
/// (análise técnica e miniaturas) e grava a origem na mídia. Não insere nada na linha do tempo (isso é uma ação do usuário).
/// </summary>
public sealed class GeneratedMediaImporter(IMediaImportService import)
{
    public const string Category = "IA (nuvem)";

    public async Task<MediaAsset> ImportAsync(
        AiJobRecord job, ProviderResult result, string destinationDirectory, string? prompt = null, CancellationToken cancellationToken = default)
    {
        var (path, _) = GeneratedMediaValidator.Validate(result, destinationDirectory);
        var origin = new AiOrigin
        {
            ProviderId = job.ProviderId ?? "", ModelId = job.ModelId, EndpointId = job.EndpointId, JobId = job.Id, CreatedAt = DateTimeOffset.UtcNow, Prompt = prompt,
        };
        var imported = await import.ImportAsync([path], Category, null, cancellationToken, origin).ConfigureAwait(false);
        if (imported.Imported.Count == 0)
            throw new GeneratedMediaRejectedException("O arquivo foi recebido, mas não pôde ser importado: " + string.Join("; ", imported.Failed.Select(f => f.Reason)));
        return imported.Imported[0];
    }
}
