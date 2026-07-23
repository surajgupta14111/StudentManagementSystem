using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementSystem.DTOs.Common;
using StudentManagementSystem.DTOs.Student;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IStudentService
    {
        Task<ApiResponse<IEnumerable<StudentResponseDto>>> GetAllStudentsAsync();
        Task<ApiResponse<StudentResponseDto>> GetStudentByIdAsync(int id);
        Task<ApiResponse<StudentResponseDto>> CreateStudentAsync(CreateStudentDto dto);
        Task<ApiResponse<StudentResponseDto>> UpdateStudentAsync(int id, UpdateStudentDto dto);
        Task<ApiResponse<bool>> DeleteStudentAsync(int id);
    }
}
