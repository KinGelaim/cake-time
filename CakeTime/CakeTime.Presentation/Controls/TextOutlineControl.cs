using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace CakeTime.Presentation.Controls;

public class TextOutlineControl : Control
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<TextOutlineControl, string>(nameof(Text), string.Empty);

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly StyledProperty<double> FontSizeProperty =
        AvaloniaProperty.Register<TextOutlineControl, double>(nameof(FontSize), 12.0);

    public double FontSize
    {
        get => GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    public static readonly StyledProperty<Color> TextColorProperty =
        AvaloniaProperty.Register<TextOutlineControl, Color>(nameof(TextColor), Colors.White);

    public Color TextColor
    {
        get => GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    public static readonly StyledProperty<Color> OutlineColorProperty =
        AvaloniaProperty.Register<TextOutlineControl, Color>(nameof(OutlineColor), Colors.Black);

    public Color OutlineColor
    {
        get => GetValue(OutlineColorProperty);
        set => SetValue(OutlineColorProperty, value);
    }

    public static readonly StyledProperty<double> OutlineThicknessProperty =
        AvaloniaProperty.Register<TextOutlineControl, double>(nameof(OutlineThickness), 0.0);

    public double OutlineThickness
    {
        get => GetValue(OutlineThicknessProperty);
        set => SetValue(OutlineThicknessProperty, value);
    }

    private FormattedText CreateFormattedText()
    {
        var typeface = new Typeface(FontManager.Current.DefaultFontFamily);
        return new FormattedText(
            Text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            typeface,
            FontSize,
            new SolidColorBrush(TextColor));
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (string.IsNullOrEmpty(Text))
        {
            return availableSize;
        }

        var formattedText = CreateFormattedText();
        return new Size(
            formattedText.WidthIncludingTrailingWhitespace,
            formattedText.Height);
    }

    public override void Render(DrawingContext context)
    {
        if (string.IsNullOrEmpty(Text))
        {
            return;
        }

        var formattedText = CreateFormattedText();
        var geometry = formattedText.BuildGeometry(new Point(0, 0));
        if (geometry is null)
        {
            return;
        }

        var fillBrush = new SolidColorBrush(TextColor);
        var outlinePen = new Pen(new SolidColorBrush(OutlineColor), OutlineThickness);
        context.DrawGeometry(fillBrush, outlinePen, geometry);
    }
}
