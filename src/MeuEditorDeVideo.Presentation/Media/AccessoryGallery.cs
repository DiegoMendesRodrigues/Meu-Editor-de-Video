// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.AIEngine.Vision;
using MeuEditorDeVideo.Core.Media;
using MeuEditorDeVideo.Domain.Effects;

namespace MeuEditorDeVideo.Presentation.Media;

/// <summary>Um acessório da galeria do efeito "Acessórios no rosto" (índice = valor do parâmetro "accessory").</summary>
public sealed record AccessoryChoice(int Index, string Id, string Name, BgraImage? Thumbnail)
{
    public override string ToString() => Name;
}

/// <summary>
/// Miniaturas dos acessórios: o próprio SVG desenhado sobre um fundo neutro (não há quadro de vídeo com rosto embutido;
/// por isso "ai.accessory" fica em resources/previews/sem-miniatura.txt). Geradas uma vez e mantidas em cache.
/// </summary>
public static class AccessoryGallery
{
    public const int Width = 96;
    public const int Height = 64;

    private static readonly Lazy<IReadOnlyList<AccessoryChoice>> All = new(() =>
        [.. AccessoryCatalog.All.Select((a, i) => new AccessoryChoice(i, a.Id, a.Name, AccessorySvgs.Thumbnail(a.Id, Width, Height)))]);

    public static IReadOnlyList<AccessoryChoice> Choices => All.Value;
}
