namespace PayrollManagement.API.DTOs
{
    public class SalaryCreateDto
    {
        public int EmployeeId { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public DateTime EffectiveFrom { get; set; }
    }
}
