using MediatR;

namespace Homely.Application.UseCases.Alerts.Delivery;

public sealed record SendPropertyAlertCommand(int AlertId) : IRequest;
