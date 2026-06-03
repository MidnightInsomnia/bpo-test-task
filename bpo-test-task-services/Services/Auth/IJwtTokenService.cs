using BpoTestTask.Services.Models.Responses.Auth;
using BpoTestTask.Database.Models;

namespace BpoTestTask.Services.Auth;

public interface IJwtTokenService
{
    JwtResult CreateAccessToken(User user);

    string CreateRefreshToken();
}
