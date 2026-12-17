using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Properties.Monitoring.GetDueReports;

public sealed class GetDuePropertyMonitoringReportsHandler(
    IPropertyMonitoringRepository properties,
    PropertyMonitoringSchedule schedule,
    TimeProvider timeProvider) : IRequestHandler<GetDuePropertyMonitoringReportsQuery, IReadOnlyList<int>>
{
    public Task<IReadOnlyList<int>> Handle(
        GetDuePropertyMonitoringReportsQuery request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        return properties.GetDuePropertyIdsAsync(now, now - schedule.ReportFrequency,
            PropertyMonitoringSchedule.BatchSize, cancellationToken);
    }
}
