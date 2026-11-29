using System.Threading.Tasks;
using CakeTime.Application;

namespace CakeTime.Presentation.ViewModels;

public sealed class EventAddViewModel(EventService eventService) : EventViewModelBase(eventService)
{
    protected override async Task StartSaveDataAsync()
    {
        try
        {
            await Task.Run(() => _eventService.AddEventAsync(EventData));
        }
        catch
        {
            return;
        }

        ClearSelectedData();
    }
}
