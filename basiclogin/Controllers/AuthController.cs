using Microsoft.AspNetCore.Mvc;
using basiclogin.Data;
using basiclogin.Models;
using System.Linq;

namespace basiclogin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            if (FakeDb.Users.Any(u => u.Username == user.Username))
            {
                return BadRequest("User already exists");
            }

            FakeDb.Users.Add(user);
            return Ok("Registered successfully");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] User user)
        {
            var existingUser = FakeDb.Users
                .FirstOrDefault(u => u.Username == user.Username && u.Password == user.Password);

            if (existingUser == null)
            {
                return Unauthorized("Invalid credentials");
            }

            return Ok("Login successful");
        }
    }
}