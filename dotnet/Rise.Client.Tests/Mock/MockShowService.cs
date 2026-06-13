using Rise.Shared.Genres;
using Rise.Shared.Shows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rise.Client.Mock
{
    public class MockShowService : IShowService
    {

        private readonly GenreDto _actionGenre = new GenreDto { Id = 1, Description = "Actie" };
        private readonly GenreDto _dramaGenre = new GenreDto { Id = 2, Description = "Drama" };
        private readonly GenreDto _comedyGenre = new GenreDto { Id = 3, Description = "Komedie" };
        // Mock GetIndexAsync to return a list of shows
        public Task<IEnumerable<ShowDto.Index>> GetIndexAsync()
        {
            var mockShows = new List<ShowDto.Index>
            {
                new ShowDto.Index
                {
                    Id = 1,
                    Titel = "Film 1",
                    Genre = _actionGenre,
                    Synopsis = "Beschrijving",
                    ShowShot = "shot1.jpg",
                    Poster = "poster1.jpg"
                },
                new ShowDto.Index
                {
                    Id = 2,
                    Titel = "Film 2",
                    Genre = _dramaGenre,
                    Synopsis = "beschrijving",
                    ShowShot = "shot2.jpg",
                    Poster = "poster2.jpg"
                },
                new ShowDto.Index
                {
                    Id = 3,
                    Titel = "Film 3",
                    Genre = _comedyGenre,
                    Synopsis = "Beschrijving",
                    ShowShot = "shot3.jpg",
                    Poster = "poster3.jpg"
                }
            };

            return Task.FromResult(mockShows.AsEnumerable());
        }

        // Mock GetDetailAsync to return detailed information for a show
        public Task<ShowDto.Detail> GetDetailAsync(int showId)
        {
            var mockDetail = new ShowDto.Detail
            {
                Id = showId,
                Titel = $"Show {showId}",
                Genre = _actionGenre,
                Directors = "Frederik",
                Language = "Nederlands",
                ReleaseDate = DateTime.Now.AddYears(-1),
                Duration = 120,
                Subtitles = "Nederlands",
                Synopsis = "Beschrijving.",
                Poster = "poster_large.jpg",
                ShowShot = "shot_large.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ"
            };

            return Task.FromResult(mockDetail);
        }

        public Task<IEnumerable<ShowDto.Index>> GetShowsByCinemaAndDateAsync(int? cinemaId, DateTime? date)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ShowDto.Index>> GetShowsByTitleAsync(string title)
        {
            throw new NotImplementedException();
        }
    }
}
