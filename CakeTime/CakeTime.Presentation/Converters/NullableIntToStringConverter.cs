using System.Globalization;
using Avalonia.Data.Converters;

namespace CakeTime.Presentation.Converters;

/// <summary>
/// int? (день, год) в текст TextBox и обратно. Пусто/не-число — null.
/// </summary>
public sealed class NullableIntToStringConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is int number ? number.ToString(culture) : string.Empty;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string text)
        {
            return null;
        }

        text = text.Trim();
        if (text.Length == 0)
        {
            return null;
        }

        return int.TryParse(
            text,
            NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,
            out var result)
            ? (object?)result
            : null;
    }
}
