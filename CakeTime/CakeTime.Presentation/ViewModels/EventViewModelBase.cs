using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CakeTime.Application;
using CakeTime.Domain;
using CakeTime.Presentation.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CakeTime.Presentation.ViewModels;

public abstract partial class EventViewModelBase : ViewModelBase
{
#pragma warning disable CA1051 // Не объявляйте видимые поля экземпляров (1-в-1 с MAUI: VM-наследники используют поле)
    protected readonly EventService _eventService;
#pragma warning restore CA1051

    public event Action? OnCloseBtnClick;

    [ObservableProperty]
    public partial EventData EventData { get; set; } = new EventData();

    [ObservableProperty]
    public partial string? DayText { get; set; }

    [ObservableProperty]
    public partial string? YearText { get; set; }

    [ObservableProperty]
    public partial int? SelectedDay { get; set; }

    [ObservableProperty]
    public partial MonthItem? SelectedMonth { get; set; }

    [ObservableProperty]
    public partial string? NameError { get; set; }

    [ObservableProperty]
    public partial string? DayError { get; set; }

    [ObservableProperty]
    public partial string? MonthError { get; set; }

    public ObservableCollection<MonthItem> Months { get; } =
    [
        new MonthItem { Number = 1, Name = "Январь" },
        new MonthItem { Number = 2, Name = "Февраль" },
        new MonthItem { Number = 3, Name = "Март" },
        new MonthItem { Number = 4, Name = "Апрель" },
        new MonthItem { Number = 5, Name = "Май" },
        new MonthItem { Number = 6, Name = "Июнь" },
        new MonthItem { Number = 7, Name = "Июль" },
        new MonthItem { Number = 8, Name = "Август" },
        new MonthItem { Number = 9, Name = "Сентябрь" },
        new MonthItem { Number = 10, Name = "Октябрь" },
        new MonthItem { Number = 11, Name = "Ноябрь" },
        new MonthItem { Number = 12, Name = "Декабрь" }
    ];

    protected EventViewModelBase(EventService eventService)
    {
        _eventService = eventService;
    }

    [RelayCommand]
    private async Task SaveEvent()
    {
        EventData.Day = int.TryParse(DayText, out var day) ? day : 0;
        EventData.Year = int.TryParse(YearText, out var year) ? (int?)year : null;
        EventData.Month = SelectedMonth?.Number ?? 0;

        ValidateEventData();

        if (NameError is not null || DayError is not null || MonthError is not null)
        {
            return;
        }

        await StartSaveDataAsync();
    }

    protected abstract Task StartSaveDataAsync();

    [RelayCommand]
    private void CloseEvent()
    {
        ClearSelectedData();
        OnCloseBtnClick?.Invoke();
    }

    protected void ClearSelectedData()
    {
        SelectedDay = null;
        SelectedMonth = null;
        DayText = null;
        YearText = null;
        EventData = new EventData();
    }

    private void ValidateEventData()
    {
        NameError = string.IsNullOrEmpty(EventData.Name) || EventData.Name.Length < 3
            ? "Имя должно содержать минимум 3 символа"
            : null;
        DayError = string.IsNullOrWhiteSpace(DayText)
            ? "Необходимо заполнить день"
            : EventData.Day is <= 0 or > 31
                ? "День должен быть между 1 и 31"
                : null;
        MonthError = SelectedMonth is null
            ? "Необходимо выбрать месяц"
            : EventData.Month is <= 0 or > 12
                ? "Месяц должен быть между 1 и 12"
                : null;
    }
}
