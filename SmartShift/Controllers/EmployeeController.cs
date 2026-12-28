
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartShift.Services.EmployeeDtos;
using SmartShift.Services.EmployeeServiceInterface;
using SmartShift.Services.HelperMethodsResult;
using System.ComponentModel.DataAnnotations;

namespace SmartShift.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeServices _employeeServices;

        public EmployeeController(IEmployeeServices employeeServices)
        {
            _employeeServices = employeeServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees([FromQuery] int page = 1, [FromQuery] int pageSize = 10, 
            [FromQuery] bool? isActive = true, [FromQuery] string? firstName = null, [FromQuery] string? lastName = null, [FromQuery] [EmailAddress] string email = null)
        {

            var employees = await _employeeServices.GetAllEmployees(page, pageSize, isActive, firstName, lastName, email);
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var employee = await _employeeServices.GetEmployeeById(id);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(
            [FromBody] CreateEmployeeDto employeeDto)
        {
            var response = await _employeeServices.CreateEmployee(employeeDto);

            if (response.Status == EmployeeOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }

            if (response.Status == EmployeeOperationStatus.Validation)
            {
                return BadRequest(response.Message);
            }

            if (response.Status == EmployeeOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }

            if (response.Status == EmployeeOperationStatus.None)
            {
                return Ok(response.Message);
            }

            return StatusCode(500, "Unexpected employee operation result");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(
            int id,
            [FromBody] UpdateEmployeeDto employeeDto)
        {
            var response = await _employeeServices.UpdateEmployee(id, employeeDto);

            if (response.Status == EmployeeOperationStatus.None)
            {
                return NoContent();
            }

            if (response.Status == EmployeeOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }

            if (response.Status == EmployeeOperationStatus.Validation)
            {
                return BadRequest(response.Message);
            }

            if (response.Status == EmployeeOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }

            return StatusCode(500, "Unexpected employee operation result");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var response = await _employeeServices.DeleteEmployee(id);

            if (response.Status == EmployeeOperationStatus.None)
            {
                return NoContent();
            }

            if (response.Status == EmployeeOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }

            if (response.Status == EmployeeOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }

            return StatusCode(500, "Unexpected employee operation result");
        }
    }
}
