using Homely.Application.UseCases.Properties.Monitoring;
using Homely.Application.UseCases.Alerts.Delivery;
using Homely.Infrastructure.Email;
using Xunit;

namespace Homely.Infrastructure.UnitTests;

public sealed class PropertyMonitoringEmailRendererTests
{
    [Fact]
    public void RendersEnglishTextAndHtmlAndEncodesPropertyData()
    {
        var report = new PropertyMonitoringReport(
            "manager@example.test", "Sam & Co.", "<Garden Apartment>", true, 1200, 3);

        var message = new PropertyMonitoringEmailRenderer(new PropertyAlertDeliveryOptions(new Uri("https://homely.example"))).Render(report);

        Assert.Equal(report.RecipientEmail, message.To);
        Assert.Equal("Homely property monitoring report", message.Subject);
        Assert.Contains("Availability: Available", message.TextBody);
        Assert.Contains("Monthly rent: $1,200.00 USD", message.TextBody);
        Assert.Contains("Pending applications: 3", message.TextBody);
        Assert.NotNull(message.HtmlBody);
        Assert.Contains("lang=\"en\"", message.HtmlBody);
        Assert.Contains("Sam &amp; Co.", message.HtmlBody);
        Assert.Contains("&lt;Garden Apartment&gt;", message.HtmlBody);
        Assert.Contains("Pending applications", message.HtmlBody);
        Assert.Contains("Review applications", message.HtmlBody);
        Assert.Contains("https://homely.example/managers/properties", message.HtmlBody);
    }

    [Fact]
    public void RendersUnavailablePropertyWithoutPendingApplications()
    {
        var report = new PropertyMonitoringReport("manager@example.test", "Sam", "Apartment", false, 1000, 0);
        var message = new PropertyMonitoringEmailRenderer(new PropertyAlertDeliveryOptions(new Uri("https://homely.example"))).Render(report);
        Assert.Contains("Unavailable", message.HtmlBody);
        Assert.Contains("No action needed", message.HtmlBody);
        Assert.Contains("Pending applications: 0", message.TextBody);
    }
}
