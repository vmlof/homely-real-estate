using Homely.Domain.Enums;

namespace Homely.Api.Contracts.Alerts;

public sealed record UpdateAlertRequest(
    string City,
    decimal MaxMonthlyRent,
    int MinimumBedRooms,
    bool IsPetAllowed,
    bool IsParkingIncluded,
    AlertFrequency Frequency,
    string Email);
