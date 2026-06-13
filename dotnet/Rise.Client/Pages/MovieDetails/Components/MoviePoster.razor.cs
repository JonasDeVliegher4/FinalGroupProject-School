using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.MovieDetails.Components
{
    public partial class MoviePoster
    {
        [Parameter] public int ShowId { get; set; } = 0;
        [Parameter] public required string Title { get; set; }
        [Parameter] public required string Poster { get; set; }

        [Parameter] public EventCallback<int> WishlistStatusChange { get; set; }

        private bool IsInWishlist { get; set; } = false;

        private void ToggleWishlist()
        {
            IsInWishlist = !IsInWishlist;
            WishlistStatusChange.InvokeAsync(ShowId);
        }
    }
}
