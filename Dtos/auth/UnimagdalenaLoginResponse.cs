using System.Text.Json.Serialization;

namespace dippro_website_backEnd.DTOs.Auth;

public class UnimagdalenaLoginResponse
{
    [JsonPropertyName("autenticado")]
    public bool Autenticado { get; set; }
}
