using Avalonia.Controls;
using CakeTime.Infrastructure.Environment;
using CakeTime.Presentation.Environment;
using CakeTime.Presentation.Views;

namespace CakeTime.Presentation.ViewModels;

public class MainViewModel : NotificationObject
{
    public EventListView EventListView { get; } = new();
    public EmptyEventListView EmptyEventListView { get; } = new();
    public CalendarView CalendarView { get; } = new();
    public SettingsView SettingsView { get; } = new();
    public EventAddView EventAddView { get; } = new();

    public DelegateCommand ShowEventListCommand { get; }
    public DelegateCommand ShowCalendarCommand { get; }
    public DelegateCommand ShowSettingsCommand { get; }
    public DelegateCommand ShowEventAddCommand { get; }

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

    public MainViewModel()
    {
        ShowEventListCommand = new DelegateCommand(OnEventListImageClick);
        ShowCalendarCommand = new DelegateCommand(OnCalendarImageClick);
        ShowSettingsCommand = new DelegateCommand(OnSettingsImageClick);
        ShowEventAddCommand = new DelegateCommand(OnEventAddImageClick);

        _currentContent = EventListView;
    }

    private void OnEventListImageClick() => CurrentContent = EventListView;

    private void OnCalendarImageClick() => CurrentContent = CalendarView;

    private void OnSettingsImageClick() => CurrentContent = SettingsView;

    private void OnEventAddImageClick() => CurrentContent = EventAddView;
}
