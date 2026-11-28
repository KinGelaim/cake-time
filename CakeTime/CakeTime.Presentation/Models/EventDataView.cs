using Avalonia.Media;

namespace CakeTime.Presentation.Models;

public sealed record EventDataView(
    int Id,
    string Name,
    DateOnly Date,
    int DaysUntil,
    IImage Avatar)
{
    public string DaysUntilText =>
        DaysUntil switch
        {
            0 => "сегодня",
            1 => "завтра",
            _ => $"через {DaysUntil} дн.",
        };
}
