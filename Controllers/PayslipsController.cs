using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PayrollManagement.API.Data;
using PayrollManagement.API.Models;
using PayrollManagement.API.DTOs;
using System.Security.Claims;

namespace PayrollManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PayslipsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PayslipsController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{payrollId}")]
        public IActionResult GeneratePayslip(int payrollId)
        {
            var payroll = _context.Payrolls
                .Include(p => p.Employee)
                .FirstOrDefault(p => p.Id == payrollId);

            if (payroll == null)
                return NotFound("Payroll not found");

            var payslip = new Payslip
            {
                PayrollId = payroll.Id,
                PayslipNumber = $"PS-{DateTime.Now.Ticks}",
                GeneratedAt = DateTime.Now
            };

            _context.Payslips.Add(payslip);
            _context.SaveChanges();

            return Ok(payslip);
        }

        [Authorize]
        [HttpGet("employee/{employeeId}")]
        public IActionResult GetEmployeePayslips(int employeeId)
        {
            var payslips = _context.Payslips
                .Include(p => p.Payroll)
                .ThenInclude(p => p.Employee)
                .Where(p => p.Payroll.EmployeeId == employeeId)
                .ToList();

            return Ok(payslips);
        }

            [HttpGet("me")]
            public IActionResult MyPayslips()
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                var payslips = _context.Payrolls
                    .Where(p => p.Employee.UserId == userId)
                    .Select(p => new PayslipDto
                    {
                        Month = p.Month,
                        Year = p.Year,
                        BaseSalary = p.BaseSalary,
                        AbsentDays = p.AbsentDays,
                        Deduction = p.Deduction,
                        NetSalary = p.NetSalary,
                        IsPaid = p.IsPaid,
                        PaidAt = p.PaidAt
                    })
                    .ToList();

                return Ok(payslips);
            }
        }
}
