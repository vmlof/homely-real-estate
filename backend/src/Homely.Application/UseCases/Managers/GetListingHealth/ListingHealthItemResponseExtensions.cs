using Homely.Domain.Repositories;
using Homely.Domain.ValueObjects;

namespace Homely.Application.UseCases.Managers.GetListingHealth;

internal static class ListingHealthItemResponseExtensions
{
    public static ListingHealthItemResponse ToListingHealthItemResponse(
        this PropertyMarketSnapshot snapshot, ListingHealthAssessment assessment)
    {
        var property = snapshot.Property;
        return new ListingHealthItemResponse(property.Id, property.Name, snapshot.City, property.Beds,
            property.PricePerMonth, snapshot.PendingApplicationsCount, snapshot.FavoritesCount,
            snapshot.ReviewsCount, assessment.Score, assessment.Status, assessment.PricePositioning,
            assessment.MarketAverageRent, assessment.PriceDifferencePercentage, assessment.Recommendations);
    }
}
