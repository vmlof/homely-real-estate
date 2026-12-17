using Homely.Api.Common.Adapters;
using Homely.Application.UseCases.Properties.Create;

namespace Homely.Api.Contracts.Properties;

internal static class CreatePropertyFormRequestExtensions
{
    public static CreatePropertyCommand ToCommand(this CreatePropertyFormRequest request)
    {
        return new CreatePropertyCommand(
            Name: request.Name,
            Description: request.Description,
            PricePerMonth: request.PricePerMonth,
            SecurityDeposit: request.SecurityDeposit,
            ApplicationFee: request.ApplicationFee,
            IsPetsAllowed: request.IsPetsAllowed,
            IsParkingIncluded: request.IsParkingIncluded,
            Beds: request.Beds,
            Baths: request.Baths,
            SquareFeet: request.SquareFeet,
            PropertyType: request.PropertyType,
            Amenities: request.Amenities,
            Highlights: request.Highlights,
            Address: request.Address,
            City: request.City,
            State: request.State,
            Country: request.Country,
            PostalCode: request.PostalCode,
            Latitude: request.Latitude,
            Longitude: request.Longitude,
            Photos: request.Photos
                .Select(photo => new FormUploadedFile(photo))
                .ToArray(),
            SixMonthRent: request.SixMonthRent,
            TwelveMonthRent: request.TwelveMonthRent);
    }
}
