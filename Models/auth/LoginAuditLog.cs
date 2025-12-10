namespace dippro_website_backEnd.Models.Auth;

public class LoginAuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string Username { get; set; } = null!;
    public string IpAddress { get; set; } = null!;
    public string? UserAgent { get; set; }
    public bool LoginAttempt { get; set; } = true;
    public bool Success { get; set; }
    public string? FailureReason { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? RequestHeaders { get; set; }
    
    public virtual User? User { get; set; }
}
