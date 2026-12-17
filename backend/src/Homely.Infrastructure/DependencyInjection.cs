using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Homely.Application.Abstractions.Authentication;
using Homely.Application.Abstractions.Email;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Application.UseCases.Alerts.Delivery;
using Homely.Application.UseCases.Properties.Monitoring;
using Homely.Application.UseCases.Properties.Monitoring.DailyReport;
using Homely.Application.UseCases.Auth;
using Homely.Domain.Abstractions;
using Homely.Domain.Enums;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Authentication;
using Homely.Infrastructure.BackgroundJobs;
using Homely.Infrastructure.Storage.S3;
using Homely.Infrastructure.Storage.Local;
using Homely.Infrastructure.Persistence;
using Homely.Infrastructure.Email;
using Homely.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MimeKit;

namespace Homely.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        return services
            .AddPersistence(configuration)
            .AddAuthenticationServices(configuration)
            .AddStorageServices(configuration)
            .AddEmailAndMonitoring(configuration);
    }

    private static IServiceCollection AddPersistence(this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? throw new InvalidOperationException(
                                   "Missing 'DefaultConnection' connection string.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql
                .MapEnum<Amenity>("amenity")
                .MapEnum<HighLight>("highlight")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IManagerRepository, ManagerRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<PropertyRepository>();
        services.AddScoped<IPropertyRepository>(provider => provider.GetRequiredService<PropertyRepository>());
        services.AddScoped<IPropertyMonitoringRepository>(provider =>
            provider.GetRequiredService<PropertyRepository>());
        services.AddScoped<IRentalApplicationRepository, RentalApplicationRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<ILeaseRepository, LeaseRepository>();
        services.AddScoped<ILeaseTerminationRequestRepository, LeaseTerminationRequestRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IAlertRepository, AlertRepository>();
        services.AddScoped<IAlertDeliveryRepository, AlertDeliveryRepository>();

        return services;
    }

    private static IServiceCollection AddAuthenticationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        var (jwt, secret) = VerifyJwt(configuration);

        services.AddSingleton(jwt);
        services.AddSingleton(new RefreshSessionLifetime(jwt.RefreshTokenDays));
        services.AddHttpContextAccessor();

        services.AddScoped<ITokenProvider, TokenProvider>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ICurrentUser, CurrentUser>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (context.Request.Path.StartsWithSegments("/hubs/notifications") &&
                            context.Request.Query.TryGetValue("access_token", out var tokens) &&
                            tokens.Count == 1 &&
                            !string.IsNullOrWhiteSpace(tokens[0]))
                        {
                            context.Token = tokens[0];
                        }

                        return Task.CompletedTask;
                    }
                };
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(secret),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    NameClaimType = "sub",
                    RoleClaimType = "role"
                };
            });

        return services;
    }

    private static (JwtOptions jwt, byte[] secret) VerifyJwt(IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
                  ?? throw new InvalidOperationException("Missing jwt configuration.");

        if (string.IsNullOrWhiteSpace(jwt.Issuer) || string.IsNullOrWhiteSpace(jwt.Audience) ||
            jwt.AccessTokenMinutes <= 0 || jwt.RefreshTokenDays <= 0)
        {
            throw new InvalidOperationException("Invalid jwt configuration.");
        }

        byte[] secret;

        try
        {
            secret = Convert.FromBase64String(jwt.SecretKey);
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException("Jwt:SecretKey is not a valid Base64.", ex);
        }

        if (secret.Length < 32)
            throw new InvalidOperationException("Jwt keys must be at least 32 bytes long.");

        return (jwt, secret);
    }

    private static IServiceCollection AddStorageServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        var provider = configuration["PhotoStorage:Provider"] ?? "S3";
        if (provider.Equals("Local", StringComparison.OrdinalIgnoreCase))
        {
            var baseUrl = configuration["PhotoStorage:Local:PublicBaseUrl"];
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
                !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
                throw new InvalidOperationException(
                    "PhotoStorage:Local:PublicBaseUrl must be an absolute HTTP(S) URL without query or fragment.");

            var directory = configuration["PhotoStorage:Local:Directory"];
            if (string.IsNullOrWhiteSpace(directory))
                throw new InvalidOperationException("PhotoStorage:Local:Directory is required.");

            services.AddSingleton(new LocalPhotoStore(directory, uri));
            services.AddScoped<IPropertyPhotoStore>(sp => sp.GetRequiredService<LocalPhotoStore>());
            services.AddScoped<IPropertyPhotoUrlProvider>(sp => sp.GetRequiredService<LocalPhotoStore>());
            services.AddScoped<IPropertyAlertPhotoReader>(sp => sp.GetRequiredService<LocalPhotoStore>());
            return services;
        }

        if (!provider.Equals("S3", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("PhotoStorage:Provider must be Local or S3.");

        services.AddOptions<S3Options>()
            .Bind(configuration.GetSection(S3Options.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Bucket) &&
                                 !string.IsNullOrWhiteSpace(options.Region) &&
                                 !string.IsNullOrWhiteSpace(options.AccessKey) &&
                                 !string.IsNullOrWhiteSpace(options.SecretKey),
                "Invalid S3 configuration.")
            .ValidateOnStart();

        services.AddSingleton<IAmazonS3>(sp =>
        {
            var s3Settings = sp.GetRequiredService<IOptions<S3Options>>().Value;

            var credentials = new BasicAWSCredentials(
                s3Settings.AccessKey,
                s3Settings.SecretKey
            );

            var config = new AmazonS3Config
            {
                RegionEndpoint = RegionEndpoint.GetBySystemName(s3Settings.Region),
            };
            return new AmazonS3Client(credentials, config);
        });

        services.AddScoped<StorageService>();
        services.AddScoped<IPropertyPhotoStore>(sp => sp.GetRequiredService<StorageService>());
        services.AddScoped<IPropertyPhotoUrlProvider>(sp => sp.GetRequiredService<StorageService>());
        services.AddScoped<IPropertyAlertPhotoReader>(sp => sp.GetRequiredService<StorageService>());

        return services;
    }

    private static IServiceCollection AddEmailAndMonitoring(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<SmtpOptions>()
            .BindConfiguration(SmtpOptions.SectionName)
            .Validate(
                o => !string.IsNullOrWhiteSpace(o.Host)
                     && o.Port is >= 1 and <= 65535
                     && MailboxAddress.TryParse(o.FromAddress, out _)
                     && Enum.IsDefined(o.Security)
                     && (string.IsNullOrWhiteSpace(o.Username) ==
                         string.IsNullOrWhiteSpace(o.Password)),
                "Invalid SMTP configuration.")
            .ValidateOnStart();

        services.AddTransient<IEmailSender, SmtpEmailSender>();
        services.AddSingleton<IPropertyAlertEmailRenderer, PropertyAlertEmailRenderer>();
        services.AddSingleton<IPropertyMonitoringEmailRenderer, PropertyMonitoringEmailRenderer>();

        var frontendUrl = configuration["Email:FrontendBaseUrl"] ?? configuration["Frontend:Origin"];
        if (!Uri.TryCreate(frontendUrl, UriKind.Absolute, out var frontend) ||
            frontend.Scheme is not ("http" or "https") || !string.IsNullOrEmpty(frontend.UserInfo))
        {
            throw new InvalidOperationException(
                "The property alerts frontend URL must be an absolute HTTP or HTTPS URL.");
        }

        var scanInterval = configuration.GetValue("PropertyAlerts:ScanInterval", TimeSpan.FromMinutes(1));
        if (scanInterval <= TimeSpan.Zero)
            throw new InvalidOperationException("PropertyAlerts:ScanInterval must be positive.");

        services.AddSingleton(new PropertyAlertDeliveryOptions(frontend) { ScanInterval = scanInterval });
        services.AddHostedService<PropertyAlertWorker>();

        services.AddOptions<PropertyMonitoringSchedule>()
            .BindConfiguration("PropertyMonitoring")
            .Validate(schedule => schedule.ScanInterval > TimeSpan.Zero &&
                                  schedule.ReportFrequency > TimeSpan.Zero,
                "Property monitoring intervals must be positive.")
            .ValidateOnStart();

        services.AddSingleton(provider =>
            provider.GetRequiredService<IOptions<PropertyMonitoringSchedule>>().Value);

        var daily = configuration.GetSection("PropertyMonitoring:DailyReport").Get<DailyReportOptions>() ??
                    new DailyReportOptions();

        if (daily.ManagerUserId <= 0 || daily.SendTime < TimeSpan.Zero ||
            daily.SendTime >= TimeSpan.FromDays(1) || daily.ScanInterval <= TimeSpan.Zero)
            throw new InvalidOperationException("Invalid daily manager report configuration.");

        try
        {
            _ = TimeZoneInfo.FindSystemTimeZoneById(daily.TimeZone);
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            throw new InvalidOperationException("Invalid daily manager report time zone.", ex);
        }

        services.AddSingleton(daily);
        services.AddScoped<IDailyReportManagerRepository, DailyReportManagerRepository>();
        services.AddHostedService<DailyReportWorker>();

        return services;
    }
}