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
    public static (IReadOnlyList<AiInputAsset> Assets, string? Error) Resolve(CloudEndpoint endpoint, IReadOnlyDictionary<string, string> values)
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
                long size;
                byte[] header;
                try
                {
                    size = new FileInfo(path).Length;
                    using var stream = File.OpenRead(path);
                    header = new byte[16];
                    header = header[..stream.Read(header, 0, header.Length)];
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
                assets.Add(new AiInputAsset(parameter.Name, name, mime, size, () => File.OpenRead(captured)));
            }
        }
        return (assets, null);
    }

    private static string KindOf(string mime) => mime.Split('/')[0];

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
