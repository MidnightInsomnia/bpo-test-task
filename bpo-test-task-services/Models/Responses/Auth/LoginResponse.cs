using System;
using System.Collections.Generic;
using System.Text;

namespace BpoTestTask.Services.Models.Responses.Auth;

public class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public string Role { get; set; } = string.Empty;

    public Guid? CustomerId { get; set; }
}
