using EmployeeManagementAPI.DTOs.Departments;
using EmployeeManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(
            IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments =
                await _departmentService.GetAllAsync();

            return Ok(departments);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetDepartmentById(
            Guid id)
        {
            var department =
                await _departmentService.GetByIdAsync(id);

            if (department == null)
            {
                return NotFound("Department not found.");
            }

            return Ok(department);
        }

        [HttpGet("{id:guid}/employees")]
        public async Task<IActionResult>
    GetDepartmentWithEmployees(Guid id)
        {
            var department =
                await _departmentService
                    .GetDepartmentWithEmployeesAsync(id);

            if (department == null)
            {
                return NotFound(
                    "Department not found.");
            }

            return Ok(department);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment(
            CreateDepartmentDto dto)
        {
            var department =
                await _departmentService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetDepartmentById),
                new { id = department.Id },
                department);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteDepartment(
            Guid id)
        {
            var deleted =
                await _departmentService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound("Department not found.");
            }

            return NoContent();
        }
    }
}