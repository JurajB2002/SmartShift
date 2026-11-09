

using System.ComponentModel.DataAnnotations;

namespace SmartShift.CustomValidators
{
    public class CostumAvailabilityDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateOnly date)
            {
                if (date <= DateOnly.FromDateTime(DateTime.Now))
                {
                    return new ValidationResult("The date must be in the future.");
                }
            }
            return ValidationResult.Success;
        }
    }
}
