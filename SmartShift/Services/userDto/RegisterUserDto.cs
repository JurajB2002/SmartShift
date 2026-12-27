using SmartShift.CustomValidators;
using System.ComponentModel.DataAnnotations;

namespace SmartShift.Services.userDto
{
    public class RegisterUserDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [CustomPasswordValidation]
        public string Password { get; set; } = null!;
        [Required]
        public string RepeatPassword { get; set; } = null!;
       

    }
}
