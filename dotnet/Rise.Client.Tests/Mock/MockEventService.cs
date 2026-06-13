using Rise.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rise.Client.Mock
{
    public class MockEventService:IEventService
    {
        public Task<IEnumerable<EventDto.Index>> GetEventsAsync()
        {
            // Return a mock list of EventDto.Index
            var mockEvents = new List<EventDto.Index>
            {
                new EventDto.Index { Date = DateTime.Now.AddDays(1), Titel = "Future Event 1", Description = "Beschrijving", Location = "Lumiere Antwerpen", Price = 21.99 },
                new EventDto.Index { Date = DateTime.Now.AddDays(2), Titel = "Future Event 2", Description = "Beschrijving", Location = "Lumiere Antwerpen", Price = 21.99 },
                new EventDto.Index { Date = DateTime.Now.AddDays(-1), Titel = "Past Event", Description = "Beschrijving", Location = "Lumiere Antwerpen", Price = 21.99 }
            };

            return Task.FromResult(mockEvents.AsEnumerable());
        }

        public Task<IEnumerable<EventDto.Index>> GetIndexAsync()
        {
            var mockIndex = new List<EventDto.Index>
            {
                new EventDto.Index { Date = DateTime.Now.AddDays(1), Titel = "Future Event 1", Description = "Beschrijving", Location = "Lumiere Antwerpen", Price = 21.99 },
                new EventDto.Index { Date = DateTime.Now.AddDays(2), Titel = "Future Event 2", Description = "Beschrijving", Location = "Lumiere Antwerpen", Price = 21.99 },
                new EventDto.Index { Date = DateTime.Now.AddDays(-1), Titel = "Past Event", Description = "Beschrijving", Location = "Lumiere Antwerpen", Price = 21.99 }
            };

            return Task.FromResult(mockIndex.AsEnumerable());
        }
    }
}
