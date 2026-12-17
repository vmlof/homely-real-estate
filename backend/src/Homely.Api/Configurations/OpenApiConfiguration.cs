using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace Homely.Api.Configurations;

public static class OpenApiConfiguration
{
    private const string BearerScheme = "Bearer";

    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            })
            .AddOpenApi(options =>
            {
                options.Document.AddDocumentTransformer((document, _, _) =>
                {
                    document.Info.Title = "Homely API";
                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes ??=
                        new Dictionary<string, IOpenApiSecurityScheme>();

                    document.Components.SecuritySchemes[BearerScheme] =
                        new OpenApiSecurityScheme
                        {
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            BearerFormat = "JWT"
                        };

                    return Task.CompletedTask;
                });

                options.Document.AddOperationTransformer((operation, context, _) =>
                {
                    var metadata = context.Description.ActionDescriptor.EndpointMetadata;

                    if (!metadata.OfType<IAllowAnonymous>().Any())
                    {
                        operation.Security ??= [];
                        operation.Security.Add(new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference(
                                BearerScheme, context.Document)] = []
                        });
                    }

                    return Task.CompletedTask;
                });
            });
        return services;
    }

    public static void MapApiDocumentation(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return;

        app.MapOpenApi().WithDocumentPerVersion().AllowAnonymous();

        app.MapScalarApiReference(options =>
        {
            options.WithTitle("Homely API")
                .AddPreferredSecuritySchemes(BearerScheme);

            foreach (var version in app.DescribeApiVersions())
            {
                options.AddDocument(
                    version.GroupName,
                    $"Homely API {version.GroupName}",
                    isDefault: version.GroupName == "v1");
            }
        }).AllowAnonymous();
    }
}