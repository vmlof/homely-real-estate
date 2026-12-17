using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Homely.Application.Abstractions.Email;
using Homely.Application.UseCases.Properties.Monitoring;
using Homely.Application.UseCases.Alerts.Delivery;

namespace Homely.Infrastructure.Email;

public sealed class PropertyMonitoringEmailRenderer(PropertyAlertDeliveryOptions options)
    : IPropertyMonitoringEmailRenderer
{
    private static readonly CultureInfo ReportCulture = CultureInfo.GetCultureInfo("en-US");
    private readonly string _template = ReadTemplate();

    public EmailMessage Render(PropertyMonitoringReport report)
    {
        var status = report.IsAvailable ? "Available" : "Unavailable";
        var rent = report.MonthlyRent.ToString("C2", ReportCulture);
        var pending = report.PendingApplications.ToString(ReportCulture);
        var action = report.PendingApplications == 0 ? "No action needed" : "Review applications";
        var propertiesUrl = new Uri(options.FrontendBaseUrl, "/managers/properties").AbsoluteUri;
        var text = $"""
                    Hello {report.RecipientName},

                    Here is the latest monitoring summary for {report.PropertyName}.
                    Availability: {status}
                    Monthly rent: {rent} USD
                    Pending applications: {pending}

                    Manage your properties and review applications: {propertiesUrl}
                    """;
        var values = new Dictionary<string, string>
        {
            ["RecipientName"] = WebUtility.HtmlEncode(report.RecipientName),
            ["PropertyName"] = WebUtility.HtmlEncode(report.PropertyName),
            ["Status"] = status,
            ["Rent"] = rent,
            ["Pending"] = pending,
            ["Action"] = action,
            ["PropertiesUrl"] = WebUtility.HtmlEncode(propertiesUrl)
        };
        var html = Regex.Replace(_template, @"\{\{([A-Za-z]+)\}\}",
            match => values[match.Groups[1].Value]);

        return new EmailMessage(report.RecipientEmail, "Homely property monitoring report", text, html);
    }

    private static string ReadTemplate()
    {
        const string resource = "Homely.Infrastructure.Email.Templates.PropertyMonitoring.html";
        using var stream = typeof(PropertyMonitoringEmailRenderer).Assembly.GetManifestResourceStream(resource)
                           ?? throw new InvalidOperationException($"Missing email template: {resource}.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}