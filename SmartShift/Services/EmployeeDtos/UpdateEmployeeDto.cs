namespace SmartShift.Services.EmployeeDtos
{
    public class UpdateEmployeeDto
    {
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int PositionId { get; set; }
    }

}
