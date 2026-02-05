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
    public class PayrollsController : ControllerBase
    {
        private readonly PayrollService _payrollService;
        private readonly AuditService _audit;

        public PayrollsController(PayrollService payrollService, AuditService audit)
        {
            _payrollService = payrollService;
            _audit = audit;
        }

        // GENERATE PAYROLL
        [HttpPost]
        public IActionResult GeneratePayroll(PayrollCreateDto dto)
        {
            var payroll = _payrollService.GeneratePayroll(dto);

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            _audit.Log(
                userId,
                "CREATE",
                "Payroll",
                HttpContext.Connection.RemoteIpAddress?.ToString()
            );

            return Ok(payroll);
        }

        // GET PAYROLLS BY EMPLOYEE
        [HttpGet("employee/{employeeId}")]
        public IActionResult GetPayrollsByEmployee(int employeeId)
        {
            var payrolls = _payrollService.GetPayrollsByEmployee(employeeId);
            return Ok(payrolls);
        }

        // FINALIZE PAYROLL
        //[Authorize(Roles = "Admin")]
        //[HttpPost("{id}/finalize")]
        //public IActionResult FinalizePayroll(int id)
        //{
        //    var result = _payrollService.FinalizePayroll(id);

        //    if (!result)
        //        return NotFound("Payroll not found");

        //    var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        //    _audit.Log(
        //        userId,
        //        "FINALIZE",
        //        "Payroll",
        //        HttpContext.Connection.RemoteIpAddress?.ToString()
        //    );

        //    return Ok("Payroll finalized");
        //}

        [Authorize(Roles = "Admin,HR")]
        [HttpGet("report/monthly")]
        public IActionResult MonthlyReport(int month, int year)
        {
            var total = _payrollService.GetMonthlyTotal(month, year);
            return Ok(new { month, year, totalSalary = total });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpGet("report/employee/{employeeId}")]
        public IActionResult EmployeeReport(int employeeId)
        {
            var payrolls = _payrollService.GetEmployeeHistory(employeeId);
            return Ok(payrolls);
        }

        //[Authorize(Roles = "Admin")]
        //[HttpGet("report/unpaid")]
        //public IActionResult UnpaidPayrolls()
        //{
        //    var payrolls = _payrollService.GetUnpaidPayrolls();
        //    return Ok(payrolls);
        //}

        [Authorize(Roles = "Admin,HR")]
        [HttpGet("unpaid")]
        public IActionResult UnpaidPayrolls()
        {
            return Ok(_payrollService.GetUnpaidPayrolls());
        }


        [Authorize(Roles = "HR")]
        [HttpPut("{id}/finalize")]
        public IActionResult Finalize(int id)
        {
            var success = _payrollService.FinalizePayroll(id);

            if (!success)
                return BadRequest("Payroll not found or already finalized");

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            _audit.Log(userId, "FINALIZE", "Payroll", HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok("Payroll finalized");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/pay")]
        public IActionResult Pay(int id)
        {
            var success = _payrollService.PayPayroll(id);

            if (!success)
                return BadRequest("Payroll not found or already paid");

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            _audit.Log(userId, "PAY", "Payroll", HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok("Payroll paid successfully");
        }



        [Authorize(Roles = "Admin,HR")]
        [HttpPost("{id}/finalize")]
        public IActionResult FinalizePayroll(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var result = _payrollService.FinalizePayroll(id);

            if (!result)
                return NotFound("Payroll not found");

            _audit.Log(
                userId,
                "FINALIZE",
                "Payroll",
                HttpContext.Connection.RemoteIpAddress?.ToString()
            );

            return Ok("Payroll finalized successfully");
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPost("{id}/pay")]
        public IActionResult PayPayroll(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var result = _payrollService.MarkAsPaid(id);

            if (!result)
                return NotFound("Payroll not found");

            _audit.Log(
                userId,
                "PAY",
                "Payroll",
                HttpContext.Connection.RemoteIpAddress?.ToString()
            );

            return Ok("Payroll marked as paid");
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpGet("report/{year}/{month}")]
        public IActionResult PayrollReport(int year, int month)
        {
            return Ok(_payrollService.GetPayrollsByMonth(month, year));
        }


    }
}
