using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using StudentManagementSystem.DTOs.Common;
using StudentManagementSystem.DTOs.Student;
using StudentManagementSystem.Entities;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository studentRepository, ILogger<StudentService> logger)
        {
            _studentRepository = studentRepository;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<StudentResponseDto>>> GetAllStudentsAsync()
        {
            _logger.LogInformation("Fetching all students from repository");
            var students = await _studentRepository.GetAllAsync();

            var dtos = students.Select(MapToResponseDto);
            return ApiResponse<IEnumerable<StudentResponseDto>>.SuccessResponse(dtos, "Students retrieved successfully");
        }

        public async Task<ApiResponse<StudentResponseDto>> GetStudentByIdAsync(int id)
        {
            _logger.LogInformation("Fetching student with ID: {StudentId}", id);
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                _logger.LogWarning("Student with ID: {StudentId} was not found", id);
                return ApiResponse<StudentResponseDto>.FailureResponse($"Student with ID {id} not found");
            }

            return ApiResponse<StudentResponseDto>.SuccessResponse(MapToResponseDto(student), "Student retrieved successfully");
        }

        public async Task<ApiResponse<StudentResponseDto>> CreateStudentAsync(CreateStudentDto dto)
        {
            _logger.LogInformation("Attempting to create student with Email: {Email}", dto.Email);

            var existingStudent = await _studentRepository.GetByEmailAsync(dto.Email);
            if (existingStudent != null)
            {
                _logger.LogWarning("Student creation failed. Email already exists: {Email}", dto.Email);
                return ApiResponse<StudentResponseDto>.FailureResponse("A student with this email address already exists.");
            }

            var student = new Student
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim().ToLower(),
                Age = dto.Age,
                Course = dto.Course.Trim(),
                CreatedDate = DateTime.UtcNow
            };

            var createdStudent = await _studentRepository.AddAsync(student);
            _logger.LogInformation("Successfully created student with ID: {StudentId}", createdStudent.Id);

            return ApiResponse<StudentResponseDto>.SuccessResponse(MapToResponseDto(createdStudent), "Student created successfully");
        }

        public async Task<ApiResponse<StudentResponseDto>> UpdateStudentAsync(int id, UpdateStudentDto dto)
        {
            _logger.LogInformation("Updating student with ID: {StudentId}", id);

            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Update failed. Student with ID {StudentId} not found", id);
                return ApiResponse<StudentResponseDto>.FailureResponse($"Student with ID {id} not found");
            }

            // Check if updated email belongs to another student
            var existingByEmail = await _studentRepository.GetByEmailAsync(dto.Email);
            if (existingByEmail != null && existingByEmail.Id != id)
            {
                _logger.LogWarning("Update failed. Email {Email} is already taken by another student", dto.Email);
                return ApiResponse<StudentResponseDto>.FailureResponse("Email address is already in use by another student.");
            }

            student.Name = dto.Name.Trim();
            student.Email = dto.Email.Trim().ToLower();
            student.Age = dto.Age;
            student.Course = dto.Course.Trim();

            var updatedStudent = await _studentRepository.UpdateAsync(student);
            _logger.LogInformation("Successfully updated student with ID: {StudentId}", id);

            return ApiResponse<StudentResponseDto>.SuccessResponse(MapToResponseDto(updatedStudent), "Student updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteStudentAsync(int id)
        {
            _logger.LogInformation("Deleting student with ID: {StudentId}", id);

            var deleted = await _studentRepository.DeleteAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("Delete failed. Student with ID {StudentId} not found", id);
                return ApiResponse<bool>.FailureResponse($"Student with ID {id} not found");
            }

            _logger.LogInformation("Successfully deleted student with ID: {StudentId}", id);
            return ApiResponse<bool>.SuccessResponse(true, "Student deleted successfully");
        }

        private static StudentResponseDto MapToResponseDto(Student student)
        {
            return new StudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age,
                Course = student.Course,
                CreatedDate = student.CreatedDate
            };
        }
    }
}
