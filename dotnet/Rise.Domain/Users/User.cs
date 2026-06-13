using Rise.Domain.Cinemas;

namespace Rise.Domain.Users;

public class User : Entity
{
    public string Email { get; set; }
    public Cinema FavoriteCinema { get; set; }
    //public bool IsBlocked { get; private set; }
    //public string UserName { get; private set; }

    public string AuthId { get; set; }
    public string V1 { get; }
    public Cinema Cinema { get; }
    public string V2 { get; }

    private User() { }

    public User(string email, Cinema favoriteCinema, /*String userName,*/ String authId /*, bool isBlocked*/)
    {
        Email = Guard.Against.InvalidFormat(email, nameof(Email), @"^[\w\-\.]+@([\w\-]+\.)+[\w\-]{2,4}$");
        FavoriteCinema = Guard.Against.Null(favoriteCinema, nameof(FavoriteCinema));
        //UserName = Guard.Against.NullOrEmpty(userName, nameof(UserName)); ;
        AuthId = Guard.Against.NullOrEmpty(authId, nameof(AuthId)); ;
        //IsBlocked = isBlocked;
    }

    public User(string email, Cinema favoriteCinema)
    {
        Email = Guard.Against.InvalidFormat(email, nameof(Email), @"^[\w\-\.]+@([\w\-]+\.)+[\w\-]{2,4}$");
        FavoriteCinema = Guard.Against.Null(favoriteCinema, nameof(FavoriteCinema));
        AuthId = string.Empty; // or provide a default value
        V1 = string.Empty; // or provide a default value
        Cinema = favoriteCinema; // or provide a default value
        V2 = string.Empty; // or provide a default value
    }
}
