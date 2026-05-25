using EmployeeMgmt.Domain.Service;
using EmployeeMgmt.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMgmt.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _employeeService;
        public EmployeesController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Employee>>> GetAllEmployeesAsync()
        {
            List<Employee> employees = await _employeeService.GetAllEmployeesAsync();
            if (employees == null || employees.Count == 0)
            {
                return NotFound("Employee not found");
            }
            return Ok(employees);
        }

        [HttpGet("id")]
        public async Task<ActionResult<Employee>> GetEmployeeByIdAsync([FromQuery] int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound($"Employee with Id {id} not found");
            }
            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult> AddEmployeeAsync([FromBody] Employee employee)
        {
            await _employeeService.AddEmployeeAsync(employee);
            return Ok("Employee added successfully");
        }

        [HttpPut]
        public async Task<ActionResult> UpdateEmployeeAsync([FromBody] Employee employee)
        {
            try
            {
                await _employeeService.UpdateEmployeeAsync(employee);
                return Ok("Employee updated successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("id")]
        public async Task<ActionResult> DeleteEmployeeAsync([FromQuery] int id)
        {
            try
            {
                await _employeeService.DeleteEmployeeAsync(id);
                return Ok("Employee deleted successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
