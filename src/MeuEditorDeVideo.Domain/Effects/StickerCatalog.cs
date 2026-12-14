// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.Domain.Model;

namespace MeuEditorDeVideo.Domain.Effects;

/// <summary>
/// Sticker 2D (SVG embutido em <c>resources/stickers-svg/&lt;Id&gt;.svg</c>). O <see cref="Id"/> é estável: nunca o renomeie nem
/// reordene a lista (só acrescente). <see cref="Anchor"/> é o ponto do rosto sugerido ao ancorar.
/// </summary>
public sealed record StickerDefinition(string Id, string Name, string Symbol, FaceAnchorPoint Anchor);

/// <summary>Stickers próprios do aplicativo (aba Elementos › Stickers).</summary>
public static class StickerCatalog
{
    public const string Credit = "Autoria: Meu Editor de Vídeo, GPL-3.0-or-later";

    /// <summary>Categoria da biblioteca de mídia em que os stickers importados ficam.</summary>
    public const string Category = "Stickers";

    public static IReadOnlyList<StickerDefinition> All { get; } =
    [
        new("estrela", "Estrela", "⭐", FaceAnchorPoint.Forehead),
        new("coracao", "Coração", "❤", FaceAnchorPoint.Forehead),
        new("chama", "Chama", "🔥", FaceAnchorPoint.Forehead),
        new("raio", "Raio", "⚡", FaceAnchorPoint.Forehead),
        new("coroa-pequena", "Coroa pequena", "👑", FaceAnchorPoint.Forehead),
        new("oculos-de-coracao", "Óculos de coração", "😍", FaceAnchorPoint.EyesCenter),
        new("labios", "Lábios", "💋", FaceAnchorPoint.Mouth),
        new("balao-de-fala", "Balão de fala", "💬", FaceAnchorPoint.Forehead),
        new("balao-de-pensamento", "Balão de pensamento", "💭", FaceAnchorPoint.Forehead),
        new("seta", "Seta", "➡", FaceAnchorPoint.Nose),
        new("exclamacao", "Ponto de exclamação", "❗", FaceAnchorPoint.Forehead),
        new("brilho", "Brilho", "✨", FaceAnchorPoint.LeftCheek),
        new("nuvem", "Nuvem", "☁", FaceAnchorPoint.Forehead),
        new("lagrima", "Lágrima", "💧", FaceAnchorPoint.LeftEye),
    ];

    public static StickerDefinition? Find(string id) => All.FirstOrDefault(s => s.Id == id);
}
