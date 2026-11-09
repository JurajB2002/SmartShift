using System.ComponentModel.DataAnnotations;

namespace SmartShift.Services.EmployeeDtos
{
    public class UpdateEmployeeDto
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Phone { get; set; } = string.Empty;
        [Required]
        [Range(2, int.MaxValue)]
        public int PositionId { get; set; }

    }

}
