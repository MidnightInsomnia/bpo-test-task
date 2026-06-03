using Serilog;

namespace BpoTestTask.Api.Extensions;

public static class SerilogExtensions
{
    public static ConfigureHostBuilder ConfigureSerilog(this ConfigureHostBuilder host)
    {
        host.UseSerilog((context, configuration) =>
        {
            configuration
                .Enrich.FromLogContext()
                .ReadFrom.Configuration(context.Configuration)
                .WriteTo.Console();
        });

        return host;
    }
}
