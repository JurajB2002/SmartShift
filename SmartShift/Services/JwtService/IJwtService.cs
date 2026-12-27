using SmartShift.Models.Users;

namespace SmartShift.Services.JwtService
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
