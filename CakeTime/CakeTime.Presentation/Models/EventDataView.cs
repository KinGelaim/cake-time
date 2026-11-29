using System;
using System.Windows.Input;

namespace CakeTime.Presentation.Models;

public sealed class EventDataView
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public DateOnly Date { get; init; }

    public string DateText { get; init; } = string.Empty;

    public int DaysUntil { get; init; }

    public required ICommand EditCommand { get; init; }
}
