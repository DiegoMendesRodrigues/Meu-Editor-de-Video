// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.IO;
using MeuEditorDeVideo.Core.Abstractions;

namespace MeuEditorDeVideo.Presentation.Media;

/// <summary>Stickers 2D embutidos (<c>resources/stickers-svg/*.svg</c>): lê o SVG do assembly e o grava numa pasta do usuário para importá-lo como mídia.</summary>
public static class StickerSvgs
{
    /// <summary>Texto SVG embutido do sticker, ou null se o id não existe.</summary>
    public static string? Source(string id)
    {
        using var stream = typeof(StickerSvgs).Assembly.GetManifestResourceStream($"stickers/{id}.svg");
        if (stream is null) return null;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>Pasta onde os SVGs são gravados (dados do usuário: o projeto referencia o arquivo, que não pode sumir com a limpeza do cache).</summary>
    public static string Folder(IAppPaths paths) => Path.Combine(paths.RoamingData, "stickers");

    /// <summary>Grava o SVG do sticker (se faltar ou diferir) e devolve o caminho; null se o id não existe.</summary>
    public static string? Extract(IAppPaths paths, string id)
    {
        if (Source(id) is not { } svg) return null;
        var folder = Folder(paths);
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, id + ".svg");
        if (!File.Exists(path) || File.ReadAllText(path) != svg) File.WriteAllText(path, svg);
        return path;
    }
}
