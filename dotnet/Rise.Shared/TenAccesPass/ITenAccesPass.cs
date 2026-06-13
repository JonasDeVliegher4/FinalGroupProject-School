namespace Rise.Shared.TenAccesPass
{
    public interface ITenAccesPassService
    {
        Task<IEnumerable<TenAccesPassDto>> GetAllTenAccesPassAsync();
        Task<TenAccesPassDto> GetTenAccesPassAsync(int TenAccesPassId);

        Task<IEnumerable<TenAccesPassDto>> GetTenAccesPassesByUserAsync(string userId);

        Task<bool> DecreaseNumberOfUsesRemainingAsync(int TenAccesPassId);

    }
}
