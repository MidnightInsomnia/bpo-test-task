using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using BpoTestTask.Services.Auth;
using BpoTestTask.Database;
using BpoTestTask.Models.EnvConfigs;
using System.Reflection;

namespace BpoTestTask.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(PostgresEnvConfig.ConnectionString);
        });

        return services;
    }

    public static IServiceCollection AddProjectServices(this IServiceCollection services)
    {
        var assemblies = new[]
        {
            typeof(AppDbContext).Assembly,
            typeof(AuthService).Assembly
        };

        var implementationTypes = assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .Where(type => !type.IsGenericTypeDefinition)
            .Where(type => !typeof(IHostedService).IsAssignableFrom(type))
            .Where(type =>
                type.Name.EndsWith("Service") ||
                type.Name.EndsWith("Repository"))
            .Where(type => type.Namespace?.Contains(".Base") != true)
            .ToList();

        foreach (var implementationType in implementationTypes)
        {
            var serviceType = implementationType
                .GetInterfaces()
                .FirstOrDefault(interfaceType =>
                    interfaceType.Name == $"I{implementationType.Name}");

            if (serviceType is null)
            {
                services.AddScoped(implementationType);
                continue;
            }

            services.AddScoped(serviceType, implementationType);
        }

        return services;
    }

    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services
            .AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter());
            });
        services.AddHealthChecks();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlFilePath = Path.Combine(AppContext.BaseDirectory, xmlFileName);

            options.IncludeXmlComments(xmlFilePath);
        });
        services.AddHostedService<UserSessionCleanupService>();

        return services;
    }
}
