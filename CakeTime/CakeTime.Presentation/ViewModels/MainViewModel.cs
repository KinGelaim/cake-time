using Avalonia.Controls;
using CakeTime.Application;
using CakeTime.Infrastructure.Environment;
using CakeTime.Presentation.Environment;
using CakeTime.Presentation.Views;

namespace CakeTime.Presentation.ViewModels;

public class MainViewModel : NotificationObject
{
    public EventListView EventListView { get; }
    public EmptyEventListView EmptyEventListView { get; } = new();
    public CalendarView CalendarView { get; } = new();
    public SettingsView SettingsView { get; } = new();

    public EventFormView EventAddView { get; }

    public DelegateCommand ShowEventListCommand { get; }
    public DelegateCommand ShowCalendarCommand { get; }
    public DelegateCommand ShowSettingsCommand { get; }
    public DelegateCommand ShowEventAddCommand { get; }

    private readonly EventService _eventService;
    private readonly string _dataDirectory;

    private Control _currentContent;

    public Control CurrentContent
    {
        get => _currentContent;
        set
        {
            _currentContent = value;
            OnPropertyChanged(nameof(CurrentContent));
        }
    }

    public MainViewModel(string dataDirectory, EventService eventService)
    {
        _dataDirectory = dataDirectory;
        _eventService = eventService;

        Task.Run(() => _eventService.LoadEventsAsync())
            .ContinueWith(t =>
            {
                if (!t.IsCompletedSuccessfully)
                {
                    return;
                }

                CurrentContent = GetCurrentEventListContent();
            });

        var eventsListViewModel = new EventsListViewModel(_dataDirectory, _eventService);
        eventsListViewModel.OnEditEventClick += OnEventEditClick;

        var eventAddViewModel = new EventAddViewModel(_dataDirectory, _eventService);
        eventAddViewModel.OnCloseBtnClick += OnEventListImageClick;

        EventListView = new EventListView(eventsListViewModel);
        EventAddView = new EventFormView(eventAddViewModel);

        _eventService.EventsChanged += CheckCurrentEventListContent;

        _currentContent = GetCurrentEventListContent();

        ShowEventListCommand = new DelegateCommand(OnEventListImageClick);
        ShowCalendarCommand = new DelegateCommand(OnCalendarImageClick);
        ShowSettingsCommand = new DelegateCommand(OnSettingsImageClick);
        ShowEventAddCommand = new DelegateCommand(OnEventAddImageClick);
    }

    private Control GetCurrentEventListContent() =>
        _eventService.Events.Count > 0
            ? EventListView
            : EmptyEventListView;

    private void CheckCurrentEventListContent()
    {
        var newContent = GetCurrentEventListContent();
        if (!ReferenceEquals(newContent, CurrentContent))
        {
            CurrentContent = newContent;
        }
    }

    private void OnEventListImageClick() => CurrentContent = GetCurrentEventListContent();

    private void OnCalendarImageClick() => CurrentContent = CalendarView;

    private void OnSettingsImageClick() => CurrentContent = SettingsView;

    private void OnEventAddImageClick() => CurrentContent = EventAddView;

    private void OnEventEditClick(int eventId)
    {
        // TODO: Memory leak (заметка из MAUI-исходника, переносится как есть)
        var eventEditViewModel = new EventEditViewModel(eventId, _dataDirectory, _eventService);
        eventEditViewModel.OnCloseBtnClick += OnEventListImageClick;

        CurrentContent = new EventFormView(eventEditViewModel);
    }
}
