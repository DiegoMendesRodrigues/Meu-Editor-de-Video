// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using Avalonia.Data.Converters;

namespace MeuEditorDeVideo.Desktop.Converters;

/// <summary>Tamanho de fonte menor que o do controle pai (por exemplo, a quantidade ao lado do nome de um item).</summary>
public sealed class FontSizeMinus(double amount) : IValueConverter
{
    public static FontSizeMinus Two { get; } = new(2);

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is double size ? Math.Max(1, size - amount) : 12d;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}
