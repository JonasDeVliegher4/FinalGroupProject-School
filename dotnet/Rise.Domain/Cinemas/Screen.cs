namespace Rise.Domain.Cinemas;

public class Screen : Entity
{
    public Cinema Cinema { get; private set; }
    public string Name { get; private set; }
    public int SeatCapacity { get; private set; }

     private Screen() { }

    public Screen(Cinema cinema, string name, int seatCapacity)
    {
        Cinema = Guard.Against.Null(cinema, nameof(Cinema));
        Name = Guard.Against.NullOrWhiteSpace(name, nameof(Name));
        SeatCapacity = Guard.Against.NegativeOrZero(seatCapacity, nameof(SeatCapacity));
    }
}
