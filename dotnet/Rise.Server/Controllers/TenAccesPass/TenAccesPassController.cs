using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.TenAccesPass;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers.TenAccePass
{
    [ApiController]
    [Route("api/[controller]")]
    public class TenAccesPassController : ControllerBase
    {
        private readonly ITenAccesPassService TenAccesPassService;

        public TenAccesPassController(ITenAccesPassService TenAccesPassService)
        {
            this.TenAccesPassService = TenAccesPassService;
        }

        [SwaggerOperation("Returns a list of all the ten-turn cards.")]
        [HttpGet, Authorize(Roles = "Administator")]
        public async Task<IEnumerable<TenAccesPassDto>> GetAllTenAccesPass()
        {
            return await TenAccesPassService.GetAllTenAccesPassAsync();
        }

        [SwaggerOperation("Returns a specific ten-turn card.")]
        [HttpGet("{TenAccesPassId}"), Authorize(Roles = "User")]
        public async Task<TenAccesPassDto> GetTenAccesPass(int TenAccesPassId)
        {
            return await TenAccesPassService.GetTenAccesPassAsync(TenAccesPassId);
        }

        [SwaggerOperation("Returns a tenaccespass of user")]

        [HttpGet("auth/{userId}"),AllowAnonymous]
         //[HttpGet("user/{userId}"), Authorize(Roles = "User")]
        public async Task<IEnumerable<TenAccesPassDto>> GetTenAccesPassesByUser(string userId) 
        {
            return await TenAccesPassService.GetTenAccesPassesByUserAsync(userId);
        }

        [SwaggerOperation("Decreases the number of uses remaining for a specific ten-turn card.")]
        [HttpPut("decrease/{TenAccesPassId}"), Authorize(Roles ="User")]
        public async Task<bool> DecreaseNumberOfUsesRemaining(int TenAccesPassId)
        {
            return await TenAccesPassService.DecreaseNumberOfUsesRemainingAsync(TenAccesPassId);
        }
    }
}
