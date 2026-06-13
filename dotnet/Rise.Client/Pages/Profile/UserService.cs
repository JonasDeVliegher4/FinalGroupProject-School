using Rise.Shared.Users;
using System.Net.Http.Json;

namespace Rise.Client.Pages.Profile
{
    public class UserService : IUserService
    {
        private readonly HttpClient httpClient;
        private const string endpoint = "api/user";

        public UserService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<UserDto.Index>> GetUsersAsync()
        {
            var users = await httpClient.GetFromJsonAsync<IEnumerable<UserDto.Index>>($"{endpoint}");
            return users ?? new List<UserDto.Index>();
        }

        public async Task<UserDto.Detail> GetUserAsync(int userId)
        {
            var user = await httpClient.GetFromJsonAsync<UserDto.Detail>($"{endpoint}/{userId}");
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }
            return user;
        }

        public async Task<UserDto.Detail> GetUserByAuthIdAsync(string authId){
            var user = await httpClient.GetFromJsonAsync<UserDto.Detail>($"{endpoint}/auth/{authId}");
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }
            return user;
        }

        public async Task EditUserAsync(int userId, UserDto.Mutate model)
        {
            await httpClient.PutAsJsonAsync($"{endpoint}/{userId}", model);
        }
    }
}