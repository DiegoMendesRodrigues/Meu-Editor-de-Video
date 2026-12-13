// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.MediaEngine.Recording.Zoom;

/// <summary>
/// Retângulo da tela gravada que ocupa o quadro inteiro (coordenadas da área gravada, em pixels) e o tamanho do cursor
/// desenhado em relação ao normal.
/// </summary>
public readonly record struct ZoomView(double X, double Y, double Width, double Height, double Zoom, double CursorScale)
{
    public bool IsIdentity => Zoom <= 1.0000001;
}

/// <summary>
/// Câmera do zoom da gravação de tela (lógica pura, sem sistema operacional): com o zoom ligado a tela é ampliada em
/// <see cref="MaxZoom"/> (+25 %) e o cursor desenhado fica com <see cref="MaxCursorScale"/> (o dobro); o recorte acompanha o
/// mouse com suavização e nunca sai da área gravada. Ligar e desligar passam por uma transição curta.
/// </summary>
public sealed class ZoomCamera
{
    public const double MaxZoom = 1.25;
    public const double MaxCursorScale = 2.0;

    private readonly double _width;
    private readonly double _height;
    private readonly double _transitionSeconds;
    private readonly double _followSeconds;
    private double _level;
    private double _centerX;
    private double _centerY;
    private bool _enabled;
    private bool _hasCenter;

    /// <param name="width">Largura da área gravada, em pixels.</param>
    /// <param name="height">Altura da área gravada, em pixels.</param>
    /// <param name="transitionSeconds">Duração de ligar ou desligar o zoom.</param>
    /// <param name="followSeconds">Constante de tempo da câmera ao seguir o mouse (menor = mais colada).</param>
    public ZoomCamera(int width, int height, double transitionSeconds = 0.3, double followSeconds = 0.12)
    {
        _width = Math.Max(1, width);
        _height = Math.Max(1, height);
        _transitionSeconds = Math.Max(0.001, transitionSeconds);
        _followSeconds = Math.Max(0.001, followSeconds);
        _centerX = _width / 2;
        _centerY = _height / 2;
    }

    /// <summary>Zoom ligado (a transição pode ainda estar em andamento).</summary>
    public bool Enabled => _enabled;

    /// <summary>Progresso da transição, de 0 (normal) a 1 (zoom completo), sem suavização de curva.</summary>
    public double Level => _level;

    /// <summary>Alterna o zoom e devolve o novo estado.</summary>
    public bool Toggle()
    {
        _enabled = !_enabled;
        return _enabled;
    }

    /// <summary>
    /// Avança a câmera <paramref name="elapsedSeconds"/> e devolve o recorte do quadro. O cursor (<paramref name="cursorX"/>,
    /// <paramref name="cursorY"/>) está em pixels da área gravada; fora dela é preso à borda.
    /// </summary>
    public ZoomView Step(double elapsedSeconds, double cursorX, double cursorY)
    {
        var dt = Math.Clamp(elapsedSeconds, 0, 1);
        var step = dt / _transitionSeconds;
        _level = _enabled ? Math.Min(1, _level + step) : Math.Max(0, _level - step);

        var tx = Math.Clamp(cursorX, 0, _width);
        var ty = Math.Clamp(cursorY, 0, _height);
        if (!_hasCenter)
        {
            _centerX = tx;
            _centerY = ty;
            _hasCenter = true;
        }
        else
        {
            var alpha = 1 - Math.Exp(-dt / _followSeconds);
            _centerX += (tx - _centerX) * alpha;
            _centerY += (ty - _centerY) * alpha;
        }
        return ViewFor(_width, _height, Ease(_level), _centerX, _centerY);
    }

    /// <summary>Recorte para um nível (0 a 1) já suavizado, centrado em (<paramref name="centerX"/>, <paramref name="centerY"/>) e preso aos limites.</summary>
    public static ZoomView ViewFor(double width, double height, double eased, double centerX, double centerY)
    {
        eased = Math.Clamp(eased, 0, 1);
        var zoom = 1 + (MaxZoom - 1) * eased;
        var cursorScale = 1 + (MaxCursorScale - 1) * eased;
        var vw = width / zoom;
        var vh = height / zoom;
        var x = Math.Clamp(centerX - vw / 2, 0, width - vw);
        var y = Math.Clamp(centerY - vh / 2, 0, height - vh);
        return new ZoomView(x, y, vw, vh, zoom, cursorScale);
    }

    private static double Ease(double t) => t * t * (3 - 2 * t);
}
