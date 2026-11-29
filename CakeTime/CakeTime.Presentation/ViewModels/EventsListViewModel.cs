using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CakeTime.Application;
using CakeTime.Presentation.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CakeTime.Presentation.ViewModels;

public sealed partial class EventsListViewModel : ViewModelBase
{
    private readonly EventService _eventService;

    [ObservableProperty]
    public partial ObservableCollection<EventDataGroup> EventsGroups { get; set; } = [];

    public event Action<int>? OnEditEventClick;

    public EventsListViewModel(EventService eventService)
    {
        _eventService = eventService;

        _eventService.EventsChanged += () => Dispatcher.UIThread.Post(LoadEvents);

        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        try
        {
            await _eventService.LoadEventsAsync();
        }
        catch
        {
            return;
        }

        LoadEvents();
    }

    private void LoadEvents()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var currentYear = today.Year;
        var nextYear = currentYear + 1;

        var eventsWithDate = _eventService.Events
            .Select(e =>
            {
                var eventDateThisYear = new DateOnly(currentYear, e.Month, e.Day);
                var eventDateNextYear = new DateOnly(nextYear, e.Month, e.Day);

                var targetDate = eventDateThisYear >= today
                    ? eventDateThisYear
                    : eventDateNextYear;
                return new { Event = e, Date = targetDate };
            })
            .ToList();

        var sortedEvents = eventsWithDate
            .OrderBy(e => e.Date)
            .ThenBy(e => e.Event.Id)
            .ToList();

        var grouped = sortedEvents
            .GroupBy(e => new
            {
                e.Date.Year,
                MonthName = e.Date.ToString("MMMM", new CultureInfo("ru-RU"))
            })
            .Select(g =>
                new EventDataGroup($"{g.Key.MonthName} {g.Key.Year}")
                {
                    Events = g
                        .Select(e => new EventDataView
                        {
                            Id = e.Event.Id,
                            Name = e.Event.Name,
                            Date = e.Date,
                            DateText = e.Date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                            DaysUntil = (int)(e.Date.DayNumber - today.DayNumber),
                            EditCommand = new RelayCommand(() => OnEditEventClick?.Invoke(e.Event.Id))
                        })
                        .ToList()
                })
            .ToList();

        EventsGroups.Clear();
        foreach (var group in grouped)
        {
            EventsGroups.Add(group);
        }
    }
}
