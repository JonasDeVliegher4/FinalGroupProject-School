namespace Rise.Shared.Events
{
    public class EventDto
    {
        public class Index
        {
            public int Id { get; set; }
            public string Titel { get; set; } = string.Empty;
            public string? Poster { get; set; }

            public string? PosterAndroid { get; set; }
            public required DateTime Date { get; set; }
            public required string Location { get; set; }
            public required string Description { get; set; }
            public required double Price { get; set; }
        }
    }
}
