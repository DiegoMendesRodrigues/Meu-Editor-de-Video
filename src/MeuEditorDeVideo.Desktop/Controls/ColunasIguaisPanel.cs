using Avalonia;
using Avalonia.Controls;

namespace MeuEditorDeVideo.Desktop.Controls;

/// <summary>
/// Painel de grade com um número fixo de colunas de largura igual, que ocupam sempre a largura inteira disponível (sem sobra no lado direito,
/// ao contrário de um WrapPanel com itens de largura fixa). Cada linha tem a altura do seu item mais alto e todos os itens da linha recebem
/// essa altura; linhas diferentes têm alturas diferentes.
/// </summary>
public sealed class ColunasIguaisPanel : Panel
{
    public static readonly StyledProperty<int> ColumnsProperty = AvaloniaProperty.Register<ColunasIguaisPanel, int>(nameof(Columns), 4);

    public static readonly StyledProperty<double> SpacingProperty = AvaloniaProperty.Register<ColunasIguaisPanel, double>(nameof(Spacing), 12);

    static ColunasIguaisPanel()
    {
        AffectsMeasure<ColunasIguaisPanel>(ColumnsProperty, SpacingProperty);
    }

    /// <summary>Quantos itens por linha (sempre este número, qualquer que seja a largura da tela).</summary>
    public int Columns
    {
        get => GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    /// <summary>Espaço entre colunas e entre linhas.</summary>
    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    private double CellWidth(double total)
    {
        var columns = Math.Max(1, Columns);
        return Math.Max(0, (total - Spacing * (columns - 1)) / columns);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var columns = Math.Max(1, Columns);
        var total = double.IsInfinity(availableSize.Width) ? 0 : availableSize.Width;
        var cell = CellWidth(total);
        var items = Children.Where(c => c.IsVisible).ToList();
        double height = 0;
        for (var i = 0; i < items.Count; i += columns)
        {
            double row = 0;
            for (var j = i; j < Math.Min(i + columns, items.Count); j++)
            {
                items[j].Measure(new Size(cell, double.PositiveInfinity));
                row = Math.Max(row, items[j].DesiredSize.Height);
            }
            height += row + (i + columns < items.Count ? Spacing : 0);
        }
        return new Size(total, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var columns = Math.Max(1, Columns);
        var cell = CellWidth(finalSize.Width);
        var items = Children.Where(c => c.IsVisible).ToList();
        double y = 0;
        for (var i = 0; i < items.Count; i += columns)
        {
            var row = items.Skip(i).Take(columns).Max(c => c.DesiredSize.Height);
            for (var j = i; j < Math.Min(i + columns, items.Count); j++)
                items[j].Arrange(new Rect((j - i) * (cell + Spacing), y, cell, row));
            y += row + Spacing;
        }
        return finalSize;
    }
}
