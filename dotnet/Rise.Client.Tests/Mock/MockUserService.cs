using Rise.Shared.Users;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class MockUserService : IUserService
{
    public Task EditUserAsync(int userId, UserDto.Mutate model)
    {
        throw new NotImplementedException();
    }

    public Task<UserDto.Detail> GetUserAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<UserDto.Detail> GetUserByAuthIdAsync(string authId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<UserDto.Index>> GetUsersAsync()
    {
        throw new NotImplementedException();
    }
}
