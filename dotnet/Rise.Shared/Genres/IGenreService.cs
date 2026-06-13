namespace Rise.Shared.Genres
{
    public interface IGenreService
    {
        Task<IEnumerable<GenreDto>> GetAllGenresAsync();
        Task<GenreDto> GetGenreAsync(int genreId);
    }
}
