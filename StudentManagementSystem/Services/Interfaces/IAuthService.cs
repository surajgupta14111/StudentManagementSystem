using System.Threading.Tasks;
using StudentManagementSystem.DTOs.Auth;
using StudentManagementSystem.DTOs.Common;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
    }
}
