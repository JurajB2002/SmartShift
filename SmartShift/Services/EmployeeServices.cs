using Microsoft.EntityFrameworkCore;
using SmartShift.Data;
using SmartShift.Models;
using SmartShift.Services.EmployeeDtos;
using SmartShift.Services.EmployeeServiceInterface;
using SmartShift.Services.HelperMethodsResult;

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

        public async Task<EmployeeOperationResult> CreateEmployee(CreateEmployeeDto emp)
        {
            var uniqueEmail = await IsEmailUnique(emp.Email, null);
            if (!uniqueEmail)
            {
                return new EmployeeOperationResult
                {
                    Message = "Email already exists.",
                    Status = EmployeeOperationStatus.Conflict
                };
            }
            var validPosition = await IsPositionValid(emp.PositionId);
            if (!validPosition)
            {
                return new EmployeeOperationResult
                {
                    Message = "Invalid position ID.",
                    Status = EmployeeOperationStatus.Validation
                };
            }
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
            return new EmployeeOperationResult { Status = EmployeeOperationStatus.None  };

        }

        public async Task<EmployeeOperationResult> DeleteEmployee(int Id)
        {
          
            var employee = await _db.Employees.Where(e => e.Id == Id).FirstOrDefaultAsync();
            if (employee == null)
            {

                return new EmployeeOperationResult
                {
                    Message = "Employee not found.",
                    Status = EmployeeOperationStatus.NotFound
                };

            }

            var hasActiveShifts = await HasActiveShifts(employee.Id);
            if (hasActiveShifts)
            {

                employee.IsActive = false;
                await _db.SaveChangesAsync();
                return new EmployeeOperationResult
                {
                    Message = "Employee has active shifts. Marked as inactive.",
                    Status = EmployeeOperationStatus.Validation
                };



            }
            return new EmployeeOperationResult { Status = EmployeeOperationStatus.None} ;

        }
        public async Task<EmployeeOperationResult> UpdateEmployee(int id, UpdateEmployeeDto emp)
        {
            var uniqueEmail = await IsEmailUnique(emp.Email, id);
            if (!uniqueEmail)
            {
                return new EmployeeOperationResult
                {
                    Message = "Email already exists.",
                    Status = EmployeeOperationStatus.Conflict
                };
            }

            var validPosition = await IsPositionValid(emp.PositionId);
            if (!validPosition)
            {
                return new EmployeeOperationResult
                {
                    Message = "Invalid position ID.",
                    Status = EmployeeOperationStatus.Validation
                };
            }


            var employee = await _db.Employees.Where(e => e.Id == id).FirstOrDefaultAsync();
            if (employee != null)
            {
                employee.Name = emp.Name;
                employee.LastName = emp.LastName;
                employee.Email = emp.Email;
                employee.Phone = emp.Phone;
                employee.PositionId = emp.PositionId;
                await _db.SaveChangesAsync();
                return new EmployeeOperationResult { Status = EmployeeOperationStatus.None};
            }

            return new EmployeeOperationResult
            {
                Message = "Employee not found.",
                Status = EmployeeOperationStatus.NotFound
            };


        }

        // helper methods

        private async Task<bool> IsEmailUnique(string email, int? id)
        {
            return !await _db.Employees.AnyAsync(e => e.Email == email && e.Id != id);
        }

        private async Task<bool> IsPositionValid(int positionId)
        {
            return await _db.Positions.AnyAsync(p => p.Id == positionId);
        }

        private async Task<bool> HasActiveShifts(int id)
        {
            return await _db.Shifts.AnyAsync(s => s.EmployeeId == id && s.StartTime > DateTime.UtcNow);

        }
    }
}
