using Homely.Domain.Entities;
using Homely.Domain.Enums;

namespace Homely.Domain.Repositories;

public interface IRentalApplicationRepository
{
    void Add(RentalApplication application);

    Task<int> CountPendingByPropertyIdAsync(int propertyId, CancellationToken cancellationToken);

    Task<bool> HasPendingAsync(int tenantId, int propertyId,
        CancellationToken cancellationToken = default);

    Task<RentalApplication?> GetByIdForManagerAsync(
        int applicationId,
        int managerId,
        CancellationToken cancellationToken = default);

    Task<List<RentalApplication>> GetByTenantUserIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<RentalApplication>> GetByManagerIdAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<ApplicationStatus, int>> CountByStatusForManagerAsync(
        int managerUserId, CancellationToken cancellationToken);
}