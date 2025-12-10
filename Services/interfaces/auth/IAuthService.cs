using dippro_website_backEnd.DTOs.Auth;

namespace dippro_website_backEnd.Services.Interfaces.Auth;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, string ipAddress, string? userAgent, Dictionary<string, string>? headers);
    Task<RefreshTokenResponseDto?> RefreshTokenAsync(string refreshToken, string ipAddress);
    Task<bool> LogoutAsync(string refreshToken);
}
