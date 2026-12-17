using Homely.Domain.Entities;

namespace Homely.Domain.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetByTenantAsync(int tenantId, CancellationToken cancellationToken);
    Task<List<Review>> GetByPropertyAsync(int propertyId, CancellationToken cancellationToken);
}