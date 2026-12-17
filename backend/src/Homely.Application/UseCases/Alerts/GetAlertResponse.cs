namespace Homely.Application.UseCases.Alerts;

using Homely.Domain.Enums;

public sealed record GetAlertResponse(
    int Id,
    string City,
    decimal MaxMonthlyRent,
    int MinimumBedRooms,
    bool IsPetAllowed,
    bool IsParkingIncluded,
    string Email,
    bool IsActive,
    AlertFrequency Frequency);
