using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Tickets;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers.Tickets
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService ticketService;

        public TicketController(ITicketService ticketService)
        {
            this.ticketService = ticketService;
        }

        [SwaggerOperation("Returns a list of all the tickets.")]
        [HttpGet, Authorize(Roles = "Administator")]
        public async Task<IEnumerable<TicketDto>> GetAllTickets()
        {
            return await ticketService.GetAllTicketsAsync();
        }

        [SwaggerOperation("Returns a specific ticket.")]
        [HttpGet("{ticketId}"),Authorize(Roles = "User")]
        public async Task<TicketDto> GetTicket(int ticketId)
        {
            return await ticketService.GetTicketAsync(ticketId);
        }

        [SwaggerOperation("Returns a list of tickets for a specific user by AuthId.")]
        //[HttpGet("auth/{authId}"), Authorize(Roles = "User")] //android werkt anders niet met api, token die opgehaalt wordt is niet correct
        [HttpGet("auth/{authId}"), AllowAnonymous]
        public async Task<IEnumerable<TicketDto>> GetTicketsByAuthId(string authId)
        {
            return await ticketService.GetTicketsByAuthIdAsync(authId);
        }
    }
}
