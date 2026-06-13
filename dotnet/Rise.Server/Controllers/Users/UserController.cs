using Auth0.ManagementApi;
using Auth0.ManagementApi.Models;
using Auth0.ManagementApi.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Users;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IManagementApiClient _managementApiClient;
        private readonly IUserService _userService;

        public UserController(IManagementApiClient managementApiClient, IUserService userService)
        {
            _managementApiClient = managementApiClient;
            _userService = userService;
        }

        [SwaggerOperation("Get all users")]
        [HttpGet, Authorize(Roles="Administrator")]
        public async Task<IEnumerable<UserDto.Index>> GetUsers()
        {
            var users = await _managementApiClient.Users.GetAllAsync(new GetUsersRequest(), new PaginationInfo());
            return users.Select(x => new UserDto.Index
            {
                Email = x.Email,
            });
        }

        [SwaggerOperation("Get a user by authId")]
        //[HttpGet("auth/{authId}"), Authorize(Roles = "User")]
        [HttpGet("auth/{authId}"), AllowAnonymous]
        public async Task<ActionResult<UserDto.Detail>> GetUserByAuthId(string authId)
        {
            var user = await _userService.GetUserByAuthIdAsync(authId);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(user);
        }

        [SwaggerOperation("Edits an existing user")]
        [HttpPut("{userId}"), Authorize(Roles ="User")]
        public async Task EditUser(int userId, UserDto.Mutate model)
        {
            await _userService.EditUserAsync(userId, model);
        }
    }
}
