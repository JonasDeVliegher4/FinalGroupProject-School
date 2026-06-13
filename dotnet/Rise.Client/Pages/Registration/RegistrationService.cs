using System.Net.Http.Json;
using Rise.Shared.UsersRegistration;
using Serilog;

namespace Rise.Client.Pages.Registration
{
    public class RegistrationService : IRegistrationService
    {
        private readonly HttpClient _httpClient;
        private const string endpoint = "api/Registration";


        public RegistrationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task AddUserAsync(AccountDto model)
        {
            var response = await _httpClient.PostAsJsonAsync($"{endpoint}", model);
            if (!response.IsSuccessStatusCode)
            {
                Log.Error(response.StatusCode.ToString());
                throw new Exception("Client: Fout bij het aanmaken van user.");
            }
            Log.Information("Client: User succesvol aangemaakt.");
        }
    }
}