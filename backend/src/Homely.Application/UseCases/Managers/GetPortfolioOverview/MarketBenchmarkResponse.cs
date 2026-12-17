namespace Homely.Application.UseCases.Managers.GetPortfolioOverview;

public sealed record MarketBenchmarkResponse(
    string City,
    int Beds,
    decimal ManagerAverageRent,
    decimal? MarketAverageRent,
    decimal? DifferencePercentage,
    int PropertiesCount);
