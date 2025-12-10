using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs.Auth;

public class RefreshTokenRequestDto
{
    [Required(ErrorMessage = "El refresh token es requerido")]
    public string RefreshToken { get; set; } = null!;
}
