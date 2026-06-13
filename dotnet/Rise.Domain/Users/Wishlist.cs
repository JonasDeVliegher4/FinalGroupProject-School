using Rise.Domain.Shows;

namespace Rise.Domain.Users;

public class Wishlist : Entity
{

    public int Id { get; set; } // Primary Key

    // Foreign Keys
    public int UserId { get; set; }
    public int ShowId { get; set; }

    public User User { get; private set; }
    public Show Show { get; private set; }


    private Wishlist(){}

    public Wishlist(User user, Show show)
    {
        User = Guard.Against.Null(user, nameof(User));
        Show = Guard.Against.Null(show, nameof(Show));
    }
}
