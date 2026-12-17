namespace Homely.Application.UseCases.Managers.GetPortfolioOverview;

public sealed record PortfolioSummaryResponse(
    int TotalProperties,
    int OccupiedProperties,
    int VacantProperties,
    decimal OccupancyRatePercentage,
    decimal MonthlyRecurringRevenue,
    decimal PotentialMonthlyRevenue,
    decimal? AveragePortfolioRating,
    int TotalReviews);
