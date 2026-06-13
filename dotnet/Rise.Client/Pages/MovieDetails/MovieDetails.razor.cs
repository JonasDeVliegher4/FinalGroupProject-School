using Microsoft.AspNetCore.Components;
using Rise.Client.Pages.Profile;
using Rise.Shared.Showings;
using Rise.Shared.Shows;
using Serilog;
using Rise.Shared.Users;
using Microsoft.AspNetCore.Components.Authorization;
using Rise.Shared.Wishlist;
using Microsoft.VisualBasic;

namespace Rise.Client.Pages.MovieDetails
{
    public partial class MovieDetails
    {
        private ShowingDto.Detail showing = null;
        private ShowDto.Detail show = new ShowDto.Detail();

        [Inject] IShowingService ShowingService { get; set; }
        [Inject] IShowService ShowService { get; set; }
        [Inject] IWishlistService WishlistService { get; set; }  // Assuming a Wishlist service exists
        [Inject] AuthenticationStateProvider AuthenticationStateProvider { get; set; }
        [Inject] IUserService UserService { get; set; }

        [Parameter] public int showId { get; set; }
        private int userId;

        protected override async Task OnInitializedAsync()
        {
            Log.Information($"MovieDetails initialized with showId: {showId}");

            try
            {
                await GetShowDetailsAsync();
                await GetShowingDetailsAsync();
                await GetUserDetailsAsync();
            }
            catch (Exception ex)
            {
                Log.Error($"Error during initialization: {ex.Message}");
            }
        }

        private async Task GetUserDetailsAsync()
        {
            try
            {
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;

                if (user.Identity != null && user.Identity.IsAuthenticated)
                {
                    var authId = user.FindFirst(c => c.Type == "sub")?.Value;

                    if(!string.IsNullOrEmpty(authId))
                    {
                        var userDetails = await UserService.GetUserByAuthIdAsync(authId);

                        if(userDetails != null)
                        {
                            userId = userDetails.Id;
                        }
                    }

                    
                }
                else
                {
                    Log.Warning("User is not authenticated");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error fetching user details: {ex.Message}");
            }
        }

        private async Task GetShowDetailsAsync()
        {
            try
            {
                // Fetching show details
                show = await ShowService.GetDetailAsync(showId);
                if (show == null)
                {
                    Log.Warning($"No show found with ID: {showId}");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error fetching show details: {ex.Message}");
            }
        }

        private async Task GetShowingDetailsAsync()
        {
            try
            {
                // Fetching showing details (e.g., timeslot, price)
                showing = await ShowingService.GetDetailAsync(showId);
            }
            catch (Exception ex)
            {
                Log.Error($"Error fetching showing details: {ex.Message}");
            }
        }

        /*private async Task GetShowingsAsync()
        {
            try
            {
                // Fetching show details
                showing = await ShowingService.GetDetailAsync(showId);
                if (showing != null)
                {
                    show = showing.Show; 
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error fetching showings: {ex.Message}");
            }
        }*/

        private string CalculateSlotPosition(DateTime showTime)
        {
            var startTime = new DateTime(showTime.Year, showTime.Month, showTime.Day, 14, 0, 0);
            var endTime = new DateTime(showTime.Year, showTime.Month, showTime.Day, 22, 30, 0);

            double totalMinutes = (endTime - startTime).TotalMinutes;
            double showTimeOffset = (showTime - startTime).TotalMinutes;
            double percentage = showTimeOffset / totalMinutes * 100;

            return $"{percentage}%";
        }

        private async Task AddToWishlist(int selectedShowId)
        {
            try
            {
                if (userId > 0)
                {
                    Console.WriteLine($"Film with ID {selectedShowId} added to wishlist for user {userId}");

                    await WishlistService.AddWishlistItem(userId, selectedShowId);
                }
                else
                {
                    Console.WriteLine("User is not authenticated");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding film with ID {selectedShowId} to wishlist: {ex.Message}");
            }
        }

    }
}
