using Homely.Domain.Common;
using Homely.Domain.Enums;
using MediatR;

namespace Homely.Application.UseCases.Properties.GetAll;

public sealed record GetPropertiesQuery(
    List<int>? FavoriteIds,
    decimal? PriceMin,
    decimal? PriceMax,
    int? Beds,
    int? Baths,
    PropertyType? PropertyType,
    int? SquareFeetMin,
    int? SquareFeetMax,
    Amenity[]? Amenities,
    DateTime? AvailableFrom,
    double? Latitude,
    double? Longitude
) : IRequest<Result<GetPropertiesResponse>>;