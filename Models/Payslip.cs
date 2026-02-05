namespace PayrollManagement.API.Models
{
    public class Payslip
    {
        public int Id { get; set; }
        public int PayrollId { get; set; }
        public Payroll Payroll { get; set; }
        public string PayslipNumber { get; set; }
        public DateTime GeneratedAt { get; set; }

    }
}
