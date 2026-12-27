using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SmartShift.Services.IUserServiceInterface;
using SmartShift.Services.JwtService;
using SmartShift.Services.userDto;
using System.Security.Claims;

namespace SmartShift.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        private readonly IJwtService _jwtService;


        public UserController(IUserService userService, IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto loginUser)
        {
            var response = await _userService.Login(loginUser.Email, loginUser.Password);
            var token = _jwtService.GenerateToken(response);

            return Ok(new LoginResponseDto { Token = token, User = new UserResponseDto { Id = response.Id, Email = response.Email, Role = response.Role, EmployeeId = response.EmployeeId } });

        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto registerUser)
        {
            var response = await _userService.Register(registerUser.Email, registerUser.Password, registerUser.RepeatPassword);
            return StatusCode(StatusCodes.Status201Created, new UserResponseDto { Id = response.Id, Email = response.Email, Role = response.Role, EmployeeId = response.EmployeeId });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPut("{userId}/link-employee/{employeeId}")]
        public async Task<IActionResult> SetUserWithEmployeeId(int userId, int employeeId)
        {
            var result = await _userService.SetUserWithEmployeeId(userId, employeeId);

            if (!result)
                return BadRequest("User or Employee not found, or already linked.");

            return Ok("User successfully linked with Employee.");
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized();

            var user = await _userService.CurrentUser(userId);

            if (user == null)
                return NotFound();

            return Ok(new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role,
                EmployeeId = user.EmployeeId
            });
        }
    }
}
