namespace dippro_website_backEnd.DTOs.Auth;

public class RefreshTokenResponseDto
{
    public string AccessToken { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
}
