using Homely.Domain.Entities;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class LeaseRepository : ILeaseRepository
{
    private readonly AppDbContext _context;

    public LeaseRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task<List<Lease>> GetByTenantUserAsync(
        int tenantUserId, CancellationToken cancellationToken = default)
    {
        return await ForUser(tenantUserId)
            .Include(l => l.Property)
            .ThenInclude(p => p.Location)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Lease>> GetActiveLeasesByTenantUserAsync(
        int tenantUserId, DateOnly date, int? preferredLeaseId, CancellationToken cancellationToken)
    {
        return await ActiveOn(ForUser(tenantUserId), date)
            .OrderByDescending(lease => lease.Id == preferredLeaseId)
            .ThenByDescending(lease => lease.StartDate)
            .ThenBy(lease => lease.Id)
            .Include(lease => lease.Property)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasStartedLeaseAsync(int tenantId, int propertyId, DateOnly date,
        CancellationToken cancellationToken)
    {
        return await StartedLeasesForProperty(propertyId, date)
            .AnyAsync(lease => lease.TenantId == tenantId, cancellationToken);
    }

    public async Task<Lease?> GetStartedLeaseAsync(int tenantId, int propertyId, DateOnly date,
        CancellationToken cancellationToken)
    {
        return await StartedLeasesForProperty(propertyId, date)
            .Where(lease => lease.TenantId == tenantId)
            .OrderByDescending(lease => lease.StartDate)
            .ThenBy(lease => lease.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<Lease>> GetStartedLeasesForPropertyAsync(int propertyId, DateOnly date,
        CancellationToken cancellationToken)
    {
        return await StartedLeasesForProperty(propertyId, date)
            .ToListAsync(cancellationToken);
    }


    public async Task<bool> HasOverlappingLeaseAsync(int propertyId, DateOnly startDate, DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Leases.AsNoTracking().AnyAsync(lease =>
            lease.PropertyId == propertyId &&
            lease.StartDate <= endDate &&
            lease.EndDate >= startDate, cancellationToken);
    }

    public async Task<Lease?> GetByIdForTenantUserAsync(
        int leaseId, int tenantUserId, CancellationToken cancellationToken = default)
    {
        return await ForUser(tenantUserId)
            .Include(l => l.Property)
            .ThenInclude(p => p.Location)
            .Include(l => l.Property)
            .ThenInclude(p => p.Manager)
            .SingleOrDefaultAsync(l => l.Id == leaseId, cancellationToken);
    }


    public async Task<List<Lease>> GetByUserAsync(
        int id, int userId, CancellationToken cancellationToken = default)
    {
        return await ForUser(userId)
            .Where(l => l.PropertyId == id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Lease>> GetByPropertyAsync(
        int id, int userId, CancellationToken cancellationToken = default)
    {
        return await _context.Leases
            .AsNoTracking()
            .Include(l => l.Tenant)
            .ThenInclude(t => t.User)
            .Where(l => l.PropertyId == id && l.Property.Manager.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<ActiveLeaseTotals> GetManagerActiveLeaseTotalsAsync(
        int managerUserId, DateOnly today, CancellationToken cancellationToken)
    {
        var active = await ActiveOn(ForManager(managerUserId), today)
            .Select(lease => new { lease.PropertyId, lease.Rent })
            .ToListAsync(cancellationToken);

        return new ActiveLeaseTotals(active.Select(lease =>
                lease.PropertyId).Distinct().Count(),
            active.Sum(lease => lease.Rent));
    }

    public async Task<IReadOnlyList<LeaseEndDetails>> GetManagerLeaseEndDetailsAsync(
        int managerUserId, DateOnly today, DateOnly through, CancellationToken cancellationToken)
    {
        var leases = ForManager(managerUserId);
        var active = await SelectLeaseEndDetails(ActiveOn(leases, today))
            .ToListAsync(cancellationToken);
        var occupiedPropertyIds = active
            .Select(lease => lease.PropertyId)
            .Distinct()
            .ToArray();

        var ended = await SelectLeaseEndDetails(leases.Where(lease =>
                lease.EndDate < today && !occupiedPropertyIds.Contains(lease.PropertyId)))
            .ToListAsync(cancellationToken);

        var latestEndedByProperty = ended.GroupBy(lease => lease.PropertyId)
            .Select(group =>
                group.MaxBy(lease => (lease.EndDate, lease.LeaseId))!);

        return active
            .Where(lease => lease.EndDate <= through)
            .Concat(latestEndedByProperty)
            .ToList();
    }

    public async Task<IReadOnlyDictionary<int, DateOnly>> GetLatestReservedEndDatesAsync(
        int[] propertyIds,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        IEnumerable<int> ids = propertyIds;

        return await _context.Leases
            .AsNoTracking()
            .Where(lease => ids.Contains(lease.PropertyId) && lease.EndDate >= today)
            .GroupBy(lease => lease.PropertyId)
            .Select(group => new
            {
                PropertyId = group.Key,
                EndDate = group.Max(lease => lease.EndDate)
            })
            .ToDictionaryAsync(
                item => item.PropertyId,
                item => item.EndDate,
                cancellationToken);
    }

    private IQueryable<Lease> ForManager(int managerUserId)
    {
        return _context.Leases
            .AsNoTracking()
            .Where(lease => lease.Property.Manager.UserId == managerUserId);
    }

    private static IQueryable<LeaseEndDetails> SelectLeaseEndDetails(IQueryable<Lease> leases)
    {
        return leases.Select(lease => new LeaseEndDetails(lease.Id, lease.PropertyId, lease.Property.Name,
            lease.Tenant.Name, lease.Rent, lease.EndDate));
    }

    private IQueryable<Lease> ForUser(int userId)
    {
        return _context.Leases
            .AsNoTracking()
            .Where(l => l.Tenant.UserId == userId);
    }

    private IQueryable<Lease> StartedLeasesForProperty(int propertyId, DateOnly date)
    {
        return _context.Leases
            .AsNoTracking()
            .Where(lease => lease.PropertyId == propertyId && lease.StartDate <= date);
    }

    private static IQueryable<Lease> ActiveOn(IQueryable<Lease> leases, DateOnly date)
    {
        return leases.Where(lease => lease.StartDate <= date && lease.EndDate >= date);
    }
}
