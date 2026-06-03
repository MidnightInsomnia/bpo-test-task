using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using BpoTestTask.Exceptions;
using BpoTestTask.Database;
using BpoTestTask.Database.Models;
using BpoTestTask.Models.Enums;
using BpoTestTask.Utils;

namespace BpoTestTask.Api.Extensions;

public static class WebApplicationExtensions
{
    public static void UseGlobalExceptionHandler(this WebApplication app)
    {
        app.UseExceptionHandler(appError =>
        {
            appError.Run(async context =>
            {
                var feature = context.Features.Get<IExceptionHandlerFeature>();
                var exception = feature?.Error;

                var logger = context.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("GlobalExceptionHandler");

                var statusCode = GetExceptionStatusCode(exception);

                if (exception is AppException)
                {
                    logger.LogWarning(
                        exception,
                        "Handled application exception. Path: {Path}, StatusCode: {StatusCode}",
                        context.Request.Path,
                        statusCode);
                }
                else
                {
                    logger.LogError(
                        exception,
                        "Unhandled exception. Path: {Path}, StatusCode: {StatusCode}",
                        context.Request.Path,
                        statusCode);
                }

                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json";

                var message = exception is AppException
                    ? exception.Message
                    : "Внутренняя ошибка сервера.";

                await context.Response.WriteAsJsonAsync(new
                {
                    error = message
                });
            });
        });
    }

    public static void ApplyDatabaseMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseMigration");

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        const int maxAttempts = 10;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                logger.LogInformation(
                    "Applying database migrations. Attempt {Attempt}/{MaxAttempts}.",
                    attempt,
                    maxAttempts);

                db.Database.Migrate();

                logger.LogInformation("Database migrations applied.");
                return;
            }
            catch (Exception exception) when (attempt < maxAttempts)
            {
                logger.LogWarning(
                    exception,
                    "Database is not ready for migrations. Retrying.");

                Thread.Sleep(TimeSpan.FromSeconds(3));
            }
        }

        db.Database.Migrate();
    }

    public static async Task AddTestManagerAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var managerExists = await db.Users.AnyAsync(x => x.Role == UserRole.Manager);

        if (managerExists)
        {
            return;
        }

        db.Users.Add(new User
        {
            Login = "ja_zoomer",
            PasswordHash = HashUtils.CreateHashFromString("1q2w3e4r5t"),
            Role = UserRole.Manager,
            IsActive = true
        });

        await db.SaveChangesAsync();
    }

    public static void UseDevelopmentSwagger(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        app.MapGet("/", (HttpContext _) => Results.Redirect("/swagger"))
            .ExcludeFromDescription();
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    public static void MapHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health");
    }

    public static void UseAuth(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
    }

    private static int GetExceptionStatusCode(Exception? exception)
    {
        return exception switch
        {
            AppException appException => appException.StatusCode,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}
