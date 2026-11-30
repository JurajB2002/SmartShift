namespace SmartShift.Services.ShiftResult
{
    public class ShiftOperationResult
    {
        public string? Message { get; set; }
        public int? Id { get; set; }

        public ShiftOperationStatus? Status { get; set; }


    }

    public enum ShiftOperationStatus
    {
        None,
        NotFound,
        Validation,
        Conflict

    }
}
