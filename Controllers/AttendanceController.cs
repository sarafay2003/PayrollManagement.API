using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PayrollManagement.API.Data;
using PayrollManagement.API.Models;
using PayrollManagement.API.DTOs;
using PayrollManagement.API.Services;
using System.Security.Claims;

namespace PayrollManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,HR")]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AuditService _audit;

        public AttendanceController(AppDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        [HttpPost]
        public IActionResult MarkAttendance(AttendanceCreateDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var attendance = new Attendance
            {
                EmployeeId = dto.EmployeeId,
                Date = dto.Date.Date,
                Status = dto.Status
            };

            _context.Attendances.Add(attendance);
            _context.SaveChanges();

            _audit.Log(userId, "CREATE", "Attendance",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(attendance);
        }

        [HttpGet("employee/{employeeId}")]
        public IActionResult GetEmployeeAttendance(int employeeId)
        {
            return Ok(
                _context.Attendances
                    .Where(a => a.EmployeeId == employeeId)
                    .OrderByDescending(a => a.Date)
                    .ToList()
            );
        }
    }
}
