using Homely.Domain.Entities;

namespace Homely.Application.Common.DTOs;

public sealed record ApplicationLeaseResponse(
    int Id,
    DateOnly StartDate,
    DateOnly EndDate)
{
    public static ApplicationLeaseResponse? FromApplication(
        RentalApplication application)
    {
        var lease = application.Lease;
        if (lease is null)
            return null;

        return new ApplicationLeaseResponse(lease.Id, lease.StartDate, lease.EndDate);
    }
}
