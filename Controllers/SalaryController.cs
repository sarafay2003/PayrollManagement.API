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
    public class SalaryController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AuditService _audit;

        public SalaryController(AppDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        [HttpPost]
        public IActionResult AssignSalary(SalaryCreateDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var salary = new SalaryStructure
            {
                EmployeeId = dto.EmployeeId,
                BasicSalary = dto.BasicSalary,
                Allowances = dto.Allowances,
                Deductions = dto.Deductions,
                EffectiveFrom = dto.EffectiveFrom
            };

            _context.SalaryStructures.Add(salary);
            _context.SaveChanges();

            _audit.Log(userId, "CREATE", "SalaryStructure",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(salary);
        }

        [HttpGet("employee/{employeeId}")]
        public IActionResult GetEmployeeSalary(int employeeId)
        {
            var salary = _context.SalaryStructures
                .Where(s => s.EmployeeId == employeeId && s.IsActive)
                .OrderByDescending(s => s.EffectiveFrom)
                .FirstOrDefault();

            if (salary == null)
                return NotFound();

            return Ok(salary);
        }
    }
}
