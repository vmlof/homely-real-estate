namespace Homely.Application.UseCases.Managers.GetPortfolioOverview;

public sealed record PortfolioOverviewResponse(
    PortfolioSummaryResponse Summary,
    ApplicationFunnelResponse ApplicationFunnel,
    IReadOnlyList<ExpiringLeaseResponse> ExpiringLeases,
    IReadOnlyList<MarketBenchmarkResponse> MarketBenchmarks);
