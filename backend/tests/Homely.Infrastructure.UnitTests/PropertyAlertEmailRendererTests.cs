using Homely.Application.Abstractions.Email;
using Homely.Domain.Enums;
using Homely.Infrastructure.Email;
using Xunit;

namespace Homely.Infrastructure.UnitTests;

public sealed class PropertyAlertEmailRendererTests
{
    private static readonly PropertyAlertListing Listing = new(
        "Garden & <Loft> {{Name}}", "Pasadena", 1850m, 2, true, true,
        new Uri("https://homely.example/search/1?a=1&b=2"),
        new Uri("cid:garden@homely.example"), "Garden & patio");

    private readonly PropertyAlertEmailRenderer _renderer = new();

    [Fact]
    public void RenderIncludesBothVersionsAndEscapesDynamicHtml()
    {
        var message = _renderer.Render(CreateAlert() with
        {
            PriceDrops = [new FavoritePriceDrop(Listing, 2000m)],
            NewListings = [Listing],
            ActiveSearches = [new PropertyAlertSearch("Pasadena", 2000m, 2, true, true, AlertFrequency.Weekly)]
        });

        Assert.NotNull(message.HtmlBody);
        Assert.Contains("Price drops on favorites", message.HtmlBody);
        Assert.Contains("New in your search", message.HtmlBody);
        Assert.Contains("Your active searches", message.HtmlBody);
        Assert.Contains("Save $150 per month", message.HtmlBody);
        Assert.Contains("Garden &amp; &lt;Loft&gt; {{Name}}", message.HtmlBody);
        Assert.Contains("a=1&amp;b=2", message.HtmlBody);
        Assert.Contains("src=\"cid:garden@homely.example\"", message.HtmlBody);
        Assert.Contains("Garden & <Loft> {{Name}}", message.TextBody);
        Assert.Contains("$2,000 → $1,850 per month", message.TextBody);
        Assert.Contains("Parking included · Weekly", message.TextBody);
        Assert.Contains("https://homely.example/tenants/alerts", message.TextBody);
    }

    [Fact]
    public void RenderOmitsEmptySectionsAndMissingImages()
    {
        var message = _renderer.Render(CreateAlert() with { NewListings = [Listing with { ImageUrl = null }] });

        Assert.NotNull(message.HtmlBody);
        Assert.Contains("New in your search", message.HtmlBody);
        Assert.DoesNotContain("Price drops on favorites", message.HtmlBody);
        Assert.DoesNotContain("Your active searches", message.HtmlBody);
        Assert.DoesNotContain("<img", message.HtmlBody);
        Assert.DoesNotContain("Price drops on favorites", message.TextBody);
    }

    [Fact]
    public void RenderRejectsNonWebLinks()
    {
        var alert = CreateAlert() with { ManageAlertsUrl = new Uri("javascript:alert(1)") };

        Assert.Throws<ArgumentException>(() => _renderer.Render(alert));
    }

    private static PropertyAlertEmail CreateAlert() => new(
        "tenant@example.com", new DateOnly(2026, 12, 11), [], [], [],
        new Uri("https://homely.example/tenants/alerts"));
}
