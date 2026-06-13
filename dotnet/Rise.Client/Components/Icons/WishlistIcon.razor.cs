using Microsoft.AspNetCore.Components;

namespace Rise.Client.Components.Icons
{
    public partial class WishlistIcon
    {
        [Parameter] public string ShowId { get; set; } = string.Empty;
        [Parameter] public string ButtonTitle { get; set; } = "Voeg toe aan watchlist";
        [Parameter] public EventCallback OnClick { get; set; }
        [Parameter] public bool IsInWishlist { get; set; } = false;

        [Parameter(CaptureUnmatchedValues = true)] 
        public Dictionary<string, object>? AdditionalAttributes { get; set; }
    }
}
