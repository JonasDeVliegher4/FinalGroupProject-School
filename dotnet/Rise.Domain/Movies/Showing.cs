using Rise.Domain.Cinemas;

namespace Rise.Domain.Shows;

public class Showing : Entity
{
    public Screen Screen { get; private set; }

    public Show Show { get; private set; }
    public DateTime ShowTime { get; private set; }
    public DateTime ShowDate { get; private set; }
    public double Price { get; private set; }

    private Showing(){}

    public Showing(Screen screen, Show show, DateTime showTime, DateTime showDate, double price)
    {
        Screen = Guard.Against.Null(screen, nameof(Screen));
        Show = Guard.Against.Null(show, nameof(Show));
        ShowTime = Guard.Against.Null(showTime, nameof(ShowTime));
        ShowDate = Guard.Against.Null(showDate, nameof(ShowDate));
        Price = Guard.Against.NegativeOrZero(price, nameof(Price));
    }
}
