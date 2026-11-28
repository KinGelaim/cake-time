using CakeTime.Application;

namespace CakeTime.Presentation.ViewModels;

public sealed class EventEditViewModel : EventViewModelBase
{
    public EventEditViewModel(int eventId, string dataDirectory, EventService eventService)
        : base(dataDirectory, eventService)
    {
        IsEditMode = true;

        // TODO: Memory leak (заметка из MAUI-исходника, переносится как есть)
        EventData = EventService.Events.First(e => e.Id == eventId);
        SelectedDay = EventData.Day;
        SelectedMonth = Months.First(m => m.Number == EventData.Month);
        EventType = string.IsNullOrEmpty(EventData.Type) ? "birthday" : EventData.Type;
    }

    protected override void StartSaveData() =>
        Task.Run(() => EventService.UpdateEventAsync(EventData))
            .ContinueWith(t =>
            {
                if (!t.IsCompletedSuccessfully)
                {
                    return;
                }

                ClearSelectedData();
                RaiseClosed();
            });
}
