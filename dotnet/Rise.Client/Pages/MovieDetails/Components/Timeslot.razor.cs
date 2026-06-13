
using Microsoft.AspNetCore.Components;
using Rise.Shared.Cinemas;
using Rise.Shared.Showings;
using System.Globalization;
using Microsoft.AspNetCore.Components.Authorization;
using Serilog;
using Rise.Shared.Users;

namespace Rise.Client.Pages.MovieDetails.Components
{
    public partial class Timeslot
    {
        [Parameter] public int ShowId { get; set; }
        [Parameter] public int SelectedCinemaId { get; set; }

        private Dictionary<string, List<string>> MovieSchedule { get; set; } = new();
        private List<CinemaDto.Index> cinemas = new();
        private UserDto.Mutate user = new();

        [Inject] IShowingService ShowingService { get; set; }
        [Inject] ICinemaService CinemaService { get; set; }
        [Inject] IUserService UserService { get; set; }
        [Inject] AuthenticationStateProvider AuthenticationStateProvider { get; set; }
        private UserDto.Detail? originalUser;

        protected override async Task OnInitializedAsync()
        {   
            await GetFavoriteCinemaAsync();
            if (user.FavoriteCinema.HasValue)
            {
                SelectedCinemaId = user.FavoriteCinema.Value;
                await LoadMovieScheduleAsync();
            }
            await GetCinemasAsync();   
        }

        protected override async Task OnParametersSetAsync()
        {
            await LoadMovieScheduleAsync();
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
        
        private async Task GetFavoriteCinemaAsync(){
            try
            {
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;

                if (user.Identity != null && user.Identity.IsAuthenticated)
                {
                    var authId = user.FindFirst(c => c.Type == "sub")?.Value;

                    if (!string.IsNullOrEmpty(authId))
                    {
                        // Fetch user details
                        originalUser = await UserService.GetUserByAuthIdAsync(authId);

                        if (originalUser != null)
                        {
                            // Map original details to the form model
                            this.user.FavoriteCinema = originalUser.FavoriteCinema?.Id;
                            Console.WriteLine($"Favorite cinema: {this.user.FavoriteCinema}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error retrieving favorite cinema: {ex.Message}");
            }
        }

  private async Task LoadMovieScheduleAsync()
{
    if (SelectedCinemaId > 0)
    {
        try
        {
            var showings = (await ShowingService.GetIndexAsync())
                .Where(s => s.Cinema?.Id == SelectedCinemaId && s.Show?.Id == ShowId)
                .GroupBy(s => s.ShowDate.Date)
                .OrderBy(g => g.Key)
                .ToDictionary(
                    g => g.Key.ToString("dddd, dd MMMM", new CultureInfo("nl-NL")),
                    g => g.Select(s => s.ShowTime.ToString("HH:mm") ?? "No Time").ToList());

            MovieSchedule = showings;

            StateHasChanged();  // Ensure re-render happens after data loading
        }
        catch (Exception ex)
        {
            Log.Error($"Error loading movie schedule: {ex.Message}");
            MovieSchedule.Clear();
            StateHasChanged();  // Ensure re-render happens on error as well
        }
    }
    else
    {
        MovieSchedule.Clear();
        StateHasChanged();  // Ensure re-render happens if no cinema is selected
    }
}
    private async void OnCinemaChanged(ChangeEventArgs e)
        {
            if (e?.Value != null && int.TryParse(e.Value.ToString(), out var cinemaId))
            {
                SelectedCinemaId = cinemaId;

                // Refresh schedule when cinema is changed
                await LoadMovieScheduleAsync();

                // Trigger UI refresh
                StateHasChanged();
            }
        }
    }
}

