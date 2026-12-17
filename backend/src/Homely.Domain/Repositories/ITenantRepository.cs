using Homely.Domain.Entities;

namespace Homely.Domain.Repositories;

public interface ITenantRepository
{
    Task<Tenant?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Tenant?> GetUserByIdToUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default);
    Task<List<Property>> GetFavoritesAsync(int id, CancellationToken cancellationToken = default);
}