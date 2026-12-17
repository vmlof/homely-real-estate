using Homely.Domain.Entities;
using Homely.Domain.Enums;

namespace Homely.Domain.Repositories;

public sealed record PropertySearchFilters(
    List<int>? FavoriteIds,
    decimal? PriceMin,
    decimal? PriceMax,
    int? Beds,
    int? Baths,
    PropertyType? PropertyType,
    int? SquareFeetMin,
    int? SquareFeetMax,
    Amenity[]? Amenities,
    DateTime? AvailableFrom,
    double? Latitude,
    double? Longitude);

public sealed record PropertyMarketSnapshot(
    Property Property,
    string City,
    decimal? MarketAverageRent,
    int PendingApplicationsCount,
    int FavoritesCount,
    int ReviewsCount);

public sealed record PropertyRent(string City, int Beds, decimal MonthlyRent);

public sealed record ReviewTotals(int Count, long RatingSum);

public interface IPropertyRepository
{
    void Add(Property property);

    Task<List<Property>> GetAllAsync(PropertySearchFilters filters, DateOnly today,
        CancellationToken cancellationToken);

    Task<Property?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Property?> GetAvailableByIdAsync(int id, DateOnly today, CancellationToken cancellationToken);
    Task<bool> IsAvailableAsync(int id, DateOnly today, CancellationToken cancellationToken);
    Task<Property?> GetManagedPropertyAsync(int id, int managerUserId, CancellationToken cancellationToken);
    Task<Property?> GetByIdToUpdateAsync(int id, CancellationToken cancellationToken);
    Task<List<Property>> GetManagerPropertiesAsync(int id, CancellationToken cancellationToken);

    Task<IReadOnlyList<PropertyMarketSnapshot>> GetManagerPropertyMarketSnapshotsAsync(
        int managerUserId, DateOnly today, CancellationToken cancellationToken);

    Task<Property?> GetManagedPropertyForPriceChangeAsync(
        int id, int managerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> GetFavoritingUserIdsAsync(int propertyId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PropertyRent>> GetManagerPropertyRentsAsync(
        int managerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PropertyRent>> GetMarketRentsByBedsAsync(
        int[] bedCounts, CancellationToken cancellationToken);

    Task<ReviewTotals> GetManagerReviewTotalsAsync(int managerUserId, CancellationToken cancellationToken);
}