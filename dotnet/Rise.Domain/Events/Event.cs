using Rise.Domain.Cinemas;

namespace Rise.Domain.Events
{
    public class Event : Entity
    {
        public string Titel { get; private set; }
        public string Poster { get; private set; }

        public string PosterAndroid { get; private set; }
        public DateTime Date { get; private set; }
        public Cinema Location { get; private set; }
        public string Description { get; private set; }
        public double Price { get; private set; }

        private Event(){}
        public Event(string titel, string poster, string posterAndroid,DateTime date, Cinema location, string description, double price)
        {
            Titel = Guard.Against.NullOrWhiteSpace(titel, nameof(Titel));
            Poster = Guard.Against.NullOrWhiteSpace(poster, nameof(Poster));
            PosterAndroid = Guard.Against.NullOrWhiteSpace(posterAndroid, nameof(PosterAndroid));
            Date = Guard.Against.Null(date, nameof(Date));
            Location = Guard.Against.Null(location, nameof(Location));
            Description = Guard.Against.NullOrWhiteSpace(description, nameof(Description));
            Price = Guard.Against.NegativeOrZero(price, nameof(Price));
        }
    }
}
