using Rise.Shared.Genres;

namespace Rise.Shared.Shows;
public class ShowDto
{
    public class Index
    {
        public int Id { get; set; }
        public string? Titel { get; set; }
        public GenreDto? Genre { get; set; }
        public string? Poster { get; set; }
        public string? PosterAndroid { get; set; }
        public string? Synopsis { get; set; }
        public string? ShowShot { get; set; }


    }

    public class Detail
    {
        public int Id { get; set; }
        public GenreDto? Genre { get; set; }
        public string? Directors { get; set; }
        public string? Language { get; set; } 
        public DateTime ReleaseDate { get; set; } 
        public int Duration { get; set; }   
        public string? Subtitles { get; set; }
        public string? Guide { get; set; } 
        public string? Synopsis { get; set; } 
        public string? Titel { get; set; }
        public string? Poster { get; set; }
        public string? PosterAndroid { get; set; }
        public string? TrailerUrl { get; set; }
        public string? ShowShot { get; set; }

    }
    
}