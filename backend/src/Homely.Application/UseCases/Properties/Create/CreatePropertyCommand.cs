using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Enums;
using MediatR;

namespace Homely.Application.UseCases.Properties.Create;

public sealed record CreatePropertyCommand(
    string Name,
    string Description,
    decimal PricePerMonth,
    decimal SecurityDeposit,
    decimal ApplicationFee,
    bool IsPetsAllowed,
    bool IsParkingIncluded,
    int Beds,
    float Baths,
    int SquareFeet,
    PropertyType PropertyType,
    Amenity[] Amenities,
    HighLight[] Highlights,
    string Address,
    string City,
    string State,
    string Country,
    string PostalCode,
    double? Latitude,
    double? Longitude,
    IReadOnlyCollection<IUploadedFile> Photos,
    decimal? SixMonthRent = null,
    decimal? TwelveMonthRent = null
) : IRequest<Result<int>>;
