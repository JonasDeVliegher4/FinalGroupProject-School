namespace Rise.Shared.Tickets
{
    public interface ITicketService
    {
        Task<TicketDto> GetTicketAsync(int ticketId);
        Task<IEnumerable<TicketDto>> GetAllTicketsAsync();
        Task<IEnumerable<TicketDto>> GetTicketsByAuthIdAsync(string authId);
    }
}
