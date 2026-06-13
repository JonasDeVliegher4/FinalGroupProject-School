using Rise.Shared.Showings;
using Rise.Shared.Users;

namespace Rise.Shared.Tickets
{
    public class TicketDto
    {
        public int Id { get; set; }
        public ShowingDto.Detail? Showing { get; set; }
        public UserDto.Index? User { get; set; }
    }
}
