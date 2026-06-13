using Rise.Shared.Showings;
using System.Net.Http.Json;

namespace Rise.Client.Pages.Showings;

public class ShowingService : IShowingService
{
    private readonly HttpClient httpClient;
    private const string endpoint = "api/showing";

    

    public ShowingService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<IEnumerable<ShowingDto.Index>> GetIndexAsync()
    {
        var showings = await httpClient.GetFromJsonAsync<IEnumerable<ShowingDto.Index>>($"{endpoint}");
        return showings ?? Enumerable.Empty<ShowingDto.Index>();
    }

    public async Task<ShowingDto.Detail> GetDetailAsync(int showingId)
    {
        var detail = await httpClient.GetFromJsonAsync<ShowingDto.Detail>($"{endpoint}/{showingId}");
        return detail ?? new ShowingDto.Detail();
    }
}
