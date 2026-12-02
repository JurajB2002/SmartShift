namespace SmartShift.Services.HelperMethodsResult
{
    public class AvailabilityOperationResult
    {
        public string? Message { get; set; }

        public AvailabilityOperationStatus? Status { get; set; }
    }

    public enum AvailabilityOperationStatus
    {
        None,
        NotFound,
        Validation,
        Conflict
    }
}
