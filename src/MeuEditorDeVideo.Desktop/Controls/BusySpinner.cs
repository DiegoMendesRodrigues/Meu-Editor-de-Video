// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace MeuEditorDeVideo.Desktop.Controls;

/// <summary>
/// Ícone de "aguarde": um arco que gira. Gira por um temporizador (e não por animação de estilo), para continuar girando
/// mesmo quando o processamento pesado da IA disputa a GPU e o processador com a interface.
/// </summary>
public sealed class BusySpinner : Control
{
    public static readonly StyledProperty<IBrush?> BrushProperty = AvaloniaProperty.Register<BusySpinner, IBrush?>(nameof(Brush), Brushes.DodgerBlue);

    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(50) };
    private double _angle;

    public BusySpinner()
    {
        _timer.Tick += (_, _) =>
        {
            if (!IsEffectivelyVisible) return;
            _angle = (_angle + 30) % 360;
            InvalidateVisual();
        };
    }

    public IBrush? Brush
    {
        get => GetValue(BrushProperty);
        set => SetValue(BrushProperty, value);
    }

    static BusySpinner() => AffectsRender<BusySpinner>(BrushProperty);

    protected override Size MeasureOverride(Size availableSize) => new(double.IsNaN(Width) ? 16 : Width, double.IsNaN(Height) ? 16 : Height);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _timer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _timer.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    public override void Render(DrawingContext context)
    {
        var size = Math.Min(Bounds.Width, Bounds.Height);
        if (size <= 0) return;
        var thickness = Math.Max(1.5, size / 8);
        var radius = (size - thickness) / 2;
        var center = new Point(Bounds.Width / 2, Bounds.Height / 2);
        // Arco de 270°: do alto, no sentido horário, até a esquerda.
        var geometry = new StreamGeometry();
        using (var g = geometry.Open())
        {
            g.BeginFigure(new Point(center.X, center.Y - radius), false);
            g.ArcTo(new Point(center.X - radius, center.Y), new Size(radius, radius), 0, true, SweepDirection.Clockwise);
            g.EndFigure(false);
        }
        var pen = new Pen(Brush, thickness, lineCap: PenLineCap.Round);
        using (context.PushTransform(Matrix.CreateTranslation(-center.X, -center.Y) * Matrix.CreateRotation(_angle * Math.PI / 180) * Matrix.CreateTranslation(center.X, center.Y)))
            context.DrawGeometry(null, pen, geometry);
    }
}
