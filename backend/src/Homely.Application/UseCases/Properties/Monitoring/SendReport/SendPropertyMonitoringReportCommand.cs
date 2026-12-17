using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Properties.Monitoring.SendReport;

public sealed record SendPropertyMonitoringReportCommand(int PropertyId) : IRequest<Result>;
