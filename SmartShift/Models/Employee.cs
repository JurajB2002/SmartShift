using SmartShift.Models.Users;
using SmartShift.Models.Users;

namespace SmartShift.Models

{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; }= string.Empty;
        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public int PositionId { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }




        public Position? Position { get; set; }

        public ICollection<Shift> Shifts { get; set; }
            = new List<Shift>();

        public ICollection<Availability> Availabilities { get; set; }
            = new List<Availability>();
        public User? User { get; set; }
    }
}
