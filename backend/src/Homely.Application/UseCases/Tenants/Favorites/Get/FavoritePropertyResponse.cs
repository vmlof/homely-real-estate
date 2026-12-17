using Homely.Application.Common.DTOs;
using Homely.Domain.Enums;

namespace Homely.Application.UseCases.Tenants.Favorites.Get;

public sealed record FavoritePropertyResponse(
    int Id,
    string Name,
    string Description,
    decimal PricePerMonth,
    decimal SecurityDeposit,
    decimal ApplicationFee,
    IReadOnlyCollection<string> PhotoUrls,
    IReadOnlyCollection<string> Amenities,
    IReadOnlyCollection<string> HighLights,
    bool IsPetsAllowed,
    bool IsParkingIncluded,
    int Beds,
    float Baths,
    int SquareFeet,
    PropertyType PropertyType,
    DateTime PostedDate,
    float? AverageRating,
    int? NumberOfReviews,
    LocationResponse Location,
    decimal? SixMonthRent,
    decimal? TwelveMonthRent,
    DateOnly? AvailableFrom,
    int ReviewsCount)
{
    internal FavoritePropertyResponse(PropertyResponse property, DateOnly? availableFrom)
        : this(property.Id, property.Name, property.Description, property.PricePerMonth, property.SecurityDeposit,
            property.ApplicationFee, property.PhotoUrls, property.Amenities, property.HighLights,
            property.IsPetsAllowed, property.IsParkingIncluded, property.Beds, property.Baths, property.SquareFeet,
            property.PropertyType, property.PostedDate, property.AverageRating, property.NumberOfReviews,
            property.Location, property.SixMonthRent, property.TwelveMonthRent, availableFrom,
            property.NumberOfReviews ?? 0)
    {
    }
}