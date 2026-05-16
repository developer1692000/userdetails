using Auth.Interface;
using Auth.Models;
 using Microsoft.AspNetCore.Mvc;

namespace Auth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly TokenService _tokenService;
        public AuthController(IUserService service,TokenService tokenService)
        {
            _service = service;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            if (user == null)
                return BadRequest("Invalid user data");

            bool result = _service.Register(user);
            return result ? Ok("Registration Successful") : BadRequest("Registration Failed");
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = _service.Login(request.Email, request.Password);

                if (user == null)
                    return Unauthorized("Invalid Credentials");

                var token = _tokenService.GenerateToken(user);

                return Ok(new
                {
                    token,
                    user
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }
        [HttpGet("GetUserDetails")]
        public IActionResult GetUserDetails(int? id)
        {
            var data = _service.GetUserDetails(id);
            return Ok(data);
        }
    }
}