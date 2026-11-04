 namespace SmartShift.Models
{
    public class Shift
    {

            public int Id { get; set; }

            public int EmployeeId { get; set; }

            public DateTime StartTime { get; set; }

            public DateTime EndTime { get; set; }

            public string? ShiftType { get; set; }

            public string? Status { get; set; }

            public Employee? Employee { get; set; }
        
    }
}
