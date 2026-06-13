using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Screens;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers.Screens
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScreenController : ControllerBase
    {
        private readonly IScreenService screenService;

        public ScreenController(IScreenService screenService)
        {
            this.screenService = screenService;
        }

        [SwaggerOperation("Returns a list of all the screens.")]
        [HttpGet, AllowAnonymous]
        public async Task<IEnumerable<ScreenDto>> GetAllScreens()
        {
            return await screenService.GetAllScreensAsync();
        }

        [SwaggerOperation("Returns a specific screen.")]
        [HttpGet("{screenId}"), AllowAnonymous]
        public async Task<ScreenDto> GetScreen(int screenId)
        {
            return await screenService.GetScreenAsync(screenId);
        }
    }
}
