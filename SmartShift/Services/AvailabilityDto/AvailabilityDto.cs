using SmartShift.CustomValidators;
using System.ComponentModel.DataAnnotations;

namespace SmartShift.Services.AvailabilityDto
{
    public class AvailabilitysDto
    {
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        [CostumAvailabilityDate]
        public DateOnly Date { get; set; }

        public bool IsAvailable { get; set; } = false;

    }
}
