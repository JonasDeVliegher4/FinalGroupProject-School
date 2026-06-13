namespace Rise.Shared.Shows;

public interface IShowService
{
    Task<IEnumerable<ShowDto.Index>> GetIndexAsync();
    Task<ShowDto.Detail> GetDetailAsync(int showId);
    Task<IEnumerable<ShowDto.Index>> GetShowsByCinemaAndDateAsync(int? cinemaId, DateTime? date);
    Task<IEnumerable<ShowDto.Index>> GetShowsByTitleAsync(string title);
}