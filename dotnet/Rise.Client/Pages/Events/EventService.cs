using Rise.Shared.Events;
using Serilog;
using System.Net.Http.Json;

namespace Rise.Client.Pages.Events
{
   public class EventService : IEventService
{
    private readonly HttpClient httpClient;
    private const string endpoint = "api/Event";

    public EventService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<IEnumerable<EventDto.Index>> GetEventsAsync()
    {
        try
        {
            var response = await httpClient.GetAsync(endpoint);

            // Check if the response is successful and contains JSON content
            if (response.IsSuccessStatusCode && response.Content.Headers.ContentType.MediaType == "application/json")
            {
                var events = await response.Content.ReadFromJsonAsync<IEnumerable<EventDto.Index>>();
                return events ?? Enumerable.Empty<EventDto.Index>();
            }
            else
            {
                Log.Error("Error retrieving events: {StatusCode} {ReasonPhrase}", response.StatusCode, response.ReasonPhrase);
                return Enumerable.Empty<EventDto.Index>();
            }
        }
        catch (Exception ex)
        {
            Log.Error("Error fetching events: {ErrorMessage}", ex.Message);
            return Enumerable.Empty<EventDto.Index>();
        }
    }

    public async Task<IEnumerable<EventDto.Index>> GetIndexAsync()
    {
        return await GetEventsAsync();
    }
}

}
