using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Giftcards;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers.Giftcards
{
    [ApiController]
    [Route("api/[controller]")]
    public class GiftcardController : ControllerBase
    {
        private readonly IGiftcardService giftcardService;

        public GiftcardController(IGiftcardService giftcardService)
        {
            this.giftcardService = giftcardService;
        }

        [SwaggerOperation("Returns a list of all the gift cards.")]
        [HttpGet, Authorize(Roles = "Administator")]
        public async Task<IEnumerable<GiftcardDto>> GetAllGiftcards()
        {
            return await giftcardService.GetAllGiftcardsAsync();
        }

        [SwaggerOperation("Returns a specific gift card.")]
        [HttpGet("{giftcardId}"), Authorize(Roles = "User")]
        public async Task<GiftcardDto> GetGiftcard(int giftcardId)
        {
            return await giftcardService.GetGiftcardAsync(giftcardId);
        }

        [SwaggerOperation("Returns all gift cards for the user by AuthId.")]
        [HttpGet("auth/{authId}"), Authorize(Roles = "User")]
        public async Task<IEnumerable<GiftcardDto>> GetGiftcardsByAuthId(string authId)
        {
            return await giftcardService.GetGiftcardsByAuthIdAsync(authId);
        }
    }
}
