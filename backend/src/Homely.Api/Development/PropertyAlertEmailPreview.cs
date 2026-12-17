using System.Net;
using Homely.Application.Abstractions.Email;
using Homely.Domain.Enums;
using Homely.Infrastructure.Email;
using Microsoft.Extensions.Options;

namespace Homely.Api.Development;

internal static class PropertyAlertEmailPreview
{
    public static async Task SendAsync(
        IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var smtp = services.GetRequiredService<IOptions<SmtpOptions>>().Value;
        if (!smtp.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) &&
            (!IPAddress.TryParse(smtp.Host, out var address) || !IPAddress.IsLoopback(address)))
        {
            throw new InvalidOperationException("The email preview requires a local SMTP server.");
        }

        if (!Uri.TryCreate(configuration["Email:FrontendBaseUrl"], UriKind.Absolute, out var frontend) ||
            frontend.Scheme is not ("http" or "https"))
        {
            throw new InvalidOperationException("Email:FrontendBaseUrl must be an absolute HTTP or HTTPS URL.");
        }

        const string stoneHouseId = "stone-house@homely.example";
        const string apartmentId = "apartment-light@homely.example";

        var favorite = new PropertyAlertListing(
            "Olive Courtyard House", "Pasadena", 1850m, 2, AllowsPets: true, IncludesParking: true,
            new Uri(frontend, "/search/1"), new Uri($"cid:{stoneHouseId}"), "Stone house with a courtyard");
        var newListing = new PropertyAlertListing(
            "Arroyo Bungalow", "Pasadena", 1750m, 2, AllowsPets: true, IncludesParking: false,
            new Uri(frontend, "/search/2"), new Uri($"cid:{apartmentId}"), "Bright apartment interior");

        var alert = new PropertyAlertEmail(
            "tenant@example.com",
            new DateOnly(2026, 12, 11),
            [new FavoritePriceDrop(favorite, 2000m)],
            [newListing],
            [
                new PropertyAlertSearch("Pasadena", 1800m, 2, true, false, AlertFrequency.Daily),
                new PropertyAlertSearch("Pasadena", 2000m, 2, true, true, AlertFrequency.Instant)
            ],
            new Uri(frontend, "/tenants/alerts"));

        var renderer = services.GetRequiredService<IPropertyAlertEmailRenderer>();
        var message = renderer.Render(alert) with
        {
            InlineImages =
            [
                await ReadImageAsync(stoneHouseId, "stone-house.jpg", cancellationToken),
                await ReadImageAsync(apartmentId, "apartment-light.jpg", cancellationToken)
            ]
        };

        var sender = services.GetRequiredService<IEmailSender>();
        await sender.SendAsync(message, cancellationToken);
        Console.WriteLine("Property alert preview accepted by the local SMTP server.");
    }

    private static async Task<EmailInlineImage> ReadImageAsync(
        string contentId,
        string fileName,
        CancellationToken cancellationToken)
    {
        var resource = $"Homely.Api.Development.EmailPreview.{fileName}";
        await using var stream = typeof(PropertyAlertEmailPreview).Assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"Email preview asset '{resource}' was not found.");
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer, cancellationToken);

        return new EmailInlineImage(contentId, fileName, buffer.ToArray());
    }
}
