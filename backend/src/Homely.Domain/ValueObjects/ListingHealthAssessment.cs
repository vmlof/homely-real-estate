using Homely.Domain.Common;
using Homely.Domain.Errors;

namespace Homely.Domain.ValueObjects;

public sealed class ListingHealthAssessment
{
    public const string BelowMarket = "BelowMarket";
    public const string Competitive = "Competitive";
    public const string AboveMarket = "AboveMarket";
    public const string NoMarketData = "NoMarketData";

    private ListingHealthAssessment(int score, string pricePositioning, decimal? marketAverageRent,
        decimal? priceDifferencePercentage, IReadOnlyList<string> recommendations)
    {
        Score = score;
        PricePositioning = pricePositioning;
        MarketAverageRent = marketAverageRent;
        PriceDifferencePercentage = priceDifferencePercentage;
        Recommendations = recommendations;
    }

    public int Score { get; }
    public string Status => Score switch
    {
        >= 80 => "Healthy",
        >= 50 => "NeedsAttention",
        _ => "Critical"
    };

    public string PricePositioning { get; }
    public decimal? MarketAverageRent { get; }
    public decimal? PriceDifferencePercentage { get; }
    public IReadOnlyList<string> Recommendations { get; }

    public static Result<ListingHealthAssessment> Create(int score, string pricePositioning,
        decimal? marketAverageRent, decimal? priceDifferencePercentage, IReadOnlyList<string> recommendations)
    {
        if (score is < 0 or > 100)
            return Result<ListingHealthAssessment>.Failure(PropertyErrors.InvalidListingHealthScore);

        if (pricePositioning is not (BelowMarket or Competitive or AboveMarket or NoMarketData))
            return Result<ListingHealthAssessment>.Failure(PropertyErrors.InvalidListingPricePositioning);

        if (recommendations is null)
            return Result<ListingHealthAssessment>.Failure(PropertyErrors.InvalidListingHealthRecommendations);

        var assessment = new ListingHealthAssessment(score, pricePositioning, marketAverageRent,
            priceDifferencePercentage, Array.AsReadOnly(recommendations.ToArray()));
        return Result<ListingHealthAssessment>.Success(assessment);
    }
}
