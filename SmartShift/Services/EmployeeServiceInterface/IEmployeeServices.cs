using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartShift.Models;
using SmartShift.Services.EmployeeDtos;
using SmartShift.Services.HelperMethodsResult;

namespace SmartShift.Services.EmployeeServiceInterface
{
    public interface IEmployeeServices
    {
        Task<CommonDtos.PageResultEmployee> GetAllEmployees(int currentPage, int pageSize, bool? isActive, string? firstName, string? lastName, string? email);
        Task<Employee?> GetEmployeeById(int id);
        Task<EmployeeOperationResult> CreateEmployee(CreateEmployeeDto employeeDto);
        Task<EmployeeOperationResult> UpdateEmployee(int id, UpdateEmployeeDto employeeDto);
        Task<EmployeeOperationResult> DeleteEmployee(int id);
    }
}
