using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Homely.Application.Abstractions.Email;
using Homely.Domain.Enums;

namespace Homely.Infrastructure.Email;

public sealed class PropertyAlertEmailRenderer : IPropertyAlertEmailRenderer
{
    private const string Subject = "What's new in your Homely searches";
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("en-US");
    private static readonly Regex Placeholder = new(@"\{\{([A-Za-z]+)\}\}", RegexOptions.Compiled);
    private static readonly string Layout = LoadTemplate("PropertyAlerts");
    private static readonly string PriceDropCard = LoadTemplate("FavoritePriceDrop");
    private static readonly string NewListingCard = LoadTemplate("NewListing");
    private static readonly string ActiveSearchRow = LoadTemplate("ActiveSearch");
    private static readonly string Section = LoadTemplate("AlertSection");

    public EmailMessage Render(PropertyAlertEmail alert)
    {
        var date = alert.ReferenceDate.ToString("MMMM d, yyyy", Culture);
        var summary = (alert.PriceDrops.Count > 0, alert.NewListings.Count > 0) switch
        {
            (true, true) => "Prices dropped on favorites and we found new listings that match your searches.",
            (true, false) => "Prices dropped on your favorites.",
            (false, true) => "We found new listings that match your searches.",
            _ => "Here are your Homely alert preferences."
        };
        var manageUrl = WebUrl(alert.ManageAlertsUrl);
        var text = new StringBuilder().AppendLine(Subject).AppendLine(date).AppendLine(summary);
        var sections = new StringBuilder();

        if (alert.PriceDrops.Count > 0)
        {
            const string heading = "Price drops on favorites";
            var cards = new StringBuilder();
            text.AppendLine().AppendLine(heading);

            foreach (var drop in alert.PriceDrops)
            {
                var rentChange = $"{Rent(drop.PreviousMonthlyRent)} → {Rent(drop.Listing.MonthlyRent)} per month";
                var tokens = ListingTokens(drop.Listing);
                tokens["PreviousRent"] = Encode(Rent(drop.PreviousMonthlyRent));
                tokens["Savings"] = Encode(Rent(drop.PreviousMonthlyRent - drop.Listing.MonthlyRent));
                cards.Append(Fill(PriceDropCard, tokens));
                AppendListingText(text, drop.Listing, rentChange);
            }

            sections.Append(RenderSection(heading, cards.ToString()));
        }

        if (alert.NewListings.Count > 0)
        {
            const string heading = "New in your search";
            var cards = new StringBuilder();
            text.AppendLine().AppendLine(heading);

            foreach (var listing in alert.NewListings)
            {
                cards.Append(Fill(NewListingCard, ListingTokens(listing, sideImage: true)));
                AppendListingText(text, listing, $"{Rent(listing.MonthlyRent)} per month");
            }

            sections.Append(RenderSection(heading, cards.ToString()));
        }

        if (alert.ActiveSearches.Count > 0)
        {
            const string heading = "Your active searches";
            var rows = new StringBuilder();
            text.AppendLine().AppendLine(heading);

            foreach (var search in alert.ActiveSearches)
            {
                var title = $"{search.City} up to {Rent(search.MaximumMonthlyRent)}";
                var details =
                    $"{Bedrooms(search.MinimumBedrooms, minimum: true)}{Features(search.AllowsPets, search.IncludesParking)} · {Frequency(search.Frequency)}";
                rows.Append(Fill(ActiveSearchRow, new Dictionary<string, string>
                {
                    ["Title"] = Encode(title),
                    ["Details"] = Encode(details)
                }));
                text.AppendLine(title).AppendLine(details);
            }

            sections.Append(RenderSection(heading, rows.ToString()));
        }

        text.AppendLine().AppendLine($"Manage alerts: {manageUrl}")
            .AppendLine(
                "You received this email because you enabled Homely alerts. Prices may change before you apply.");

        var html = Fill(Layout, new Dictionary<string, string>
        {
            ["Subject"] = Encode(Subject),
            ["Date"] = Encode(date),
            ["Summary"] = Encode(summary),
            ["Sections"] = sections.ToString(),
            ["ManageUrl"] = Encode(manageUrl)
        });

        return new EmailMessage(alert.Recipient, Subject, text.ToString(), html);
    }

    private static Dictionary<string, string> ListingTokens(PropertyAlertListing listing, bool sideImage = false)
    {
        return new Dictionary<string, string>
        {
            ["Name"] = Encode(listing.Name),
            ["Details"] = Encode(ListingDetails(listing)),
            ["Rent"] = Encode(Rent(listing.MonthlyRent)),
            ["PropertyUrl"] = Encode(WebUrl(listing.PropertyUrl)),
            ["Image"] = RenderImage(listing, sideImage)
        };
    }

    private static string RenderImage(PropertyAlertListing listing, bool sideImage)
    {
        if (listing.ImageUrl is not { IsAbsoluteUri: true } url || url.Scheme is not ("https" or "cid"))
            return "";

        var width = sideImage ? 200 : 536;
        var radius = sideImage ? "12px 0 0 12px" : "12px 12px 0 0";
        var image =
            $"""<img src="{Encode(url.AbsoluteUri)}" width="{width}" alt="{Encode(listing.ImageAlt ?? listing.Name)}" style="display:block;width:100%;max-width:{width}px;height:auto;border:0;border-radius:{radius};">""";

        return sideImage
            ? $"""<td class="stack-col listing-photo" width="200" valign="top">{image}</td>"""
            : $"""<tr><td>{image}</td></tr>""";
    }

    private static string RenderSection(string heading, string content) =>
        Fill(Section, new Dictionary<string, string>
        {
            ["Heading"] = Encode(heading),
            ["Content"] = content
        });

    private static void AppendListingText(StringBuilder text, PropertyAlertListing listing, string rent) =>
        text.AppendLine(listing.Name).AppendLine(ListingDetails(listing)).AppendLine(rent)
            .AppendLine(WebUrl(listing.PropertyUrl)).AppendLine();

    private static string ListingDetails(PropertyAlertListing listing) =>
        $"{listing.City} · {Bedrooms(listing.Bedrooms)}{Features(listing.AllowsPets, listing.IncludesParking)}";

    private static string Bedrooms(int count, bool minimum = false) =>
        $"{count}{(minimum ? "+" : "")} {(count == 1 && !minimum ? "bedroom" : "bedrooms")}";

    private static string Features(bool pets, bool parking) =>
        (pets ? " · Pets allowed" : "") + (parking ? " · Parking included" : "");

    private static string Frequency(AlertFrequency frequency) => frequency switch
    {
        AlertFrequency.Instant => "Instant",
        AlertFrequency.Daily => "Daily",
        AlertFrequency.Weekly => "Weekly",
        _ => throw new ArgumentOutOfRangeException(nameof(frequency))
    };

    private static string Rent(decimal amount) => amount.ToString(amount % 1 == 0 ? "C0" : "C2", Culture);

    private static string WebUrl(Uri url)
    {
        if (!url.IsAbsoluteUri || url.Scheme is not ("http" or "https"))
            throw new ArgumentException("Email links require an absolute HTTP or HTTPS URL.", nameof(url));

        return url.AbsoluteUri;
    }

    private static string Encode(string text) => WebUtility.HtmlEncode(text);

    private static string Fill(string template, IReadOnlyDictionary<string, string> values) =>
        Placeholder.Replace(template, match => values[match.Groups[1].Value]);

    private static string LoadTemplate(string name)
    {
        var resource = $"Homely.Infrastructure.Email.Templates.{name}.html";
        using var stream = typeof(PropertyAlertEmailRenderer).Assembly.GetManifestResourceStream(resource)
                           ?? throw new InvalidOperationException($"Email template '{resource}' was not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}