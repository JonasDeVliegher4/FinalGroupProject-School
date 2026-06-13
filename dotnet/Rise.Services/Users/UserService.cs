using Microsoft.EntityFrameworkCore;
using Rise.Domain.Cinemas;
using Rise.Domain.Exceptions;
using Rise.Domain.Users;
using Rise.Persistence;
using Rise.Shared.Cinemas;
using Rise.Shared.Users;

namespace Rise.Services.Users
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<UserDto.Detail> GetUserAsync(int userId)
        {
            UserDto.Detail? user = await dbContext.Users.Select(x => new UserDto.Detail
            {
                Id = x.Id,
                Email = x.Email,
                FavoriteCinema = new CinemaDto.Index
                {
                    Name = x.FavoriteCinema.Name,
                },
                AuthId = x.AuthId
                /*,
                IsBlocked = x.IsBlocked*/

            }).SingleOrDefaultAsync(x => x.Id == userId);

            if (user is null)
                throw new EntityNotFoundException(nameof(user), userId);

            return user;
        }

        public async Task<IEnumerable<UserDto.Index>> GetUsersAsync()
        {
            var query = dbContext.Users.AsQueryable();
            var users = await query.Select(x => new UserDto.Index
            {
                Id = x.Id,
                Email = x.Email,
            }).ToListAsync();

            return users;
        }

        public async Task<UserDto.Detail> GetUserByAuthIdAsync(string authId)
        {
            var user = await dbContext.Users
                .Where(x => x.AuthId == authId)
                .Select(x => new UserDto.Detail
                {
                    Id = x.Id,
                    Email = x.Email,
                    AuthId = x.AuthId,
                    FavoriteCinema = x.FavoriteCinema != null ? new CinemaDto.Index
                    {
                        Id = x.FavoriteCinema.Id,
                        Name = x.FavoriteCinema.Name
                    } : null
                })
                .SingleOrDefaultAsync();

            if (user == null)
                throw new EntityNotFoundException(nameof(user), authId);

            return user;
        }

        public async Task EditUserAsync(int userId, UserDto.Mutate model)
        {
            // Find the user
            User? user = await dbContext.Users.SingleOrDefaultAsync(x => x.Id == userId);
            if (user == null)
            {
                throw new EntityNotFoundException(nameof(User), userId);
            }

            // Find the cinema
            var favoriteCinema = await dbContext.Cinemas.SingleOrDefaultAsync(x => x.Id == model.FavoriteCinema);
            if (favoriteCinema == null)
            {
                throw new EntityNotFoundException(nameof(Cinema), model.FavoriteCinema!);
            }

            // Update user properties
            user.Email = model.Email!;
            user.FavoriteCinema = favoriteCinema;

            // Save changes
            await dbContext.SaveChangesAsync();

        }
    }
}
