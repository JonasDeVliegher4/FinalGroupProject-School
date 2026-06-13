using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Wishlist;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;

namespace Rise.Server.Controllers.Wishlists
{
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            this.wishlistService = wishlistService;
        }

        [SwaggerOperation("Returns a list of all the wishlists.")]
        [HttpGet, Authorize(Roles ="Administator")]
        public async Task<IEnumerable<WishlistDto>> GetAllWishlists()
        {
            return await wishlistService.GetAllWishlistsAsync();
        }

        [SwaggerOperation("Returns a specific wishlist.")]
        [HttpGet("{wishlistId}")]
        public async Task<WishlistDto> GetWishlist(int wishlistId)
        {
            return await wishlistService.GetWishlistAsync(wishlistId);
        }

        [SwaggerOperation("Nieuwe wishlist item toevoegen")]
        [HttpPost, Authorize(Roles = "User")]
        public async Task<IActionResult> AddWishlistItem(int userId, int showId)
        {
            await wishlistService.AddWishlistItem(userId, showId);

            return CreatedAtAction(nameof(GetWishlist), new { userId, showId }, null);
        }

        [SwaggerOperation("Verwijderd wishlist met ID")]
        [HttpDelete("{wishlistId}"), Authorize(Roles = "User")]
        public async Task<IActionResult> DeleteById(int wishlistId)
        {
            await wishlistService.DeleteById(wishlistId);

            return NoContent();
        }

        [HttpGet("auth/{authId}"), Authorize(Roles = "User")]
        public async Task<ActionResult<IEnumerable<WishlistDto>>> GetWishlistByAuthId(string authId)
        {
       
            var wishlists = await wishlistService.GetWishlistByAuthIdAsync(authId);
            return Ok(wishlists);
        }
         
    }   

}

