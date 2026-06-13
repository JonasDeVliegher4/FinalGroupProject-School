using Rise.Shared.Giftcards;
using System.Net.Http.Json;

namespace Rise.Client.Pages.Giftcards
{
    public class GiftcardService : IGiftcardService
    {
        private readonly HttpClient httpClient;
        private const string endpoint = "api/giftcard";

        public GiftcardService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<GiftcardDto>> GetAllGiftcardsAsync()
        {
            var giftcards = await httpClient.GetFromJsonAsync<IEnumerable<GiftcardDto>>($"{endpoint}");
            return giftcards ?? new List<GiftcardDto>();
        }

        public async Task<GiftcardDto> GetGiftcardAsync(int giftcardId)
        {
            var giftcard = await httpClient.GetFromJsonAsync<GiftcardDto>($"{endpoint}/{giftcardId}");
            return giftcard ?? new GiftcardDto();
        }
        public async Task DeleteGiftCard(int giftcardId)
        {
            var response = await httpClient.DeleteAsync($"{endpoint}/{giftcardId}");
        if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Failed to delete gift card. Status code: {response.StatusCode}");
            }
        }

        public async Task<IEnumerable<GiftcardDto>> GetGiftcardsByAuthIdAsync(string authId)
        {
            var url = $"{endpoint}/auth/{authId}";
            var giftcards = await httpClient.GetFromJsonAsync<IEnumerable<GiftcardDto>>(url);
            return giftcards ?? new List<GiftcardDto>();
        }

    }
}
