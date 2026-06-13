using Rise.Shared.Shows;
using Rise.Shared.Users;

namespace Rise.Shared.Wishlist
{
    public class WishlistDto
    {
        public int Id { get; set; }
        public UserDto.Index? User { get; set; }
        public ShowDto.Index? Show { get; set; }
    }
}
