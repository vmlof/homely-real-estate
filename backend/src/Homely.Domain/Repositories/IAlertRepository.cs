using Homely.Domain.Entities;

namespace Homely.Domain.Repositories;

public interface IAlertRepository
{
    Task AddAsync(Alert alert, CancellationToken cancellationToken = default);
    Task<Alert?> GetByIdAsync(int id, int tenantId, CancellationToken cancellationToken = default);
    Task<Alert?> GetToUpdateByIdAsync(int id, int tenantId, CancellationToken cancellationToken = default);
    Task<List<Alert>> GetAllAsync(int tenantId, CancellationToken cancellationToken = default);
    void Delete(Alert alert, CancellationToken cancellationToken = default);
}