using SmartShift.CustomValidators;
using System.ComponentModel.DataAnnotations;

namespace SmartShift.Services.ShiftDto
{
    public class ShiftDtos
    {
        [Required]
        [Range(1, int.MaxValue)]
        public List<int> EmployeeIds { get; set; } = new List<int>();

        [Required]
        [CostumAvailabilityDate]
        public DateTime StartTime { get; set; }

        [Required]
        [CustomEndTime(nameof(StartTime))]
        public DateTime EndTime { get; set; }

        [Required]
        [StringLength(30)]
        public string? ShiftType { get; set; }

        [Required]
        [StringLength(20)]
        public string? Status { get; set; }


    }
}
