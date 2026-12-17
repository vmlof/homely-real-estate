using Homely.Application.Abstractions.Photos;
using Homely.Application.Common.DTOs;
using Homely.Application.Common.DTOs.Mappings;
using Homely.Domain.Entities;

namespace Homely.Application.UseCases.Applications.GetByTenant;

public static class TenantExtensions
{
    public static List<TenantApplicationResponse> ToTenantApplicationsResponse(
        this List<RentalApplication> applications,
        IPropertyPhotoUrlProvider storage)
    {
        return applications
            .Select(application => application.ToTenantApplicationResponse(storage))
            .ToList();
    }

    private static TenantApplicationResponse ToTenantApplicationResponse(
        this RentalApplication application,
        IPropertyPhotoUrlProvider storage)
    {
        var property = application.Property;
        var manager = property.Manager;

        return new TenantApplicationResponse(
            application.Id,
            application.ApplicationDate,
            application.PreferredMoveInDate,
            application.ApprovedAt,
            application.Status.ToString(),
            new ApplicationPropertyResponse(
                property.Id,
                property.Name,
                property.PhotoIds,
                property.GetPhotoUrls(storage),
                application.Lease?.Rent ?? application.OfferedMonthlyRent ?? property.PricePerMonth,
                property.Location.City,
                property.Location.Country),
            new ApplicationManagerContact(
                manager.Name,
                manager.User.Email,
                manager.PhoneNumber),
            ApplicationLeaseResponse.FromApplication(application),
            application.RequestedLeaseMonths,
            application.OfferedSecurityDeposit,
            application.OfferedApplicationFee);
    }
}
