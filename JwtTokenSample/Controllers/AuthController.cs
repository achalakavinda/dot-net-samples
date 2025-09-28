using JwtTokenSample.Enitities;
using JwtTokenSample.Enitities.Models;
using JwtTokenSample.Services.Intefaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtTokenSample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthSercice authSercice) : ControllerBase
    {

        public static User user = new User();

        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(UserDto request) 
        {

            var user = await authSercice.RegisterAsync(request);

            if (user == null)
            {
                return BadRequest("something when wrong!");
            }

            return Ok(user);
            
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> login(UserDto request)
        {
            string? token = await authSercice.LoginAsync(request);

            if (token == null) {
                return BadRequest("Invalid user!");
            }

            return Ok(token);
        }

        [Authorize]
        [HttpGet("isAuth")]
        public ActionResult IsAuth()
        {

            return Ok("you are authenticated");
        }
    }
}
