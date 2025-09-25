using MotoRental.Domain.DTOs;

namespace MotoRental.Domain.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> AuthenticateAsync(LoginDto loginDto);
    Task<bool> ValidateTokenAsync(string token);
}
