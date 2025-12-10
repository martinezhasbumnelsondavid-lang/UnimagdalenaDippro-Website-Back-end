namespace dippro_website_backEnd.Services.Interfaces.Auth;

public interface IUnimagdalenaAuthService
{
    Task<bool> ValidateCredentialsAsync(string username, string password);
}
