namespace SmartShift.Services.HelperMethodsResult
{
    public class PositionOperationResult
    {
        public string? Message { get; set; }
        public PositionOperationStatus Result { get; set; }
}
    public enum PositionOperationStatus
    {
        None,
        NotFound,
        Validation,
        Conflict
    }
}

