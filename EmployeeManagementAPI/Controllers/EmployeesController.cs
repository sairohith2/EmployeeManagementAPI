using EmployeeManagementAPI.DTOs.Employees;
using EmployeeManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(
            IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees =
                await _employeeService.GetAllAsync();

            return Ok(employees);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetEmployeeById(
            Guid id)
        {
            var employee =
                await _employeeService.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound("Employee not found.");
            }

            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(
            CreateEmployeeDto dto)
        {
            try
            {
                var employee =
                    await _employeeService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetEmployeeById),
                    new { id = employee.Id },
                    employee);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateEmployee(
            Guid id,
            UpdateEmployeeDto dto)
        {
            try
            {
                var updated =
                    await _employeeService.UpdateAsync(
                        id,
                        dto);

                if (!updated)
                {
                    return NotFound(
                        "Employee not found.");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteEmployee(
            Guid id)
        {
            var deleted =
                await _employeeService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound("Employee not found.");
            }

            return NoContent();
        }
    }
}