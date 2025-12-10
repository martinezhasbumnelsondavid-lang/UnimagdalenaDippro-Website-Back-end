using System.Diagnostics;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace dippro_website_backEnd.Middleware;

public class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditLoggingMiddleware> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public AuditLoggingMiddleware(
        RequestDelegate next,
        ILogger<AuditLoggingMiddleware> logger,
        IServiceScopeFactory serviceScopeFactory)
    {
        _next = next;
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? "";
        
        if (path.Contains("/api/auth/login") || path.Contains("/api/auth/refresh") || path.Contains("/api/auth/logout"))
        {
            var stopwatch = Stopwatch.StartNew();
            var originalBodyStream = context.Response.Body;

            try
            {
                using var responseBody = new MemoryStream();
                context.Response.Body = responseBody;

                await _next(context);

                stopwatch.Stop();
                
                if (context.Response.StatusCode >= 400 || 
                    (path.Contains("/api/auth/login") && context.Response.StatusCode == 401))
                {
                    await LogSecurityEventAsync(context, stopwatch.ElapsedMilliseconds);
                }

                responseBody.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalBodyStream);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en AuditLoggingMiddleware");
                await LogSecurityEventAsync(context, stopwatch.ElapsedMilliseconds, ex.Message);
                throw;
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }
        else
        {
            await _next(context);
        }
    }

    private async Task LogSecurityEventAsync(HttpContext context, long durationMs, string? errorMessage = null)
    {
        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<SliderDbContext>();

            var userIdClaim = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var username = userIdClaim != null 
                ? context.User?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? "unknown"
                : context.Request.Headers["Username"].FirstOrDefault() ?? "anonymous";

            var ipAddress = GetClientIpAddress(context);
            var userAgent = context.Request.Headers["User-Agent"].ToString();

            var auditLog = new LoginAuditLog
            {
                UserId = userIdClaim != null ? int.TryParse(userIdClaim, out var id) ? id : null : null,
                Username = username,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                LoginAttempt = context.Request.Path.Value?.Contains("/api/auth/login") ?? false,
                Success = context.Response.StatusCode < 400 && errorMessage == null,
                FailureReason = errorMessage ?? (context.Response.StatusCode >= 400 
                    ? $"HTTP {context.Response.StatusCode}" 
                    : null),
                Timestamp = DateTime.UtcNow,
                RequestHeaders = null 
            };

            dbContext.LoginAuditLogs.Add(auditLog);
            await dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar evento de seguridad en auditoría");
        }
    }

    private string GetClientIpAddress(HttpContext context)
    {
        var ipAddress = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        }
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }
        else
        {
            ipAddress = ipAddress.Split(',')[0].Trim();
        }
        return ipAddress;
    }
}
