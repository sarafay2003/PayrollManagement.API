using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PayrollManagement.API.Data;
using PayrollManagement.API.Models;
using PayrollManagement.API.DTOs;
using System.Security.Claims;
using PayrollManagement.API.Services;
using System.Security.Claims;

namespace PayrollManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,HR")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AuditService _audit;

        public EmployeesController(AppDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        // CREATE
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult<Employee> CreateEmployee(EmployeeCreateDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var employee = new Employee
            {
                EmployeeCode = dto.EmployeeCode,
                FullName = dto.FullName,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary,
                JoiningDate = dto.JoiningDate
            };

            _context.Employees.Add(employee);
            _context.SaveChanges();

            _audit.Log(
                userId,
                "CREATE",
                $"Employee:{ employee.Id}",
                HttpContext.Connection.RemoteIpAddress?.ToString()
            );
            return Ok(employee);
        }

        // GET ALL
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetEmployees()
        {
            return Ok(_context.Employees.ToList());
        }

        // GET BY ID
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            if (employee == null)
                return NotFound();
            _audit.Log(
                userId,
                "READ",
                $"Employee:{employee.Id}",
                HttpContext.Connection.RemoteIpAddress?.ToString()
            );

            return Ok(employee);
        }

        [Authorize]
        [HttpGet("me")]
        public ActionResult getMyProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var employee = _context.Employees.FirstOrDefault(e => e.UserId == userId);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

    }
}
