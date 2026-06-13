using Rise.Shared.Wishlist;
using System.Net.Http.Json;

namespace Rise.Client.Pages.Profile
{
    public class WishlistService : IWishlistService
    {
        private readonly HttpClient httpClient;
        private const string endpoint = "api/wishlist";

        public WishlistService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        // Get all wishlists
        public async Task<IEnumerable<WishlistDto>> GetAllWishlistsAsync()
        {
            var wishlist = await httpClient.GetFromJsonAsync<IEnumerable<WishlistDto>>($"{endpoint}");
            return wishlist ?? new List<WishlistDto>();
        }

        // Get a specific wishlist by its ID
        public async Task<WishlistDto> GetWishlistAsync(int wishlistId)
        {
            var wishlistItem = await httpClient.GetFromJsonAsync<WishlistDto>($"{endpoint}/{wishlistId}");
            return wishlistItem ?? new WishlistDto();
        }

        // Add a new wishlist item
        public async Task AddWishlistItem(int userId, int showId)
        {
            var url = $"{endpoint}?userId={userId}&showId={showId}";
            var response = await httpClient.PostAsync(url, null);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Failed to add wishlist item. Status code: {response.StatusCode}");
            }
        }

        // Delete a wishlist item by its ID
        public async Task DeleteById(int wishlistId)
        {
            var url = $"{endpoint}/{wishlistId}";
            var response = await httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Failed to delete wishlist item. Status code: {response.StatusCode}");
            }
        }

        // Get wishlist items for a user by AuthId
        public async Task<IEnumerable<WishlistDto>> GetWishlistByAuthIdAsync(string authId)
        {
            var url = $"{endpoint}/auth/{authId}";
            var wishlist = await httpClient.GetFromJsonAsync<IEnumerable<WishlistDto>>(url);
            return wishlist ?? new List<WishlistDto>();
        }
    }
}
