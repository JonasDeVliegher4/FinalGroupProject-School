using Rise.Shared.Wishlist;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rise.Client.Mock
{
    public class MockWishlistService : IWishlistService
    {
        public Task AddWishlistItem(int userId, int showId)
        {
            throw new NotImplementedException();
        }

        public Task DeleteById(int wishlistId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<WishlistDto>> GetAllWishlistsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<WishlistDto> GetWishlistAsync(int wishlistId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<WishlistDto>> GetWishlistByAuthIdAsync(string authId)
        {
            throw new NotImplementedException();
        }
    }
}
