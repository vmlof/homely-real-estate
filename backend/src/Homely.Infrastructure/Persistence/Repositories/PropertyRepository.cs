using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class PropertyRepository : IPropertyRepository, IPropertyMonitoringRepository
{
    private readonly AppDbContext _context;

    public PropertyRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Property property)
    {
        _context.Properties.Add(property);
    }

    public async Task<IReadOnlyList<int>> GetDuePropertyIdsAsync(
        DateTimeOffset now, DateTimeOffset threshold, int limit, CancellationToken cancellationToken)
    {
        return await _context.Properties.AsNoTracking()
            .Where(property => property.IsMonitored &&
                               (property.LastMonitoringReportAtUtc ?? property.PostedDate) <= threshold &&
                               (property.MonitoringReservedUntilUtc == null ||
                                property.MonitoringReservedUntilUtc <= now))
            .OrderBy(property => property.MonitoringReservedUntilUtc != null)
            .ThenBy(property => property.LastMonitoringReportAtUtc ?? property.PostedDate)
            .ThenBy(property => property.Id)
            .Select(property => property.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public Task<Property?> GetForMonitoringReportAsync(int propertyId, CancellationToken cancellationToken)
    {
        return _context.Properties
            .Include(property => property.Manager)
            .ThenInclude(manager => manager.User)
            .FirstOrDefaultAsync(property => property.Id == propertyId, cancellationToken);
    }

    public async Task<List<Property>> GetAllAsync(PropertySearchFilters filters, DateOnly today,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Property> query = AvailableProperties(today)
            .Include(p => p.Location);

        if (filters.FavoriteIds != null && filters.FavoriteIds.Count > 0)
            query = query.Where(p => filters.FavoriteIds.Contains(p.Id));

        if (filters.PriceMin != null && filters.PriceMin > 0)
            query = query.Where(p => p.PricePerMonth >= filters.PriceMin);

        if (filters.PriceMax != null && filters.PriceMax > 0)
            query = query.Where(p => p.PricePerMonth <= filters.PriceMax);

        if (filters.Beds != null && filters.Beds > 0)
            query = query.Where(p => p.Beds >= filters.Beds);

        if (filters.Baths != null && filters.Baths > 0)
            query = query.Where(p => p.Baths >= filters.Baths);

        if (filters.PropertyType != null)
            query = query.Where(p => p.PropertyType == filters.PropertyType.Value);

        if (filters.SquareFeetMin != null && filters.SquareFeetMin > 0)
            query = query.Where(p => p.SquareFeet >= filters.SquareFeetMin);

        if (filters.SquareFeetMax != null && filters.SquareFeetMax > 0)
            query = query.Where(p => p.SquareFeet <= filters.SquareFeetMax);

        if (filters.Amenities is not null)
        {
            foreach (var amenity in filters.Amenities)
            {
                query = query.Where(property => property.Amenities.Contains(amenity));
            }
        }

        if (filters.AvailableFrom is not null)
        {
            var selectedDate = filters.AvailableFrom.Value;

            var cutoff = selectedDate.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(selectedDate, DateTimeKind.Utc)
                : selectedDate.ToUniversalTime();

            var cutoffDate = DateOnly.FromDateTime(cutoff);
            query = query.Where(property => !_context.Leases.Any(lease =>
                lease.PropertyId == property.Id &&
                lease.StartDate <= cutoffDate && lease.EndDate >= cutoffDate));
        }

        if (filters.Latitude is not null && filters.Longitude is not null)
        {
            var searchLatitude = filters.Latitude.Value;
            var searchLongitude = filters.Longitude.Value;

            const double radiusInDegrees = 1000d / 111d;
            const double radiusSquared = radiusInDegrees * radiusInDegrees;

            query = query.Where(property =>
                (property.Location.Coordinates.Latitude - searchLatitude) *
                (property.Location.Coordinates.Latitude - searchLatitude) +
                (property.Location.Coordinates.Longitude - searchLongitude) *
                (property.Location.Coordinates.Longitude - searchLongitude) <= radiusSquared);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Property?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await WithDetails(_context.Properties.AsNoTracking())
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public Task<Property?> GetAvailableByIdAsync(int id, DateOnly today, CancellationToken cancellationToken)
    {
        return WithDetails(AvailableProperties(today))
            .Include(property => property.Manager)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public Task<bool> IsAvailableAsync(int id, DateOnly today, CancellationToken cancellationToken)
    {
        return AvailableProperties(today).AnyAsync(p => p.Id == id, cancellationToken);
    }

    public Task<Property?> GetManagedPropertyAsync(int id, int managerUserId,
        CancellationToken cancellationToken)
    {
        return WithDetails(_context.Properties.AsNoTracking())
            .FirstOrDefaultAsync(p =>
                p.Id == id && p.Manager.UserId == managerUserId, cancellationToken);
    }

    internal IQueryable<Property> AvailableProperties(DateOnly date)
    {
        return _context.Properties
            .AsNoTracking()
            .Where(property => !_context.Leases.Any(lease =>
                lease.PropertyId == property.Id &&
                lease.EndDate >= date));
    }

    public async Task<Property?> GetByIdToUpdateAsync(
        int id, CancellationToken cancellationToken = default)
    {
        return await WithDetails(_context.Properties)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<List<Property>> GetManagerPropertiesAsync(
        int id, CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .AsNoTracking()
            .Where(p => p.Manager.UserId == id)
            .Include(p => p.Location)
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PropertyMarketSnapshot>> GetManagerPropertyMarketSnapshotsAsync(
        int managerUserId, DateOnly today, CancellationToken cancellationToken)
    {
        var managerProperties = await GetManagerPropertiesAsync(managerUserId, cancellationToken);
        if (managerProperties.Count == 0)
            return [];

        var propertyIds = managerProperties.Select(property => property.Id).ToArray();
        var bedCounts = managerProperties.Select(property => property.Beds).Distinct().ToArray();

        var pendingApplicationsByProperty = await _context.Applications.AsNoTracking()
            .Where(application => propertyIds.Contains(application.PropertyId) &&
                                  application.Status == ApplicationStatus.Pending)
            .GroupBy(application => application.PropertyId)
            .Select(group =>
                new { PropertyId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item =>
                item.PropertyId, item => item.Count, cancellationToken);

        var favoritesByProperty = await _context.FavoriteProperties
            .AsNoTracking()
            .Where(favorite => Enumerable.Contains(propertyIds, favorite.PropertyId))
            .GroupBy(favorite => favorite.PropertyId)
            .Select(group => new
            {
                PropertyId = group.Key,
                Count = group.Count()
            })
            .ToDictionaryAsync(
                item => item.PropertyId,
                item => item.Count,
                cancellationToken);

        var reviewsByProperty = await _context.Set<Review>()
            .AsNoTracking()
            .Where(review => Enumerable.Contains(propertyIds, review.PropertyId))
            .GroupBy(review => review.PropertyId)
            .Select(group => new
            {
                PropertyId = group.Key,
                Count = group.Count()
            })
            .ToDictionaryAsync(
                item => item.PropertyId,
                item => item.Count,
                cancellationToken);

        var comparables = await AvailableProperties(today)
            .Where(comparable => Enumerable.Contains(bedCounts, comparable.Beds))
            .Select(comparable => new
            {
                comparable.Id,
                comparable.Beds,
                comparable.PricePerMonth,
                comparable.Location.City,
                comparable.Location.State,
                comparable.Location.Country
            })
            .ToListAsync(cancellationToken);

        var comparablesByBeds = comparables.ToLookup(comparable => comparable.Beds);

        return managerProperties.Select(property =>
        {
            var location = property.Location;
            var marketAverageRent = comparablesByBeds[property.Beds]
                .Where(comparable => comparable.Id != property.Id &&
                                     HasSameLocationPart(comparable.City, location.City) &&
                                     HasSameLocationPart(comparable.State, location.State) &&
                                     HasSameLocationPart(comparable.Country, location.Country))
                .Average(comparable => (decimal?)comparable.PricePerMonth);

            return new PropertyMarketSnapshot(property, location.City, marketAverageRent,
                pendingApplicationsByProperty.GetValueOrDefault(property.Id),
                favoritesByProperty.GetValueOrDefault(property.Id),
                reviewsByProperty.GetValueOrDefault(property.Id));
        }).ToList();
    }

    private static bool HasSameLocationPart(string left, string right) =>
        string.Equals(left.Trim(), right.Trim(), StringComparison.OrdinalIgnoreCase);

    public Task<Property?> GetManagedPropertyForPriceChangeAsync(int id, int managerUserId,
        CancellationToken cancellationToken)
    {
        return _context.Properties.FirstOrDefaultAsync(property =>
            property.Id == id && property.Manager.UserId == managerUserId, cancellationToken);
    }


    public async Task<IReadOnlyList<int>> GetFavoritingUserIdsAsync(int propertyId,
        CancellationToken cancellationToken)
    {
        return await _context.FavoriteProperties.AsNoTracking()
            .Where(favorite => favorite.PropertyId == propertyId)
            .Select(favorite => favorite.Tenant.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }


    public async Task<IReadOnlyList<PropertyRent>> GetManagerPropertyRentsAsync(
        int managerUserId, CancellationToken cancellationToken)
    {
        return await _context.Properties
            .AsNoTracking()
            .Where(property => property.Manager.UserId == managerUserId)
            .Select(property =>
                new PropertyRent(property.Location.City, property.Beds, property.PricePerMonth))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PropertyRent>> GetMarketRentsByBedsAsync(
        int[] bedCounts, CancellationToken cancellationToken)
    {
        return await _context.Properties
            .AsNoTracking()
            .Where(property => bedCounts.AsEnumerable().Contains(property.Beds))
            .Select(property =>
                new PropertyRent(property.Location.City, property.Beds, property.PricePerMonth))
            .ToListAsync(cancellationToken);
    }

    public async Task<ReviewTotals> GetManagerReviewTotalsAsync(
        int managerUserId, CancellationToken cancellationToken)
    {
        var ratings = await _context.Set<Review>().AsNoTracking()
            .Where(review => review.Property.Manager.UserId == managerUserId)
            .Select(review => review.Rating)
            .ToListAsync(cancellationToken);

        return new ReviewTotals(ratings.Count, ratings.Sum(rating => (long)rating));
    }

    private static IQueryable<Property> WithDetails(IQueryable<Property> properties)
    {
        return properties
            .Include(p => p.Location)
            .Include(p => p.Reviews)
            .AsSplitQuery();
    }
}