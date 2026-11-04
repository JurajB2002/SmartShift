using SmartShift.Models;
using SmartShift.Services.EmployeeDtos;

namespace SmartShift.Services.EmployeeServiceInterface
{
    public interface IEmployeeServices
    {
        Task<List<Employee>> GetAllEmployees();
        Task<Employee?> GetEmployeeById(int id);
        Task CreateEmployee(CreateEmployeeDto employeeDto);
        Task<bool> UpdateEmployee(int id, UpdateEmployeeDto employeeDto);
        Task<bool> DeleteEmployee(int id);
    }
}
