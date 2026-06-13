using Auth0.ManagementApi.Models.Actions;
using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Rise.Shared.Cinemas;
using Rise.Shared.Shows;
using Serilog;

namespace Rise.Client.Pages.HomePage
{
    public partial class HomePage : IDisposable
    {   
        private IEnumerable<ShowDto.Index> shows = new List<ShowDto.Index>();
        private IEnumerable<ShowDto.Index> filteredShows = new List<ShowDto.Index>();
        private ShowDto.Index? shownShow; 

        [Inject] private NavigationManager NavigationManager { get; set; } = null!;
        [Inject] public IShowService ShowService { get; set; }
        [Inject] public ICinemaService CinemaService { get; set; }

        [Parameter] public string ImageSrc { get; set; } = "img/whiteArrow.webp";

        private List<ShowDto.Index> selectedShows = new();
        private List<CinemaDto.Index> cinemas = new();

        private string? selectedDateOption = "";
        private int? selectedCinemaId = 0;
        private System.Timers.Timer? posterTimer;
        private string zoomClass = "zoom-in";
        private int currentPosterIndex = 0;
        private List<WishList> wishLists = new List<WishList>();

        private List<DateTime> availableDates = new();
        private DateTime selectedDate;


        protected override async Task OnInitializedAsync()
        {
            await GetShowsAsync();
            await GetCinemasAsync();

            if (shows?.Any() == true)
            {
                shownShow = shows.ElementAt(currentPosterIndex);
            }

            InitializeTimer();
        }

        private async Task GetShowsAsync()
        {
            try
            {
                shows = await ShowService.GetIndexAsync();
                filteredShows = shows;
            }
            catch (Exception ex)
            {
                Log.Error($"Error fetching shows: {ex.Message}");
            }
        }

        private async Task GetCinemasAsync()
        {
            try
            {
                cinemas = (await CinemaService.GetIndexAsync()).ToList();
            }
            catch (Exception ex)
            {
                Log.Error($"Error fetching cinemas: {ex.Message}");
            }
        }

        private async Task ApplyFilters()
        {
            try
            {
                // Als er geen filters zijn geselecteerd toont het weer alle shows
                if (string.IsNullOrEmpty(selectedDateOption) && selectedCinemaId == null)
                {
                    filteredShows = shows;
                    return;
                }

                // Stel de geselecteerde datum in
                switch (selectedDateOption)
                {
                    case "today": 
                        selectedDate = DateTime.Now.Date; 
                        break;
                    case "tomorrow":
                        selectedDate = DateTime.Now.AddDays(1);
                        break;
                    case "dayAfterTomorrow":
                        selectedDate = DateTime.Now.AddDays(2);
                        break;
                    default:
                        if (DateTime.TryParse(selectedDateOption, out selectedDate))
                        {
                            selectedDate = selectedDate.Date;
                            break;
                        }
                        break;
                }

                Log.Information($"selectedDate: {selectedDate}");
                Log.Information($"cinema id: {selectedCinemaId}");

                //de filter toepasenen
                filteredShows = await ShowService.GetShowsByCinemaAndDateAsync(selectedCinemaId, selectedDate);
            }catch(Exception ex) 
            {
                Log.Error($"Error applying filters: {ex.Message}");
                filteredShows = new List<ShowDto.Index>();
            }

            StateHasChanged(); // UI vernieuwen
        }

        public void GoToBooking(int showId)
        {
            Log.Information($"Navigating to booking page with showId: {showId}");
            NavigationManager.NavigateTo($"/film-info/{showId}");
        }
        
        private void ResetFilters()
        { 
            selectedDateOption = null;
            selectedCinemaId = 0;
            filteredShows = shows; // Toon alle shows

            StateHasChanged(); // UI vernieuwen
        }

        // Generate a URL for the current slide (poster)
        private string getUrlSlide()
        {
            if (shownShow == null)
            {
                return "#";
            }
            return $"/film-info/{shownShow.Id}";
        }

        // Initialize a timer to change posters
        private void InitializeTimer()
        {
            posterTimer = new System.Timers.Timer(8000);
            posterTimer.Elapsed += OnPosterTimerElapsed;
            posterTimer.AutoReset = true;
            posterTimer.Enabled = true;
        }

        // Event handler for the timer to switch posters
        private void OnPosterTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            InvokeAsync(() =>
            {
                ShowNextPoster();
                StateHasChanged();
            });
        }

        // Reset the timer after switching the poster
        private void ResetTimer()
        {
            posterTimer?.Stop();
            posterTimer?.Start();
        }

        // Show the next poster in the list
        private async void ShowNextPoster()
        {
            currentPosterIndex = (currentPosterIndex + 1) % shows.Count(); 
            shownShow = shows.ElementAt(currentPosterIndex); 
            ResetTimer();
            await ScaleKlasLeeg();
            await ResetZoom();
        }

        // Show the previous poster in the list
        private async void ShowPreviousPoster()
        {
            currentPosterIndex = (currentPosterIndex - 1 + shows.Count()) % shows.Count(); 
            shownShow = shows.ElementAt(currentPosterIndex); 
            ResetTimer();
            await ScaleKlasLeeg();
            await ResetZoom();
        }

        // Helper method to trigger a state change
        private async Task ScaleKlasLeeg()
        {
            await Task.Delay(500);
            StateHasChanged();
        }

        // Handle wishlist status change (example)
        private void whishlistStatusChange(int showId)
        {
            Console.WriteLine($"wishlist aangeroepen met {showId}");
        }

        // Reset the zoom animation
        private async Task ResetZoom()
        {
            zoomClass = "";
            await Task.Delay(10);
            zoomClass = "zoom-in";
        }

        // Cleanup when the component is disposed
        public void Dispose()
        {
            if (posterTimer != null)
            {
                posterTimer.Stop();
                posterTimer.Dispose();
            }
        }
    }
}
