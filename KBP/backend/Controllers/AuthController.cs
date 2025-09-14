using KnowledgeBasePortal.Api.DTOs;
using KnowledgeBasePortal.Api.Services;
using KnowledgeBasePortal.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;


namespace KnowledgeBasePortal.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtTokenService _jwtService;

        public AuthController(AppDbContext context, JwtTokenService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("admin/login")]
        public async Task<IActionResult> AdminLogin([FromBody] LoginDto model)
        {
            if (!model.Email.EndsWith("@relevantz.com"))
                return BadRequest("Invalid domain");
            

            var user = await _context.Users.Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.Email == model.Email && u.Role.Name == "Admin");

            if (user == null || PasswordHasher.Verify(model.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = _jwtService.GenerateToken(user);

            return Ok(new { Token = token });
        }
    }
}
