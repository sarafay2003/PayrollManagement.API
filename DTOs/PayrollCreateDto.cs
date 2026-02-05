namespace PayrollManagement.API.DTOs
{
    public class PayrollCreateDto
    {
        public int EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int AbsentDays { get; set; }
    }
}
