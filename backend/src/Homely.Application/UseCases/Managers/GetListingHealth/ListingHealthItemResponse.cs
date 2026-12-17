namespace Homely.Application.UseCases.Managers.GetListingHealth;

public sealed record ListingHealthItemResponse(
    int PropertyId,
    string PropertyName,
    string City,
    int Beds,
    decimal PricePerMonth,
    int PendingApplicationsCount,
    int FavoritesCount,
    int ReviewsCount,
    int Score,
    string Status,
    string PricePositioning,
    decimal? MarketAverageRent,
    decimal? PriceDifferencePercentage,
    IReadOnlyList<string> Recommendations);