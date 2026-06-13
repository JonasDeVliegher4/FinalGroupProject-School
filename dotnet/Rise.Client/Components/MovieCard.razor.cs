using Microsoft.AspNetCore.Components;

namespace Rise.Client.Components
{
    public partial class MovieCard
    {
        [Parameter] public int ShowId { get; set; } = 0;
        [Parameter] public string Poster { get; set; } = string.Empty;
        [Parameter] public string Title { get; set; } = string.Empty;
        [Parameter] public EventCallback<int> WishlistStatusChange { get; set; }

        [Parameter] public EventCallback<int> OnButtonClick { get; set; }

    }
}