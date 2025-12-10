using System.Text.Json.Serialization;

namespace dippro_website_backEnd.DTOs.Auth;

public class UnimagdalenaLoginRequest
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = null!;

    [JsonPropertyName("password")]
    public string Password { get; set; } = null!;
}
