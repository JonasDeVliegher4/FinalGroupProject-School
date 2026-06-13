using Rise.Shared.Cinemas;
using System.Net.Http.Json;

namespace Rise.Client.Pages.Cinemas;

public class CinemaService : ICinemaService
{
    private readonly HttpClient httpClient;
    private const string endpoint = "api/cinema";

    public CinemaService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<IEnumerable<CinemaDto>> GetCinemasAsync()
    {
        var cinemas = await httpClient.GetFromJsonAsync<IEnumerable<CinemaDto>>("cinemas");
        return cinemas ?? Enumerable.Empty<CinemaDto>();
    }

    public async Task<IEnumerable<CinemaDto.Index>> GetIndexAsync()
    {
        var cinemas = await httpClient.GetFromJsonAsync<IEnumerable<CinemaDto.Index>>($"{endpoint}");
        return cinemas ?? Enumerable.Empty<CinemaDto.Index>();
    }

    public async Task<CinemaDto.Detail> GetDetailAsync(int cinemaId)
    {
        var detail = await httpClient.GetFromJsonAsync<CinemaDto.Detail>($"{endpoint}/{cinemaId}");
        if (detail == null)
        {
            throw new InvalidOperationException("Cinema detail not found.");
        }
        return detail;
    }

    public async Task<IEnumerable<CinemaDto.Detail>> GetAllDetailsAsync()
    {
        var details = await httpClient.GetFromJsonAsync<IEnumerable<CinemaDto.Detail>>($"{endpoint}/details");
        return details ?? Enumerable.Empty<CinemaDto.Detail>();
    }
}