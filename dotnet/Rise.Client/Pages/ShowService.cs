using Rise.Shared.Shows;
using Serilog;
using System.Net.Http.Json;

namespace Rise.Client.Pages
{
    public class ShowService : IShowService
    {
        private readonly HttpClient httpClient;
        private const string endpoint = "api/show";

        public ShowService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<ShowDto.Index>> GetIndexAsync()
        {
            try
            {
                var response = await httpClient.GetAsync(endpoint);

                if (response.IsSuccessStatusCode && response.Content.Headers.ContentType.MediaType == "application/json")
                {
                    var shows = await response.Content.ReadFromJsonAsync<IEnumerable<ShowDto.Index>>();
                    return shows ?? Enumerable.Empty<ShowDto.Index>();
                }
                else
                {
                    Log.Error("Error retrieving shows: {StatusCode} {ReasonPhrase}", response.StatusCode, response.ReasonPhrase);
                    return Enumerable.Empty<ShowDto.Index>();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error fetching shows: {ErrorMessage}", ex.Message);
                return Enumerable.Empty<ShowDto.Index>();
            }
        }

        public async Task<ShowDto.Detail> GetDetailAsync(int showId)
        {
            try
            {
                var response = await httpClient.GetAsync($"{endpoint}/{showId}");


                if (response.IsSuccessStatusCode && response.Content.Headers.ContentType.MediaType == "application/json")
                {
                    var show = await response.Content.ReadFromJsonAsync<ShowDto.Detail>();
                    return show ?? new ShowDto.Detail();
                }
                else
                {
                    Log.Error("Error retrieving show details for ID {ShowId}: {StatusCode} {ReasonPhrase}", showId, response.StatusCode, response.ReasonPhrase);
                    return new ShowDto.Detail();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error fetching show details for ID {ShowId}: {ErrorMessage}", showId, ex.Message);
                return new ShowDto.Detail();
            }
        }

        public async Task<IEnumerable<ShowDto.Index>> GetShowsByTitleAsync(string title)
        {
            try
            {
                var response = await httpClient.GetAsync($"{endpoint}/title/{title}");

                if (response.IsSuccessStatusCode && response.Content.Headers.ContentType.MediaType == "application/json")
                {
                    var shows = await response.Content.ReadFromJsonAsync<IEnumerable<ShowDto.Index>>();
                    return shows ?? Enumerable.Empty<ShowDto.Index>();
                }
                else
                {
                    Log.Error("Error retrieving show for title {title}: {StatusCode} {ReasonPhrase}", title, response.StatusCode, response.ReasonPhrase);
                    return Enumerable.Empty<ShowDto.Index>();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error fetching show for title {title}: {ErrorMessage}", title, ex.Message);
                return Enumerable.Empty<ShowDto.Index>(); ;
            }
        }

        public async Task<IEnumerable<ShowDto.Index>> GetShowsByCinemaAndDateAsync(int? cinemaId, DateTime? date)
        {
            try
            {
                var response = await httpClient.GetAsync($"{endpoint}/cinema/{cinemaId}/date/{date.Value.ToString("yyyy-MM-ddTHH:mm:ss")}");

                if (response.IsSuccessStatusCode && response.Content.Headers.ContentType.MediaType == "application/json")
                {
                    var shows = await response.Content.ReadFromJsonAsync<IEnumerable<ShowDto.Index>>();
                    return shows ?? Enumerable.Empty<ShowDto.Index>();
                }
                else
                {
                    Log.Error("Error retrieving show for ID {cinemaId} and showDate {date}: {StatusCode} {ReasonPhrase}", cinemaId, date, response.StatusCode, response.ReasonPhrase);
                    return Enumerable.Empty<ShowDto.Index>();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error fetching show for ID {cinemaId} and showDate {date}: {ErrorMessage}", cinemaId, date, ex.Message);
                return Enumerable.Empty<ShowDto.Index>(); ;
            }
        }
    }
}
