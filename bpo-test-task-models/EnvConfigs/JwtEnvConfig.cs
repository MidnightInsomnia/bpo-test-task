namespace BpoTestTask.Models.EnvConfigs;

public static class JwtEnvConfig
{
    public static string Issuer => GetEnv("JWT_ISSUER", "BpoTestTask");

    public static string Audience => GetEnv("JWT_AUDIENCE", "BpoTestTask.Client");

    public static string Secret => GetEnv(
        "JWT_SECRET",
        "bpo_test_task_local_development_secret_key_please_change_in_production_123456");

    public static int AccessTokenLifetimeMinutes =>
        int.TryParse(GetEnv("JWT_ACCESS_TOKEN_LIFETIME_MINUTES", "15"), out var value)
            ? value
            : 15;

    public static int RefreshTokenLifetimeDays =>
        int.TryParse(GetEnv("JWT_REFRESH_TOKEN_LIFETIME_DAYS", "7"), out var value)
            ? value
            : 7;

    private static string GetEnv(string name, string defaultValue)
    {
        return Environment.GetEnvironmentVariable(name) ?? defaultValue;
    }
}
