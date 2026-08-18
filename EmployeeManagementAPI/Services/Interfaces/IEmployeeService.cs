using EmployeeManagementAPI.DTOs.Employees;

namespace EmployeeManagementAPI.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeResponseDto>> GetAllAsync();

        Task<EmployeeResponseDto?> GetByIdAsync(Guid id);

        Task<EmployeeResponseDto> CreateAsync(
            CreateEmployeeDto dto);

        Task<bool> UpdateAsync(
            Guid id,
            UpdateEmployeeDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}