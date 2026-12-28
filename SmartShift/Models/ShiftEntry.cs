 namespace SmartShift.Models
{
    public class ShiftEntry
    {
        public int Id { get; set; }
        public int ShiftId { get; set; }
        public int EmployeeId { get; set; }

        public Shift Shift { get; set; } = null!;
        public Employee Employee { get; set; } = null!;


    }
}
