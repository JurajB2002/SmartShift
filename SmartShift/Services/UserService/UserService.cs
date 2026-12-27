using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartShift.Data;
using SmartShift.Models.Users;
using SmartShift.Services.IUserServiceInterface;


namespace SmartShift.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;

        private readonly IPasswordHasher<User> _passwordHasher;



        public UserService(AppDbContext db, IPasswordHasher<User> passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;


        }

        public async Task<User?> GetUserByEmail(string email)
        {

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            return user;

        }

        public async Task<User> Login(string email, string password)
        {
            var user = await GetUserByEmail(email);
            if (user == null)
                throw new UnauthorizedAccessException("Email or password incorrect");

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Invalid email or password");
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, password);
                await _db.SaveChangesAsync();
            }
            return user;


        }





        public async Task<User> Register(string email, string password, string repeatPassword)
        {
            var existingEmail = await GetUserByEmail(email);
            if (existingEmail == null)
            {
                if (password == repeatPassword)
                {
                    var user = new User
                    {
                        Email = email,
                        Role = UserRole.Employee
                    };
                    user.PasswordHash = _passwordHasher.HashPassword(user, password);
                    _db.Users.Add(user);
                    await _db.SaveChangesAsync();
                    return user;
                }
                else
                {
                    throw new ArgumentException("Passwords do not match");
                }


            }
            else
            {
                throw new InvalidOperationException("Email already exists");
            }
        }

        public async Task<bool> SetUserWithEmployeeId(int userId, int employeeId)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return false;


            var employee = await _db.Employees
                .FirstOrDefaultAsync(e => e.Id == employeeId);

            if (employee == null)
                return false;


            if (user.EmployeeId != null)
                return false;


            var isAlreadyLinked = await _db.Users
                .AnyAsync(u => u.EmployeeId == employeeId);

            if (isAlreadyLinked)
                return false;


            user.EmployeeId = employeeId;

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<User?> CurrentUser(int userId)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            return user;


        }
    }
}
