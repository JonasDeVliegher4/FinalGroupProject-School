using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Events;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers.Events
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
        private readonly IEventService eventService;

        public EventController(IEventService eventService)
        {
            this.eventService = eventService;
        }

        [SwaggerOperation("Returns a list of all the events.")]
        [HttpGet, AllowAnonymous]
        public async Task<IEnumerable<EventDto.Index>> GetEvents()
        {
            return await eventService.GetEventsAsync();
        }
    }
}
