using System.Security.Claims;
using System.Threading.Tasks;
using ApplicationCore.Requests.User;
using ApplicationCore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;
        public UserController(
            IUserService userService,
            ITokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        [HttpGet("/roles/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserRolesByUserId([FromRoute] string userId)
        {
            var result = await _userService.GetUserRoles(userId);
            return Ok(result);
        }

        [HttpGet("/roles/user")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserRoles()
        {
            var userId = _tokenService.GetUser().Id;

            var result = await _userService.GetUserRoles(userId);
            return Ok(result);
        }

        [HttpPost("/roles/add")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AddUserToRole([FromBody] AddUserToRoleRequest request)
        {
            var result = await _userService.AddUserToRole(request);
            return Ok(result);
        }

        [HttpGet("/token/validate")]
        [Authorize]
        public IActionResult ValidateToken()
        {
            return Ok(new { valid = true });
        }
    }
}
