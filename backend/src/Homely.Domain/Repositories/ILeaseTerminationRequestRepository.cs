using Homely.Domain.Entities;

namespace Homely.Domain.Repositories;

public interface ILeaseTerminationRequestRepository
{
    Task<bool> HasPendingAsync(int leaseId, CancellationToken cancellationToken);

    Task<IReadOnlyList<LeaseTerminationRequest>> GetByLeaseForTenantAsync(
        int leaseId, int tenantUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<LeaseTerminationRequest>> GetByManagerUserAsync(
        int managerUserId, CancellationToken cancellationToken);

    Task<LeaseTerminationRequest?> GetByIdForManagerDecisionAsync(
        int requestId, int managerUserId, CancellationToken cancellationToken);

    void Add(LeaseTerminationRequest request);
}