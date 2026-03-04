using BarberShop.API.DTOs;

namespace BarberShop.API.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
    string GenerateJwtToken(UserDto user);
    string GenerateRefreshToken();
}











