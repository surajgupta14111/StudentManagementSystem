using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StudentManagementSystem.Configurations;
using StudentManagementSystem.DTOs.Auth;
using StudentManagementSystem.DTOs.Common;
using StudentManagementSystem.Entities;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepository,
            IJwtTokenGenerator jwtTokenGenerator,
            IOptions<JwtSettings> jwtSettings,
            ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }

        public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            _logger.LogInformation("Attempting registration for Username: {Username}, Email: {Email}", dto.Username, dto.Email);

            var exists = await _userRepository.ExistsAsync(dto.Username, dto.Email);
            if (exists)
            {
                _logger.LogWarning("Registration failed. Username or Email already exists.");
                return ApiResponse<AuthResponseDto>.FailureResponse("Username or Email is already taken.");
            }

            var user = new User
            {
                Username = dto.Username.Trim(),
                Email = dto.Email.Trim().ToLower(),
                PasswordHash = HashPassword(dto.Password),
                Role = "User",
                CreatedDate = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            _logger.LogInformation("Successfully registered user: {Username}", user.Username);

            var token = _jwtTokenGenerator.GenerateToken(user);
            var response = new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryInMinutes)
            };

            return ApiResponse<AuthResponseDto>.SuccessResponse(response, "User registered successfully");
        }

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            _logger.LogInformation("Attempting login for Username: {Username}", dto.Username);

            var user = await _userRepository.GetByUsernameAsync(dto.Username);
            if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            {
                _logger.LogWarning("Login failed for Username: {Username}. Invalid credentials.", dto.Username);
                return ApiResponse<AuthResponseDto>.FailureResponse("Invalid username or password.");
            }

            _logger.LogInformation("Login successful for Username: {Username}", user.Username);

            var token = _jwtTokenGenerator.GenerateToken(user);
            var response = new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryInMinutes)
            };

            return ApiResponse<AuthResponseDto>.SuccessResponse(response, "Login successful");
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            var hashOfInput = HashPassword(password);
            return string.Equals(hashOfInput, storedHash);
        }
    }
}
