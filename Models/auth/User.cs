namespace dippro_website_backEnd.Models.Auth;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public int FailedLoginAttempts { get; set; } = 0;
    public DateTime? LockedUntil { get; set; }
    public string? RefreshTokenHash { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<LoginAuditLog> LoginAuditLogs { get; set; } = new List<LoginAuditLog>();
    
    public bool IsLocked()
    {
        return LockedUntil.HasValue && LockedUntil.Value > DateTime.UtcNow;
    }
    
    public void ResetFailedAttempts()
    {
        FailedLoginAttempts = 0;
        LockedUntil = null;
    }
    
    public void IncrementFailedAttempts()
    {
        FailedLoginAttempts++;
        if (FailedLoginAttempts >= 15)
        {
            // Bloqueo permanente si se pasa de 15 intentos fallidos: Se debe desbloquear manualmente
            LockedUntil = DateTime.UtcNow.AddYears(100);
        }
        else if (FailedLoginAttempts >= 10)
        {
            // Bloqueo: 2 horas
            LockedUntil = DateTime.UtcNow.AddHours(2);
        }
        else if (FailedLoginAttempts >= 5)
        {
            // Bloqueo: 30 minutos
            LockedUntil = DateTime.UtcNow.AddMinutes(30);
        }
    }
}
