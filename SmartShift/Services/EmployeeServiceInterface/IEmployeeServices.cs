using SmartShift.Models;
using SmartShift.Services.EmployeeDtos;
using SmartShift.Services.HelperMethodsResult;

namespace SmartShift.Services.EmployeeServiceInterface
{
    public interface IEmployeeServices
    {
        Task<List<Employee>> GetAllEmployees();
        Task<Employee?> GetEmployeeById(int id);
        Task<EmployeeOperationResult> CreateEmployee(CreateEmployeeDto employeeDto);
        Task<EmployeeOperationResult> UpdateEmployee(int id, UpdateEmployeeDto employeeDto);
        Task<EmployeeOperationResult> DeleteEmployee(int id);
    }
}
