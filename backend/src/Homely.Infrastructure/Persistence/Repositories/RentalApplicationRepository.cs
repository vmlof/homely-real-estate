using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class RentalApplicationRepository : IRentalApplicationRepository
{
    private readonly AppDbContext _context;

    public RentalApplicationRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(RentalApplication application)
    {
        _context.Applications.Add(application);
    }

    public Task<int> CountPendingByPropertyIdAsync(int propertyId, CancellationToken cancellationToken)
    {
        return _context.Applications
            .AsNoTracking()
            .CountAsync(application => application.PropertyId == propertyId &&
                                       application.Status == ApplicationStatus.Pending, cancellationToken);
    }

    public Task<bool> HasPendingAsync(int tenantId, int propertyId,
        CancellationToken cancellationToken = default)
    {
        return _context.Applications.AnyAsync(
            application => application.TenantId == tenantId
                           && application.PropertyId == propertyId
                           && application.Status == ApplicationStatus.Pending,
            cancellationToken);
    }

    public async Task<RentalApplication?> GetByIdForManagerAsync(
        int applicationId,
        int managerId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Applications
            .Include(application => application.Property)
            .Include(application => application.Tenant)
            .Include(application => application.Lease)
            .FirstOrDefaultAsync(application =>
                    application.Id == applicationId &&
                    application.Property.Manager.UserId == managerId,
                cancellationToken);
    }


    public Task<List<RentalApplication>> GetByTenantUserIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Applications
            .AsNoTracking()
            .Where(application => application.Tenant.UserId == id)
            .Include(application => application.Property)
            .ThenInclude(property => property.Location)
            .Include(application => application.Property)
            .ThenInclude(property => property.Manager)
            .ThenInclude(manager => manager.User)
            .Include(application => application.Lease)
            .OrderByDescending(application => application.ApplicationDate)
            .ThenByDescending(application => application.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<List<RentalApplication>> GetByManagerIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Applications
            .AsNoTracking()
            .Where(application => application.Property.Manager.UserId == id)
            .Include(application => application.Property)
            .ThenInclude(property => property.Location)
            .Include(application => application.Lease)
            .OrderByDescending(application => application.ApplicationDate)
            .ThenByDescending(application => application.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyDictionary<ApplicationStatus, int>> CountByStatusForManagerAsync(
        int managerUserId, CancellationToken cancellationToken)
    {
        return await _context.Applications.AsNoTracking()
            .Where(application => application.Property.Manager.UserId == managerUserId)
            .GroupBy(application => application.Status)
            .Select(group =>
                new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(group =>
                group.Status, group => group.Count, cancellationToken);
    }
}