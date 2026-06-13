namespace Rise.Domain.Shows;

using Rise.Domain.Genres;
public class Show : Entity
{
    public Genre Genre { get; private set; }
    public string Directors { get; private set; }
    public string Language { get; private set; }
    public DateTime ReleaseDate { get; private set; }
    public int Duration { get; private set; }
    public string Subtitles { get; private set; }
    public string Guide { get; private set; }
    public string Synopsis { get; private set; }
    public string Title { get; private set; }
    public string Poster { get; private set; }
    public string PosterAndroid { get; private set; }

    public string TrailerUrl { get; private set; }
    public string ShowShot { get; private set; }

    private Show(){}
    public Show(string title, string directors, string language, DateTime releaseDate, int duration,
            string subtitles, string guide, string synopsis, Genre genre, string poster,string posterAndroid, string trailerUrl, string showShot)
{
    Title = Guard.Against.NullOrWhiteSpace(title, nameof(Title));
    Directors = Guard.Against.NullOrWhiteSpace(directors, nameof(Directors));
    Language = Guard.Against.NullOrWhiteSpace(language, nameof(Language));
    ReleaseDate = Guard.Against.Null(releaseDate, nameof(ReleaseDate));
    Duration = Guard.Against.Null(duration, nameof(Duration));
    Subtitles = Guard.Against.NullOrWhiteSpace(subtitles, nameof(Subtitles));
    Guide = Guard.Against.NullOrWhiteSpace(guide, nameof(Guide));
    Synopsis = Guard.Against.NullOrWhiteSpace(synopsis, nameof(Synopsis));
    Genre = Guard.Against.Null(genre, nameof(Genre));
    Poster = Guard.Against.NullOrWhiteSpace(poster, nameof(Poster));
    PosterAndroid = Guard.Against.NullOrWhiteSpace(posterAndroid, nameof(PosterAndroid));
    TrailerUrl = Guard.Against.NullOrWhiteSpace(trailerUrl, nameof(TrailerUrl));
    ShowShot = Guard.Against.NullOrWhiteSpace(showShot, nameof(ShowShot));
}
}
