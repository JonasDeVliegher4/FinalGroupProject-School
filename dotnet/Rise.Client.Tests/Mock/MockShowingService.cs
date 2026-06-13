using Rise.Shared.Cinemas;
using Rise.Shared.Genres;
using Rise.Shared.Screens;
using Rise.Shared.Showings;
using Rise.Shared.Shows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rise.Client.Mock
{
    public class MockShowingService : IShowingService
    {
        // Mock data for CinemaDto
        private readonly CinemaDto.Index _cinemaOne = new CinemaDto.Index { Id = 1, Name = "Cinema One" };
        private readonly CinemaDto.Index _cinemaTwo = new CinemaDto.Index { Id = 2, Name = "Cinema Two" };

        // Mock data for ScreenDto
        private readonly ScreenDto _screenOne = new ScreenDto { Id = 1, Name = "Screen One", SeatCapacity = 100 };
        private readonly ScreenDto _screenTwo = new ScreenDto { Id = 2, Name = "Screen Two", SeatCapacity = 150 };

        // Mock data for ShowDto
        private readonly ShowDto.Index _mockShowOne = new ShowDto.Index
        {
            Id = 1,
            Titel = "Film 1",
            Genre = new GenreDto { Id = 1, Description = "Action" },
            Synopsis = "Action-packed movie!",
            ShowShot = "shot1.jpg",
            Poster = "poster1.jpg"
        };

        private readonly ShowDto.Index _mockShowTwo = new ShowDto.Index
        {
            Id = 2,
            Titel = "Film 2",
            Genre = new GenreDto { Id = 2, Description = "Drama" },
            Synopsis = "Emotional drama movie.",
            ShowShot = "shot2.jpg",
            Poster = "poster2.jpg"
        };

        // Mock GetIndexAsync to return a list of showings
        public Task<IEnumerable<ShowingDto.Index>> GetIndexAsync()
        {
            var mockShowings = new List<ShowingDto.Index>
            {
                new ShowingDto.Index
                {
                    Id = 1,
                    Cinema = _cinemaOne,
                    Show = _mockShowOne,
                    ShowDate = DateTime.Today,
                    ShowTime = DateTime.Today.AddHours(14)
                },
                new ShowingDto.Index
                {
                    Id = 2,
                    Cinema = _cinemaTwo,
                    Show = _mockShowTwo,
                    ShowDate = DateTime.Today.AddDays(1),
                    ShowTime = DateTime.Today.AddDays(1).AddHours(16)
                }
            };

            return Task.FromResult(mockShowings.AsEnumerable());
        }

        // Mock GetDetailAsync to return detailed information for a showing
        public Task<ShowingDto.Detail> GetDetailAsync(int showingId)
        {
            var mockDetail = showingId switch
            {
                1 => new ShowingDto.Detail
                {
                    Id = 1,
                    Cinema = _cinemaOne,
                    Screen = _screenOne,
                    Show = new ShowDto.Detail
                    {
                        Id = 1,
                        Titel = "Film 1",
                        Directors = "Frederik",
                        Language = "Dutch",
                        Subtitles = "English",
                        Duration = 120,
                        Synopsis = "An exciting action movie.",
                        Poster = "poster1_large.jpg",
                        ShowShot = "shot1_large.jpg"
                    },
                    ShowDate = DateTime.Today,
                    ShowTime = DateTime.Today.AddHours(14),
                    Price = 15.5
                },
                2 => new ShowingDto.Detail
                {
                    Id = 2,
                    Cinema = _cinemaTwo,
                    Screen = _screenTwo,
                    Show = new ShowDto.Detail
                    {
                        Id = 2,
                        Titel = "Film 2",
                        Directors = "Anne",
                        Language = "English",
                        Subtitles = "Dutch",
                        Duration = 130,
                        Synopsis = "A thought-provoking drama.",
                        Poster = "poster2_large.jpg",
                        ShowShot = "shot2_large.jpg"
                    },
                    ShowDate = DateTime.Today.AddDays(1),
                    ShowTime = DateTime.Today.AddDays(1).AddHours(16),
                    Price = 12.0
                },
                _ => null
            };

            return Task.FromResult(mockDetail!);
        }
    }
}
