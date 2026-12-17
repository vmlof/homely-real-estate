using Homely.Domain.Entities;

namespace Homely.Domain.Repositories;

public interface IManagerRepository
{
    Task<Manager?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Manager?> GetUserByIdToUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Manager manager, CancellationToken cancellationToken = default);
}