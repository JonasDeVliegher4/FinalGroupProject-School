namespace Rise.Shared.Wishlist
{
    public interface IWishlistService
    {
        Task<WishlistDto> GetWishlistAsync(int wishlistId);
        Task<IEnumerable<WishlistDto>> GetAllWishlistsAsync();
        Task<IEnumerable<WishlistDto>> GetWishlistByAuthIdAsync(string authId);
        Task AddWishlistItem(int userId, int showId);
        Task DeleteById(int wishlistId);

    }
}
