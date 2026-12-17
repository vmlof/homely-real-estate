using Homely.Domain.Repositories;

namespace Homely.Application.UseCases.Properties.GetAll;

public static class PropertiesQueryExtensions
{
    public static PropertySearchFilters ToSearchFilters(this GetPropertiesQuery query)
    {
        return new PropertySearchFilters(
            query.FavoriteIds,
            query.PriceMin,
            query.PriceMax,
            query.Beds,
            query.Baths,
            query.PropertyType,
            query.SquareFeetMin,
            query.SquareFeetMax,
            query.Amenities,
            query.AvailableFrom,
            query.Latitude,
            query.Longitude);
    }
}