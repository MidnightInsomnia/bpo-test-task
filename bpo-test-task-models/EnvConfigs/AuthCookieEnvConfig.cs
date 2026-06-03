namespace BpoTestTask.Models.EnvConfigs;

public static class AuthCookieEnvConfig
{
    public static string JwtTokenCookieName => GetEnv(
        "ACCESS_TOKEN_COOKIE_NAME",
        "jt");

    public static string RefreshTokenCookieName => GetEnv(
        "REFRESH_TOKEN_COOKIE_NAME",
        "rt");

    private static string GetEnv(string name, string defaultValue)
    {
        return Environment.GetEnvironmentVariable(name) ?? defaultValue;
    }
}
