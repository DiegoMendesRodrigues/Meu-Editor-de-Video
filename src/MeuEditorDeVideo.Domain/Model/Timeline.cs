// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using MeuEditorDeVideo.Domain.Time;

namespace MeuEditorDeVideo.Domain.Model;

public enum TrackKind
{
    Video,
    Audio,
    Image,
    Text,
    Subtitle,
    Effect,
}

/// <summary>Como a fonte fosca decide o que aparece: pelo alfa (transparência) ou pela luminância (claro aparece, escuro some).</summary>
public enum TrackMatteMode
{
    Alpha,
    Luma,
}

/// <summary>Configuração do Track Matte de um clipe.</summary>
public sealed record TrackMatte
{
    /// <summary>Trilha (vídeo, imagem, texto ou legenda) cuja imagem no instante serve de máscara.</summary>
    public required Guid SourceTrackId { get; init; }

    public TrackMatteMode Mode { get; init; } = TrackMatteMode.Alpha;

    /// <summary>Inverte a máscara: aparece onde a fonte não cobre.</summary>
    public bool Invert { get; init; }
}

/// <summary>Transformações espaciais de um clipe (RF065–RF069). Posição em pixels relativa ao centro do quadro.</summary>
public sealed record Transform
{
    public static readonly Transform Identity = new();

    public double X { get; init; }
    public double Y { get; init; }
    public double ScaleX { get; init; } = 1;
    public double ScaleY { get; init; } = 1;
    public double RotationDegrees { get; init; }
    public bool FlipHorizontal { get; init; }
    public bool FlipVertical { get; init; }
    public double CropLeft { get; init; }
    public double CropTop { get; init; }
    public double CropRight { get; init; }
    public double CropBottom { get; init; }

    /// <summary>Giro em torno do eixo horizontal, em graus (composição 2,5D, RF154).</summary>
    public double RotationX { get; init; }

    /// <summary>Giro em torno do eixo vertical, em graus (composição 2,5D, RF154).</summary>
    public double RotationY { get; init; }

    /// <summary>Profundidade em pixels do projeto: positivo afasta (fica menor), negativo aproxima (RF154).</summary>
    public double Depth { get; init; }

    /// <summary>Usa a projeção em perspectiva (giros X/Y ou profundidade).</summary>
    public bool Is3D => RotationX != 0 || RotationY != 0 || Depth != 0;
}

/// <summary>Clipe na timeline (§6.3).</summary>
public sealed record Clip
{
    public required Guid Id { get; init; }

    /// <summary>Mídia de origem; nulo para clipes gerados (texto, cor sólida etc.).</summary>
    public Guid? MediaAssetId { get; init; }

    /// <summary>Posição inicial na timeline.</summary>
    public required MediaTime Start { get; init; }

    /// <summary>Duração na timeline (já considerando a velocidade).</summary>
    public required MediaTime Duration { get; init; }

    /// <summary>Ponto inicial dentro da mídia de origem.</summary>
    public MediaTime SourceIn { get; init; }

    public Rational Speed { get; init; } = Rational.One;
    public double Opacity { get; init; } = 1;
    public double Volume { get; init; } = 1;
    public Transform Transform { get; init; } = Transform.Identity;
    public Guid? GroupId { get; init; }

    /// <summary>
    /// Clipes com o mesmo LinkId (ex.: vídeo e áudio da mesma mídia) são movidos, aparados e divididos juntos,
    /// preservando a sincronização (RF059, RF064).
    /// </summary>
    public Guid? LinkId { get; init; }

    /// <summary>Conteúdo textual (clipes de texto/legenda).</summary>
    public string? Text { get; init; }

    /// <summary>Formatação do texto (estilo, posição, animações); nula = padrão (RF136–RF139).</summary>
    public TextFormat? TextFormat { get; init; }

    /// <summary>Clipe gerado de texto/título/créditos/tarja/legenda.</summary>
    public bool IsText => Text is not null && MediaAssetId is null;

    /// <summary>Elemento gráfico vetorial gerado (RF152).</summary>
    public ShapeStyle? Shape { get; init; }

    public bool IsShape => Shape is not null && MediaAssetId is null && Text is null;

    /// <summary>Cor de identificação do clipe na linha do tempo ("#RRGGBB"); nula = cor automática pelo tipo.</summary>
    public string? LabelColor { get; init; }

    /// <summary>Máscaras de recorte, aplicadas em ordem (RF110, RF149, RF111).</summary>
    public ImmutableList<Mask> Masks { get; init; } = [];

    /// <summary>Rastreamentos de movimento calculados neste clipe (RF150).</summary>
    public ImmutableList<MotionTracker> Trackers { get; init; } = [];

    /// <summary>Segue o movimento rastreado de outro clipe (RF150).</summary>
    public TrackerLink? MotionLink { get; init; }

    /// <summary>Rosto principal por quadro deste clipe de vídeo, medido para os elementos ancorados a ele (formato 1.7).</summary>
    public FaceTrack? FaceTrack { get; init; }

    /// <summary>Âncora a um ponto do rosto de outro clipe (formato 1.7).</summary>
    public FaceLink? FaceLink { get; init; }

    /// <summary>Estabilização de vídeo (RF075).</summary>
    public Stabilization? Stabilization { get; init; }

    /// <summary>Efeitos, correção de cor e chroma key, aplicados em ordem (RF077, RF088).</summary>
    public ImmutableList<EffectInstance> Effects { get; init; } = [];

    /// <summary>Modo de mistura com as camadas abaixo (RF151).</summary>
    public BlendMode BlendMode { get; init; }

    /// <summary>Keyframes por propriedade animada (<see cref="AnimatedProperty"/>); offsets relativos ao início do clipe.</summary>
    public ImmutableDictionary<string, ImmutableList<Keyframe>> Keyframes { get; init; } = ImmutableDictionary<string, ImmutableList<Keyframe>>.Empty;

    /// <summary>Congelamento de quadro (RF073): instante fixo da mídia mostrado durante todo o clipe.</summary>
    public MediaTime? FreezeAt { get; init; }

    /// <summary>Câmera lenta suavizada: mistura quadros vizinhos quando a velocidade é menor que 1 (RF071).</summary>
    public bool FrameBlending { get; init; }

    /// <summary>Entrada gradual a partir do transparente (RF079).</summary>
    public MediaTime FadeIn { get; init; }

    /// <summary>Saída gradual para o transparente (RF079).</summary>
    public MediaTime FadeOut { get; init; }

    /// <summary>Com velocidade diferente de 1×, mantém o tom original da voz/música (esticamento de tempo).</summary>
    public bool PreservePitch { get; init; } = true;

    /// <summary>Reproduzir ao contrário: o clipe mostra o trecho [SourceIn, SourceOut) do fim para o começo.</summary>
    public bool Reverse { get; init; }

    /// <summary>
    /// Curva de velocidade (speed ramping): pontos em fração da duração do clipe com o multiplicador relativo. Vazia = velocidade
    /// constante. A curva é normalizada: o trecho de origem consumido continua igual, só muda o ritmo dentro do clipe.
    /// </summary>
    public ImmutableList<SpeedPoint> SpeedRamp { get; init; } = [];

    /// <summary>Time Warp: a curva de velocidade usa interpolação suave (em S) entre os pontos, em vez de linear. Só vale com <see cref="SpeedRamp"/>.</summary>
    public bool SpeedRampSmooth { get; init; }

    /// <summary>Desfoque de movimento (0…1) aplicado quando a posição, escala ou rotação estão animadas por keyframes.</summary>
    public double MotionBlur { get; init; }

    /// <summary>Câmera lenta por interpolação de quadros (fluxo óptico) em vez da mistura simples.</summary>
    public bool OpticalFlow { get; init; }

    /// <summary>Clipe ativo. Desativado, não aparece nem soa (multicâmera, "Desativar clipe").</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>
    /// Track Matte: outra trilha serve de fonte fosca (máscara) deste clipe, por alfa ou por luminância. Nulo = sem máscara.
    /// A trilha usada como fonte não aparece sozinha enquanto algum clipe a usa.
    /// </summary>
    public TrackMatte? Matte { get; init; }

    /// <summary>Camada de ajuste: sem mídia; os efeitos dela valem para tudo o que está abaixo na composição.</summary>
    public bool IsAdjustment { get; init; }

    /// <summary>Clipe composto: mostra (e toca) outra sequência do projeto, a partir de <see cref="SourceIn"/>.</summary>
    public Guid? NestedSequenceId { get; init; }

    public bool IsCompound => NestedSequenceId is not null && MediaAssetId is null;

    public MediaTime End => Start + Duration;

    /// <summary>
    /// Pedaço de uma curva maior (depois de dividir ou aparar um clipe com <see cref="SpeedRamp"/>). Nulo = a curva cobre o clipe
    /// inteiro (padrão). Com valor, a curva é a do clipe original e o mapa de tempo não muda com o corte.
    /// </summary>
    public SpeedRampSlice? SpeedRampSlice { get; init; }

    /// <summary>Tem curva de velocidade em uso (duas ou mais pontos e uma duração).</summary>
    public bool HasSpeedRamp => SpeedRamp.Count >= 2 && Duration.Ticks > 0;

    /// <summary>Base do mapa de tempo da curva: início e trecho de origem do clipe original, sua duração e onde este clipe está nela.</summary>
    private SpeedRampSlice RampBase => SpeedRampSlice ?? new(SourceIn, Speed.SourceDurationOf(Duration), Duration, MediaTime.Zero);

    /// <summary>Tempo de origem já "tocado" (ticks da origem desde o início da curva original) no ponto <paramref name="u"/> da curva.</summary>
    private long RampPlayed(SpeedRampSlice b, long u) =>
        b.BaseDuration.Ticks <= 0 ? 0
            : (long)Math.Round(b.BaseSpan.Ticks * SpeedRamps.ProgressUnbounded(SpeedRamp, (double)u / b.BaseDuration.Ticks, SpeedRampSmooth));

    /// <summary>Ponto final dentro da mídia de origem.</summary>
    public MediaTime SourceOut
    {
        get
        {
            if (!HasSpeedRamp || SpeedRampSlice is not { } b) return SourceIn + Speed.SourceDurationOf(Duration);
            return Reverse
                ? new MediaTime(b.BaseIn.Ticks + b.BaseSpan.Ticks - RampPlayed(b, b.Offset.Ticks))
                : new MediaTime(b.BaseIn.Ticks + RampPlayed(b, b.Offset.Ticks + Duration.Ticks));
        }
    }

    /// <summary>
    /// Origem do começo do pedaço (<c>SourceIn</c>) (pode sair negativo ao estender além do começo da mídia) que combina com o mapa de tempo da curva para o recorte
    /// [<paramref name="offset"/>, <paramref name="offset"/> + <paramref name="duration"/>) da curva inteira.
    /// </summary>
    public static MediaTime RampSourceIn(SpeedRampSlice b, MediaTime offset, MediaTime duration, IReadOnlyList<SpeedPoint> points, bool smooth, bool reverse)
    {
        long Played(long u) => b.BaseDuration.Ticks <= 0 ? 0
            : (long)Math.Round(b.BaseSpan.Ticks * SpeedRamps.ProgressUnbounded(points, (double)u / b.BaseDuration.Ticks, smooth));
        var ticks = reverse
            ? b.BaseIn.Ticks + b.BaseSpan.Ticks - Played(offset.Ticks + duration.Ticks)
            : b.BaseIn.Ticks + Played(offset.Ticks);
        return new MediaTime(ticks);
    }

    /// <summary>
    /// Instante da mídia de origem mostrado no tempo <paramref name="timelineTime"/> da linha do tempo (sem considerar o
    /// congelamento). Ao contrário, o início do clipe mostra o fim do trecho (um tick antes do <see cref="SourceOut"/>).
    /// </summary>
    public MediaTime SourceTimeAt(MediaTime timelineTime)
    {
        if (!HasSpeedRamp)
        {
            var constant = Speed.SourceDurationOf(timelineTime - Start);
            if (!Reverse) return SourceIn + constant;
            var r = SourceOut - constant - new MediaTime(1);
            return r < SourceIn ? SourceIn : r;
        }
        var b = RampBase;
        var local = Math.Clamp((timelineTime - Start).Ticks, 0, Duration.Ticks);
        var u = b.Offset.Ticks + local;
        var played = RampPlayed(b, u);
        if (!Reverse) return new MediaTime(b.BaseIn.Ticks + played);
        var t = b.BaseIn.Ticks + b.BaseSpan.Ticks - played - 1;
        // Dentro da curva original o piso é o início da origem; ao estender além do início (pedaço), só a mídia limita.
        var floor = u <= b.BaseDuration.Ticks ? b.BaseIn.Ticks : 0;
        return new MediaTime(Math.Max(t, floor));
    }

    /// <summary>
    /// Posição contínua (em ticks da origem, sem arredondar) lida pelo clipe <paramref name="offsetTicks"/> ticks depois do início
    /// dele; vale também antes do início e depois do fim (a velocidade das pontas continua). É o mesmo mapa de
    /// <see cref="SourceTimeAt"/> sem o arredondamento, e a base do áudio com curva de velocidade (preview = exportação).
    /// Ao contrário, é a posição lida (o trecho é percorrido do fim para o começo).
    /// </summary>
    public double SourceTicksAtOffset(double offsetTicks)
    {
        if (!HasSpeedRamp)
            return Reverse ? SourceOut.Ticks - offsetTicks * Speed.Value : SourceIn.Ticks + offsetTicks * Speed.Value;
        var b = RampBase;
        var played = b.BaseSpan.Ticks * SpeedRamps.ProgressUnbounded(SpeedRamp, b.BaseDuration.Ticks <= 0 ? 0 : (b.Offset.Ticks + offsetTicks) / b.BaseDuration.Ticks, SpeedRampSmooth);
        return Reverse ? b.BaseIn.Ticks + b.BaseSpan.Ticks - played : b.BaseIn.Ticks + played;
    }

    /// <summary>
    /// Pontos da curva na escala do próprio clipe (0…1 ao longo da duração dele). Num pedaço de curva maior, é o recorte
    /// da curva original; no clipe inteiro, são os próprios pontos.
    /// </summary>
    public ImmutableList<SpeedPoint> LocalSpeedRamp()
    {
        if (SpeedRamp.Count < 2 || SpeedRampSlice is not { } b || b.BaseDuration.Ticks <= 0) return SpeedRamp;
        return SpeedRamps.Crop(SpeedRamp, SpeedRampSmooth, (double)b.Offset.Ticks / b.BaseDuration.Ticks, (double)(b.Offset + Duration).Ticks / b.BaseDuration.Ticks);
    }

    /// <summary>Velocidade efetiva (multiplicador sobre a origem) no instante da linha do tempo: constante, ou a da curva de velocidade.</summary>
    public double EffectiveSpeedAt(MediaTime timelineTime)
    {
        if (!HasSpeedRamp) return Speed.Value;
        var b = RampBase;
        var u = b.Offset.Ticks + Math.Clamp((timelineTime - Start).Ticks, 0, Duration.Ticks);
        var f = (double)u / b.BaseDuration.Ticks;
        // Origem por tick da linha do tempo da curva inteira × a forma relativa (a curva é normalizada pela média).
        var nominal = SpeedRampSlice is null ? Speed.Value : (double)b.BaseSpan.Ticks / b.BaseDuration.Ticks;
        return nominal * SpeedRamps.RelativeAt(SpeedRamp, f, SpeedRampSmooth);
    }
}

public sealed record Track
{
    public required Guid Id { get; init; }
    public required TrackKind Kind { get; init; }
    public required string Name { get; init; }
    public bool IsLocked { get; init; }
    public bool IsHidden { get; init; }
    public bool IsMuted { get; init; }

    /// <summary>Faixa solo: com alguma trilha em solo, só as trilhas em solo soam (mixer, RF130).</summary>
    public bool IsSolo { get; init; }

    /// <summary>Volume da trilha no mixer (1 = 0 dB; até 4 = +12 dB).</summary>
    public double Volume { get; init; } = 1;

    /// <summary>Panorâmica: −1 = esquerda, 0 = centro, 1 = direita.</summary>
    public double Pan { get; init; }

    public ImmutableList<Clip> Clips { get; init; } = [];

    /// <summary>Transições entre clipes adjacentes desta trilha (RF078–RF085).</summary>
    public ImmutableList<Transition> Transitions { get; init; } = [];

    /// <summary>Tipos de trilha que exibem imagem (vídeo, imagens, textos, legendas, efeitos).</summary>
    public bool IsVisual => Kind != TrackKind.Audio;
}

public sealed record Marker
{
    public required Guid Id { get; init; }
    public required MediaTime Time { get; init; }
    public string Name { get; init; } = "";
    public string Color { get; init; } = "#3D9BFF";
}

public sealed record Sequence
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public ImmutableList<Track> Tracks { get; init; } = [];
    public ImmutableList<Marker> Markers { get; init; } = [];

    public MediaTime Duration =>
        Tracks.SelectMany(t => t.Clips).Select(c => c.End).DefaultIfEmpty(MediaTime.Zero).Max();
}
