using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Xunit;

namespace Homely.Domain.UnitTests;

public sealed class ListingHealthTests
{
    private static readonly DateTimeOffset PostedAt = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0, 39, 1, 1, 0, 0, 0, 37, 7)]
    [InlineData(1, 40, 2, 1, 1, 0, 0, 57, 7)]
    [InlineData(2, 119, 2, 1, 2, 0, 0, 57, 7)]
    [InlineData(3, 120, 3, 2, 3, 1, 1, 93, 1)]
    [InlineData(4, 120, 3, 2, 3, 1, 1, 93, 1)]
    [InlineData(5, 120, 3, 2, 3, 1, 1, 100, 0)]
    public void ListingHealthScoresCompletenessAndEngagementWithoutMarketData(
        int photos, int descriptionLength, int amenities, int highlights, int favorites, int applications, int reviews,
        int expectedScore, int expectedRecommendations)
    {
        var property = CreateProperty(photoCount: photos, description: new string('d', descriptionLength),
            amenityCount: amenities, highlightCount: highlights).Value;

        var assessment = property.EvaluateListingHealth(null, applications, favorites, reviews);

        Assert.Equal(expectedScore, assessment.Score);
        Assert.Equal(expectedRecommendations, assessment.Recommendations.Count);
        Assert.Equal("NoMarketData", assessment.PricePositioning);
        Assert.Null(assessment.MarketAverageRent);
        Assert.Null(assessment.PriceDifferencePercentage);
    }

    [Theory]
    [InlineData(899, "BelowMarket", -10.1, 100)]
    [InlineData(900, "Competitive", -10, 100)]
    [InlineData(1050, "Competitive", 5, 100)]
    [InlineData(1051, "AboveMarket", 5.1, 90)]
    [InlineData(1150, "AboveMarket", 15, 90)]
    [InlineData(1151, "AboveMarket", 15.1, 80)]
    public void ListingHealthAppliesMarketPositioningThresholds(
        int rent, string expectedPositioning, double difference, int expectedScore)
    {
        var property = CreateProperty(photoCount: 5, description: new string('d', 120), amenityCount: 3,
            highlightCount: 2, pricePerMonth: rent).Value;

        var assessment = property.EvaluateListingHealth(1000m, 1, 3, 1);

        Assert.Equal(expectedPositioning, assessment.PricePositioning);
        Assert.Equal(1000m, assessment.MarketAverageRent);
        Assert.Equal((decimal)difference, assessment.PriceDifferencePercentage);
        Assert.Equal(expectedScore, assessment.Score);
        if (expectedPositioning == "AboveMarket")
            Assert.Contains("lowering the monthly rent", Assert.Single(assessment.Recommendations));
        else
            Assert.Empty(assessment.Recommendations);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void ListingHealthTreatsNonPositiveMarketRentsAsMissing(int marketAverageRent)
    {
        var property = CreateProperty().Value;

        var assessment = property.EvaluateListingHealth(marketAverageRent, 0, 0, 0);

        Assert.Equal("NoMarketData", assessment.PricePositioning);
        Assert.Null(assessment.MarketAverageRent);
        Assert.Null(assessment.PriceDifferencePercentage);
        Assert.Equal(property.EvaluateListingHealth(null, 0, 0, 0).Score, assessment.Score);
    }

    [Fact]
    public void UpdatingTheBaseRentReportsOnlyReductionsAndPreservesLeaseOffers()
    {
        var property = CreateProperty(sixMonthRent: 1400m, twelveMonthRent: 1300m).Value;

        Assert.True(property.UpdatePricePerMonth(0.01m).Value);
        Assert.Equal(0.01m, property.PricePerMonth);
        Assert.False(property.UpdatePricePerMonth(9999999999999999.99m).Value);
        Assert.False(property.UpdatePricePerMonth(9999999999999999.99m).Value);
        Assert.Equal(9999999999999999.99m, property.PricePerMonth);
        Assert.Equal(1400m, property.SixMonthRent);
        Assert.Equal(1300m, property.TwelveMonthRent);
    }

    [Fact]
    public void RejectsInvalidRentsWithoutChangingTheProperty()
    {
        var property = CreateProperty().Value;

        foreach (var invalidRent in new[] { -1m, 0m, 1200.001m, 10000000000000000m })
        {
            Assert.Equal(PropertyErrors.InvalidPricePerMonth, property.UpdatePricePerMonth(invalidRent).Error);
            Assert.Equal(1200m, property.PricePerMonth);
        }
    }

    private static Result<Property> CreateProperty(
        int photoCount = 0, string name = "Garden Apartment", string description = "Description",
        int amenityCount = 1, int highlightCount = 1, decimal pricePerMonth = 1200m,
        decimal? sixMonthRent = null, decimal? twelveMonthRent = null)
    {
        var location = Location.Create("Main Street", "Austin", "TX", "US", "78701", 30, -97).Value;
        var photos = Enumerable.Range(0, photoCount).Select(_ => Guid.NewGuid()).ToArray();
        var amenities = Enum.GetValues<Amenity>().Take(amenityCount).ToArray();
        var highlights = Enum.GetValues<HighLight>().Take(highlightCount).ToArray();
        return Property.Create(name, description, pricePerMonth, 900, 40, false, false, 2, 1, 650,
            PropertyType.Apartment, amenities, highlights, photos, location, 1, PostedAt, sixMonthRent, twelveMonthRent);
    }
}
