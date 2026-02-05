using PayrollManagement.API.Data;
using PayrollManagement.API.Models;
using PayrollManagement.API.DTOs;

namespace PayrollManagement.API.Services
{
    public class PayrollService
    {
        private readonly AppDbContext _context;

        public PayrollService(AppDbContext context)
        {
            _context = context;
        }

        public Payroll GeneratePayroll(PayrollCreateDto dto)
        {
            if (_context.Payrolls.Any(p =>
                p.EmployeeId == dto.EmployeeId &&
                p.Month == dto.Month &&
                p.Year == dto.Year &&
                p.IsFinalized))
            {
                throw new Exception("Payroll already finalized for this period");
            }

            var employee = _context.Employees.Find(dto.EmployeeId);

            if (employee == null)
                throw new Exception("Employee not found");

            var baseSalary = employee.Salary;
            var absentDays = dto.AbsentDays;
            var dailySalary = baseSalary / 30;
            var deduction = dailySalary * absentDays;

            var netSalary = baseSalary - deduction;


            var payroll = new Payroll
            {
                EmployeeId = employee.Id,
                BaseSalary = baseSalary,
                AbsentDays = absentDays,
                Deduction = deduction,
                NetSalary = netSalary,
                Month = dto.Month,
                Year = dto.Year,
                IsFinalized = false,
                GeneratedAt = DateTime.UtcNow
            };

            _context.Payrolls.Add(payroll);
            _context.SaveChanges();

            return payroll;
        }

        public List<Payroll> GetPayrollsByEmployee(int employeeId)
        {
            return _context.Payrolls
                .Where(p => p.EmployeeId == employeeId)
                .OrderByDescending(p => p.Year)
                .ThenByDescending(p => p.Month)
                .ToList();
        }

        //public bool FinalizePayroll(int payrollId)
        //{
        //    var payroll = _context.Payrolls.Find(payrollId);

        //    if (payroll == null || payroll.IsFinalized)
        //        return false;

        //    payroll.IsFinalized = true;
        //    _context.SaveChanges();

        //    return true;
        //}

        public bool PayPayroll(int payrollId)
        {
            var payroll = _context.Payrolls.Find(payrollId);

            if (payroll == null || payroll.IsPaid == true)
                return false;

            payroll.IsPaid = true;
            payroll.PaidAt = DateTime.UtcNow;

            _context.SaveChanges();
            return true;
        }


        //public List<Payroll> GetPayrollsByMonth(int month, int year)
        //{
        //    return _context.Payrolls
        //        .Where(p => p.Month == month && p.Year == year)
        //        .ToList();
        //}

        public List<Payroll> GetPayrollsByMonth(int month, int year)
        {
            return _context.Payrolls
                .Where(p => p.Month == month && p.Year == year)
                .ToList();
        }

        public List<Payroll> GetPayrollsByDepartment(int departmentId)
        {
            return _context.Payrolls
                .Join(_context.Employees,
                      p => p.EmployeeId,
                      e => e.Id,
                      (p, e) => new { Payroll = p, Employee = e })
                .Where(x => x.Employee.DepartmentId == departmentId)
                .Select(x => x.Payroll)
                .ToList();
        }


        public decimal GetMonthlyTotal(int month, int year)
        {
            return _context.Payrolls
                .Where(p => p.Month == month && p.Year == year)
                .Sum(p => p.NetSalary);
        }

        public List<Payroll> GetEmployeeHistory(int employeeId)
        {
            return _context.Payrolls
                .Where(p => p.EmployeeId == employeeId)
                .OrderByDescending(p => p.Year)
                .ThenByDescending(p => p.Month)
                .ToList();
        }

        //public List<Payroll> GetUnpaidPayrolls()
        //{
        //    return _context.Payrolls
        //        .Where(p => p.IsFinalized == false)
        //        .ToList();
        //}

        public List<Payroll> GetUnpaidPayrolls()
        {
            return _context.Payrolls
                .Where(p => !p.IsPaid)
                .ToList();
        }


        public bool FinalizePayroll(int payrollId)
        {
            var payroll = _context.Payrolls.Find(payrollId);

            if (payroll == null)
                return false;

            if (payroll.IsFinalized)
                throw new Exception("Payroll already finalized");

            payroll.IsFinalized = true;
            payroll.FinalizedAt = DateTime.UtcNow;

            _context.SaveChanges();
            return true;
        }

        public bool MarkAsPaid(int payrollId)
        {
            var payroll = _context.Payrolls.Find(payrollId);

            if (payroll == null)
                return false;

            if (!payroll.IsFinalized)
                throw new Exception("Payroll must be finalized before payment");

            if (payroll.IsPaid)
                throw new Exception("Payroll already paid");

            payroll.IsPaid = true;
            payroll.PaidAt = DateTime.UtcNow;

            _context.SaveChanges();
            return true;
        }


    }
}
