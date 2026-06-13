namespace Rise.Shared.Cinemas
{
    public interface ICinemaService
    {
        Task<IEnumerable<CinemaDto.Index>> GetIndexAsync();
        Task<CinemaDto.Detail> GetDetailAsync(int cinemaId);
        Task<IEnumerable<CinemaDto.Detail>> GetAllDetailsAsync();
    }
}
