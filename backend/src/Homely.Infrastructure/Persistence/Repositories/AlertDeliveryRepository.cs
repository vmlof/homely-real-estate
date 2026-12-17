using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

internal sealed class AlertDeliveryRepository(AppDbContext context, PropertyRepository properties)
    : IAlertDeliveryRepository
{
    public async Task<IReadOnlyList<int>> GetDueIdsAsync(int afterId, int limit, DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        var dailyCutoff = nowUtc.AddDays(-1);
        var weeklyCutoff = nowUtc.AddDays(-7);
        return await context.Alerts.AsNoTracking()
            .Where(alert => alert.Id > afterId && alert.IsActive &&
                            (alert.DeliveryReservedUntilUtc == null || alert.DeliveryReservedUntilUtc <= nowUtc) &&
                            (alert.LastTriggeredAt == null ||
                             alert.Frequency == AlertFrequency.Instant ||
                             (alert.Frequency == AlertFrequency.Daily && alert.LastTriggeredAt <= dailyCutoff) ||
                             (alert.Frequency == AlertFrequency.Weekly && alert.LastTriggeredAt <= weeklyCutoff)))
            .OrderBy(alert => alert.Id)
            .Select(alert => alert.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public Task<Alert?> GetForDeliveryAsync(int id, CancellationToken cancellationToken)
    {
        return context.Alerts.AsNoTracking()
            .FirstOrDefaultAsync(alert => alert.Id == id && alert.Tenant.User.Role == Role.Tenant,
                cancellationToken);
    }


    public async Task<IReadOnlyList<Property>> FindUnsentMatchesAsync(Alert alert, DateOnly today, int limit,
        CancellationToken cancellationToken)
    {
        var city = alert.City.Trim().ToLowerInvariant();
        return await properties.AvailableProperties(today)
            .Include(property => property.Location)
            .Where(property => property.Location.City.ToLower() == city &&
                               property.PricePerMonth <= alert.MaxMonthlyRent &&
                               property.Beds >= alert.MinimumBedRooms &&
                               (!alert.IsPetAllowed || property.IsPetsAllowed) &&
                               (!alert.IsParkingIncluded || property.IsParkingIncluded) &&
                               !context.Set<AlertDelivery>().Any(sent =>
                                   sent.AlertId == alert.Id && sent.PropertyId == property.Id))
            .OrderByDescending(property => property.PostedDate)
            .ThenBy(property => property.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> TryReserveAsync(
        Alert alert, Guid reservationId, DateTime nowUtc, DateTime expiresUtc, CancellationToken cancellationToken)
    {
        var claimed = await CurrentCriteria(alert)
            .Where(current =>
                current.DeliveryReservedUntilUtc == null || current.DeliveryReservedUntilUtc <= nowUtc)
            .ExecuteUpdateAsync(setters => setters
                    .SetProperty(current => current.DeliveryReservationId, reservationId)
                    .SetProperty(current => current.DeliveryReservedUntilUtc, expiresUtc),
                cancellationToken);
        return claimed == 1;
    }

    public Task<Alert?> GetReservedAsync(Alert alert, Guid reservationId, DateTime expiresAfterUtc,
        CancellationToken cancellationToken)
    {
        return CurrentCriteria(alert)
            .Include(current => current.Tenant)
            .ThenInclude(tenant => tenant.User)
            .FirstOrDefaultAsync(current =>
                current.Tenant.User.Role == Role.Tenant &&
                current.DeliveryReservationId == reservationId &&
                current.DeliveryReservedUntilUtc > expiresAfterUtc, cancellationToken);
    }


    public void RecordDelivery(int alertId, IReadOnlyList<Property> properties)
    {
        context.Set<AlertDelivery>()
            .AddRange(properties.Select(property
                => new AlertDelivery(alertId, property.Id)));
    }


    private IQueryable<Alert> CurrentCriteria(Alert snapshot)
    {
        return context.Alerts
            .Where(alert =>
                alert.Id == snapshot.Id && alert.IsActive &&
                alert.Frequency == snapshot.Frequency &&
                alert.City == snapshot.City &&
                alert.MaxMonthlyRent == snapshot.MaxMonthlyRent &&
                alert.MinimumBedRooms == snapshot.MinimumBedRooms &&
                alert.IsPetAllowed == snapshot.IsPetAllowed &&
                alert.IsParkingIncluded == snapshot.IsParkingIncluded &&
                alert.LastTriggeredAt == snapshot.LastTriggeredAt);
    }
}