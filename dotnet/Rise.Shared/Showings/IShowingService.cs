namespace Rise.Shared.Showings
{
    public interface IShowingService
    {
        Task<IEnumerable<ShowingDto.Index>> GetIndexAsync();
        Task<ShowingDto.Detail> GetDetailAsync(int showingId);
    }
}
