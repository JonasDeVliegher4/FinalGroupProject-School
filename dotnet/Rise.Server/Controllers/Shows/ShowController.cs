using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Services.Shows;
using Rise.Shared.Shows;
using Serilog;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers.Shows;

[ApiController]
[Route("api/[controller]")]
public class ShowController : ControllerBase
{
    private readonly IShowService showService;

    public ShowController(IShowService showService)
    {
        this.showService = showService;
    }

    [SwaggerOperation("Returns a list of all the movies.")]
    [HttpGet, AllowAnonymous]
    public async Task<IEnumerable<ShowDto.Index>> GetIndex()
    {
        return await showService.GetIndexAsync();
    }

    [SwaggerOperation("Returns a specific movie.")]
    [HttpGet("{showId}"), AllowAnonymous]
    public async Task<ShowDto.Detail> GetDetail(int showId)
    {
        return await showService.GetDetailAsync(showId);
    }

    [SwaggerOperation("Returns a movie with a specified title")]
    [HttpGet("title/{title}"), AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ShowDto.Index>>> GetShowsByTitle(string title)
    {
        var shows = await showService.GetShowsByTitleAsync(title);

        if (shows is null)
        {
            return NotFound("No movies with that title");
        }

        return Ok(shows);
    }

    [SwaggerOperation("Returns a list of all the movies filterd by cinema an showing date.")]
    [HttpGet("cinema/{cinemaId}/date/{date}"), AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ShowDto.Index>>> GetShowsByCinemaAndShowingDate(int? cinemaId, DateTime? date)
    {
        Log.Information($"date: {date}");
        var shows = await showService.GetShowsByCinemaAndDateAsync(cinemaId, date);
        if (shows is null)
        {
            return NotFound("No Shows found for the specified cinema and date.");
        }

        return Ok(shows);
    }
}