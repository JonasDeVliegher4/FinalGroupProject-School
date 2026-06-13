namespace Rise.Domain.Genres;

public class Genre : Entity
{
    public string Description { get; private set; }

    private Genre(){}
    public Genre(string description)
    {
        Description = Guard.Against.NullOrWhiteSpace(description, nameof(Description));
    }
}
