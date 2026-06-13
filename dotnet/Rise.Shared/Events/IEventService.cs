namespace Rise.Shared.Events
{
    public interface IEventService
    {
        Task<IEnumerable<EventDto.Index>> GetIndexAsync();
        Task<IEnumerable<EventDto.Index>> GetEventsAsync();

    }
}
