namespace BpoTestTask.Models.EnvConfigs;

public static class PostgresEnvConfig
{
    public static string Host => GetEnv("POSTGRES_HOST", "localhost");
    public static string Port => GetEnv("POSTGRES_PORT", "5433");
    public static string Database => GetEnv("POSTGRES_DATABASE", "bpo_test_task");
    public static string Username => GetEnv("POSTGRES_USERNAME", "postgres");
    public static string Password => GetEnv("POSTGRES_PASSWORD", "postgres");

    public static string ConnectionString =>
        $"Host={Host};" +
        $"Port={Port};" +
        $"Database={Database};" +
        $"Username={Username};" +
        $"Password={Password}";

    private static string GetEnv(string name, string defaultValue)
    {
        return Environment.GetEnvironmentVariable(name) ?? defaultValue;
    }
}
