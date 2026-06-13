using Microsoft.EntityFrameworkCore;
using Rise.Domain.Exceptions;
using Rise.Persistence;
using Rise.Shared.Cinemas;
using Rise.Shared.Screens;
using Rise.Shared.Showings;
using Rise.Shared.Shows;
using Rise.Shared.Genres;

namespace Rise.Services.Showings
{
    public class ShowingService : IShowingService
    {
        private readonly ApplicationDbContext dbContext;

        public ShowingService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ShowingDto.Detail> GetDetailAsync(int showingId)
        {
            ShowingDto.Detail? showing = await dbContext.Showings
                .Include(x => x.Screen)
                .Include(x => x.Screen.Cinema)
                .Include(x => x.Show)
                .ThenInclude(s => s.Genre)
                .Select(x => new ShowingDto.Detail
                {
                    Id = x.Id,
                    Screen = new ScreenDto
                    {
                        Id = x.Screen.Id,
                        Name = x.Screen.Name,
                        Cinema = x.Screen.Cinema != null ? new CinemaDto.Index
                        {
                            Id = x.Screen.Cinema.Id,
                            Name = x.Screen.Cinema.Name,
                        } : null,
                        SeatCapacity = x.Screen.SeatCapacity,
                    },
                    Cinema = x.Screen.Cinema != null ? new CinemaDto.Index
                    {
                        Id = x.Screen.Cinema.Id,
                        Name = x.Screen.Cinema.Name,
                    } : null,
                    Show = new ShowDto.Detail
                    {
                        Id = x.Show.Id,
                        Genre = x.Show.Genre != null ? new GenreDto
                        {
                            Id = x.Show.Genre.Id,
                            Description = x.Show.Genre.Description,
                        } : null,
                        Directors = x.Show.Directors,
                        Language = x.Show.Language,
                        ReleaseDate = x.Show.ReleaseDate,
                        Duration = x.Show.Duration,
                        Subtitles = x.Show.Subtitles,
                        Guide = x.Show.Guide,
                        Synopsis = x.Show.Synopsis,
                        Titel = x.Show.Title,
                        Poster = x.Show.Poster,
                        TrailerUrl = x.Show.TrailerUrl,
                    },
                    ShowTime = x.ShowTime,
                    ShowDate = x.ShowDate,
                    Price = (double)Convert.ToDecimal(x.Price),
                })
                .SingleOrDefaultAsync(x => x.Id == showingId);

            if (showing is null)
                throw new EntityNotFoundException(nameof(showing), showingId);

            return showing;
        }



        public async Task<IEnumerable<ShowingDto.Index>> GetIndexAsync()
        {
            var query = dbContext.Showings.AsQueryable();
            var showings = await query.Select(x => new ShowingDto.Index
            {
                Id = x.Id,
                Cinema = x.Screen.Cinema != null ? new CinemaDto.Index
                {
                    Id = x.Screen.Cinema.Id,
                    Name = x.Screen.Cinema.Name
                } : null,
                Show = new ShowDto.Index
                {
                    Id = x.Show.Id,
                    Titel = x.Show.Title,
                    Genre = x.Show.Genre != null ? new GenreDto
                    {
                        Id = x.Show.Genre.Id,
                        Description = x.Show.Genre.Description
                    } : null,
                    Poster = x.Show.Poster,
                    Synopsis = x.Show.Synopsis,
                    ShowShot = x.Show.ShowShot
                },
                ShowTime = x.ShowTime,
                ShowDate = x.ShowDate,
            }).ToListAsync();

            return showings;
        }
    }
}
