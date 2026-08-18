namespace EmployeeManagementAPI.Models
{
    public class Employee
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public Guid DepartmentId { get; set; }  // FOREIGN KEY

        public Department Department { get; set; } = null!;
    }
}