
using Microsoft.EntityFrameworkCore;
using SmartShift.Models;
using SmartShift.Models.Users;


namespace SmartShift.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ShiftEntry> ShiftEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<ShiftEntry>()
                .HasOne(se => se.Shift)
                .WithMany(s => s.ShiftEntries)
                .HasForeignKey(se => se.ShiftId);

            modelBuilder.Entity<ShiftEntry>()
                .HasOne(se => se.Employee)
                .WithMany(e => e.ShiftEntries)
                .HasForeignKey(se => se.EmployeeId);

            modelBuilder.Entity<ShiftEntry>()
                .HasIndex(se => new { se.ShiftId, se.EmployeeId })
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.Employee)
                .WithOne(e => e.User)
                .HasForeignKey<User>(u => u.EmployeeId)
                .IsRequired(false);

            modelBuilder.HasDefaultSchema("public");
        }


    }

}
