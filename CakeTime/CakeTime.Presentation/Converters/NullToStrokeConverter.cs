using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace CakeTime.Presentation.Converters;

/// <summary>
/// Ненулевое значение (ошибка валидации) — красная обводка, иначе прозрачная.
/// </summary>
public sealed class NullToStrokeConverter : IValueConverter
{
    public IBrush ErrorBrush { get; set; } = Brushes.Red;

    public IBrush NormalBrush { get; set; } = Brushes.Transparent;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not null ? ErrorBrush : NormalBrush;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
