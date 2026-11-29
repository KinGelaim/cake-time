namespace CakeTime.Domain;

public interface IEventRepository
{
    Task<List<EventData>> GetEventsAsync();

    Task AddEventAsync(EventData eventData);

    Task UpdateEventAsync(EventData eventData);

    Task DeleteEventAsync(EventData eventData);
}
