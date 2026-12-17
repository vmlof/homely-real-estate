using System.Threading.RateLimiting;
using Homely.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Homely.Api.Configurations;

public static class SecurityConfiguration
{
    public static IServiceCollection AddSecurityPolicies(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var frontendOrigin = configuration["Frontend:Origin"]
                             ?? throw new InvalidOperationException("Frontend:Origin is not configured.");

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build())
            .AddPolicy("ManagerOnly", p =>
                p.RequireRole(nameof(Role.Manager)))
            .AddPolicy("TenantOnly", p =>
                p.RequireRole(nameof(Role.Tenant)));

        services.AddCors(options =>
        {
            options.AddPolicy("NextJsPolicy", policy =>
            {
                policy.WithOrigins(frontendOrigin)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy("auth", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
        });

        return services;
    }
}