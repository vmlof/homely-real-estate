using Homely.Domain.Errors;
using Homely.Domain.ValueObjects;
using Xunit;

namespace Homely.Domain.UnitTests;

public sealed class ListingHealthAssessmentTests
{
    [Theory]
    [InlineData(0, "Critical")]
    [InlineData(49, "Critical")]
    [InlineData(50, "NeedsAttention")]
    [InlineData(79, "NeedsAttention")]
    [InlineData(80, "Healthy")]
    [InlineData(100, "Healthy")]
    public void DerivesStatusFromScore(int score, string expectedStatus)
    {
        var assessment = ListingHealthAssessment.Create(score, "NoMarketData", null, null, []).Value;

        Assert.Equal(score, assessment.Score);
        Assert.Equal(expectedStatus, assessment.Status);
        Assert.Null(assessment.MarketAverageRent);
        Assert.Null(assessment.PriceDifferencePercentage);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void RejectsScoresOutsideTheValidRange(int score)
    {
        var result = ListingHealthAssessment.Create(score, "NoMarketData", null, null, []);

        Assert.Equal(PropertyErrors.InvalidListingHealthScore, result.Error);
    }

    [Theory]
    [InlineData("BelowMarket")]
    [InlineData("Competitive")]
    [InlineData("AboveMarket")]
    public void PreservesMarketData(string positioning)
    {
        var assessment = ListingHealthAssessment.Create(80, positioning, 2000m, 5m, []).Value;

        Assert.Equal(positioning, assessment.PricePositioning);
        Assert.Equal(2000m, assessment.MarketAverageRent);
        Assert.Equal(5m, assessment.PriceDifferencePercentage);
    }

    [Fact]
    public void RejectsUnknownPricePositioning()
    {
        var result = ListingHealthAssessment.Create(80, "Unknown", null, null, []);

        Assert.Equal(PropertyErrors.InvalidListingPricePositioning, result.Error);
    }

    [Fact]
    public void RejectsMissingRecommendations()
    {
        var result = ListingHealthAssessment.Create(80, "NoMarketData", null, null, null!);

        Assert.Equal(PropertyErrors.InvalidListingHealthRecommendations, result.Error);
    }

    [Fact]
    public void TakesAReadOnlySnapshotOfRecommendations()
    {
        string[] recommendations = ["Add photos.", "Improve the description."];
        var assessment = ListingHealthAssessment.Create(50, "NoMarketData", null, null, recommendations).Value;

        recommendations[0] = "Changed externally.";

        Assert.Equal(new[] { "Add photos.", "Improve the description." }, assessment.Recommendations);
    }
}
