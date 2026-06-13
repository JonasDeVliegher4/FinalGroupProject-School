using Microsoft.EntityFrameworkCore;
using Rise.Domain.Exceptions;
using Rise.Persistence;
using Rise.Shared.Genres;

namespace Rise.Services.Shows;

public class GenreService : IGenreService
{
    private readonly ApplicationDbContext dbContext;

    public GenreService(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IEnumerable<GenreDto>> GetAllGenresAsync()
    {
        var query = dbContext.Genres.AsQueryable();
        var genres = await query.Select(x => new GenreDto

        {
            Id = x.Id,
            Description = x.Description,
        }).ToListAsync();

        return genres;
    }

    public async Task<GenreDto> GetGenreAsync(int genreId)
    {
        GenreDto? genre = await dbContext.Genres.Select(x => new GenreDto
        {
            Id = x.Id,
            Description = x.Description,
        }).SingleOrDefaultAsync(x => x.Id == genreId);

        if (genre is null)
            throw new EntityNotFoundException(nameof(genre), genreId);

        return genre;
    }
}
