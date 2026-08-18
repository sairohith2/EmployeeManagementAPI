using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementAPI.DTOs.Employees
{
    public class CreateEmployeeDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(1, double.MaxValue)]
        public decimal Salary { get; set; }

        [Required]
        public Guid DepartmentId { get; set; }
    }
}