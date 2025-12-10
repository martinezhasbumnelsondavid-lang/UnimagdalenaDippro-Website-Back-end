using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using dippro_website_backEnd.DTOs.Auth;
using dippro_website_backEnd.Services.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;
    private static readonly Dictionary<string, List<DateTime>> _loginAttempts = new();
    private static readonly Dictionary<string, List<DateTime>> _refreshAttempts = new();
    private readonly IConfiguration _configuration;

    public AuthController(
        IAuthService authService,
        ILogger<AuthController> logger,
        IConfiguration configuration)
    {
        _authService = authService;
        _logger = logger;
        _configuration = configuration;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var ipAddress = GetIpAddress();
        
        // Rate limiting para login
        if (!CheckRateLimit(_loginAttempts, ipAddress, "login"))
        {
            _logger.LogWarning("Rate limit excedido para login desde IP {IpAddress}", ipAddress);
            return StatusCode((int)HttpStatusCode.TooManyRequests, new { message = "Demasiados intentos. Por favor intenta más tarde." });
        }

        var userAgent = Request.Headers["User-Agent"].ToString();
        var headers = Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString());

        var result = await _authService.LoginAsync(request, ipAddress, userAgent, headers);

        if (result == null)
        {
            return Unauthorized(new { message = "Credenciales inválidas o usuario no autorizado." });
        }

        RecordLoginAttempt(ipAddress);
        return Ok(result);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var ipAddress = GetIpAddress();

        // Rate limiting para refresh
        if (!CheckRateLimit(_refreshAttempts, ipAddress, "refresh"))
        {
            _logger.LogWarning("Rate limit excedido para refresh desde IP {IpAddress}", ipAddress);
            return StatusCode((int)HttpStatusCode.TooManyRequests, new { message = "Demasiados intentos. Por favor intenta más tarde." });
        }

        var result = await _authService.RefreshTokenAsync(request.RefreshToken, ipAddress);

        if (result == null)
        {
            return Unauthorized(new { message = "Refresh token inválido o expirado." });
        }

        RecordRefreshAttempt(ipAddress);
        return Ok(result);
    }
    
    [HttpGet("me")]
    [Authorize]
    public IActionResult GetCurrentUserInfo()
    {
        var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        var username = User.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value;
        var email = User.FindFirst(JwtRegisteredClaimNames.Email)?.Value;
        
        var rolesFromClaimTypes = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var rolesFromJwt = User.FindAll("role").Select(c => c.Value).ToList();
        var allRoles = rolesFromClaimTypes.Union(rolesFromJwt).Distinct().ToList();
        
        var allClaims = User.Claims.Select(c => new { Type = c.Type, Value = c.Value }).ToList();

        return Ok(new
        {
            userId,
            username,
            email,
            roles = allRoles,
            rolesCount = allRoles.Count,
            rolesFromClaimTypes,
            rolesFromJwt,
            isAuthenticated = User.Identity?.IsAuthenticated ?? false,
            authenticationType = User.Identity?.AuthenticationType,
            allClaims
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _authService.LogoutAsync(request.RefreshToken);

        if (!result)
        {
            return BadRequest(new { message = "Error al cerrar sesión." });
        }

        return Ok(new { message = "Sesión cerrada exitosamente." });
    }

    private string GetIpAddress()
    {
        var ipAddress = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = Request.Headers["X-Real-IP"].FirstOrDefault();
        }
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }
        else
        {
            ipAddress = ipAddress.Split(',')[0].Trim();
        }
        return ipAddress;
    }

    private bool CheckRateLimit(Dictionary<string, List<DateTime>> attempts, string key, string type)
    {
        var rateLimitConfig = _configuration.GetSection("RateLimiting");
        int maxAttempts;
        TimeSpan window;

        if (type == "login")
        {
            maxAttempts = rateLimitConfig.GetValue<int>("LoginMaxAttempts", 5);
            var windowMinutes = rateLimitConfig.GetValue<int>("LoginWindowMinutes", 15);
            window = TimeSpan.FromMinutes(windowMinutes);
        }
        else
        {
            maxAttempts = rateLimitConfig.GetValue<int>("RefreshMaxAttempts", 10);
            var windowHours = rateLimitConfig.GetValue<int>("RefreshWindowHours", 1);
            window = TimeSpan.FromHours(windowHours);
        }

        var now = DateTime.UtcNow;
        
        if (!attempts.ContainsKey(key))
        {
            attempts[key] = new List<DateTime>();
        }
        
        attempts[key] = attempts[key].Where(t => t > now - window).ToList();
        
        if (attempts[key].Count >= maxAttempts)
        {
            return false;
        }

        return true;
    }

    private void RecordLoginAttempt(string ipAddress)
    {
        if (!_loginAttempts.ContainsKey(ipAddress))
        {
            _loginAttempts[ipAddress] = new List<DateTime>();
        }
        _loginAttempts[ipAddress].Add(DateTime.UtcNow);
    }

    private void RecordRefreshAttempt(string ipAddress)
    {
        if (!_refreshAttempts.ContainsKey(ipAddress))
        {
            _refreshAttempts[ipAddress] = new List<DateTime>();
        }
        _refreshAttempts[ipAddress].Add(DateTime.UtcNow);
    }
}
