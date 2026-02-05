namespace PayrollManagement.API.DTOs
{
    public class PayslipDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BaseSalary { get; set; }
        public int AbsentDays { get; set; }
        public decimal Deduction { get; set; }
        public decimal NetSalary { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidAt { get; set; }
    }
}
