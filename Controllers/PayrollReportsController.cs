using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollManagement.API.Data;

namespace PayrollManagement.API.Controllers
{
    [ApiController]
    [Route("api/reports/payroll")]
    [Authorize(Roles = "Admin,HR")]
    public class PayrollReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PayrollReportsController(AppDbContext context)
        {
            _context = context;
        }

        // 1️⃣ Payroll by month
        [HttpGet("by-month")]
        public IActionResult GetByMonth(int month, int year)
        {
            var data = _context.Payrolls
                .Where(p => p.Month == month && p.Year == year)
                .ToList();

            return Ok(data);
        }

        // 2️⃣ Payroll by employee
        [HttpGet("by-employee/{employeeId}")]
        public IActionResult GetByEmployee(int employeeId)
        {
            var data = _context.Payrolls
                .Where(p => p.EmployeeId == employeeId)
                .ToList();

            return Ok(data);
        }

        // 3️⃣ Payroll by department
        [HttpGet("by-department")]
        public IActionResult GetByDepartment(string department)
        {
            var data = _context.Payrolls
                .Where(p => p.Employee.Department == department)
                .ToList();

            return Ok(data);
        }
    }
}
