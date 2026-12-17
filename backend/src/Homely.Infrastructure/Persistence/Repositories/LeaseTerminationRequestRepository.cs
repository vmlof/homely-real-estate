using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Homely.Infrastructure.Persistence.Repositories;

public sealed class LeaseTerminationRequestRepository(AppDbContext context)
    : ILeaseTerminationRequestRepository
{
    public Task<bool> HasPendingAsync(int leaseId, CancellationToken cancellationToken)
    {
        return context.LeaseTerminationRequests
            .AsNoTracking()
            .AnyAsync(request => request.LeaseId == leaseId &&
                                 request.Status == LeaseTerminationRequestStatus.Pending,
                cancellationToken);
    }

    public void Add(LeaseTerminationRequest request)
    {
        context.LeaseTerminationRequests.Add(request);
    }

    public Task<LeaseTerminationRequest?> GetByIdForManagerDecisionAsync(
        int requestId, int managerUserId, CancellationToken cancellationToken)
    {
        return context.LeaseTerminationRequests
            .Include(request => request.Lease)
            .ThenInclude(lease => lease.Property)
            .Include(request => request.Lease)
            .ThenInclude(lease => lease.Tenant)
            .SingleOrDefaultAsync(request => request.Id == requestId &&
                                             request.Lease.Property.Manager.UserId == managerUserId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<LeaseTerminationRequest>> GetByLeaseForTenantAsync(
        int leaseId, int tenantUserId, CancellationToken cancellationToken)
    {
        return await context.LeaseTerminationRequests.AsNoTracking()
            .Where(request => request.LeaseId == leaseId && request.Lease.Tenant.UserId == tenantUserId)
            .OrderByDescending(request => request.SubmittedAt)
            .ThenByDescending(request => request.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LeaseTerminationRequest>> GetByManagerUserAsync(
        int managerUserId, CancellationToken cancellationToken)
    {
        return await context.LeaseTerminationRequests.AsNoTracking()
            .Where(request => request.Lease.Property.Manager.UserId == managerUserId)
            .Include(request => request.Lease).ThenInclude(lease => lease.Property)
            .Include(request => request.Lease).ThenInclude(lease => lease.Tenant)
            .OrderByDescending(request => request.Status == LeaseTerminationRequestStatus.Pending)
            .ThenByDescending(request => request.SubmittedAt)
            .ThenByDescending(request => request.Id)
            .ToListAsync(cancellationToken);
    }
}