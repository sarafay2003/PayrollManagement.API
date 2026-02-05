namespace PayrollManagement.API.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string EmployeeCode { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Department { get; set; }

        public decimal Salary { get; set; }

        public DateTime JoiningDate { get; set; }

        public bool IsActive { get; set; } = true;
        public int UserId { get; set; }

        public int DepartmentId { get; set; }

    }
}
