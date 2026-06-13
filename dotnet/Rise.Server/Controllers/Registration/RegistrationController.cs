using Auth0.ManagementApi;
using Auth0.ManagementApi.Models;
using Auth0.ManagementApi.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rise.Shared.Users;
using Rise.Shared.UsersRegistration;
using Swashbuckle.AspNetCore.Annotations;

namespace Rise.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;
        private readonly ILogger<RegistrationController> _logger;

        public RegistrationController(IRegistrationService registrationService, ILogger<RegistrationController> logger)
        {
            _registrationService = registrationService;
            _logger = logger;
        }

        [SwaggerOperation("Create a user")]
        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> AddUserAsync(AccountDto model)
        {
            _logger.LogInformation("Controller: Aanmaken van user met email: {email}", model.Email);
            var task = Task.Run(() => _registrationService.AddUserAsync(model));

            await task;

            if (task.IsFaulted)
            {
                return BadRequest("Fout bij het aanmaken van user.");
            }

            return Ok("User succesvol aangemaakt.");
        }
    }
}
