using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs.Auth;

public class LoginRequestDto
{
    [Required(ErrorMessage = "El nombre de usuario es requerido")]
    [EmailAddress(ErrorMessage = "El nombre de usuario debe ser un correo electrónico válido")]
    [MaxLength(200, ErrorMessage = "El nombre de usuario no puede exceder 200 caracteres")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "La contraseña es requerida")]
    [MinLength(1, ErrorMessage = "La contraseña no puede estar vacía")]
    public string Password { get; set; } = null!;
}
