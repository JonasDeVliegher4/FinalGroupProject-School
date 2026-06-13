using Microsoft.EntityFrameworkCore;
using Rise.Domain.Exceptions;
using Rise.Persistence;
using Rise.Shared.Genres;
using Rise.Shared.Shows;

namespace Rise.Services.Shows;

public class ShowService : IShowService
{
    private readonly ApplicationDbContext dbContext;

    public ShowService(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IEnumerable<ShowDto.Index>> GetIndexAsync()
    {
        var query = dbContext.Shows.AsQueryable();
        var shows = await query.Select(x => new ShowDto.Index
        {
            Id = x.Id,
            Titel = x.Title,
            Genre = new GenreDto
            {
                Description = x.Genre.Description,
            },
            Poster = x.Poster,
            Synopsis = x.Synopsis,
            ShowShot = x.ShowShot,
        }).ToListAsync();

        return shows;
    }
    public async Task<ShowDto.Detail> GetDetailAsync(int showId)
    {
        ShowDto.Detail? show = await dbContext.Shows.Select(x => new ShowDto.Detail
        {
            Id = x.Id,
            Genre = new GenreDto
            {
                Description = x.Genre.Description,
            },
            Directors = x.Directors,
            Language = x.Language,
            ReleaseDate = x.ReleaseDate,
            Duration = x.Duration,
            Subtitles = x.Subtitles,
            Guide = x.Guide,
            Synopsis = x.Synopsis,
            Titel = x.Title,
            Poster = x.Poster,
            PosterAndroid=x.PosterAndroid, 
            ShowShot = x.ShowShot,
            TrailerUrl = x.TrailerUrl,
        }).SingleOrDefaultAsync(x => x.Id == showId);

        if (show is null)
            throw new EntityNotFoundException(nameof(show), showId);

        return show;
    }

    public async Task<IEnumerable<ShowDto.Index>> GetShowsByTitleAsync(string title)
    {
        var query = dbContext.Shows.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(x => x.Title.Contains(title));
        }

        var shows = await query.Select(x => new ShowDto.Index
        {
            Id = x.Id,
            Titel = x.Title,
            Genre = new GenreDto
            {
                Description = x.Genre.Description,
            },
            Poster = x.Poster
        }).ToListAsync();

        return shows;
    }

    public async Task<IEnumerable<ShowDto.Index>> GetShowsByCinemaAndDateAsync(int? cinemaId, DateTime? date)
    {
        var query = dbContext.Showings
            .Include(s => s.Screen.Cinema)
            .Include(s => s.Show)
            .AsQueryable();

        if (cinemaId != 0)
        {
            query = query.Where(s => s.Screen.Cinema.Id == cinemaId);
        }
        if (date != DateTime.MinValue && date.HasValue)
        {
            query = query.Where(s => s.ShowDate.Date == date.Value.Date);
        }

        var shows = await query.Select(x => new ShowDto.Index
        {
            Id = x.Show.Id,
            Titel = x.Show.Title,
            Genre = new GenreDto
            {
                Description = x.Show.Genre.Description,
            },
            Poster = x.Show.Poster,
            PosterAndroid=x.Show.PosterAndroid,
            Synopsis = x.Show.Synopsis,
            ShowShot = x.Show.ShowShot,
        }).ToListAsync();

        return shows.GroupBy(s => s.Id)
                .Select(g => g.First())
                .ToList();
    }
}