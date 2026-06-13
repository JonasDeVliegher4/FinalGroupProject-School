using Rise.Shared.Giftcards;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Rise.Client.Pages.TicketOverview.Components
{
    public partial class TicketCadeaubon : ComponentBase
    {
        private List<GiftcardDto> GiftCards { get; set; } = new();
        private bool IsLoading { get; set; } = true;

        [Inject] IGiftcardService GiftcardService { get; set; } = null!;
        [Inject] AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                IsLoading = true;

                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;

                if (user.Identity?.IsAuthenticated ?? false)
                {
                    var authId = user.FindFirst(c => c.Type == "sub")?.Value;

                    if (!string.IsNullOrEmpty(authId))
                    {
                        GiftCards = (await GiftcardService.GetGiftcardsByAuthIdAsync(authId)).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error loading gift cards: {ex.Message}");
                GiftCards = new List<GiftcardDto>();
            }
            finally
            {
                IsLoading = false;
            }
        }

    }

}
