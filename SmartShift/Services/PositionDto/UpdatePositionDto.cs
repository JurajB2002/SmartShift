using System.ComponentModel.DataAnnotations;

namespace SmartShift.Services.PositionDto
{
    public class UpdatePositionDto
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string? Name { get; set; }

        public string? Description { get; set; }
    }
}
