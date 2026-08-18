using EmployeeManagementAPI.DTOs.Employees;

namespace EmployeeManagementAPI.DTOs.Departments
{
    public class DepartmentWithEmployeesDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public List<EmployeeResponseDto> Employees { get; set; }
            = new List<EmployeeResponseDto>();
    }
}