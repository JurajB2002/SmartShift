
using System.ComponentModel.DataAnnotations;

namespace SmartShift.CustomValidators
{
    public class CustomPasswordValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is not string password)
                return ValidationResult.Success;

            if (password.Length < 8)
            {
                return new ValidationResult(
                    "Password must contain at least 8 characters.");
            }

            if (!password.Any(char.IsUpper))
            {
                return new ValidationResult(
                    "Password must contain at least one uppercase letter.");
            }

            if (!password.Any(char.IsLower))
            {
                return new ValidationResult(
                    "Password must contain at least one lowercase letter.");
            }

            if (!password.Any(char.IsDigit))
            {
                return new ValidationResult(
                    "Password must contain at least one number.");
            }

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
            {
                return new ValidationResult(
                    "Password must contain at least one special character.");
            }

            return ValidationResult.Success;
        }
    }
}
