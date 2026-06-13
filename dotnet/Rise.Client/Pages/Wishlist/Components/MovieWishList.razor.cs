using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Rise.Shared.Auth;
using Rise.Shared.Wishlist;
using Serilog;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rise.Client.Pages.Wishlist.Components
{
    public partial class MovieWishList : ComponentBase
    {
        private List<WishlistDto>? WishListItems { get; set; }

        [Inject] IWishlistService WishListService { get; set; }

        [Inject] AuthenticationStateProvider AuthenticationStateProvider { get; set; }

        private string? authId;
        private bool IsLoading { get; set; } = true;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                IsLoading = true;

                // Retrieve the authentication state
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;

                // Check if the user is authenticated
                if (user.Identity != null && user.Identity.IsAuthenticated)
                {
                    authId = user.FindFirst(c => c.Type == "sub")?.Value;

                    if (!string.IsNullOrEmpty(authId))
                    {
                        // Fetch the wishlist items for the authenticated user
                        var wishlist = await WishListService.GetWishlistByAuthIdAsync(authId);
                        WishListItems = wishlist?.ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error loading wishlist: {ex.Message}");
                WishListItems = new List<WishlistDto>();
            }
            finally
            {
                IsLoading = false;
            }
        }

       private async Task RemoveFromWishList(int itemId)
{
    try
    {
        // Call service method to delete the item
        await WishListService.DeleteById(itemId);
        
        // Update the list locally after deletion
        var itemToRemove = WishListItems?.FirstOrDefault(item => item.Id == itemId);
        if (itemToRemove != null)
        {
            WishListItems?.Remove(itemToRemove);
            StateHasChanged();
        }
    }
    catch (Exception ex)
    {
        // Handle error and display message if needed
        Console.Error.WriteLine($"Error removing item: {ex.Message}");
    }
}

    }
}
