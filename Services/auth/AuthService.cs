using System.Text.Json;
using BCrypt.Net;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs.Auth;
using dippro_website_backEnd.Models.Auth;
using dippro_website_backEnd.Services.Interfaces.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace dippro_website_backEnd.Services.Auth;

public class AuthService : IAuthService
{
    private readonly SliderDbContext _context;
    private readonly IUnimagdalenaAuthService _unimagdalenaAuth;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<AuthService> _logger;
    private readonly SecuritySettings _securitySettings;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        SliderDbContext context,
        IUnimagdalenaAuthService unimagdalenaAuth,
        IJwtTokenService jwtTokenService,
        ILogger<AuthService> logger,
        IOptions<SecuritySettings> securitySettings,
        IOptions<JwtSettings> jwtSettings)
    {
        _context = context;
        _unimagdalenaAuth = unimagdalenaAuth;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
        _securitySettings = securitySettings.Value;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, string ipAddress, string? userAgent, Dictionary<string, string>? headers)
    {
        try
        {
            var username = request.Username?.Trim().ToLowerInvariant();
            var password = request.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await LogLoginAttemptAsync(null, username ?? "unknown", ipAddress, userAgent, false, "Credenciales vacías", headers);
                return null;
            }

            // Validar que el usuario sea el administrador autorizado
            if (!username.Equals(_securitySettings.AllowedAdminEmail, StringComparison.OrdinalIgnoreCase))
            {
                await LogLoginAttemptAsync(null, username, ipAddress, userAgent, false, "Usuario no autorizado para acceder al panel administrativo", headers);
                _logger.LogWarning("Intento de login con usuario no autorizado: {Username} desde {IpAddress}", username, ipAddress);
                return null;
            }

            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(u => u.Username == username);
            
            if (user == null)
            {
                _logger.LogInformation("Usuario {Username} no existe en BD, se creará después de validar credenciales", username);
            }
            else
            {
                // Verificar si la cuenta está bloqueada
                if (user.IsLocked())
                {
                    await LogLoginAttemptAsync(user.Id, username, ipAddress, userAgent, false, "Cuenta bloqueada", headers);
                    _logger.LogWarning("Intento de login en cuenta bloqueada: {Username} desde {IpAddress}", username, ipAddress);
                    return null;
                }

                // Verificar si la cuenta está activa
                if (!user.IsActive)
                {
                    await LogLoginAttemptAsync(user.Id, username, ipAddress, userAgent, false, "Cuenta desactivada", headers);
                    return null;
                }
            }
            
            var isValid = await _unimagdalenaAuth.ValidateCredentialsAsync(username, password);

            if (!isValid)
            {
                if (user != null)
                {
                    user.IncrementFailedAttempts();
                    await _context.SaveChangesAsync();
                }

                await LogLoginAttemptAsync(user?.Id, username, ipAddress, userAgent, false, "Credenciales inválidas", headers);
                return null;
            }
            
            if (user == null)
            {
                user = new User
                {
                    Username = username,
                    Email = username,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    FailedLoginAttempts = 0
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Asignar rol SuperAdmin si no tiene roles
                var superAdminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "SuperAdmin");
                if (superAdminRole != null)
                {
                    _context.UserRoles.Add(new UserRole
                    {
                        UserId = user.Id,
                        RoleId = superAdminRole.Id
                    });
                    await _context.SaveChangesAsync();
                }
                
                user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                            .ThenInclude(r => r.RolePermissions)
                                .ThenInclude(rp => rp.Permission)
                    .FirstOrDefaultAsync(u => u.Id == user.Id);
            }
            
            user.ResetFailedAttempts();
            user.LastLoginAt = DateTime.UtcNow;
            
            var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Name)
                .Distinct()
                .ToList();

            var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Username, user.Email, roles, permissions);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();
            
            user.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword(refreshToken);
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);

            await _context.SaveChangesAsync();

            // LOG IN exitoso
            await LogLoginAttemptAsync(user.Id, username, ipAddress, userAgent, true, null, headers);

            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes);

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt,
                UserInfo = new UserInfoDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Roles = roles,
                    Permissions = permissions
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error durante el proceso de login para usuario {Username}", request.Username);
            await LogLoginAttemptAsync(null, request.Username, ipAddress, userAgent, false, $"Error: {ex.Message}", headers);
            return null;
        }
    }

    public async Task<RefreshTokenResponseDto?> RefreshTokenAsync(string refreshToken, string ipAddress)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return null;
            }
            
            var users = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Where(u => u.RefreshTokenHash != null && u.RefreshTokenExpiry.HasValue && u.RefreshTokenExpiry > DateTime.UtcNow)
                .ToListAsync();

            var user = users.FirstOrDefault(u => 
                u.RefreshTokenHash != null && 
                BCrypt.Net.BCrypt.Verify(refreshToken, u.RefreshTokenHash));

            if (user == null || !user.IsActive || user.IsLocked())
            {
                _logger.LogWarning("Intento de refresh token inválido desde {IpAddress}", ipAddress);
                return null;
            }
            
            var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.Name)
                .Distinct()
                .ToList();

            var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Username, user.Email, roles, permissions);

            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes);

            return new RefreshTokenResponseDto
            {
                AccessToken = accessToken,
                ExpiresAt = expiresAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error durante refresh token desde {IpAddress}", ipAddress);
            return null;
        }
    }

    public async Task<bool> LogoutAsync(string refreshToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return false;
            }

            var users = await _context.Users
                .Where(u => u.RefreshTokenHash != null)
                .ToListAsync();

            var user = users.FirstOrDefault(u => 
                u.RefreshTokenHash != null && 
                BCrypt.Net.BCrypt.Verify(refreshToken, u.RefreshTokenHash));

            if (user != null)
            {
                user.RefreshTokenHash = null;
                user.RefreshTokenExpiry = null;
                await _context.SaveChangesAsync();
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error durante logout");
            return false;
        }
    }

    private async Task LogLoginAttemptAsync(int? userId, string username, string ipAddress, string? userAgent, bool success, string? failureReason, Dictionary<string, string>? headers)
    {
        try
        {
            var headersJson = headers != null ? JsonSerializer.Serialize(headers) : null;

            var auditLog = new LoginAuditLog
            {
                UserId = userId,
                Username = username,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                LoginAttempt = true,
                Success = success,
                FailureReason = failureReason,
                Timestamp = DateTime.UtcNow,
                RequestHeaders = headersJson
            };

            _context.LoginAuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar intento de login en auditoría");
        }
    }

}

public class SecuritySettings
{
    public string AllowedAdminEmail { get; set; } = null!;
    public int MaxLoginAttempts { get; set; } = 5;
    public int LockoutDurationMinutes { get; set; } = 30;
    public int MaxFailedAttemptsForPermanentLock { get; set; } = 15;
}
