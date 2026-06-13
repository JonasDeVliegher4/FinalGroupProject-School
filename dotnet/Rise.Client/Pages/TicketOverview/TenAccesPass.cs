using Rise.Shared.TenAccesPass;
using Rise.Shared.Users;
using System.Net.Http.Json;

namespace Rise.Client.Pages.TicketOverview
{
    public class TenAccesPassService : ITenAccesPassService
    {
        private readonly HttpClient httpClient;
        private const string endpoint = "api/TenAccesPass";

        public TenAccesPassService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<TenAccesPassDto>> GetAllTenAccesPassAsync()
        {
            var TenAccesPass = await httpClient.GetFromJsonAsync<IEnumerable<TenAccesPassDto>>($"{endpoint}");
            return TenAccesPass ?? new List<TenAccesPassDto>();
        }

        public async Task<TenAccesPassDto> GetTenAccesPassAsync(int tienbeurtId)
        {
            var tienbeurt = await httpClient.GetFromJsonAsync<TenAccesPassDto>($"{endpoint}/{tienbeurtId}");
            return tienbeurt ?? new TenAccesPassDto() {
                Id = 0,
                User = new UserDto.Index{
                    Id = 0,
                    Email = string.Empty
                },
                ActivationCode = string.Empty,
                ValueDate = DateTime.MinValue,
                NumberOfUsesRemaining = 0,
            };
        }

        public async Task<IEnumerable<TenAccesPassDto>> GetTenAccesPassesByUserAsync(string userId)
        {
            var userTenAccesPasses = await httpClient.GetFromJsonAsync<IEnumerable<TenAccesPassDto>>($"{endpoint}/auth/{userId}");
            return userTenAccesPasses ?? new List<TenAccesPassDto>();
        }

        public async Task<bool> DecreaseNumberOfUsesRemainingAsync(int TenAccesPassId)
        {
            var response = await httpClient.PutAsync($"{endpoint}/decrease/{TenAccesPassId}", null);
            return response.IsSuccessStatusCode;
        }
    }   
}