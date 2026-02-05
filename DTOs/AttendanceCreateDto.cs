namespace PayrollManagement.API.DTOs
{
    public class AttendanceCreateDto
    {
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
    }
}
