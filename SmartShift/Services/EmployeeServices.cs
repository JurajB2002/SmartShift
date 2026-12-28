using Microsoft.EntityFrameworkCore;
using SmartShift.Data;
using SmartShift.Models;
using SmartShift.Services.CommonDtos;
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

        public async Task<PageResultEmployee> GetAllEmployees(int currentPage, int pageSize, bool? isActive, string? firstName, string? lastName, string? email)
        {
            if (currentPage < 1)
                currentPage = 1;

            if (pageSize < 1)
                pageSize = 10;

            if (pageSize > 100)
                pageSize = 100;

            var query = _db.Employees.AsQueryable();

            if (isActive.HasValue)
                query = query.Where(e => e.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(firstName))
                query = query.Where(e => e.Name.Contains(firstName));

            if (!string.IsNullOrWhiteSpace(lastName))
                query = query.Where(e => e.LastName.Contains(lastName));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(e => e.Email.Contains(email));

            var skip = (currentPage - 1) * pageSize;

            var totalCount = await query.CountAsync();

            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var employees = await query
                .OrderBy(e => e.Id)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            return new CommonDtos.PageResultEmployee
            {
                Items = employees,
                CurrentPage = currentPage,
                PageSize = pageSize,
                Totalcount = totalCount,
                Totalpage = totalPages
            };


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
            return await _db.Shifts.AnyAsync(s => s.ShiftEntries.Any(se => se.EmployeeId == id) && s.StartTime > DateTime.UtcNow);

        }
    }
}
