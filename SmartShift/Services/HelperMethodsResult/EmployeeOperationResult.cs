using SmartShift.Services.ShiftResult;

namespace SmartShift.Services.HelperMethodsResult
{
    public class EmployeeOperationResult
    {
        public string? Message { get; set; }

        public EmployeeOperationStatus? Status { get; set; }
    }

    public enum EmployeeOperationStatus
    {
        None,
        NotFound,
        Validation,
        Conflict
    }
}
