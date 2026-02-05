namespace PayrollManagement.API.Models
{
    public class SalaryStructure
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }

        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }

        public DateTime EffectiveFrom { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
