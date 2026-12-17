using Homely.Domain.Entities;
using Homely.Domain.Enums;

namespace Homely.Application.Common.DTOs;

public sealed record PropertyResponse(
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
    decimal? TwelveMonthRent);

public sealed record LocationResponse(
    string Address,
    string City,
    string State,
    string Country,
    string PostalCode,
    Coordinate Coordinates
);
