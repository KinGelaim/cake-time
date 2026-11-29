using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace CakeTime.Presentation.Controls;

public enum TextHAlign
{
    Left,
    Center,
    Right,
}

public enum TextVAlign
{
    Top,
    Center,
    Bottom,
}

/// <summary>
/// Текст с обводкой (аналог TextOutlineDrawable из MAUI-версии).
/// </summary>
public class OutlinedText : Control
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<OutlinedText, string>(nameof(Text), string.Empty);

    public static readonly StyledProperty<double> FontSizeProperty =
        AvaloniaProperty.Register<OutlinedText, double>(nameof(FontSize), 38);

    public static readonly StyledProperty<IBrush> FillProperty =
        AvaloniaProperty.Register<OutlinedText, IBrush>(nameof(Fill), Brushes.Black);

    public static readonly StyledProperty<IBrush> StrokeProperty =
        AvaloniaProperty.Register<OutlinedText, IBrush>(nameof(Stroke), Brushes.Black);

    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<OutlinedText, double>(nameof(StrokeThickness), 0);

    public static readonly StyledProperty<TextHAlign> HorizontalTextAlignmentProperty =
        AvaloniaProperty.Register<OutlinedText, TextHAlign>(nameof(HorizontalTextAlignment), TextHAlign.Center);

    public static readonly StyledProperty<TextVAlign> VerticalTextAlignmentProperty =
        AvaloniaProperty.Register<OutlinedText, TextVAlign>(nameof(VerticalTextAlignment), TextVAlign.Center);

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public double FontSize
    {
        get => GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    public IBrush Fill
    {
        get => GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    public IBrush Stroke
    {
        get => GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    public double StrokeThickness
    {
        get => GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    public TextHAlign HorizontalTextAlignment
    {
        get => GetValue(HorizontalTextAlignmentProperty);
        set => SetValue(HorizontalTextAlignmentProperty, value);
    }

    public TextVAlign VerticalTextAlignment
    {
        get => GetValue(VerticalTextAlignmentProperty);
        set => SetValue(VerticalTextAlignmentProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (string.IsNullOrEmpty(Text) || Bounds.Width <= 0 || Bounds.Height <= 0)
        {
            return;
        }

        var formattedText = new FormattedText(
            Text,
            CultureInfo.CurrentUICulture,
            FlowDirection.LeftToRight,
            new Typeface("Inter"),
            FontSize,
            Fill)
        {
            MaxTextWidth = Bounds.Width,
        };

        var width = formattedText.Width;
        var height = formattedText.Height;

        double x = HorizontalTextAlignment switch
        {
            TextHAlign.Center => (Bounds.Width - width) / 2,
            TextHAlign.Right => Bounds.Width - width,
            _ => 0,
        };

        double y = VerticalTextAlignment switch
        {
            TextVAlign.Center => (Bounds.Height - height) / 2,
            TextVAlign.Bottom => Bounds.Height - height,
            _ => 0,
        };

        var geometry = formattedText.BuildGeometry(new Point(x, y));
        if (geometry is null)
        {
            return;
        }

        var pen = StrokeThickness > 0
            ? new Pen(Stroke, StrokeThickness)
            : null;

        context.DrawGeometry(Fill, pen, geometry);
    }
}
