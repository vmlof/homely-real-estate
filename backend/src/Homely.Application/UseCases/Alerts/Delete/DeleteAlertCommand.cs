using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Alerts.Delete;

public sealed record DeleteAlertCommand(int Id) : IRequest<Result>;
