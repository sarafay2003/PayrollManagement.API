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
    [Authorize(Roles = "Admin")]
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AuditService _audit;

        public DepartmentsController(AppDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        [HttpPost]
        public IActionResult CreateDepartment(DepartmentCreateDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var department = new Department
            {
                Name = dto.Name,
                Code = dto.Code
            };

            _context.Departments.Add(department);
            _context.SaveChanges();

            _audit.Log(userId, "CREATE", "Department",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(department);
        }

        [HttpGet]
        public IActionResult GetDepartments()
        {
            return Ok(_context.Departments.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetDepartment(int id)
        {
            var dept = _context.Departments.Find(id);
            if (dept == null)
                return NotFound();

            return Ok(dept);
        }
    }
}
