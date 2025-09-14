using KnowledgeBasePortal.Api.Data;
using KnowledgeBasePortal.Api.DTOs;
using KnowledgeBasePortal.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace KnowledgeBasePortal.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasswordController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEmailSender _emailSender;

        public PasswordController(AppDbContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        [HttpPost("request-reset")]
        public async Task<IActionResult> RequestPasswordReset([FromBody] PasswordResetRequestDto request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());
            if (user == null)
                return BadRequest("Email not found");

            user.PasswordResetToken = GenerateToken();
            user.PasswordResetTokenExpires = DateTime.UtcNow.AddHours(1);

            await _context.SaveChangesAsync();

            var resetLink = $"https://your-frontend/reset-password?email={user.Email}&token={Uri.EscapeDataString(user.PasswordResetToken)}";

            await _emailSender.SendEmailAsync(
                user.Email,
                "Password Reset",
                $"Click here to reset your password: {resetLink} (expires in 1 hour)"
            );

            return Ok("Password reset link sent to your email.");
        }

        [HttpPost("reset")]
        public async Task<IActionResult> ResetPassword([FromBody]PasswordResetDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email.ToLower() == dto.Email.ToLower() &&
                u.PasswordResetToken == dto.Token &&
                u.PasswordResetTokenExpires > DateTime.UtcNow);

            if (user == null)
                return BadRequest("Invalid or expired token.");

            user.PasswordHash = PasswordHasher.Hash(dto.NewPassword);
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpires = null;

            await _context.SaveChangesAsync();

            return Ok("Password has been reset successfully.");
        }

        private string GenerateToken(int length = 32)
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[length];
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
