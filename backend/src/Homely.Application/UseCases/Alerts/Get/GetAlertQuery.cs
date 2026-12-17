using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Alerts.Get;

public sealed record GetAlertQuery(int Id) : IRequest<Result<GetAlertResponse>>;
