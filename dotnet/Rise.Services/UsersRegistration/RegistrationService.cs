using Microsoft.EntityFrameworkCore;
using Rise.Domain.Cinemas;
using Rise.Domain.Exceptions;
using Rise.Domain.Users;
using Rise.Persistence;
using Rise.Shared.Cinemas;
using Rise.Shared.Users;
using Auth0.ManagementApi;
using Auth0.ManagementApi.Models;
using Rise.Shared.UsersRegistration;

namespace Rise.Services.UsersRegistration
{
    public class RegistrationService : IRegistrationService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IManagementApiClient _managementApiClient;

        public RegistrationService(ApplicationDbContext dbContext, IManagementApiClient managementApiClient)
        {
            this.dbContext = dbContext;
            _managementApiClient = managementApiClient;
        }

        public async Task AddUserAsync(AccountDto registerDto)
        {
            var email = registerDto.Email ?? throw new ArgumentNullException(nameof(registerDto.Email), "Email is required");
            if(dbContext.Users.Any(u => u.Email == email))
            {
                throw new Exception("Gebruiker bestaat al");
            }

            var favoriteCinemaName = registerDto.PreferredCinema;
            var favoriteCinema = await dbContext.Cinemas
                 .FirstOrDefaultAsync(c => c.Id == favoriteCinemaName);
                // .FirstOrDefaultAsync(c => c.Id == registerDto.PreferredCinema || c.Name == registerDto.PreferredCinema);
                // id moet ook opgehaald worden toch?

            if (favoriteCinema is null)
            {
                throw new Exception("Cinema niet gevonden");
            }

            var user = new Domain.Users.User(registerDto.Email, favoriteCinema);
                        
                var userCreateRequest = new UserCreateRequest
                {
                    Email = registerDto.Email,
                    Password = registerDto.Password,
                    Connection = "Username-Password-Authentication",
                    VerifyEmail = false,
                    AppMetadata = new Dictionary<string, object>
                    {
                        { "lumiereUserId", user?.Id ?? throw new Exception("User not found") }
                    }
                };

                // maak user in auth0
                var authUser = await _managementApiClient.Users.CreateAsync(userCreateRequest);
                var auth0UserId = authUser.UserId; // Auth0 id
                user.AuthId = auth0UserId;

            // geef user rol aan gebruiker
            var roleAssignmentRequest = new AssignRolesRequest
            {
                Roles = new[] { "rol_t8vaesPcQ4fyGaMS" } // rol id van 'user' in Auth0
            };

            await _managementApiClient.Users.AssignRolesAsync(auth0UserId, roleAssignmentRequest);

                
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();
        }
    }
}