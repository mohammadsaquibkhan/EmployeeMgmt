using EmployeeMgmt.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMgmt.Domain.Repository
{
    public class EmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        // Implement repository methods for CRUD operations
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            List<Employee> employees = await _context.Employees.ToListAsync();
            List<Employee> activeEmployees = employees.Where(e => !e.Disabled).ToList();
            return activeEmployees;
            //return  employees; // Return all employees, including disabled ones
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            return employee;
        }

        public async Task AddEmpoyeeAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmployeeAsync(Employee employee)
        {
            employee.Disabled = true;
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();


            //_context.Employees.Remove(employee);
            //await _context.SaveChangesAsync();
        }
    }
}
