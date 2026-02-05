namespace PayrollManagement.API.Models
{
    public class Attendance
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }

        public DateTime Date { get; set; }
        public string Status { get; set; } // Present, Absent, Leave

        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
    }
}
