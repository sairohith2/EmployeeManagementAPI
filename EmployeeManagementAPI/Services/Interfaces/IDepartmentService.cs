using EmployeeManagementAPI.DTOs.Departments;

namespace EmployeeManagementAPI.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<DepartmentResponseDto>> GetAllAsync();

        Task<DepartmentResponseDto?> GetByIdAsync(Guid id);

        Task<DepartmentWithEmployeesDto?>
            GetDepartmentWithEmployeesAsync(Guid id);

        Task<DepartmentResponseDto> CreateAsync(
            CreateDepartmentDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}