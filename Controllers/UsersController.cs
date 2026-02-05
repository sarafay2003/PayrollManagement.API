using Microsoft.AspNetCore.Mvc;
using PayrollManagement.API.Data;
using PayrollManagement.API.Models;
using Microsoft.AspNetCore.Authorization;
using BCrypt.Net;
using PayrollManagement.API.DTOs;
using PayrollManagement.API.Services;
using System.Security.Claims;

namespace PayrollManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AuditService _audit;

        public UsersController(AppDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CreateUser(RegisterUserDto dto)
        {
            if (_context.Users.Any(u => u.Email == dto.Email))
                return BadRequest("User already exists");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // ✅ HERE
                Role = dto.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            _audit.Log(
                userId,
                "CREATE",
                "User",
                HttpContext.Connection.RemoteIpAddress?.ToString()
            );

            return Ok("User created successfully");
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(_context.Users.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            _audit.Log(
                userId,
                "READ",
                "User",
                HttpContext.Connection.RemoteIpAddress?.ToString()
            );
            return Ok(user);
        }
    }
}
