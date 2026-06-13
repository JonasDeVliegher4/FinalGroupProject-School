namespace Rise.Shared.Users;

public interface IUserService
{
    Task<IEnumerable<UserDto.Index>> GetUsersAsync();

    Task<UserDto.Detail> GetUserAsync(int userId);

    Task<UserDto.Detail> GetUserByAuthIdAsync(string authId);

    Task EditUserAsync(int userId, UserDto.Mutate model);

}