using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.MovieDetails.Components
{
    public partial class MovieSynopsis
    {
        [Parameter] public required string Synopsis { get; set; }

        [Parameter] public required string TrailerLink { get; set; }
    }
}
