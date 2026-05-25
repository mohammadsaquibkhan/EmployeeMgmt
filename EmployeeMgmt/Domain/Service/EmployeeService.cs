using EmployeeMgmt.Domain.Repository;
using EmployeeMgmt.Models;

namespace EmployeeMgmt.Domain.Service
{
    public class EmployeeService
    {
        private readonly EmployeeRepository _employeeRepository;

        public EmployeeService(EmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            List<Employee> employees = await _employeeRepository.GetAllEmployeesAsync();
            //employees = null;
            //if(employees is null || employees.Count == 0)
            //{
            //    return new List<Employee>();
            //}

            return employees;
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
            return employee;
        }

        public async Task AddEmployeeAsync(Employee employee)
        {
            await _employeeRepository.AddEmpoyeeAsync(employee);
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            var existingEmployee = await _employeeRepository.GetEmployeeByIdAsync(employee.Id);
            if (existingEmployee != null)
                await _employeeRepository.UpdateEmployeeAsync(employee);
            else
                throw new Exception($"Employee with Id {employee.Id} not found.");
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            var existingEmployee = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (existingEmployee != null)
                await _employeeRepository.DeleteEmployeeAsync(existingEmployee);
            else
                throw new Exception($"Employee with Id {id} not found.");
        }
    }
}
