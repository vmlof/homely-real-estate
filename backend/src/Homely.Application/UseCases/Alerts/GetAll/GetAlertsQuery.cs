using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Alerts.GetAll;

public sealed record GetAlertsQuery : IRequest<Result<List<GetAlertResponse>>>;
