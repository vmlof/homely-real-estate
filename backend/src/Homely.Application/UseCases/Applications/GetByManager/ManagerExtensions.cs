using Homely.Application.Abstractions.Photos;
using Homely.Application.Common.DTOs;
using Homely.Application.Common.DTOs.Mappings;
using Homely.Domain.Entities;

namespace Homely.Application.UseCases.Applications.GetByManager;

public static class ManagerExtensions
{
    public static List<ManagerApplicationResponse> ToManagerApplicationsResponse(
        this List<RentalApplication> applications,
        IPropertyPhotoUrlProvider storage)
    {
        return applications
            .Select(application => application.ToManagerApplicationResponse(storage))
            .ToList();
    }

    public static ManagerApplicationResponse ToManagerApplicationResponse(
        this RentalApplication application,
        IPropertyPhotoUrlProvider storage)
    {
        var property = application.Property;

        return new ManagerApplicationResponse(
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
            new ApplicantContact(
                application.Name,
                application.Email,
                application.PhoneNumber),
            application.Message,
            ApplicationLeaseResponse.FromApplication(application),
            application.RequestedLeaseMonths,
            application.OfferedSecurityDeposit,
            application.OfferedApplicationFee);
    }
}
