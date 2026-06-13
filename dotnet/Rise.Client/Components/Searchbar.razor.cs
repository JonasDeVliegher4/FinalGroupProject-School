using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Rise.Shared.Shows;
using Serilog;

namespace Rise.Client.Components
{
    public partial class Searchbar
    {
        private ShowDto.Index selectedShow = null!; // Show geselecteerd via typeahead
        private string? titleShow; // Handmatig ingevoerde titel of tekst

        [Inject]
        public required IShowService ShowService { get; set; }
        [Inject]
        public required NavigationManager NavigationManager { get; set; }
        [Inject]
        public required IToastService ToastService { get; set; }

        private async Task PerformSearch()
        {
            // Controleer of er een show is geselecteerd via typeahead
            if (selectedShow?.Id != null)
            {
                Log.Information($"navigate to film: {selectedShow.Titel}");
                NavigationManager.NavigateTo($"/film-info/{selectedShow.Id}");
                return;
            }

            Log.Information($"searchTitle: {titleShow}");

            // Als er handmatig een titel is ingevoerd
            if (!string.IsNullOrWhiteSpace(titleShow))
            {
                var shows = await ShowService.GetShowsByTitleAsync(titleShow);
                var firstMatch = shows.FirstOrDefault();

                if (firstMatch != null)
                {
                    Log.Information($"navigate to film: {firstMatch.Titel}");
                    NavigationManager.NavigateTo($"/film-info/{firstMatch.Id}");
                }
                else
                {
                    Log.Information("Er bestaat geen film met die titel.");
                    ToastService.ShowWarning("Er bestaat geen film met die titel.");
                }
            }
            else
            {
                Log.Information("Voer een titel in of selecteer een film.");
                ToastService.ShowWarning("Voer een titel in of selecteer een film.");
            }
            await Task.CompletedTask;
        }

        private async Task<IEnumerable<ShowDto.Index>> GetShowByTitle(string searchTitle)
        {

            titleShow = searchTitle;
            if (string.IsNullOrWhiteSpace(searchTitle))
                return Enumerable.Empty<ShowDto.Index>();

            try
            {
                return await ShowService.GetShowsByTitleAsync(searchTitle);
            }
            catch (Exception ex)
            {
                Log.Error($"Error bij het zoeken van films met titel: {ex.Message}");
            }
            return Enumerable.Empty<ShowDto.Index>();
        }
    }
}
