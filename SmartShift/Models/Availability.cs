namespace SmartShift.Models
{
    public class Availability
    {
            public int Id { get; set; }

            public int EmployeeId { get; set; }

            public DateOnly Date { get; set; }

            public bool IsAvailable { get; set; }

            public Employee? Employee { get; set; }
        
    }
}
