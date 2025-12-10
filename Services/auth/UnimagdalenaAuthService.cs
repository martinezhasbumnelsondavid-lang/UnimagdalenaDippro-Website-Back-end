using System.Text;
using System.Text.Json;
using dippro_website_backEnd.DTOs.Auth;
using dippro_website_backEnd.Services.Interfaces.Auth;
using Microsoft.Extensions.Options;

namespace dippro_website_backEnd.Services.Auth;

public class UnimagdalenaAuthService : IUnimagdalenaAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UnimagdalenaAuthService> _logger;
    private readonly UnimagdalenaAuthSettings _settings;

    public UnimagdalenaAuthService(
        HttpClient httpClient,
        ILogger<UnimagdalenaAuthService> logger,
        IOptions<UnimagdalenaAuthSettings> settings)
    {
        _httpClient = httpClient;
        _logger = logger;
        _settings = settings.Value;
        
        _httpClient.Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
    }

    public async Task<bool> ValidateCredentialsAsync(string username, string password)
    {
        var request = new UnimagdalenaLoginRequest
        {
            Username = username,
            Password = password
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        int attempt = 0;
        Exception? lastException = null;

        while (attempt < _settings.RetryAttempts)
        {
            try
            {
                var response = await _httpClient.PostAsync(_settings.ApiUrl, content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<UnimagdalenaLoginResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return result?.Autenticado ?? false;
                }
                else
                {
                    _logger.LogWarning("API de Unimagdalena respondió con código {StatusCode} en intento {Attempt}", 
                        response.StatusCode, attempt + 1);
                    
                    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                    }
                }
            }
            catch (TaskCanceledException ex)
            {
                lastException = ex;
                _logger.LogWarning(ex, "Timeout en intento {Attempt} de validación con API Unimagdalena", attempt + 1);
            }
            catch (HttpRequestException ex)
            {
                lastException = ex;
                _logger.LogWarning(ex, "Error HTTP en intento {Attempt} de validación con API Unimagdalena", attempt + 1);
            }
            catch (Exception ex)
            {
                lastException = ex;
                _logger.LogError(ex, "Error inesperado en intento {Attempt} de validación con API Unimagdalena", attempt + 1);
            }

            attempt++;
            if (attempt < _settings.RetryAttempts)
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
            }
        }

        _logger.LogError("Falló la validación después de {Attempts} intentos. Último error: {Error}", 
            _settings.RetryAttempts, lastException?.Message);
        
        return false;
    }
}

public class UnimagdalenaAuthSettings
{
    public string ApiUrl { get; set; } = null!;
    public int TimeoutSeconds { get; set; } = 10;
    public int RetryAttempts { get; set; } = 3;
}
