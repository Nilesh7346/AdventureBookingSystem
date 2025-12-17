using AdventureBookingSystem.Services;
using AdventureBookingSystem.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace AdventureBookingSystem.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserRequest request)
        {
            var userId = await _userService.RegisterAsync(request.Name, request.Email);
            return Ok(new { UserId = userId });
        }
    }

}
