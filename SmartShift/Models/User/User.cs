using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace SmartShift.Models.Users
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public int? EmployeeId { get; set; }

        //navigation property
        public Employee? Employee { get; set; }
    }
}
