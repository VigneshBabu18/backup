using KnowledgeBasePortal.Api.DTOs;
using KnowledgeBasePortal.Api.Models;
using KnowledgeBasePortal.Api.Services;
using KnowledgeBasePortal.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace KnowledgeBasePortal.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController] 
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEmailSender _emailSender;

        public UsersController(AppDbContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto model)
        {
            if (_context.Users.Any(u => u.Email == model.Email))

                return BadRequest("Email already exists");
          
           
            
            

            var tempPassword = GenerateRandomPassword();
            var passwordHash = PasswordHasher.Hash(tempPassword);

            var user = new User
            {
                Name = model.Name,
                EmployeeId = model.EmployeeId,
                Email = model.Email,
                PasswordHash = passwordHash,
                RoleId = 3, // Regular user
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(model.Email, "Account Created", $"Your temporary password is: {tempPassword}");

            return Ok("User created and email sent");
        }

        private string GenerateRandomPassword()
        {
            return System.Guid.NewGuid().ToString().Substring(0, 8);
        }
    }
}
