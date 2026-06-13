using Microsoft.AspNetCore.Components;
using Rise.Shared.Auth;
using Rise.Shared.Users;
using Rise.Shared.Cinemas;
using Serilog;
using Microsoft.AspNetCore.Components.Authorization;

namespace Rise.Client.Pages.Profile
{
    partial class ProfilePage
    {

        [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; }
        [Inject] IUserService UserService { get; set; }

        [Inject] ICinemaService CinemaService { get; set; }

        private UserDto.Mutate user = new(); // Form model
        private List<CinemaDto.Index> cinemas = new();

        private bool IsLoading { get; set; } = true;
        private bool ShowUserDetailsSection { get; set; } = true;
        private bool ShowTicketsSection { get; set; } = false;
        private bool ShowWishListSection { get; set; } = false;
        private bool IsUserDetailsActive { get; set; } = true;
        private bool IsTicketsActive { get; set; } = false;
        private bool IsWishListActive { get; set; } = false;

        private UserDto.Detail? originalUser; // To hold original values for cancel

        protected override async Task OnInitializedAsync()
        {
            try
            {
                IsLoading = true;
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;

                if (user.Identity != null && user.Identity.IsAuthenticated)
                {
                    var authId = user.FindFirst(c => c.Type == "sub")?.Value;

                    if (!string.IsNullOrEmpty(authId))
                    {
                        // Fetch user details
                        originalUser = await UserService.GetUserByAuthIdAsync(authId);

                        if (originalUser != null)
                        {
                            // Map original details to the form model
                            this.user.Id = originalUser.Id;
                            this.user.Email = originalUser.Email;
                            this.user.FavoriteCinema = originalUser.FavoriteCinema?.Id;
                        }
                    }
                }

                // Fetch cinemas
                cinemas = (await CinemaService.GetIndexAsync()).ToList();
            }
            catch (Exception ex)
            {
                Log.Error($"Error initializing profile page: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task SaveProfile()
        {
            try
            {
                await UserService.EditUserAsync(user.Id, user); // Save changes
                Log.Information("Profile updated successfully.");

                // Update originalUser to reflect the saved state
                if (originalUser != null)
                {
                    originalUser.Email = user.Email!;
                    originalUser.FavoriteCinema = cinemas.FirstOrDefault(c => c.Id == user.FavoriteCinema);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error saving profile: {ex.Message}");
            }
        }

        private void CancelEdit()
        {
            // Reset the form model to the original user details
            if (originalUser != null)
            {
                user.Email = originalUser.Email;
                user.FavoriteCinema = originalUser.FavoriteCinema?.Id;
            }

            Log.Information("Profile changes canceled.");
        }

        private void ShowUserDetails()
        {
            ShowUserDetailsSection = true;
            ShowTicketsSection = false;
            ShowWishListSection = false;

            IsUserDetailsActive = true;
            IsTicketsActive = false;
            IsWishListActive = false;
        }

        private void ShowTickets()
        {
            ShowUserDetailsSection = false;
            ShowTicketsSection = true;
            ShowWishListSection = false;

            IsUserDetailsActive = false;
            IsTicketsActive = true;
            IsWishListActive = false;
        }

        private void ShowWishList()
        {
            ShowUserDetailsSection = false;
            ShowTicketsSection = false;
            ShowWishListSection = true;

            IsUserDetailsActive = false;
            IsTicketsActive = false;
            IsWishListActive = true;
        }
    }
}
