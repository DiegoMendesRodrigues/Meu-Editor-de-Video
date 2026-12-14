// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Domain.Effects;

/// <summary>Ponto do rosto em que um acessório é preso (malha de 478 pontos do Face Mesh).</summary>
public enum AccessoryAnchor
{
    /// <summary>Óculos: centro dos olhos, largura pela distância entre os cantos externos dos olhos.</summary>
    Eyes,

    /// <summary>Chapéu, coroa, boné, orelhas: sobre o topo da testa, largura pela largura do rosto.</summary>
    Crown,

    /// <summary>Faixa/bandana: no meio da testa.</summary>
    Forehead,

    /// <summary>Bigode: entre a base do nariz e o lábio superior.</summary>
    Mustache,

    /// <summary>Barba: em volta da boca e do queixo.</summary>
    Beard,

    /// <summary>Nariz de palhaço: ponta do nariz.</summary>
    Nose,

    /// <summary>Máscara de olhos (herói): região dos olhos.</summary>
    EyeMask,
}

/// <summary>
/// Acessório 2D (SVG embutido em <c>resources/accessories/&lt;Id&gt;.svg</c>). O <see cref="Id"/> é gravado no projeto
/// indiretamente (índice na lista) e no arquivo travado pelos testes: nunca o renomeie nem reordene a lista (só acrescente).
/// </summary>
/// <param name="WidthFactor">Largura do desenho = medida do rosto da âncora × este fator (ver <c>AccessoryAnchors</c>).</param>
/// <param name="PivotY">Fração da altura do desenho (0 = topo, 1 = base) que fica sobre o ponto de âncora.</param>
public sealed record AccessoryDefinition(string Id, string Name, AccessoryAnchor Anchor, string Category, double WidthFactor, double PivotY);

/// <summary>Biblioteca de acessórios 2D do efeito "Acessórios no rosto" (<see cref="EffectCatalog.Accessory"/>).</summary>
public static class AccessoryCatalog
{
    public const string Credit = "Autoria: Meu Editor de Vídeo, GPL-3.0-or-later";

    /// <summary>A ordem é gravada nos projetos (parâmetro "accessory" = índice): só acrescente ao final.</summary>
    public static IReadOnlyList<AccessoryDefinition> All { get; } =
    [
        new("oculos-redondos", "Óculos redondos", AccessoryAnchor.Eyes, "Óculos", 1.55, 0.5),
        new("oculos-quadrados", "Óculos quadrados", AccessoryAnchor.Eyes, "Óculos", 1.55, 0.5),
        new("oculos-de-sol", "Óculos de sol", AccessoryAnchor.Eyes, "Óculos", 1.6, 0.5),
        new("oculos-nerd", "Óculos de nerd", AccessoryAnchor.Eyes, "Óculos", 1.55, 0.5),
        new("chapeu-de-festa", "Chapéu de festa", AccessoryAnchor.Crown, "Cabeça", 0.55, 0.97),
        new("cartola", "Cartola", AccessoryAnchor.Crown, "Cabeça", 1.0, 0.94),
        new("bone", "Boné", AccessoryAnchor.Crown, "Cabeça", 1.15, 0.92),
        new("coroa", "Coroa", AccessoryAnchor.Crown, "Cabeça", 0.85, 0.95),
        new("orelhas-de-gato", "Orelhas de gato", AccessoryAnchor.Crown, "Cabeça", 1.05, 0.9),
        new("orelhas-de-coelho", "Orelhas de coelho", AccessoryAnchor.Crown, "Cabeça", 0.9, 0.97),
        new("bandana", "Faixa (bandana)", AccessoryAnchor.Forehead, "Cabeça", 1.05, 0.5),
        new("bigode", "Bigode", AccessoryAnchor.Mustache, "Pelos do rosto", 1.7, 0.5),
        new("barba", "Barba", AccessoryAnchor.Beard, "Pelos do rosto", 1.0, 0.48),
        new("nariz-de-palhaco", "Nariz de palhaço", AccessoryAnchor.Nose, "Nariz", 1.5, 0.5),
        new("mascara-de-heroi", "Máscara de herói", AccessoryAnchor.EyeMask, "Máscaras", 1.5, 0.5),
    ];

    public static IReadOnlyList<string> Names { get; } = [.. All.Select(a => a.Name)];

    public static AccessoryDefinition? Find(string id) => All.FirstOrDefault(a => a.Id == id);

    /// <summary>Acessório do índice gravado no efeito (índice fora da lista vira o primeiro).</summary>
    public static AccessoryDefinition FromIndex(double index) => All[Math.Clamp((int)Math.Round(index), 0, All.Count - 1)];
}
