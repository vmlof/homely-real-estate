using Homely.Domain.Entities;

namespace Homely.Domain.Repositories;

public interface IPropertyMonitoringRepository
{
    Task<IReadOnlyList<int>> GetDuePropertyIdsAsync(
        DateTimeOffset now, DateTimeOffset threshold, int limit, CancellationToken cancellationToken);

    Task<Property?> GetForMonitoringReportAsync(int propertyId, CancellationToken cancellationToken);
}