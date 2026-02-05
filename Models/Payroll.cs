namespace PayrollManagement.API.Models
{
    public class Payroll
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }

        public decimal BaseSalary { get; set; }
        public int AbsentDays { get; set; }
        public decimal Deduction { get; set; }
        public decimal NetSalary { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }

        public bool IsFinalized { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime GeneratedAt { get; set; }
        public Employee Employee { get; set; }

        public DateTime? FinalizedAt { get; set; }


    }
}
