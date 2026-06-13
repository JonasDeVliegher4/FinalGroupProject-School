using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Cinemas;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers.Cinemas
{

    [ApiController]
    [Route("api/[controller]")]
    public class CinemaController : ControllerBase
    {
        private readonly ICinemaService cinemaService;

        public CinemaController(ICinemaService cinemaService)
        {
            this.cinemaService = cinemaService;
        }

        [SwaggerOperation("Returns a list of all the cinemas.")]
        [HttpGet, AllowAnonymous]
        public async Task<IEnumerable<CinemaDto.Index>> GetIndex()
        {
            return await cinemaService.GetIndexAsync();
        }

        [SwaggerOperation("Returns a specific cinema.")]
        [HttpGet("{cinemaId}"), AllowAnonymous]
        public async Task<CinemaDto.Detail> GetDetail(int cinemaId)
        {
            return await cinemaService.GetDetailAsync(cinemaId);
        }

        [SwaggerOperation("Returns a list of all the cinemas with their details.")]
        [HttpGet("details"), AllowAnonymous]
        public async Task<IEnumerable<CinemaDto.Detail>> GetAllDetails()
        {
            return await cinemaService.GetAllDetailsAsync();
        }


    }
}

