namespace BpoTestTask.Services.Models.Responses.Auth;

public class JwtResult
{
    public string AccessToken { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }
}