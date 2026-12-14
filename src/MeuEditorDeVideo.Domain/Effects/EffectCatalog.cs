// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using System.Globalization;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Domain.Effects;

public enum EffectCategory
{
    /// <summary>Correção e gradação de cor (RF090–RF100).</summary>
    Color,

    /// <summary>Efeitos visuais (RF086).</summary>
    Stylize,

    /// <summary>Remoção de fundo por cor (RF112–RF118).</summary>
    Key,

    /// <summary>Processamento de áudio: equalizador, compressor, redução de ruído e efeitos sonoros (RF123–RF125, RF131).</summary>
    Audio,

    /// <summary>Efeitos que dependem de um modelo de IA local (RF102–RF109, RF156). Inseridos pela aba IA.</summary>
    Ai,
}

public enum ParameterKind
{
    Slider,

    /// <summary>Lista de opções; o valor é o índice.</summary>
    Choice,

    /// <summary>Cor RGB 0–1 gravada em três parâmetros: chave.r, chave.g, chave.b.</summary>
    Color,

    /// <summary>Curva de tons (pontos 0–1) gravada como chave.n, chave.i.x, chave.i.y.</summary>
    Curve,

    /// <summary>Roda de cor: deslocamento cromático (chave.x, chave.y em −1…1) e luminância (chave.l).</summary>
    Wheel,
}

public sealed record EffectParameter(string Key, string Label, ParameterKind Kind, double Min = 0, double Max = 100, double Default = 0,
    string Unit = "", IReadOnlyList<string>? Options = null, (double R, double G, double B)? DefaultColor = null)
{
    /// <summary>
    /// O parâmetro pode ser animado por keyframes: só controles deslizantes contínuos (não escolhas, cores, curvas, rodas
    /// nem valores discretos como a semente do sorteio). Ver <c>EffectAnimation</c>.
    /// </summary>
    public bool Animatable { get; init; } = Kind == ParameterKind.Slider;
}

/// <param name="Family">Família da biblioteca de efeitos (<see cref="EffectFamilies"/>); vazia nos efeitos básicos mais antigos.</param>
public sealed record EffectDefinition(string Type, string Name, string Description, EffectCategory Category,
    IReadOnlyList<EffectParameter> Parameters, bool UsesResource = false, bool AffectsAlpha = false, string Family = "");

/// <summary>Famílias do catálogo visual (também são as categorias das galerias de efeitos prontos).</summary>
public static class EffectFamilies
{
    public const string ColorImage = "Cor e imagem";
    public const string Cinematic = "Cinematográficos";
    public const string Lighting = "Iluminação";
    public const string Glitch = "Distorção e glitch";
    public const string Ambient = "Partículas e ambiente";
    public const string Camera = "Movimento e câmera";
    public const string Compose = "Composição";
    public const string Artistic = "Transformação visual";

    public static IReadOnlyList<string> All { get; } = [ColorImage, Cinematic, Lighting, Glitch, Ambient, Camera, Compose, Artistic];
}

/// <summary>
/// Catálogo de efeitos (§10): definição dos parâmetros usada pela interface e pelo processamento de imagem.
/// Os valores ficam em <see cref="EffectInstance.Parameters"/>; ausentes = padrão.
/// </summary>
public static class EffectCatalog
{
    public const string ColorAdjust = "color.adjust";
    public const string WhiteBalance = "color.whitebalance";
    public const string Curves = "color.curves";
    public const string Wheels = "color.wheels";
    public const string Lut = "color.lut";
    public const string Hsl = "color.hsl";
    public const string Hdr = "color.hdr";

    /// <summary>Visão noturna: realça cenas escuras ou limpa cenas noturnas bem iluminadas (modo 0 = escura, 1 = iluminada).</summary>
    public const string NightView = "color.nightview";
    public const string CameraTrack = "ai.cameratrack";
    public const string ColorMatch = "color.match";
    public const string Lens = "fx.lens";

    /// <summary>Reenquadrar vídeo 360° (equirretangular) numa vista plana com direção, inclinação e campo de visão.</summary>
    public const string Reframe360 = "fx.reframe360";

    /// <summary>Proporções da vista do "Reenquadrar 360°" (largura/altura), na ordem das opções.</summary>
    public static readonly double[] Reframe360Aspects = [16 / 9.0, 9 / 16.0, 1, 4 / 3.0, 4 / 5.0];
    public const string VideoDenoise = "fx.denoise";
    public const string AudioVisualizer = "fx.audioviz";
    public const string FaceBlur = "ai.faceblur";
    public const string VoiceChanger = "audio.voice";

    /// <summary>Vozes prontas do "Mudar a voz": nome, semitons e robô (%).</summary>
    public static IReadOnlyList<(string Name, double Pitch, double Robot)> VoicePresets { get; } =
    [
        ("Personalizado", 0, 0), ("Grave", -5, 0), ("Agudo", 5, 0), ("Esquilo", 10, 0), ("Monstro", -10, 0), ("Robô", 0, 80),
    ];

    /// <summary>Faixas de cor do ajuste HSL: chave, nome e matiz central (graus).</summary>
    public static IReadOnlyList<(string Key, string Name, double Hue)> HslBands { get; } =
    [
        ("red", "Vermelho", 0), ("orange", "Laranja", 30), ("yellow", "Amarelo", 60), ("green", "Verde", 120),
        ("cyan", "Ciano", 180), ("blue", "Azul", 240), ("purple", "Roxo", 275), ("magenta", "Magenta", 310),
    ];

    private static IReadOnlyList<EffectParameter> HslParameters() =>
        HslBands.SelectMany(b => new EffectParameter[]
        {
            new(b.Key + ".h", b.Name + " · matiz", ParameterKind.Slider, -30, 30, 0, "°"),
            new(b.Key + ".s", b.Name + " · saturação", ParameterKind.Slider, -100, 100),
            new(b.Key + ".l", b.Name + " · luminância", ParameterKind.Slider, -100, 100),
        }).ToList();
    public const string Blur = "fx.blur";
    public const string Sharpen = "fx.sharpen";
    public const string Vignette = "fx.vignette";
    public const string Grayscale = "fx.grayscale";
    public const string Sepia = "fx.sepia";
    public const string Invert = "fx.invert";
    public const string Pixelate = "fx.pixelate";
    public const string Noise = "fx.noise";
    public const string Posterize = "fx.posterize";
    public const string Glow = "fx.glow";

    /// <summary>Duotone: mapeia a luminância entre uma cor das sombras e uma dos realces.</summary>
    public const string Duotone = "fx.duotone";

    /// <summary>Isolar cor: mantém uma faixa de matiz e dessatura o resto.</summary>
    public const string ColorIsolate = "fx.colorisolate";

    /// <summary>Tilt-shift: faixa nítida com desfoque gradual acima e abaixo (efeito miniatura).</summary>
    public const string TiltShift = "fx.tiltshift";

    /// <summary>Foco suave: véu luminoso e levemente desfocado sobre a imagem.</summary>
    public const string SoftFocus = "fx.softfocus";
    public const string ChromaKey = "key.chroma";
    public const string EdgeRefine = "edgeRefine";
    public const string AiBackground = "ai.background";
    public const string Beauty = "ai.beauty";
    public const string Makeup = "ai.makeup";

    /// <summary>Acessórios 2D (óculos, chapéus, bigode…) presos aos pontos do rosto (<see cref="AccessoryCatalog"/>).</summary>
    public const string Accessory = "ai.accessory";

    /// <summary>Looks prontos da maquiagem (índice = valor do parâmetro "look").</summary>
    public static IReadOnlyList<string> MakeupLooks { get; } = ["Nenhum", "Natural", "Glamour", "Noite", "Rosado"];
    public const string Equalizer = "audio.eq";
    public const string Compressor = "audio.compressor";
    public const string Denoise = "audio.denoise";
    public const string Echo = "audio.echo";
    public const string Reverb = "audio.reverb";
    public const string Telephone = "audio.telephone";
    public const string Distortion = "audio.distortion";

    public static IReadOnlyList<string> CurveChannels { get; } = ["master", "r", "g", "b"];

    public static IReadOnlyList<EffectDefinition> All { get; } =
    [
        new(ColorAdjust, "Ajustes de cor", "Exposição, brilho, contraste, saturação, temperatura, matiz, sombras e realces.", EffectCategory.Color,
        [
            new("exposure", "Exposição", ParameterKind.Slider, -3, 3, 0, " EV"),
            new("brightness", "Brilho", ParameterKind.Slider, -100, 100),
            new("contrast", "Contraste", ParameterKind.Slider, -100, 100),
            new("saturation", "Saturação", ParameterKind.Slider, -100, 100),
            new("temperature", "Temperatura", ParameterKind.Slider, -100, 100),
            new("tint", "Tonalidade (verde/magenta)", ParameterKind.Slider, -100, 100),
            new("hue", "Matiz", ParameterKind.Slider, -180, 180, 0, "°"),
            new("shadows", "Sombras", ParameterKind.Slider, -100, 100),
            new("highlights", "Realces", ParameterKind.Slider, -100, 100),
        ]),
        new(WhiteBalance, "Balanço de branco", "Indique a cor que deveria ser cinza neutro; o efeito compensa a dominante.", EffectCategory.Color,
        [
            new("neutral", "Cor de referência (deveria ser neutra)", ParameterKind.Color, DefaultColor: (0.5, 0.5, 0.5)),
            new("amount", "Intensidade", ParameterKind.Slider, 0, 100, 100, "%"),
        ]),
        new(Curves, "Curvas", "Curvas de tons geral e por canal (vermelho, verde, azul).", EffectCategory.Color,
        [
            new("master", "Geral", ParameterKind.Curve),
            new("r", "Vermelho", ParameterKind.Curve),
            new("g", "Verde", ParameterKind.Curve),
            new("b", "Azul", ParameterKind.Curve),
        ]),
        new(Wheels, "Rodas de cor", "Gradação por faixas: sombras (lift), tons médios (gamma) e realces (gain).", EffectCategory.Color,
        [
            new("lift", "Sombras", ParameterKind.Wheel),
            new("gamma", "Tons médios", ParameterKind.Wheel),
            new("gain", "Realces", ParameterKind.Wheel),
        ]),
        new(Lut, "LUT 3D (.cube)", "Aplica uma tabela de cores no formato .cube.", EffectCategory.Color,
        [
            new("intensity", "Intensidade", ParameterKind.Slider, 0, 100, 100, "%"),
        ], UsesResource: true),

        new(Hsl, "HSL", "Matiz, saturação e luminância por faixa de cor (ex.: só o azul do céu ou o verde das folhas).", EffectCategory.Color,
            HslParameters()),
        new(Hdr, "HDR", "Aspecto HDR: recupera sombras e realces e reforça os detalhes locais.", EffectCategory.Color,
        [
            new("strength", "Intensidade", ParameterKind.Slider, 0, 100, 60, "%"),
            new("shadows", "Sombras", ParameterKind.Slider, 0, 100, 50, "%"),
            new("highlights", "Realces", ParameterKind.Slider, 0, 100, 50, "%"),
            new("detail", "Detalhes", ParameterKind.Slider, 0, 100, 40, "%"),
            new("vibrance", "Vivacidade", ParameterKind.Slider, -100, 100, 15),
        ]),
        new(NightView, "Visão noturna", "Melhora vídeos noturnos: em cenas escuras clareia e recupera os detalhes das sombras; em cenas iluminadas reduz ruído e controla as áreas muito claras.", EffectCategory.Color,
        [
            new("mode", "Tipo de cena", ParameterKind.Choice, 0, 1, 0, Options: ["Escura (clarear sombras)", "Iluminada (limpar ruído e brilho)"]),
            new("strength", "Intensidade", ParameterKind.Slider, 0, 100, 60, "%"),
            new("denoise", "Reduzir ruído", ParameterKind.Slider, 0, 100, 40, "%"),
            new("highlights", "Proteger realces", ParameterKind.Slider, 0, 100, 50, "%"),
        ]),
        new(Blur, "Desfoque", "Desfoque gaussiano.", EffectCategory.Stylize, [new("radius", "Raio", ParameterKind.Slider, 0, 100, 8, " px")]),
        new(Sharpen, "Nitidez", "Realça detalhes (máscara de nitidez).", EffectCategory.Stylize, [new("amount", "Intensidade", ParameterKind.Slider, 0, 200, 60, "%")]),
        new(Vignette, "Vinheta", "Escurece as bordas do quadro.", EffectCategory.Stylize,
        [
            new("amount", "Intensidade", ParameterKind.Slider, 0, 100, 50, "%"),
            new("size", "Tamanho", ParameterKind.Slider, 0, 100, 50, "%"),
        ]),
        new(Grayscale, "Preto e branco", "Remove a cor.", EffectCategory.Stylize, [new("intensity", "Intensidade", ParameterKind.Slider, 0, 100, 100, "%")]),
        new(Sepia, "Sépia", "Tom envelhecido.", EffectCategory.Stylize, [new("intensity", "Intensidade", ParameterKind.Slider, 0, 100, 100, "%")]),
        new(Invert, "Negativo", "Inverte as cores.", EffectCategory.Stylize, [new("intensity", "Intensidade", ParameterKind.Slider, 0, 100, 100, "%")]),
        new(Pixelate, "Pixelizar", "Mosaico de blocos.", EffectCategory.Stylize, [new("size", "Tamanho do bloco", ParameterKind.Slider, 2, 100, 16, " px")]),
        new(Noise, "Granulado", "Ruído de filme.", EffectCategory.Stylize, [new("amount", "Intensidade", ParameterKind.Slider, 0, 100, 20, "%")]),
        new(Posterize, "Posterizar", "Reduz o número de tons.", EffectCategory.Stylize, [new("levels", "Níveis", ParameterKind.Slider, 2, 32, 6)]),
        new(Glow, "Brilho suave", "Halo luminoso nas áreas claras.", EffectCategory.Stylize,
        [
            new("amount", "Intensidade", ParameterKind.Slider, 0, 100, 40, "%"),
            new("radius", "Raio", ParameterKind.Slider, 1, 100, 20, " px"),
            new("threshold", "Limiar", ParameterKind.Slider, 0, 100, 60, "%"),
        ]),

        new(Duotone, "Duotone", "Pinta as sombras e os realces com duas cores à sua escolha, como num cartaz de duas tintas.", EffectCategory.Color,
        [
            new("amount", "Intensidade", ParameterKind.Slider, 0, 100, 100, "%"),
            new("shadow", "Cor das sombras", ParameterKind.Color, DefaultColor: (0.07, 0.05, 0.32)),
            new("light", "Cor dos realces", ParameterKind.Color, DefaultColor: (1.0, 0.62, 0.25)),
            new("contrast", "Contraste", ParameterKind.Slider, -50, 50, 0),
        ], Family: EffectFamilies.ColorImage),
        new(ColorIsolate, "Isolar cor", "Mantém só uma faixa de cor (por exemplo, o vermelho) e deixa o resto em preto e branco.", EffectCategory.Color,
        [
            new("hue", "Cor a manter (matiz)", ParameterKind.Slider, 0, 360, 0, "°"),
            new("range", "Largura da faixa", ParameterKind.Slider, 5, 180, 35, "°"),
            new("softness", "Suavidade da transição", ParameterKind.Slider, 0, 100, 40, "%"),
            new("amount", "Dessaturar o resto", ParameterKind.Slider, 0, 100, 100, "%"),
        ], Family: EffectFamilies.ColorImage),
        new(TiltShift, "Tilt-shift", "Deixa uma faixa nítida e desfoca gradualmente o resto, como uma maquete em miniatura.", EffectCategory.Stylize,
        [
            new("blur", "Desfoque", ParameterKind.Slider, 0, 100, 12, " px"),
            new("position", "Posição da faixa nítida", ParameterKind.Slider, 0, 100, 50, "%"),
            new("size", "Altura da faixa nítida", ParameterKind.Slider, 5, 90, 25, "%"),
            new("angle", "Inclinação", ParameterKind.Slider, -90, 90, 0, "°"),
            new("saturation", "Realçar as cores", ParameterKind.Slider, 0, 100, 20, "%"),
        ], Family: EffectFamilies.ColorImage),
        new(SoftFocus, "Foco suave", "Véu luminoso e levemente desfocado, que suaviza detalhes e dá um ar sonhador.", EffectCategory.Stylize,
        [
            new("amount", "Intensidade", ParameterKind.Slider, 0, 100, 50, "%"),
            new("radius", "Raio", ParameterKind.Slider, 1, 100, 10, " px"),
        ], Family: EffectFamilies.ColorImage),

        new(ChromaKey, "Chroma key", "Remove o fundo verde, azul ou de outra cor (RF112–RF118).", EffectCategory.Key,
        [
            new("preset", "Cor de remoção", ParameterKind.Choice, 0, 2, 0, Options: ["Verde", "Azul", "Cor personalizada"]),
            new("keyColor", "Cor personalizada", ParameterKind.Color, DefaultColor: (0.0, 0.8, 0.2)),
            new("tolerance", "Tolerância", ParameterKind.Slider, 0, 100, 30, "%"),
            new("softness", "Suavidade da transição", ParameterKind.Slider, 0, 100, 15, "%"),
            new("edge", "Suavizar bordas", ParameterKind.Slider, 0, 10, 1, " px"),
            new("spill", "Remover reflexo da cor", ParameterKind.Slider, 0, 100, 60, "%"),
            new("transparency", "Transparência do fundo removido", ParameterKind.Slider, 0, 100, 100, "%"),
            new("background", "Fundo", ParameterKind.Choice, 0, 1, 0, Options: ["Transparente (mostra as trilhas abaixo)", "Cor sólida"]),
            new("backgroundColor", "Cor do fundo", ParameterKind.Color, DefaultColor: (0.0, 0.0, 0.0)),
        ], AffectsAlpha: true),
        new(AiBackground, "Remover fundo (IA)", "Separa a pessoa do fundo com um modelo de segmentação local e deixa o fundo transparente, com cor, desfocado ou trocado por outra imagem/vídeo (RF102–RF109).", EffectCategory.Ai,
        [
            new("mode", "Fundo", ParameterKind.Choice, 0, 3, 0, Options: ["Transparente", "Cor sólida", "Desfoque", "Imagem ou vídeo da biblioteca"]),
            new("color", "Cor do fundo", ParameterKind.Color, DefaultColor: (0.0, 0.69, 0.25)),
            new("blur", "Desfoque do fundo", ParameterKind.Slider, 1, 100, 25, " px"),
            new("keep", "Manter", ParameterKind.Choice, 0, 1, 0, Options: ["A pessoa (primeiro plano)", "O fundo (remove a pessoa)"]),
            new("choke", "Contrair/expandir borda", ParameterKind.Slider, -20, 20, 0, " px"),
            new("feather", "Suavizar borda", ParameterKind.Slider, 0, 30, 2, " px"),
            new("threshold", "Limiar da máscara", ParameterKind.Slider, 0, 100, 0, "%"),
            new("temporal", "Suavização entre quadros", ParameterKind.Slider, 0, 100, 50, "%"),
        ], AffectsAlpha: true),
        new(Beauty, "Beleza", "Retoque do rosto com a malha de pontos do rosto (modelo local): pele suave e mais clara, menos linhas de expressão e bolsas sob os olhos, e ajustes de rosto, olhos, nariz, boca e sobrancelhas.", EffectCategory.Ai,
        [
            new("smooth", "Pele · suavizar", ParameterKind.Slider, 0, 100, 50, "%"),
            new("white", "Pele · clarear", ParameterKind.Slider, 0, 100, 20, "%"),
            new("lines", "Linhas de expressão", ParameterKind.Slider, 0, 100, 30, "%"),
            new("bags", "Bolsas abaixo dos olhos", ParameterKind.Slider, 0, 100, 30, "%"),
            new("face", "Rosto · afinar", ParameterKind.Slider, -100, 100, 0),
            new("eyes", "Olhos · aumentar", ParameterKind.Slider, -100, 100, 0),
            new("nose", "Nariz · afinar", ParameterKind.Slider, -100, 100, 0),
            new("mouth", "Boca · tamanho", ParameterKind.Slider, -100, 100, 0),
            new("brows", "Sobrancelhas · erguer", ParameterKind.Slider, -100, 100, 0),
        ]),
        new(Makeup, "Maquiagem", "Maquiagem virtual aplicada sobre a malha de pontos do rosto (modelo local): looks prontos ou cada item com cor e intensidade.", EffectCategory.Ai,
        [
            new("look", "Look", ParameterKind.Choice, 0, 4, 1, Options: MakeupLooks),
            new("lashes", "Cílios", ParameterKind.Slider, 0, 100, 0, "%"),
            new("shadow", "Sombra de olhos", ParameterKind.Slider, 0, 100, 0, "%"),
            new("shadowColor", "Cor da sombra", ParameterKind.Color, DefaultColor: (0.55, 0.36, 0.32)),
            new("liner", "Delineador", ParameterKind.Slider, 0, 100, 0, "%"),
            new("browfill", "Sobrancelhas", ParameterKind.Slider, 0, 100, 0, "%"),
            new("browColor", "Cor das sobrancelhas", ParameterKind.Color, DefaultColor: (0.26, 0.17, 0.12)),
            new("lipstick", "Batom", ParameterKind.Slider, 0, 100, 0, "%"),
            new("lipColor", "Cor do batom", ParameterKind.Color, DefaultColor: (0.75, 0.12, 0.2)),
            new("blush", "Blush", ParameterKind.Slider, 0, 100, 0, "%"),
            new("blushColor", "Cor do blush", ParameterKind.Color, DefaultColor: (0.92, 0.45, 0.45)),
            new("contour", "Contorno", ParameterKind.Slider, 0, 100, 0, "%"),
            new("highlight", "Realces", ParameterKind.Slider, 0, 100, 0, "%"),
            new("eyecolor", "Cor dos olhos", ParameterKind.Slider, 0, 100, 0, "%"),
            new("irisColor", "Cor da íris", ParameterKind.Color, DefaultColor: (0.25, 0.5, 0.75)),
            new("freckles", "Sardas", ParameterKind.Slider, 0, 100, 0, "%"),
        ]),
        new(Accessory, "Acessórios no rosto", "Prende imagens 2D (óculos, chapéus, bigode, barba, nariz de palhaço, máscara…) aos pontos do rosto (modelo local) e acompanha o rosto no vídeo.", EffectCategory.Ai,
        [
            new("accessory", "Acessório", ParameterKind.Choice, 0, AccessoryCatalog.All.Count - 1, 0, Options: AccessoryCatalog.Names),
            new("scale", "Escala", ParameterKind.Slider, 20, 300, 100, "%"),
            new("offsetX", "Deslocar na horizontal", ParameterKind.Slider, -100, 100, 0, "%"),
            new("offsetY", "Deslocar na vertical", ParameterKind.Slider, -100, 100, 0, "%"),
            new("rotation", "Girar", ParameterKind.Slider, -180, 180, 0, "°"),
            new("opacity", "Opacidade", ParameterKind.Slider, 0, 100, 100, "%"),
            new("follow", "Seguir a inclinação da cabeça", ParameterKind.Choice, 0, 1, 0, Options: ["Sim", "Não"]),
        ]),
        new(CameraTrack, "Rastreamento de câmera", "Uma câmera virtual acompanha a cabeça ou o corpo da pessoa (modelo de segmentação local): corte automático, agitar e fundo desfocado.", EffectCategory.Ai,
        [
            new("target", "Acompanhar", ParameterKind.Choice, 0, 1, 0, Options: ["Cabeça", "Corpo"]),
            new("autocrop", "Corte automático (zoom)", ParameterKind.Slider, 0, 100, 40, "%"),
            new("follow", "Seguir o movimento", ParameterKind.Slider, 0, 100, 100, "%"),
            new("shake", "Agitar", ParameterKind.Slider, 0, 100, 0, "%"),
            new("bgblur", "Fundo desfocado", ParameterKind.Slider, 0, 100, 0, "%"),
            new("temporal", "Suavização entre quadros", ParameterKind.Slider, 0, 100, 70, "%"),
        ]),
        new(ColorMatch, "Combinar cor", "Iguala a cor deste clipe à de outro (média e contraste por canal). Use \"Combinar cor com…\" na aba Cor.", EffectCategory.Color,
        [
            new("amount", "Intensidade", ParameterKind.Slider, 0, 100, 100, "%"),
            new("r.gain", "Vermelho · ganho", ParameterKind.Slider, 0.25, 4, 1),
            new("g.gain", "Verde · ganho", ParameterKind.Slider, 0.25, 4, 1),
            new("b.gain", "Azul · ganho", ParameterKind.Slider, 0.25, 4, 1),
            new("r.offset", "Vermelho · deslocamento", ParameterKind.Slider, -1, 1, 0),
            new("g.offset", "Verde · deslocamento", ParameterKind.Slider, -1, 1, 0),
            new("b.offset", "Azul · deslocamento", ParameterKind.Slider, -1, 1, 0),
        ]),
        new(Lens, "Correção de lente", "Corrige a distorção de lentes grande-angulares e de câmeras de ação (barril) ou de teleobjetivas (almofada).", EffectCategory.Stylize,
        [
            new("distortion", "Distorção (barril → almofada)", ParameterKind.Slider, -100, 100, 0),
            new("zoom", "Zoom para esconder as bordas", ParameterKind.Slider, 0, 50, 0, "%"),
        ]),
        new(Reframe360, "Reenquadrar 360°", "Transforma um vídeo 360° (equirretangular) numa vista comum: escolha para onde a câmera olha e o campo de visão. Anime com keyframes para mover a câmera.", EffectCategory.Stylize,
        [
            new("yaw", "Direção (esquerda ↔ direita)", ParameterKind.Slider, -180, 180, 0, "°"),
            new("pitch", "Inclinação (baixo ↔ cima)", ParameterKind.Slider, -90, 90, 0, "°"),
            new("roll", "Giro", ParameterKind.Slider, -180, 180, 0, "°"),
            new("fov", "Campo de visão", ParameterKind.Slider, 30, 150, 90, "°"),
            new("aspect", "Proporção da vista", ParameterKind.Choice, 0, 4, 0, Options: ["16:9", "9:16", "1:1", "4:3", "4:5"]),
        ]),
        new(VideoDenoise, "Redução de ruído de vídeo", "Suaviza o granulado de gravações com pouca luz, preservando as bordas.", EffectCategory.Stylize,
        [
            new("strength", "Intensidade", ParameterKind.Slider, 0, 100, 50, "%"),
            new("detail", "Preservar detalhes", ParameterKind.Slider, 0, 100, 50, "%"),
        ]),
        new(AudioVisualizer, "Visualizador de áudio", "Barras que dançam com o som de uma música da biblioteca (escolha a mídia em Recurso).", EffectCategory.Stylize,
        [
            new("style", "Estilo", ParameterKind.Choice, 0, 2, 0, Options: ["Barras", "Barras espelhadas", "Onda"]),
            new("bars", "Número de barras", ParameterKind.Slider, 8, 128, 48),
            new("height", "Altura", ParameterKind.Slider, 5, 100, 35, "%"),
            new("color", "Cor", ParameterKind.Color, DefaultColor: (1.0, 1.0, 1.0)),
            new("opacity", "Opacidade", ParameterKind.Slider, 0, 100, 90, "%"),
        ], UsesResource: true),
        new(FaceBlur, "Desfocar rostos", "Encontra o rosto em cada quadro (modelo local de pontos do rosto) e o desfoca, pixeliza ou cobre com tarja.", EffectCategory.Ai,
        [
            new("mode", "Modo", ParameterKind.Choice, 0, 2, 0, Options: ["Desfoque", "Pixelizar", "Tarja preta"]),
            new("amount", "Intensidade", ParameterKind.Slider, 0, 100, 70, "%"),
            new("size", "Tamanho da área", ParameterKind.Slider, 80, 200, 125, "%"),
        ]),
        new(EdgeRefine, "Refinar bordas", "Contrai ou expande, suaviza e limpa as bordas da transparência (use depois do chroma key ou de máscaras).", EffectCategory.Key,
        [
            new("choke", "Contrair/expandir", ParameterKind.Slider, -20, 20, 0, " px"),
            new("feather", "Suavizar", ParameterKind.Slider, 0, 30, 2, " px"),
            new("decontaminate", "Limpar cor das bordas", ParameterKind.Slider, 0, 100, 50, "%"),
        ], AffectsAlpha: true),

        new(Equalizer, "Equalizador", "Equalizador paramétrico: graves, médios ajustáveis, agudos e corte de graves.", EffectCategory.Audio,
        [
            new("lowcut", "Corte de graves", ParameterKind.Slider, 0, 400, 0, " Hz"),
            new("lowGain", "Graves", ParameterKind.Slider, -15, 15, 0, " dB"),
            new("lowFreq", "Frequência dos graves", ParameterKind.Slider, 40, 500, 120, " Hz"),
            new("midGain", "Médios", ParameterKind.Slider, -15, 15, 0, " dB"),
            new("midFreq", "Frequência dos médios", ParameterKind.Slider, 200, 8000, 1000, " Hz"),
            new("midQ", "Largura dos médios (Q)", ParameterKind.Slider, 0.3, 8, 1),
            new("highGain", "Agudos", ParameterKind.Slider, -15, 15, 0, " dB"),
            new("highFreq", "Frequência dos agudos", ParameterKind.Slider, 2000, 16000, 8000, " Hz"),
        ]),
        new(Compressor, "Compressor", "Compressão dinâmica: aproxima trechos fortes e fracos.", EffectCategory.Audio,
        [
            new("threshold", "Limiar", ParameterKind.Slider, -60, 0, -18, " dB"),
            new("ratio", "Razão", ParameterKind.Slider, 1, 20, 4, ":1"),
            new("attack", "Ataque", ParameterKind.Slider, 0.1, 100, 10, " ms"),
            new("release", "Liberação", ParameterKind.Slider, 10, 1000, 150, " ms"),
            new("makeup", "Ganho de compensação", ParameterKind.Slider, 0, 24, 0, " dB"),
        ]),
        new(Denoise, "Redução de ruído", "Reduz chiado e ruído de fundo constante (ventilador, ar-condicionado).", EffectCategory.Audio,
        [
            new("amount", "Intensidade", ParameterKind.Slider, 0, 100, 70, "%"),
            new("sensitivity", "Sensibilidade", ParameterKind.Slider, 0, 100, 50, "%"),
        ]),
        new(Echo, "Eco", "Repetições do som com atraso.", EffectCategory.Audio,
        [
            new("delay", "Atraso", ParameterKind.Slider, 20, 2000, 300, " ms"),
            new("feedback", "Repetições", ParameterKind.Slider, 0, 90, 35, "%"),
            new("mix", "Mistura", ParameterKind.Slider, 0, 100, 35, "%"),
        ]),
        new(Reverb, "Reverberação", "Simula a ambiência de uma sala.", EffectCategory.Audio,
        [
            new("room", "Tamanho da sala", ParameterKind.Slider, 0, 100, 60, "%"),
            new("damping", "Abafamento", ParameterKind.Slider, 0, 100, 50, "%"),
            new("mix", "Mistura", ParameterKind.Slider, 0, 100, 25, "%"),
        ]),
        new(Telephone, "Telefone / rádio", "Som de telefone ou rádio antigo (banda estreita).", EffectCategory.Audio,
        [
            new("intensity", "Intensidade", ParameterKind.Slider, 0, 100, 100, "%"),
        ]),
        new(VoiceChanger, "Mudar a voz", "Altera o tom da voz (grave, agudo, esquilo, monstro) ou dá um timbre de robô, sem mudar a velocidade.", EffectCategory.Audio,
        [
            new("preset", "Voz", ParameterKind.Choice, 0, 5, 0, Options: ["Personalizado", "Grave", "Agudo", "Esquilo", "Monstro", "Robô"]),
            new("pitch", "Tom", ParameterKind.Slider, -12, 12, 0, " semitons"),
            new("robot", "Robô", ParameterKind.Slider, 0, 100, 0, "%"),
            new("mix", "Mistura", ParameterKind.Slider, 0, 100, 100, "%"),
        ]),
        new(Distortion, "Distorção", "Saturação do som.", EffectCategory.Audio,
        [
            new("drive", "Intensidade", ParameterKind.Slider, 0, 100, 40, "%"),
            new("mix", "Mistura", ParameterKind.Slider, 0, 100, 100, "%"),
        ]),
        .. VideoEffects.Definitions,
    ];

    /// <summary>Efeitos de áudio do clipe (ativos), na ordem de aplicação.</summary>
    public static ImmutableList<EffectInstance> ActiveAudioEffects(Clip clip) =>
        clip.Effects.Where(e => !IsNeutral(e) && Find(e.Type)?.Category == EffectCategory.Audio).ToImmutableList();

    public static bool IsAudio(string type) => Find(type)?.Category == EffectCategory.Audio;

    public static EffectDefinition? Find(string type) => All.FirstOrDefault(d => d.Type == type);

    public static EffectInstance Create(string type, string? resource = null) =>
        Find(type) is null
            ? throw new ArgumentException($"Efeito desconhecido: {type}", nameof(type))
            : new EffectInstance { Id = Guid.NewGuid(), Type = type, Resource = resource };

    /// <summary>Valor de um parâmetro numérico (ou o padrão do catálogo).</summary>
    public static double Value(EffectInstance e, string key)
    {
        if (e.Parameters.TryGetValue(key, out var v)) return v;
        var p = Find(e.Type)?.Parameters.FirstOrDefault(x => x.Key == key);
        return p?.Default ?? 0;
    }

    public static (double R, double G, double B) ColorValue(EffectInstance e, string key)
    {
        var def = Find(e.Type)?.Parameters.FirstOrDefault(x => x.Key == key)?.DefaultColor ?? (0, 0, 0);
        return (e.Parameters.GetValueOrDefault(key + ".r", def.R),
                e.Parameters.GetValueOrDefault(key + ".g", def.G),
                e.Parameters.GetValueOrDefault(key + ".b", def.B));
    }

    public static EffectInstance WithColor(EffectInstance e, string key, double r, double g, double b) => e with
    {
        Parameters = e.Parameters.SetItem(key + ".r", Math.Clamp(r, 0, 1)).SetItem(key + ".g", Math.Clamp(g, 0, 1)).SetItem(key + ".b", Math.Clamp(b, 0, 1)),
    };

    /// <summary>Pontos da curva (ordenados por x); sem pontos gravados = identidade.</summary>
    public static IReadOnlyList<(double X, double Y)> CurvePoints(EffectInstance e, string channel)
    {
        var n = (int)e.Parameters.GetValueOrDefault(channel + ".n", 0);
        if (n < 2) return [(0, 0), (1, 1)];
        var list = new List<(double, double)>(n);
        for (var i = 0; i < n; i++)
            list.Add((Math.Clamp(e.Parameters.GetValueOrDefault(Key(channel, i, "x"), 0), 0, 1),
                      Math.Clamp(e.Parameters.GetValueOrDefault(Key(channel, i, "y"), 0), 0, 1)));
        return list.OrderBy(p => p.Item1).ToList();
    }

    public static EffectInstance WithCurve(EffectInstance e, string channel, IReadOnlyList<(double X, double Y)> points)
    {
        var b = e.Parameters.ToBuilder();
        foreach (var k in b.Keys.Where(k => k.StartsWith(channel + ".", StringComparison.Ordinal)).ToList()) b.Remove(k);
        var sorted = points.OrderBy(p => p.X).ToList();
        b[channel + ".n"] = sorted.Count;
        for (var i = 0; i < sorted.Count; i++)
        {
            b[Key(channel, i, "x")] = Math.Clamp(sorted[i].X, 0, 1);
            b[Key(channel, i, "y")] = Math.Clamp(sorted[i].Y, 0, 1);
        }
        return e with { Parameters = b.ToImmutable() };
    }

    public static (double X, double Y, double L) WheelValue(EffectInstance e, string key) =>
        (e.Parameters.GetValueOrDefault(key + ".x", 0), e.Parameters.GetValueOrDefault(key + ".y", 0), e.Parameters.GetValueOrDefault(key + ".l", 0));

    public static EffectInstance WithWheel(EffectInstance e, string key, double x, double y, double l)
    {
        // Mantém o ponto dentro do círculo unitário.
        var r = Math.Sqrt(x * x + y * y);
        if (r > 1) { x /= r; y /= r; }
        return e with { Parameters = e.Parameters.SetItem(key + ".x", x).SetItem(key + ".y", y).SetItem(key + ".l", Math.Clamp(l, -1, 1)) };
    }

    public static EffectInstance WithValue(EffectInstance e, string key, double value)
    {
        var p = Find(e.Type)?.Parameters.FirstOrDefault(x => x.Key == key);
        if (p is { Kind: ParameterKind.Slider or ParameterKind.Choice }) value = Math.Clamp(value, p.Min, p.Max);
        return e with { Parameters = e.Parameters.SetItem(key, value) };
    }

    private static string Key(string channel, int i, string axis) => string.Create(CultureInfo.InvariantCulture, $"{channel}.{i}.{axis}");

    /// <summary>O efeito não altera a imagem com os valores atuais (pode ser pulado).</summary>
    public static bool IsNeutral(EffectInstance e)
    {
        if (!e.Enabled) return true;
        return e.Type switch
        {
            ColorAdjust => Find(e.Type)!.Parameters.All(p => Math.Abs(Value(e, p.Key)) < 1e-9),
            Curves => CurveChannels.All(c => CurvePoints(e, c) is var pts && pts.All(p => Math.Abs(p.X - p.Y) < 1e-9)),
            Wheels => new[] { "lift", "gamma", "gain" }.All(k => WheelValue(e, k) == (0, 0, 0)),
            Lut => string.IsNullOrEmpty(e.Resource) || Value(e, "intensity") <= 0,
            Hsl => Find(e.Type)!.Parameters.All(p => Math.Abs(Value(e, p.Key)) < 1e-9),
            Hdr => Value(e, "strength") <= 0,
            NightView => Value(e, "strength") <= 0 && Value(e, "denoise") <= 0,
            Beauty => Find(e.Type)!.Parameters.All(p => Math.Abs(Value(e, p.Key)) < 0.5),
            Makeup => Value(e, "look") < 0.5 && Find(e.Type)!.Parameters.Where(p => p.Kind == ParameterKind.Slider).All(p => Value(e, p.Key) < 0.5),
            Accessory => Value(e, "opacity") < 0.5,
            ColorMatch => Value(e, "amount") <= 0 || new[] { "r", "g", "b" }.All(c => Math.Abs(Value(e, c + ".gain") - 1) < 1e-9 && Math.Abs(Value(e, c + ".offset")) < 1e-9),
            Lens => Math.Abs(Value(e, "distortion")) < 1e-9 && Value(e, "zoom") <= 0,
            VideoDenoise => Value(e, "strength") <= 0,
            AudioVisualizer => string.IsNullOrEmpty(e.Resource) || Value(e, "opacity") <= 0,
            FaceBlur => Value(e, "amount") <= 0 && Value(e, "mode") < 2,
            VoiceChanger => Value(e, "mix") <= 0 || (VoiceSettings(e) is var v && Math.Abs(v.Pitch) < 1e-9 && v.Robot <= 0),
            CameraTrack => Value(e, "autocrop") <= 0 && Value(e, "shake") <= 0 && Value(e, "bgblur") <= 0,
            Blur => Value(e, "radius") <= 0,
            Duotone or ColorIsolate or SoftFocus => Value(e, "amount") <= 0,
            TiltShift => Value(e, "blur") <= 0,
            EdgeRefine => Math.Abs(Value(e, "choke")) < 0.5 && Value(e, "feather") < 0.5 && Value(e, "decontaminate") <= 0,
            Equalizer => new[] { "lowGain", "midGain", "highGain", "lowcut" }.All(k => Math.Abs(Value(e, k)) < 1e-9),
            Denoise or Telephone => Value(e, e.Type == Denoise ? "amount" : "intensity") <= 0,
            Echo or Reverb or Distortion => Value(e, "mix") <= 0,
            _ when VideoEffects.IsVideoEffect(e.Type) => Find(e.Type)?.Parameters.Any(p => p.Key == "amount") == true && Value(e, "amount") <= 0,
            _ => false,
        };
    }

    /// <summary>Tom (semitons) e robô (0…1) efetivos do "Mudar a voz": a voz pronta substitui os controles manuais.</summary>
    public static (double Pitch, double Robot) VoiceSettings(EffectInstance e)
    {
        var preset = (int)Math.Round(Value(e, "preset"));
        if (preset > 0 && preset < VoicePresets.Count) return (VoicePresets[preset].Pitch, VoicePresets[preset].Robot / 100);
        return (Value(e, "pitch"), Value(e, "robot") / 100);
    }

    /// <summary>Efeitos visuais ativos do clipe, com os valores fixos (sem avaliar keyframes).</summary>
    public static ImmutableList<EffectInstance> ActiveEffects(Clip clip) =>
        clip.Effects.Where(e => !IsNeutral(e) && Find(e.Type)?.Category != EffectCategory.Audio).ToImmutableList();

    /// <summary>
    /// Efeitos visuais ativos do clipe no instante <paramref name="offset"/> (relativo ao início do clipe): os parâmetros
    /// animados já vêm avaliados em <see cref="EffectInstance.Parameters"/> e <see cref="EffectInstance.Keyframes"/> vai vazio,
    /// de modo que preview e exportação (e o teste de efeito neutro) veem só valores fixos.
    /// </summary>
    public static ImmutableList<EffectInstance> ActiveEffects(Clip clip, MediaTime offset) =>
        clip.Effects.Select(e => EffectAnimation.ResolveAt(e, offset))
            .Where(e => !IsNeutral(e) && Find(e.Type)?.Category != EffectCategory.Audio).ToImmutableList();
}
