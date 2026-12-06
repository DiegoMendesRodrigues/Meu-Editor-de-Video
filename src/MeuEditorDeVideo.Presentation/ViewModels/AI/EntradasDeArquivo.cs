// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Presentation.ViewModels.AI;

/// <summary>
/// Arquivos de entrada (imagem, vídeo, áudio) que o usuário escolhe nos campos de arquivo do formulário de um endpoint da nuvem.
/// O valor do campo guarda um caminho por linha; aqui cada caminho vira um <see cref="AiInputAsset"/> com o tipo de mídia decidido
/// pela extensão E conferido pelos primeiros bytes do arquivo (um arquivo renomeado é recusado), e com o tamanho real. O caminho
/// nunca sai do aplicativo: o pedido ao provedor leva só o nome do arquivo.
/// </summary>
public static class EntradasDeArquivo
{
    private static readonly Dictionary<string, string> MimeByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg", [".png"] = "image/png", [".webp"] = "image/webp", [".gif"] = "image/gif",
        [".bmp"] = "image/bmp", [".tif"] = "image/tiff", [".tiff"] = "image/tiff", [".heic"] = "image/heic", [".heif"] = "image/heif",
        [".mp4"] = "video/mp4", [".mov"] = "video/quicktime", [".webm"] = "video/webm",
        [".mp3"] = "audio/mpeg", [".wav"] = "audio/wav",
    };

    /// <summary>Filtro do seletor de arquivos (formato do <c>IDialogService</c>: "Texto (*.a;*.b)|*.a;*.b") para os tipos aceitos pelo campo.</summary>
    public static string FileFilter(IReadOnlyList<string> kinds)
    {
        var wanted = kinds.Count == 0 ? ["image", "video", "audio"] : kinds;
        var extensions = MimeByExtension.Where(e => wanted.Contains(KindOf(e.Value))).Select(e => "*" + e.Key).ToList();
        var pattern = string.Join(';', extensions);
        return $"{Describe(wanted)} ({pattern})|{pattern}";
    }

    /// <summary>Filtro do seletor para um campo: só as extensões dos tipos que o provedor aceita (quando o catálogo os declara).</summary>
    public static string FileFilter(CloudEndpointParameter parameter)
    {
        if (parameter.MediaTypes.Count == 0) return FileFilter(parameter.AssetKinds);
        var extensions = MimeByExtension.Where(e => parameter.MediaTypes.Contains(e.Value)).Select(e => "*" + e.Key).ToList();
        var pattern = string.Join(';', extensions);
        return $"{Describe(parameter.AssetKinds)} ({pattern})|{pattern}";
    }

    /// <summary>O campo aceita este caminho? Confere a extensão contra os tipos declarados no catálogo (sem declaração, aceita todos os do tipo).</summary>
    public static bool Accepts(CloudEndpointParameter parameter, string path)
    {
        if (!MimeByExtension.TryGetValue(Path.GetExtension(path), out var mime)) return false;
        if (parameter.AssetKinds.Count > 0 && !parameter.AssetKinds.Contains(KindOf(mime))) return false;
        return parameter.MediaTypes.Count == 0 || parameter.MediaTypes.Contains(mime);
    }

    /// <summary>Nome dos tipos aceitos em linguagem comum, para o seletor e para a dica do campo.</summary>
    public static string Describe(IReadOnlyList<string> kinds)
    {
        var names = kinds.Select(k => k switch { "image" => "imagem", "video" => "vídeo", "audio" => "áudio", _ => k }).ToList();
        return names.Count == 0 ? "arquivo" : string.Join(" ou ", names);
    }

    public static IReadOnlyList<string> Paths(string value) =>
        value.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>
    /// Resolve os campos de arquivo preenchidos em <paramref name="values"/>. Devolve os arquivos prontos para o envio ou a mensagem
    /// do primeiro problema (arquivo ausente, vazio, de tipo que o campo não aceita ou cujo conteúdo não confere com a extensão).
    /// </summary>
    public static (IReadOnlyList<AiInputAsset> Assets, string? Error) Resolve(CloudEndpoint endpoint, IReadOnlyDictionary<string, string> values, bool hashContent = false)
    {
        var assets = new List<AiInputAsset>();
        foreach (var parameter in endpoint.Parameters.Where(p => p.Type == CloudParameterType.Asset))
        {
            if (!values.TryGetValue(parameter.Name, out var raw) || string.IsNullOrWhiteSpace(raw)) continue;
            foreach (var path in Paths(raw))
            {
                var name = Path.GetFileName(path);
                if (!File.Exists(path)) return ([], $"O arquivo \"{name}\" não foi encontrado.");
                if (!MimeByExtension.TryGetValue(Path.GetExtension(path), out var mime))
                    return ([], $"O tipo do arquivo \"{name}\" não é aceito para envio.");
                if (parameter.AssetKinds.Count > 0 && !parameter.AssetKinds.Contains(KindOf(mime)))
                    return ([], $"O campo \"{parameter.Name}\" aceita só {Describe(parameter.AssetKinds)}; \"{name}\" não é.");
                if (parameter.MediaTypes.Count > 0 && !parameter.MediaTypes.Contains(mime))
                    return ([], $"O campo \"{parameter.Name}\" não aceita arquivos {Path.GetExtension(path).ToUpperInvariant()}; aceita: {string.Join(", ", AcceptedExtensions(parameter))}.");
                long size;
                byte[] header;
                string? hash = null;
                try
                {
                    size = new FileInfo(path).Length;
                    using var stream = File.OpenRead(path);
                    header = new byte[16];
                    header = header[..stream.Read(header, 0, header.Length)];
                    // Com o hash do conteúdo, uma troca do arquivo por outro de mesmo tamanho depois da autorização é percebida.
                    if (hashContent)
                    {
                        stream.Position = 0;
                        hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream));
                    }
                }
                catch (IOException)
                {
                    return ([], $"Não foi possível ler o arquivo \"{name}\".");
                }
                catch (UnauthorizedAccessException)
                {
                    return ([], $"Não foi possível ler o arquivo \"{name}\".");
                }
                if (size <= 0) return ([], $"O arquivo \"{name}\" está vazio.");
                if (!MatchesContent(mime, header)) return ([], $"O conteúdo de \"{name}\" não corresponde ao tipo indicado pela extensão.");
                var captured = path;
                assets.Add(new AiInputAsset(parameter.Name, name, mime, size,
                    hash is null ? () => File.OpenRead(captured) : () => new VerifiedReadStream(File.OpenRead(captured), hash), hash));
            }
        }
        return (assets, null);
    }

    private static string KindOf(string mime) => mime.Split('/')[0];

    private static IEnumerable<string> AcceptedExtensions(CloudEndpointParameter parameter) =>
        MimeByExtension.Where(e => parameter.MediaTypes.Contains(e.Value)).Select(e => e.Key.TrimStart('.').ToUpperInvariant()).Distinct();

    /// <summary>
    /// Lê o arquivo e, ao chegar ao fim, confere o hash do que foi lido com o do que o usuário autorizou. Se o arquivo mudou no meio do
    /// caminho, a leitura termina com erro e o adaptador interrompe o envio (e apaga o que já tinha subido).
    /// </summary>
    private sealed class VerifiedReadStream(Stream inner, string expectedHash) : Stream
    {
        private readonly System.Security.Cryptography.IncrementalHash _hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
        private bool _verified;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => inner.Length;
        public override long Position { get => inner.Position; set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

        public override int Read(Span<byte> buffer) => Seen(buffer, inner.Read(buffer));

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            var read = await inner.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
            return Seen(buffer.Span, read);
        }

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
            ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

        private int Seen(Span<byte> buffer, int read)
        {
            if (read > 0) _hash.AppendData(buffer[..read]);
            else if (!_verified)
            {
                _verified = true;
                if (!string.Equals(Convert.ToHexString(_hash.GetHashAndReset()), expectedHash, StringComparison.OrdinalIgnoreCase))
                    throw new IOException("O arquivo mudou depois da autorização do envio.");
            }
            return read;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                inner.Dispose();
                _hash.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>Assinatura dos primeiros bytes: o tipo declarado pela extensão precisa ser o conteúdo real.</summary>
    public static bool MatchesContent(string mime, ReadOnlySpan<byte> b)
    {
        static bool Starts(ReadOnlySpan<byte> data, params byte[] prefix) => data.Length >= prefix.Length && data[..prefix.Length].SequenceEqual(prefix);
        static bool Tag(ReadOnlySpan<byte> data, int offset, string tag) =>
            data.Length >= offset + tag.Length && System.Text.Encoding.ASCII.GetString(data.Slice(offset, tag.Length)) == tag;
        return mime switch
        {
            "image/png" => Starts(b, 0x89, 0x50, 0x4E, 0x47),
            "image/jpeg" => Starts(b, 0xFF, 0xD8, 0xFF),
            "image/webp" => Tag(b, 0, "RIFF") && Tag(b, 8, "WEBP"),
            "image/gif" => Tag(b, 0, "GIF8"),
            "image/bmp" => Tag(b, 0, "BM"),
            "image/tiff" => Starts(b, 0x49, 0x49, 0x2A, 0x00) || Starts(b, 0x4D, 0x4D, 0x00, 0x2A),
            "image/heic" or "image/heif" => Tag(b, 4, "ftyp"),
            "video/mp4" => Tag(b, 4, "ftyp"),
            "video/quicktime" => Tag(b, 4, "ftyp") || Tag(b, 4, "moov") || Tag(b, 4, "mdat") || Tag(b, 4, "wide") || Tag(b, 4, "free"),
            "video/webm" => Starts(b, 0x1A, 0x45, 0xDF, 0xA3),
            "audio/mpeg" => Tag(b, 0, "ID3") || (b.Length >= 2 && b[0] == 0xFF && (b[1] & 0xE0) == 0xE0),
            "audio/wav" => Tag(b, 0, "RIFF") && Tag(b, 8, "WAVE"),
            _ => false,
        };
    }
}
