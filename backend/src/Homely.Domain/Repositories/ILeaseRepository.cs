using Homely.Domain.Entities;

namespace Homely.Domain.Repositories;

public sealed record ActiveLeaseTotals(int OccupiedProperties, decimal MonthlyRent);

public sealed record LeaseEndDetails(
    int LeaseId,
    int PropertyId,
    string PropertyName,
    string TenantName,
    decimal MonthlyRent,
    DateOnly EndDate);

public interface ILeaseRepository
{
    Task<List<Lease>> GetByUserAsync(int id, int userId, CancellationToken cancellationToken);
    Task<List<Lease>> GetByPropertyAsync(int id, int userId, CancellationToken cancellationToken);
    Task<Lease?> GetByIdForTenantUserAsync(int leaseId, int tenantUserId, CancellationToken cancellationToken);
    Task<List<Lease>> GetByTenantUserAsync(int tenantUserId, CancellationToken cancellationToken);

    Task<List<Lease>> GetActiveLeasesByTenantUserAsync(
        int tenantUserId, DateOnly date, int? preferredLeaseId, CancellationToken cancellationToken);

    Task<bool> HasOverlappingLeaseAsync(int propertyId, DateOnly startDate, DateOnly endDate,
        CancellationToken cancellationToken);

    Task<Lease?> GetStartedLeaseAsync(int tenantId, int propertyId, DateOnly date,
        CancellationToken cancellationToken);

    Task<bool> HasStartedLeaseAsync(int tenantId, int propertyId, DateOnly date,
        CancellationToken cancellationToken);

    Task<List<Lease>> GetStartedLeasesForPropertyAsync(
        int propertyId, DateOnly date, CancellationToken cancellationToken);

    Task<ActiveLeaseTotals> GetManagerActiveLeaseTotalsAsync(
        int managerUserId, DateOnly today, CancellationToken cancellationToken);

    Task<IReadOnlyList<LeaseEndDetails>> GetManagerLeaseEndDetailsAsync(
        int managerUserId, DateOnly today, DateOnly through, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<int, DateOnly>> GetLatestReservedEndDatesAsync(
        int[] propertyIds, DateOnly today, CancellationToken cancellationToken);
}