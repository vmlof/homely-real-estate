using Homely.Application.UseCases.Tenants.GetResidenceDetail;
using Homely.Application.Common.DTOs;
using Homely.Application.Abstractions.Photos;
using Homely.Application.UseCases.Tenants.GetResidences;
using Homely.Domain.Entities;
using Homely.Domain.Enums;

namespace Homely.Application.Common.DTOs.Mappings;

public static class LeaseExtensions
{
    public static List<LeaseResponse> ToLeaseResponse(this List<Lease> leases)
    {
        return leases.Select(l => new LeaseResponse(
            l.Id,
            l.StartDate,
            l.EndDate,
            l.Rent,
            l.Deposit,
            l.PropertyId,
            l.TenantId)).ToList();
    }

    public static List<LeaseOverview> ToLeaseOverview(this List<Lease> leases)
    {
        return leases.Select(l => new LeaseOverview(
            l.Id,
            new TenantOverview(l.Tenant.User.Email, l.Tenant.Name, l.Tenant.PhoneNumber),
            l.StartDate,
            l.EndDate,
            l.Rent)
        ).ToList();
    }

    private static Lease SelectMostRelevant(IEnumerable<Lease> leases, DateOnly date)
    {
        var active = leases.FirstOrDefault(lease => lease.IsActiveOn(date));
        if (active is not null)
            return active;

        var upcoming = leases
            .Where(lease => lease.GetStatusOn(date) == LeaseStatus.Upcoming)
            .OrderBy(lease => lease.StartDate)
            .ThenBy(lease => lease.Id)
            .FirstOrDefault();

        return upcoming ?? leases
            .OrderByDescending(lease => lease.EndDate)
            .ThenBy(lease => lease.Id)
            .First();
    }

    public static List<ResidenceResponse> ToResidencesResponse(this IEnumerable<Lease> leases, DateOnly today,
        IPropertyPhotoUrlProvider storage)
    {
        return leases
            .OrderByDescending(lease => lease.StartDate)
            .ThenBy(lease => lease.Id)
            .GroupBy(lease => lease.PropertyId)
            .Select(group => SelectMostRelevant(group, today)
                .ToResidenceResponse(today, storage,
                    group.Any(lease => lease.HasStartedOn(today))))
            .ToList();
    }

    private static ResidenceResponse ToResidenceResponse(this Lease lease, DateOnly today,
        IPropertyPhotoUrlProvider storage, bool canWriteReview)
    {
        return new ResidenceResponse(
            lease.Id,
            lease.StartDate,
            lease.EndDate,
            lease.GetStatusOn(today).ToString(),
            canWriteReview,
            lease.Rent,
            lease.Property.ToPropertyResponse(storage));
    }

    public static ResidenceDetail ToResidenceDetail(this Lease lease, DateOnly today,
        IPropertyPhotoUrlProvider storage, bool canWriteReview) =>
        new(lease.ToResidenceResponse(today, storage, canWriteReview));
}
