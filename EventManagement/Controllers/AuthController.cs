using Microsoft.AspNetCore.Mvc;
using EventManagement.Data;
using EventManagement.Models;
using EventManagement.Services;

namespace EventManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ITokenService _tokenService;

        public AuthController(AppDbContext db, ITokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public IActionResult Register(User dto)
        {
            if (_db.Users.Any(u => u.Username == dto.Username))
                return BadRequest("Username taken.");

            dto.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordHash);
            _db.Users.Add(dto);
            _db.SaveChanges();

            var token = _tokenService.CreateToken(dto);
            return Ok(new { token });
        }

        [HttpPost("login")]
        public IActionResult Login(User dto)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == dto.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.PasswordHash, user.PasswordHash))
                return Unauthorized("Invalid credentials.");

            var token = _tokenService.CreateToken(user);
            return Ok(new { token });
        }
    }
}