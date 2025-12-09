using Place_App.Core.DTOs;

namespace Place_App.Core.Interfaces;

public interface IAuthService
{
    Task<(bool Success, int? UserId, string? Role)> AuthenticateAsync(LoginDto dto);
    Task<(bool Success, string? ErrorMessage)> RegisterAsync(RegisterUserDto dto);
    Task<bool> EmailExistsAsync(string email);
}

