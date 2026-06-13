using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.Programmas.Components
{
    partial class ProgrammaMovieCard
    {
        [Parameter]
        public CinemaProgramma.MovieWithShowings Movie { get; set; } = default!;

        [Parameter] public EventCallback<int> OnShowtimeSelected { get; set; }

    }
}
