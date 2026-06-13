namespace Rise.Shared.Screens
{
    public interface IScreenService
    {
        Task<ScreenDto> GetScreenAsync(int screenId);
        Task<IEnumerable<ScreenDto>> GetAllScreensAsync();
    }
}
