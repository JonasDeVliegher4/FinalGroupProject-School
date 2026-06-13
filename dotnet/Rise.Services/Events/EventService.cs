using Microsoft.EntityFrameworkCore;
using Rise.Persistence;
using Rise.Shared.Events;

namespace Rise.Services.Events
{
    public class EventService : IEventService
    {
        private readonly ApplicationDbContext dbContext;

        public EventService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<EventDto.Index>> GetIndexAsync()
        {
            var query = dbContext.Events.AsQueryable();
            var events = await query.Select(x => new EventDto.Index
            {
                Id = x.Id,
                Titel = x.Titel,
                Poster = x.Poster,
                PosterAndroid=x.PosterAndroid,
                Date = x.Date,
                Location = x.Location.Name,
                Description = x.Description,
                Price = x.Price
            }).ToListAsync();

            return events;
        }

        public async Task<IEnumerable<EventDto.Index>> GetEventsAsync()
        {
            return await GetIndexAsync();
        }
    }
}
