using Avalonia.Media;
using CakeTime.Application;
using CakeTime.Domain;
using CakeTime.Infrastructure.Environment;
using CakeTime.Presentation.Environment;
using CakeTime.Presentation.Models;
using System.Collections.ObjectModel;

namespace CakeTime.Presentation.ViewModels;

public abstract class EventViewModelBase : NotificationObject
{
    private const string TypeBirthday = "birthday";
    private const string TypeEvent = "event";

    private readonly EventService _eventService;

    protected EventService EventService => _eventService;

    private readonly string _dataDirectory;

    private string _eventType = TypeBirthday;

    public DelegateCommand SaveEventCommand { get; }
    public DelegateCommand CloseEventCommand { get; }
    public DelegateCommand DeleteEventCommand { get; }

    public event Action? OnCloseBtnClick;
    public event Action? OnAvatarSelected;

    public bool IsEditMode { get; protected set; }

    /// <summary>"birthday" (Именинник) или "event" (Событие).</summary>
    public string EventType
    {
        get => _eventType;
        set
        {
            _eventType = value;
            OnPropertyChanged(nameof(EventType));
            OnPropertyChanged(nameof(IsBirthdayType));
            OnPropertyChanged(nameof(IsEventType));
        }
    }

    public bool IsBirthdayType => EventType == TypeBirthday;
    public bool IsEventType => EventType == TypeEvent;

    public EventData EventData
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(EventData));
        }
    } = new EventData();

    public IImage AvatarImage { get; private set; }

    public IReadOnlyList<BuiltInAvatar> BuiltInAvatars { get; }

    public string? NameError
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(NameError));
        }
    }

    public string? DayError
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(DayError));
        }
    }

    public string? MonthError
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(MonthError));
        }
    }

    public int? SelectedDay
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(SelectedDay));
        }
    }

    public MonthItem? SelectedMonth
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(SelectedMonth));
        }
    }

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

    protected EventViewModelBase(string dataDirectory, EventService eventService)
    {
        _dataDirectory = dataDirectory;
        _eventService = eventService;

        AvatarImage = AvatarImageLoader.Load(null, dataDirectory);

        BuiltInAvatars = AvatarImageLoader.BuiltInAvatarKeys
            .Select(key => new BuiltInAvatar(
                key,
                AvatarImageLoader.Load(key, dataDirectory),
                new DelegateCommand(() => SelectBuiltInAvatar(key))))
            .ToList();

        SaveEventCommand = new DelegateCommand(OnSaveEventBtnClick);
        CloseEventCommand = new DelegateCommand(OnCloseEventBtnClick);
        DeleteEventCommand = new DelegateCommand(OnDeleteEventBtnClick);
    }

    private void OnSaveEventBtnClick()
    {
        EventData.Day = SelectedDay ?? 0;
        EventData.Month = SelectedMonth?.Number ?? 0;
        EventData.Type = EventType;

        ValidateEventData();

        if (NameError is not null || DayError is not null || MonthError is not null)
        {
            return;
        }

        StartSaveData();
    }

    protected void RaiseClosed() => OnCloseBtnClick?.Invoke();

    protected abstract void StartSaveData();

    private void OnCloseEventBtnClick()
    {
        ClearSelectedData();
        OnCloseBtnClick?.Invoke();
    }

    private void OnDeleteEventBtnClick()
    {
        var id = EventData.Id;

        Task.Run(() => _eventService.DeleteEventAsync(id))
            .ContinueWith(t =>
            {
                if (!t.IsCompletedSuccessfully)
                {
                    return;
                }

                ClearSelectedData();
                OnCloseBtnClick?.Invoke();
            });
    }

    protected void ClearSelectedData()
    {
        SelectedDay = null;
        SelectedMonth = null;
        EventData = new EventData();
        AvatarImage = AvatarImageLoader.Load(null, _dataDirectory);
    }

    /// <summary>
    /// Выбор аватара из встроенного набора.
    /// </summary>
    public void SelectBuiltInAvatar(string key)
    {
        EventData.Avatar = key;
        AvatarImage = AvatarImageLoader.Load(key, _dataDirectory);
        OnAvatarSelected?.Invoke();
    }

    /// <summary>
    /// Копирует выбранный файл в &lt;dataDirectory&gt;/avatars/
    /// и сохраняет относительный путь в EventData.Avatar.
    /// </summary>
    public async Task SetAvatarFromFileAsync(string sourceFilePath)
    {
        var avatarsDirectory = Path.Combine(_dataDirectory, "avatars");
        Directory.CreateDirectory(avatarsDirectory);

        var extension = Path.GetExtension(sourceFilePath);
        if (string.IsNullOrEmpty(extension))
        {
            extension = ".png";
        }

        var fileName = Guid.NewGuid().ToString("N") + extension.ToLowerInvariant();
        var targetPath = Path.Combine(avatarsDirectory, fileName);

        await Task.Run(() => File.Copy(sourceFilePath, targetPath, overwrite: true));

        EventData.Avatar = "avatars/" + fileName;
        AvatarImage = AvatarImageLoader.Load(EventData.Avatar, _dataDirectory);
        OnAvatarSelected?.Invoke();
    }

    private void ValidateEventData()
    {
        NameError = string.IsNullOrEmpty(EventData.Name) || EventData.Name.Length < 3
            ? "Имя должно содержать минимум 3 символа"
            : null;
        DayError = SelectedDay is null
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
