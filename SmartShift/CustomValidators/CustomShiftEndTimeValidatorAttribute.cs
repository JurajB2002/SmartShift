using System.ComponentModel.DataAnnotations;

namespace SmartShift.CustomValidators
{
    public class CustomEndTimeAttribute : ValidationAttribute
    {
        private readonly string _startTimeProperty;

        public CustomEndTimeAttribute(string startTimeProperty)
        {
            _startTimeProperty = startTimeProperty;
        }

        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is not DateTime endTime)
            {
                throw new InvalidOperationException(
                    "The CustomEndTimeAttribute can only be applied to DateTime properties.");
            }
                

            var property = validationContext.ObjectType
                .GetProperty(_startTimeProperty);

            if (property == null)
            {
                throw new ArgumentException(
                    $"Property {_startTimeProperty} was not found.");
            }

            var startTimeValue = property.GetValue(
                validationContext.ObjectInstance);

            if (startTimeValue is not DateTime startTime)
            {
                throw new ArgumentException(
                    $"Property {_startTimeProperty} must be of type DateTime.");
            }

            if (endTime <= startTime)
            {
                return new ValidationResult(
                    "End time must be greater than start time.",
                    new[] { validationContext.MemberName! });
            }

            return ValidationResult.Success;
        }
    }
}