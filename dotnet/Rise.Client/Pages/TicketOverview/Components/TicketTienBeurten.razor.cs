using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;
using Rise.Shared.TenAccesPass;
using Serilog;
using Rise.Shared.Users;
using Rise.Domain.Exceptions;

namespace Rise.Client.Pages.TicketOverview.Components
{
    public partial class TicketTienBeurten : ComponentBase
    {
        private List<TenAccesPassDto>? tenaccesPassItems { get; set; }
        [Inject] ITenAccesPassService TenAccesPassService { get; set; }
        [Inject] IUserService UserService { get; set; }

        [Inject] AuthenticationStateProvider AuthenticationStateProvider { get; set; }

        private string? authId;
        private bool IsLoading { get; set; } = true;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                IsLoading = true;
                //tenaccesPassItems = (await TenAccesPassService.GetTenAccesPassesByUserAsync(1))?.ToList();

                // Retrieve the authentication state
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;

                // Check if the user is authenticated
                if (user.Identity != null && user.Identity.IsAuthenticated)
                {
                    authId = user.FindFirst(c => c.Type == "sub")?.Value;

                    if (!string.IsNullOrEmpty(authId))
                    {
                        var userByAuth = await UserService.GetUserByAuthIdAsync(authId);
                        if (userByAuth == null)
                            throw new EntityNotFoundException("User not found with the provided AuthId", authId);
                        // Fetch the wishlist items for the authenticated user
                        var tenaccespasses = await TenAccesPassService.GetTenAccesPassesByUserAsync(userByAuth.AuthId);
                        tenaccesPassItems = tenaccespasses?.ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error loading tenaccesPassItems: {ex.Message}");
                tenaccesPassItems = new List<TenAccesPassDto>();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private string GenerateQRCodeUrl(string code)
        {
            // Placeholder for QR code generation, using a free API for demonstration
            return $"https://api.qrserver.com/v1/create-qr-code/?size=150x150&data={code}";
        }

        private async void GebruikTicket(TenAccesPassDto kaart)
        {
            try
            {
                IsLoading = true;
                StateHasChanged();
                // Verlaag het aantal resterende beurten
                var success = await TenAccesPassService.DecreaseNumberOfUsesRemainingAsync(kaart.Id);

                if (success)
                {
                    // Haal de bijgewerkte lijst op
                    if (!string.IsNullOrEmpty(authId))
                    {
                        var userByAuth = await UserService.GetUserByAuthIdAsync(authId);
                        if (userByAuth != null)
                        {
                            var updatedTenAccesPasses = await TenAccesPassService.GetTenAccesPassesByUserAsync(userByAuth.AuthId);
                            tenaccesPassItems = updatedTenAccesPasses?.ToList();
                        }
                    }
                }
                else
                {
                    Log.Warning("Het verlagen van het aantal resterende beurten is niet gelukt.");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error bij gebruiken van TenAccesPass: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
                StateHasChanged();
            }
        }
    }
}