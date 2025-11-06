using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistrationEmailAPI.Data;
using RegistrationEmailAPI.Models;
using RegistrationEmailAPI.Services;

namespace RegistrationEmailAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public UserController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            if (string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Email))
                return BadRequest("Username and Email are required.");

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            string message = $"<h3>Hello {user.Username}</h3><p>You have successfully registered!</p>";
            var response = await _emailService.SendEmailAsync(user.Email, "Registration Successful", message);

            _context.Notifications.Add(new Notification
            {
                UserId = user.Id,
                Message = message,
                Status = response.Contains("successfully") ? "Success" : "Failed",
                Response = response
            });
            await _context.SaveChangesAsync();

            return Ok(new { message = "User registered and email sent.", emailResponse = response });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers() =>
            Ok(await _context.Users.OrderByDescending(u => u.CreatedAt).ToListAsync());

        [HttpGet("logs")]
        public async Task<IActionResult> GetAllLogs() =>
            Ok(await _context.Notifications.OrderByDescending(n => n.CreatedAt).ToListAsync());
    }
}
