using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Showings;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers.Showings
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShowingController : ControllerBase
    {
        private readonly IShowingService showingService;

        public ShowingController(IShowingService showingService)
        {
            this.showingService = showingService;
        }

        [SwaggerOperation("Returns a list of all the showings of movies.")]
        [HttpGet, AllowAnonymous]
        public async Task<IEnumerable<ShowingDto.Index>> GetIndex()
        {
            return await showingService.GetIndexAsync();
        }

        [SwaggerOperation("Returns a specific showing of a movie.")]
        [HttpGet("{showingId}"), AllowAnonymous]
        public async Task<ShowingDto.Detail> GetDetail(int showingId)
        {
            return await showingService.GetDetailAsync(showingId);
        }
    }
}
