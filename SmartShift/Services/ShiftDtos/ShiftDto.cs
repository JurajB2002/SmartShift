namespace SmartShift.Services.ShiftDto
{
    public class ShiftDtos
    {
        public int EmployeeId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string? ShiftType { get; set; }

        public string? Status { get; set; }

    }
}
