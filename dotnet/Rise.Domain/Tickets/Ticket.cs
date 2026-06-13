using Rise.Domain.Shows;
using Rise.Domain.Users;

namespace Rise.Domain.Tickets;

public class Ticket : Entity
{
    public Showing Showing { get; private set; }
    public User User { get; private set; }

    private Ticket(){}

    public Ticket(Showing showing, User user)
    {
        Showing = Guard.Against.Null(showing, nameof(Showing));
        User = Guard.Against.Null(user, nameof(User));
    }
}
