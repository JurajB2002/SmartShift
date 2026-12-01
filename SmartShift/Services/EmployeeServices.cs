using Microsoft.EntityFrameworkCore;
using SmartShift.Data;
using SmartShift.Models;
using SmartShift.Services.EmployeeDtos;
using SmartShift.Services.EmployeeServiceInterface;

namespace SmartShift.Services
{
    public class EmployeeService : IEmployeeServices
    {
        public AppDbContext _db { get; set; }
        public EmployeeService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Employee>> GetAllEmployees()
        {

            return await _db.Employees.ToListAsync();


        }

        public async Task<Employee?> GetEmployeeById(int Id)
        {
            return await _db.Employees.Where(e => e.Id == Id).FirstOrDefaultAsync();

        }

        public async Task CreateEmployee(CreateEmployeeDto emp)
        {
            Employee employee = new Employee()
            {
                Name = emp.Name,
                LastName = emp.LastName,
                Email = emp.Email,
                Phone = emp.Phone,
                PositionId = emp.PositionId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();

        }

        public async Task<bool> DeleteEmployee(int Id)
        {
            var employee = await _db.Employees.Where(e => e.Id == Id).FirstOrDefaultAsync();
            if (employee != null)
            {
                _db.Employees.Remove(employee);
                await _db.SaveChangesAsync();
                return true;
            }
            return false;

        }
        public async Task<bool> UpdateEmployee(int id, UpdateEmployeeDto emp)
        {
            var employee = await _db.Employees.Where(e => e.Id == id).FirstOrDefaultAsync();
            if (employee != null)
            {
                employee.Name = emp.Name;
                employee.LastName = emp.LastName;
                employee.Email = emp.Email;
                employee.Phone = emp.Phone;
                employee.PositionId = emp.PositionId;
                await _db.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }

        }

        // helper methods

        private async Task<bool>IsEmailUnique (string email, int? id)
        {
            return !await _db.Employees.AnyAsync(e => e.Email == email && e.Id != id);
        }

        private async Task<bool> IsPositionValid(int positionId)
        {
            return await _db.Positions.AnyAsync(p => p.Id == positionId);
        }

    }
}
