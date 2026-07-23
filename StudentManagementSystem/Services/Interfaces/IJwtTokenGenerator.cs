using StudentManagementSystem.Entities;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
