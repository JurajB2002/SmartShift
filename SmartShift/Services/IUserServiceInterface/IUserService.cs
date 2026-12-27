using SmartShift.Models.Users;

namespace SmartShift.Services.IUserServiceInterface
{
    public interface IUserService
    {
        Task<User> Register(string email, string password, string repeatPassword);

        Task<User> Login(string email, string password);

        Task<User?> GetUserByEmail(string email);
        Task<bool> SetUserWithEmployeeId(int userId, int employeeId);

        Task<User?> CurrentUser(int userId);

    }
}
