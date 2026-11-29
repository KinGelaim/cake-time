using System.Threading.Tasks;
using Avalonia.Threading;
using CakeTime.Application;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CakeTime.Presentation.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly EventService _eventService;

    [ObservableProperty]
    public partial object? CurrentViewModel { get; set; }

    public EventsListViewModel EventsListViewModel { get; }
    public EmptyEventListViewModel EmptyEventListViewModel { get; }
    public CalendarViewModel CalendarViewModel { get; }
    public SettingsViewModel SettingsViewModel { get; }
    public EventAddViewModel EventAddViewModel { get; }

    public MainViewModel(EventService eventService)
    {
        _eventService = eventService;

        EventsListViewModel = new EventsListViewModel(_eventService);
        EmptyEventListViewModel = new EmptyEventListViewModel();
        CalendarViewModel = new CalendarViewModel();
        SettingsViewModel = new SettingsViewModel();
        EventAddViewModel = new EventAddViewModel(_eventService);

        EventsListViewModel.OnEditEventClick += OnEventEditClick;
        EventAddViewModel.OnCloseBtnClick += OnEventListImageClick;

        _eventService.EventsChanged += () => Dispatcher.UIThread.Post(SwitchToEventsListIfCurrentIsEventPage);

        CurrentViewModel = GetCurrentEventsListViewModel();

        _ = InitializeAsync();
    }

    private object? GetCurrentEventsListViewModel() =>
        _eventService.Events.Count > 0 ? EventsListViewModel : EmptyEventListViewModel;

    private void SwitchToEventsListIfCurrentIsEventPage()
    {
        var newViewModel = GetCurrentEventsListViewModel();
        if (!ReferenceEquals(newViewModel, CurrentViewModel))
        {
            CurrentViewModel = newViewModel;
        }
    }

    [RelayCommand]
    private void ShowEvents()
    {
        CurrentViewModel = GetCurrentEventsListViewModel();
    }

    [RelayCommand]
    private void ShowCalendar()
    {
        CurrentViewModel = CalendarViewModel;
    }

    [RelayCommand]
    private void ShowSettings()
    {
        CurrentViewModel = SettingsViewModel;
    }

    [RelayCommand]
    private void ShowAddEvent()
    {
        CurrentViewModel = EventAddViewModel;
    }

    private void OnEventListImageClick()
    {
        CurrentViewModel = GetCurrentEventsListViewModel();
    }

    private void OnEventEditClick(int eventId)
    {
        var eventEditViewModel = new EventEditViewModel(eventId, _eventService);
        eventEditViewModel.OnCloseBtnClick += OnEventListImageClick;
        CurrentViewModel = eventEditViewModel;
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

        CurrentViewModel = GetCurrentEventsListViewModel();
    }
}
