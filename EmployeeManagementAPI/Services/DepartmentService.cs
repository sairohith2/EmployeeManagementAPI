using EmployeeManagementAPI.DTOs.Departments;
using EmployeeManagementAPI.DTOs.Employees;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.Repositories.Interfaces;
using EmployeeManagementAPI.Services.Interfaces;

namespace EmployeeManagementAPI.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(
            IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<List<DepartmentResponseDto>> GetAllAsync()
        {
            var departments =
                await _departmentRepository.GetAllAsync();

            return departments
                .Select(d => new DepartmentResponseDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description
                })
                .ToList();
        }

        public async Task<DepartmentResponseDto?> GetByIdAsync(
            Guid id)
        {
            var department =
                await _departmentRepository.GetByIdAsync(id);

            if (department == null)
            {
                return null;
            }

            return new DepartmentResponseDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description
            };
        }

        public async Task<DepartmentWithEmployeesDto?>
    GetDepartmentWithEmployeesAsync(Guid id)
        {
            var department =
                await _departmentRepository
                    .GetDepartmentWithEmployeesAsync(id);

            if (department == null)
            {
                return null;
            }

            return new DepartmentWithEmployeesDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,

                Employees = department.Employees
                    .Select(e => new EmployeeResponseDto
                    {
                        Id = e.Id,
                        Name = e.Name,
                        Email = e.Email,
                        Salary = e.Salary,
                        DepartmentId = e.DepartmentId,
                        DepartmentName = department.Name
                    })
                    .ToList()
            };
        }

        public async Task<DepartmentResponseDto> CreateAsync(
            CreateDepartmentDto dto)
        {
            var department = new Department
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description
            };

            var createdDepartment =
                await _departmentRepository.AddAsync(department);

            return new DepartmentResponseDto
            {
                Id = createdDepartment.Id,
                Name = createdDepartment.Name,
                Description = createdDepartment.Description
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var department =
                await _departmentRepository.GetByIdAsync(id);

            if (department == null)
            {
                return false;
            }

            await _departmentRepository.DeleteAsync(department);

            return true;
        }
    }
}