namespace EmployeeManagementAPI.Models
{
    public class Department
    {
        public Guid Id { get; set; }

        public String Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ICollection<Employee> Employees { get; set; }
            = new List<Employee>();   // ONE DEPARTMENT CAN CONTAINS MANY EMPLOYEES
    }
}
