using EmployeeManagementAPI.DTOs.Employees;
using EmployeeManagementAPI.Exceptions;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.Repositories.Interfaces;
using EmployeeManagementAPI.Services.Interfaces;

namespace EmployeeManagementAPI.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            IDepartmentRepository departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
        }

        public async Task<List<EmployeeResponseDto>> GetAllAsync()
        {
            var employees =
                await _employeeRepository.GetAllAsync();

            return employees
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Salary = e.Salary,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.Name
                })
                .ToList();
        }

        public async Task<EmployeeResponseDto?> GetByIdAsync(
            Guid id)
        {
            var employee =
                await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                return null;
            }

            return new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.Name
            };
        }

        public async Task<EmployeeResponseDto> CreateAsync(
            CreateEmployeeDto dto)
        {
            var department =
                await _departmentRepository.GetByIdAsync(
                    dto.DepartmentId);

            if (department == null)
            {
                throw new Exception("Department not found.");
            }

            var employee = new Employee
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                Salary = dto.Salary,
                DepartmentId = dto.DepartmentId
            };

            var createdEmployee =
                await _employeeRepository.AddAsync(employee);

            return new EmployeeResponseDto
            {
                Id = createdEmployee.Id,
                Name = createdEmployee.Name,
                Email = createdEmployee.Email,
                Salary = createdEmployee.Salary,
                DepartmentId = createdEmployee.DepartmentId,
                DepartmentName = department.Name
            };
        }

        public async Task<bool> UpdateAsync(
            Guid id,
            UpdateEmployeeDto dto)
        {
            var employee =
                await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                return false;
            }

            var department =
                await _departmentRepository.GetByIdAsync(
                    dto.DepartmentId);

            if (department == null)
            {
                throw new BadRequestException(
    "Department not found.");
            }

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Salary = dto.Salary;
            employee.DepartmentId = dto.DepartmentId;

            await _employeeRepository.UpdateAsync(employee);

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var employee =
                await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                return false;
            }

            await _employeeRepository.DeleteAsync(employee);

            return true;
        }
    }
}