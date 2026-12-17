using Homely.Domain.Common;
using Homely.Domain.Enums;
using MediatR;

namespace Homely.Application.UseCases.Alerts.Update;

public sealed record UpdateAlertCommand(
    int Id,
    string City,
    decimal MaxMonthlyRent,
    int MinimumBedRooms,
    bool IsPetAllowed,
    bool IsParkingIncluded,
    AlertFrequency Frequency,
    string Email) : IRequest<Result>;
