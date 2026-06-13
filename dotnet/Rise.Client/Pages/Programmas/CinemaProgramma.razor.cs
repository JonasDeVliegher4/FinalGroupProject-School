using Rise.Shared.Showings;
using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.Programmas
{
    public partial class CinemaProgramma
    {
        [Inject] private IShowingService ShowingService { get; set; } = null!;
        [Inject] private NavigationManager NavigationManager { get; set; } = null!;
        public List<DateTime> AvailableDates { get; set; } = new();
        public DateTime SelectedDate { get; set; }
        public List<MovieWithShowings> MoviesForSelectedDate { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            var showings = await ShowingService.GetIndexAsync();

            AvailableDates = showings
                .Select(s => s.ShowDate.Date)
                .Distinct()
                .Where(d => d >= DateTime.Now.Date) // Exclude past dates
                .OrderBy(d => d)
                .ToList();

            SelectedDate = AvailableDates.Any() ? AvailableDates.First() : DateTime.Now.Date; // Ensure valid default date

            FilterMovies(showings);
        }

        private void FilterMovies(IEnumerable<ShowingDto.Index> showings)
        {
            MoviesForSelectedDate = (from showing in showings
                                     where showing.ShowDate.Date == SelectedDate
                                     group showing by showing.Show into grouped
                                     select new MovieWithShowings
                                     {
                                         Titel = grouped.Key.Titel,
                                         Poster = grouped.Key.Poster,
                                         Showings = grouped
                                             .Where(s => s.ShowDate.Date == SelectedDate)
                                             .OrderBy(s => s.ShowTime)
                                             .ToList()
                                     })
                                     .Where(m => m.Showings.Any())
                                     .ToList();
        }

        public async Task FilterByDate(DateTime date)
        {
            SelectedDate = date;

            var showings = await ShowingService.GetIndexAsync();

            FilterMovies(showings);
        }

        public void GoToBooking(int showingId)
        {
            NavigationManager.NavigateTo($"/film-info/{showingId}");
        }

        public class MovieWithShowings
        {
            public string Titel { get; set; } = string.Empty;
            public string Poster { get; set; } = string.Empty;
            public List<ShowingDto.Index> Showings { get; set; } = new();

            // Property to get the earliest showing
            public ShowingDto.Index? EarliestShowing => Showings?.OrderBy(s => s.ShowTime).FirstOrDefault();
        }
    }
}
