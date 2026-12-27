using SmartShift.Models.Users;

namespace SmartShift.Services.userDto
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public UserRole Role { get; set; }

        public int ? EmployeeId { get; set; }   

    }
}
