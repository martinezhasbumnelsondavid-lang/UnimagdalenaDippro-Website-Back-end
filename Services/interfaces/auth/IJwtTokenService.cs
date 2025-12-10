using System.Security.Claims;

namespace dippro_website_backEnd.Services.Interfaces.Auth;

public interface IJwtTokenService
{
    string GenerateAccessToken(int userId, string username, string email, List<string> roles, List<string> permissions);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromToken(string token);
    bool ValidateToken(string token);
}
