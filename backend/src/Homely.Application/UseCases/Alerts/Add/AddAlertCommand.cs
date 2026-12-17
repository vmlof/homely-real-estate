using Homely.Domain.Common;
using Homely.Domain.Enums;
using MediatR;

namespace Homely.Application.UseCases.Alerts.Add;

public sealed record AddAlertCommand(
    string City,
    decimal MaxMonthlyRent,
    int MinimumBedRooms,
    bool IsPetAllowed,
    bool IsParkingIncluded,
    AlertFrequency Frequency,
    string Email) : IRequest<Result<GetAlertResponse>>;
