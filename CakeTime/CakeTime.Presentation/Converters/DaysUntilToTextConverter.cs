using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace CakeTime.Presentation.Converters;

public sealed class DaysUntilToTextConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not int days)
        {
            return string.Empty;
        }

        return days switch
        {
            0 => "Сегодня",
            1 => "Завтра",
            _ => $"Через {days} дн."
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
