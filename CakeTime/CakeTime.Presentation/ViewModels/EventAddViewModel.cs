using CakeTime.Application;

namespace CakeTime.Presentation.ViewModels;

public sealed class EventAddViewModel : EventViewModelBase
{
    public EventAddViewModel(string dataDirectory, EventService eventService)
        : base(dataDirectory, eventService)
    {
    }

    protected override void StartSaveData() =>
        Task.Run(() => EventService.AddEventAsync(EventData))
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
