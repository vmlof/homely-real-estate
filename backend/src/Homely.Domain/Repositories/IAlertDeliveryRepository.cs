using Homely.Domain.Entities;

namespace Homely.Domain.Repositories;

public interface IAlertDeliveryRepository
{
    Task<IReadOnlyList<int>> GetDueIdsAsync(int afterId, int limit, DateTime nowUtc,
        CancellationToken cancellationToken);

    Task<Alert?> GetForDeliveryAsync(int id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Property>> FindUnsentMatchesAsync(Alert alert, DateOnly today, int limit,
        CancellationToken cancellationToken);

    Task<bool> TryReserveAsync(Alert alert, Guid reservationId, DateTime nowUtc, DateTime expiresUtc,
        CancellationToken cancellationToken);

    Task<Alert?> GetReservedAsync(Alert alert, Guid reservationId, DateTime expiresAfterUtc,
        CancellationToken cancellationToken);

    void RecordDelivery(int alertId, IReadOnlyList<Property> properties);
}