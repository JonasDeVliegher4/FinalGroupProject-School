using Rise.Shared.Giftcards;

namespace Rise.Shared.Giftcards
{
    public interface IGiftcardService
    {
        Task<IEnumerable<GiftcardDto>> GetAllGiftcardsAsync();
        Task<GiftcardDto> GetGiftcardAsync(int cadeaubonId);
        Task<IEnumerable<GiftcardDto>> GetGiftcardsByAuthIdAsync(string authId);
    }
}
