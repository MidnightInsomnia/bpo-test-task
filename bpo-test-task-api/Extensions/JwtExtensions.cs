using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using BpoTestTask.Models.Authentication;
using BpoTestTask.Models.EnvConfigs;

namespace BpoTestTask.Api.Extensions;

public static class JwtExtensions
{
    public static IServiceCollection AddJwtAuth(this IServiceCollection services)
    {
        var jwtOptions = new JwtOptions
        {
            Issuer = JwtEnvConfig.Issuer,
            Audience = JwtEnvConfig.Audience,
            Secret = JwtEnvConfig.Secret,
            AccessTokenLifetimeMinutes = JwtEnvConfig.AccessTokenLifetimeMinutes,
            RefreshTokenLifetimeDays = JwtEnvConfig.RefreshTokenLifetimeDays
        };

        services.AddSingleton(Microsoft.Extensions.Options.Options.Create(jwtOptions));

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (string.IsNullOrWhiteSpace(context.Token)
                            && context.Request.Cookies.TryGetValue(
                                AuthCookieEnvConfig.JwtTokenCookieName,
                                out var tokenFromCookie))
                        {
                            context.Token = tokenFromCookie;
                        }

                        return Task.CompletedTask;
                    }
                };

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,

                    ValidateLifetime = true,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptions.Secret)),

                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();

        return services;
    }
}
