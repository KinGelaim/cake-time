using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CakeTime.Application;

namespace CakeTime.Presentation.ViewModels;

public sealed class EventEditViewModel : EventViewModelBase
{
    public EventEditViewModel(int eventId, EventService eventService) : base(eventService)
    {
        if (_eventService.Events.FirstOrDefault(e => e.Id == eventId) is { } existingEvent)
        {
            EventData = existingEvent;
            SelectedDay = existingEvent.Day;
            DayText = existingEvent.Day.ToString(CultureInfo.InvariantCulture);
            YearText = existingEvent.Year?.ToString(CultureInfo.InvariantCulture);
            SelectedMonth = Months.FirstOrDefault(m => m.Number == existingEvent.Month);
        }
    }

    protected override async Task StartSaveDataAsync()
    {
        try
        {
            await Task.Run(() => _eventService.UpdateEventAsync(EventData));
        }
        catch
        {
            return;
        }

        ClearSelectedData();
    }
}
