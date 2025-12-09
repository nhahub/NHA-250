using Place_App.Core.Constants;
using Place_App.Core.Domain;
using Place_App.Core.DTOs;
using Place_App.Core.Interfaces;

namespace Place_App.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<(bool Success, int? UserId, string? Role)> AuthenticateAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);
        
        if (user == null)
        {
            return (false, null, null);
        }

        // Verify password
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return (false, null, null);
        }

        return (true, user.UserId, user.Role);
    }

    public async Task<(bool Success, string? ErrorMessage)> RegisterAsync(RegisterUserDto dto)
    {
        // Check if email already exists
        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            return (false, "Email is already registered");
        }

        // Determine role based on user type
        var role = dto.UserType == UserTypes.Business ? UserRoles.Owner : UserRoles.Customer;

        // Create new user
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            PhoneNumber = dto.PhoneNumber,
            Role = role,
            UserType = dto.UserType,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        
        return (true, null);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        return user != null;
    }
}

