// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Immutable;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using MeuEditorDeVideo.Domain.Model;
using MeuEditorDeVideo.Presentation.Media;
using System.Windows.Input;

namespace MeuEditorDeVideo.Desktop.Controls;

/// <summary>
/// Editor da curva de velocidade do clipe (Time Warp): o eixo X é o tempo do clipe, o Y a velocidade (0,1× a 10×, escala
/// logarítmica, linha de 1×). Arraste um ponto para mudar tempo e velocidade; clique duas vezes no vazio para criar um ponto e em
/// um ponto (ou Delete) para removê-lo. Teclado: Tab/Shift+Tab trocam de ponto, as setas movem o selecionado (Shift = passo maior).
/// A lógica (conversões, busca, edição) é <see cref="SpeedRampEditing"/>; aqui ficam só o desenho e os eventos.
/// </summary>
public sealed class SpeedRampEditor : Control
{
    public static readonly StyledProperty<ImmutableList<SpeedPoint>?> PointsProperty =
        AvaloniaProperty.Register<SpeedRampEditor, ImmutableList<SpeedPoint>?>(nameof(Points));

    public static readonly StyledProperty<bool> SmoothProperty = AvaloniaProperty.Register<SpeedRampEditor, bool>(nameof(Smooth));

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<SpeedRampEditor, int>(nameof(SelectedIndex), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>Recebe a lista de pontos (<c>IReadOnlyList&lt;SpeedPoint&gt;</c>) a cada mudança, inclusive durante o arraste.</summary>
    public static readonly StyledProperty<ICommand?> EditCommandProperty = AvaloniaProperty.Register<SpeedRampEditor, ICommand?>(nameof(EditCommand));

    private const double Pad = 8;
    private const double HitRadius = 9;
    private ImmutableList<SpeedPoint> _points = [new(0, 1), new(1, 1)];
    private int _dragging = -1;

    static SpeedRampEditor()
    {
        AffectsRender<SpeedRampEditor>(PointsProperty, SmoothProperty, SelectedIndexProperty);
        PointsProperty.Changed.AddClassHandler<SpeedRampEditor>((editor, e) =>
        {
            // Durante um arraste a lista local é a verdade (o modelo devolve os mesmos pontos com atraso).
            if (editor._dragging < 0) editor._points = e.NewValue as ImmutableList<SpeedPoint> is { Count: >= 2 } list ? list : [new(0, 1), new(1, 1)];
        });
    }

    public SpeedRampEditor()
    {
        Focusable = true;
        ActualThemeVariantChanged += (_, _) => InvalidateVisual();
        GotFocus += (_, _) => InvalidateVisual();
        LostFocus += (_, _) => InvalidateVisual();
        MinHeight = 90;
        AutomationProperties.SetName(this, "Editor da curva de velocidade");
    }

    public ImmutableList<SpeedPoint>? Points
    {
        get => GetValue(PointsProperty);
        set => SetValue(PointsProperty, value);
    }

    public bool Smooth
    {
        get => GetValue(SmoothProperty);
        set => SetValue(SmoothProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public ICommand? EditCommand
    {
        get => GetValue(EditCommandProperty);
        set => SetValue(EditCommandProperty, value);
    }

    /// <summary>Pontos que o editor mostra agora (cópia, para os testes).</summary>
    public IReadOnlyList<SpeedPoint> CurrentPoints => _points;

    private Rect Area => new(Pad, Pad, Math.Max(1, Bounds.Width - 2 * Pad), Math.Max(1, Bounds.Height - 2 * Pad));

    private Point ToScreen(SpeedPoint p)
    {
        var a = Area;
        var px = SpeedRampEditing.ToPixel(p, a.Width, a.Height);
        return new Point(a.Left + px.X, a.Top + px.Y);
    }

    protected override Size MeasureOverride(Size availableSize) =>
        new(double.IsInfinity(availableSize.Width) ? 220 : availableSize.Width, Math.Max(MinHeight, Height is double.NaN ? 110 : Height));

    private int Hit(Point p)
    {
        var a = Area;
        return SpeedRampEditing.HitTest(_points, p.X - a.Left, p.Y - a.Top, a.Width, a.Height, HitRadius);
    }

    /// <summary>Aplica uma nova lista de pontos: atualiza o desenho e avisa o modelo.</summary>
    internal void Apply(ImmutableList<SpeedPoint> points, int selected)
    {
        _points = points;
        SelectedIndex = Math.Clamp(selected, 0, points.Count - 1);
        InvalidateVisual();
        if (EditCommand is { } command && command.CanExecute(points)) command.Execute(points);
    }

    public override void Render(DrawingContext context)
    {
        var area = Area;
        var bg = this.Brush("Med.PanelAlt", Brushes.Black);
        var grid = this.Brush("Med.Border", Brushes.Gray);
        var accent = this.Brush("Med.Accent", Brushes.DodgerBlue);
        var text = this.Brush("Med.Text", Brushes.White);
        context.DrawRectangle(bg, null, new Rect(Bounds.Size), 4, 4);
        var gridPen = new Pen(grid, 1);
        foreach (var (speed, major) in new[] { (0.1, false), (0.5, false), (1.0, true), (2.0, false), (10.0, false) })
        {
            var y = area.Top + (1 - SpeedRampEditing.SpeedToUnit(speed)) * area.Height;
            context.DrawLine(major ? new Pen(grid, 1.5, DashStyle.Dash) : gridPen, new Point(area.Left, y), new Point(area.Right, y));
            var label = new FormattedText(speed.ToString("0.#", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")) + "×", System.Globalization.CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight, Typeface.Default, 9, text);
            context.DrawText(label, new Point(area.Left + 2, Math.Clamp(y - 11, 0, Bounds.Height - 11)));
        }
        for (var i = 1; i < 4; i++)
        {
            var x = area.Left + area.Width * i / 4;
            context.DrawLine(gridPen, new Point(x, area.Top), new Point(x, area.Bottom));
        }

        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            const int steps = 96;
            for (var i = 0; i <= steps; i++)
            {
                var f = (double)i / steps;
                var p = ToScreen(new SpeedPoint(f, SpeedRamps.Raw(_points, f, Smooth)));
                if (i == 0) ctx.BeginFigure(p, false);
                else ctx.LineTo(p);
            }
            ctx.EndFigure(false);
        }
        context.DrawGeometry(null, new Pen(accent, 2), geometry);

        var ring = new Pen(bg, 1.5);
        var selected = Math.Clamp(SelectedIndex, 0, _points.Count - 1);
        for (var i = 0; i < _points.Count; i++)
        {
            var c = ToScreen(_points[i]);
            context.DrawEllipse(i == selected ? text : accent, i == selected ? new Pen(accent, 2) : ring, c, i == selected ? 6 : 5, i == selected ? 6 : 5);
        }
        if (IsKeyboardFocusWithin) context.DrawRectangle(null, new Pen(accent, 1, DashStyle.Dot), new Rect(Bounds.Size).Deflate(0.5), 4, 4);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var props = e.GetCurrentPoint(this).Properties;
        if (!props.IsLeftButtonPressed) return;
        Focus();
        var pos = e.GetPosition(this);
        var hit = Hit(pos);
        var a = Area;
        if (e.ClickCount >= 2)
        {
            if (hit >= 0)
            {
                Apply(SpeedRampEditing.Remove(_points, hit), Math.Max(0, hit - 1));
            }
            else
            {
                var c = SpeedRampEditing.FromPixel(pos.X - a.Left, pos.Y - a.Top, a.Width, a.Height);
                var (list, index) = SpeedRampEditing.Insert(_points, c.Position, c.Speed);
                if (index >= 0) Apply(list, index);
            }
            e.Handled = true;
            return;
        }
        if (hit < 0) return;
        SelectedIndex = hit;
        _dragging = hit;
        e.Pointer.Capture(this);
        InvalidateVisual();
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_dragging < 0) return;
        var a = Area;
        var pos = e.GetPosition(this);
        var c = SpeedRampEditing.FromPixel(pos.X - a.Left, pos.Y - a.Top, a.Width, a.Height);
        Apply(SpeedRampEditing.Move(_points, _dragging, c.Position, c.Speed), _dragging);
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        EndDrag(e.Pointer);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _dragging = -1;
    }

    private void EndDrag(IPointer pointer)
    {
        if (_dragging < 0) return;
        _dragging = -1;
        pointer.Capture(null);
        // Depois do arraste, o modelo manda a lista final e o editor volta a segui-lo.
        if (Points is { Count: >= 2 } fromModel) _points = fromModel;
        InvalidateVisual();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        var index = Math.Clamp(SelectedIndex, 0, _points.Count - 1);
        var big = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
        var step = big ? 0.05 : 0.01;
        var factor = big ? 1.25 : 1.05;
        switch (e.Key)
        {
            case Key.Tab when e.KeyModifiers.HasFlag(KeyModifiers.Shift):
                if (index > 0) SelectIndex(index - 1); else return;
                break;
            case Key.Tab:
                if (index < _points.Count - 1) SelectIndex(index + 1); else return;
                break;
            case Key.Left: Apply(SpeedRampEditing.Nudge(_points, index, -step, 1), index); break;
            case Key.Right: Apply(SpeedRampEditing.Nudge(_points, index, step, 1), index); break;
            case Key.Up: Apply(SpeedRampEditing.Nudge(_points, index, 0, factor), index); break;
            case Key.Down: Apply(SpeedRampEditing.Nudge(_points, index, 0, 1 / factor), index); break;
            case Key.Delete or Key.Back:
                Apply(SpeedRampEditing.Remove(_points, index), Math.Max(0, index - 1));
                break;
            default: return;
        }
        e.Handled = true;
    }

    private void SelectIndex(int index)
    {
        SelectedIndex = index;
        InvalidateVisual();
    }
}
