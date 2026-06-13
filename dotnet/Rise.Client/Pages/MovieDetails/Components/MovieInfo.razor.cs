using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.MovieDetails.Components
{
    public partial class MovieInfo
    {
        [Parameter] public required string Directors { get; set; }
        [Parameter] public double Duration { get; set; }
        [Parameter] public required string Language { get; set; }
        [Parameter] public required string Subtitles { get; set; }
        [Parameter] public DateTime ReleaseDate { get; set; }
        [Parameter] public required string RatingDescription { get; set; }
    }
}
