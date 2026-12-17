using Homely.Application.UseCases.Alerts;
using Homely.Domain.Entities;

namespace Homely.Application.Common.DTOs.Mappings;

public static class AlertExtensions
{
    public static GetAlertResponse ToGetAlertResponse(this Alert alert)
    {
        return new GetAlertResponse(
            alert.Id,
            alert.City,
            alert.MaxMonthlyRent,
            alert.MinimumBedRooms,
            alert.IsPetAllowed,
            alert.IsParkingIncluded,
            alert.Email,
            alert.IsActive,
            alert.Frequency);
    }

    public static List<GetAlertResponse> ToGetAlertsResponse(this List<Alert> alerts)
    {
        return alerts.Select(alert => alert.ToGetAlertResponse()).ToList();
    }
}
