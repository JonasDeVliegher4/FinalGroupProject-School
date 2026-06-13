using Rise.Shared.Tickets;
using System.Net.Http.Json;

namespace Rise.Client.Pages.TicketOverview
{
    public class TicketService : ITicketService
    {
        private readonly HttpClient httpClient;
        private const string endpoint = "api/ticket";

        public TicketService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<TicketDto>> GetAllTicketsAsync()
        {
            var tickets = await httpClient.GetFromJsonAsync<IEnumerable<TicketDto>>($"{endpoint}");
            return tickets ?? new List<TicketDto>();
        }

        public async Task<TicketDto> GetTicketAsync(int ticketId)
        {
            var ticket = await httpClient.GetFromJsonAsync<TicketDto>($"{endpoint}/{ticketId}");
            return ticket ?? new TicketDto();
        }

        // New method to fetch tickets by AuthId
        public async Task<IEnumerable<TicketDto>> GetTicketsByAuthIdAsync(string authId)
        {
            var tickets = await httpClient.GetFromJsonAsync<IEnumerable<TicketDto>>($"{endpoint}/auth/{authId}");
            return tickets ?? new List<TicketDto>();
        }
    }
}
