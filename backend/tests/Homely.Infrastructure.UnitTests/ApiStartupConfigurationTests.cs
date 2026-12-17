using Homely.Api.Configurations;
using Homely.Api.Development;
using Homely.Infrastructure.Email;
using Homely.Infrastructure.Storage.Local;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace Homely.Infrastructure.UnitTests;

public sealed class ApiStartupConfigurationTests
{
    [Theory]
    [InlineData("Local", true)]
    [InlineData("local", true)]
    [InlineData("S3", false)]
    [InlineData(null, false)]
    public async Task PhotoEndpointIsMappedOnlyForLocalStorage(string? provider, bool expected)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["PhotoStorage:Provider"] = provider;
        builder.Services.AddSingleton(new LocalPhotoStore(Path.GetTempPath(), new Uri("https://localhost")));
        await using var app = builder.Build();
        app.MapLocalPropertyPhotos();

        var endpoints = ((IEndpointRouteBuilder)app).DataSources.SelectMany(source => source.Endpoints);
        Assert.Equal(expected, endpoints.OfType<RouteEndpoint>().Any(endpoint =>
            endpoint.RoutePattern.RawText == "/property-photos/{id:guid}"));
    }

    [Theory]
    [InlineData("Development", false)]
    [InlineData("Production", true)]
    [InlineData("Production", false)]
    public async Task PreviewIsSkippedOutsideEnabledDevelopment(string environment, bool enabled)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = environment });
        builder.Configuration["Email:SmokeTest"] = enabled.ToString();
        await using var app = builder.Build();
        Assert.False(await app.RunPropertyAlertEmailPreviewAsync());
    }

    [Fact]
    public async Task EnabledDevelopmentPreviewInvokesPreviewValidation()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
        builder.Configuration["Email:SmokeTest"] = "true";
        builder.Services.AddSingleton(Options.Create(new SmtpOptions { Host = "example.com" }));
        await using var app = builder.Build();
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => app.RunPropertyAlertEmailPreviewAsync());
        Assert.Contains("local SMTP server", error.Message);
    }
}
