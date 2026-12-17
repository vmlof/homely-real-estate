using Homely.Application.Common.DTOs;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Entities;

namespace Homely.Application.Common.DTOs.Mappings;

public static class PropertyExtensions
{
    public static List<PropertyResponse> ToPropertiesResponse(this List<Property> properties,
        IPropertyPhotoUrlProvider storage)
    {
        return properties.Select(property => property.ToPropertyResponse(storage)).ToList();
    }

    public static PropertyResponse ToPropertyResponse(this Property property, IPropertyPhotoUrlProvider storage)
    {
        return new PropertyResponse(
            property.Id,
            property.Name,
            property.Description,
            property.PricePerMonth,
            property.SecurityDeposit,
            property.ApplicationFee,
            property.GetPhotoUrls(storage),
            property.Amenities.Select(amenity => amenity.ToString()).ToArray(),
            property.HighLights.Select(highlight => highlight.ToString()).ToArray(),
            property.IsPetsAllowed,
            property.IsParkingIncluded,
            property.Beds,
            property.Baths,
            property.SquareFeet,
            property.PropertyType,
            property.PostedDate,
            property.AverageRating,
            property.NumberOfReviews,
            property.Location.ToLocationResponse(),
            property.SixMonthRent,
            property.TwelveMonthRent
        );
    }

    internal static string[] GetPhotoUrls(this Property property, IPropertyPhotoUrlProvider storage)
    {
        return property.PhotoIds.Select(storage.GetPreSignedUrl).ToArray();
    }

    public static LocationResponse ToLocationResponse(this Location location)
    {
        return new LocationResponse(
            location.Address,
            location.City,
            location.State,
            location.Country,
            location.PostalCode,
            location.Coordinates
        );
    }
}
