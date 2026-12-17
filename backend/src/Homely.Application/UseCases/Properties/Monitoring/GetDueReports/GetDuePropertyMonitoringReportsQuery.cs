using MediatR;

namespace Homely.Application.UseCases.Properties.Monitoring.GetDueReports;

public sealed record GetDuePropertyMonitoringReportsQuery : IRequest<IReadOnlyList<int>>;
