using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Genres;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers.Genres
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenreController : ControllerBase
    {
        private readonly IGenreService genreService;

        public GenreController(IGenreService genreService)
        {
            this.genreService = genreService;
        }

        [SwaggerOperation("Returns a list of all genres.")]
        [HttpGet, AllowAnonymous]
        public async Task<IEnumerable<GenreDto>> GetAllGenres()
        {
            return await genreService.GetAllGenresAsync();
        }

        [SwaggerOperation("Returns a specific genre.")]
        [HttpGet("{id}"), AllowAnonymous]
        public async Task<GenreDto> GetGenre(int genreId)
        {
            return await genreService.GetGenreAsync(genreId);
        }
    }
}
