using Rise.Shared.Users;

namespace Rise.Shared.Giftcards
{
    public class GiftcardDto
    {
        public int Id { get; set; }
        public UserDto.Index? User { get; set; }
        public DateTime ValueDate { get; set; }
        public bool IsUsed { get; set; }
    }
}
