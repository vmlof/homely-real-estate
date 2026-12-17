using Homely.Domain.Enums;

namespace Homely.Application.Abstractions.Email;

public interface IPropertyAlertEmailRenderer
{
    EmailMessage Render(PropertyAlertEmail alert);
}

public sealed record PropertyAlertEmail(
    string Recipient,
    DateOnly ReferenceDate,
    IReadOnlyList<FavoritePriceDrop> PriceDrops,
    IReadOnlyList<PropertyAlertListing> NewListings,
    IReadOnlyList<PropertyAlertSearch> ActiveSearches,
    Uri ManageAlertsUrl);

public sealed record PropertyAlertListing(
    string Name,
    string City,
    decimal MonthlyRent,
    int Bedrooms,
    bool AllowsPets,
    bool IncludesParking,
    Uri PropertyUrl,
    Uri? ImageUrl = null,
    string? ImageAlt = null);

public sealed record FavoritePriceDrop(PropertyAlertListing Listing, decimal PreviousMonthlyRent);

public sealed record PropertyAlertSearch(
    string City,
    decimal MaximumMonthlyRent,
    int MinimumBedrooms,
    bool AllowsPets,
    bool IncludesParking,
    AlertFrequency Frequency);
