using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Managing.Models;

namespace Managing.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ManagerContext _context;

        public AuthController(ManagerContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == request.Email
                && x.PasswordHash == request.Password);

            if (user == null)
                return Unauthorized("Invalid email or password");

            return Ok(user);
        }
    }
}