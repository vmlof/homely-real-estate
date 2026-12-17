using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Managers.GetPortfolioOverview;

public sealed class GetManagerPortfolioOverviewHandler(
    ICurrentUser currentUser,
    IManagerRepository managerRepository,
    IPropertyRepository propertyRepository,
    ILeaseRepository leaseRepository,
    IRentalApplicationRepository applicationRepository,
    TimeProvider timeProvider)
    : IRequestHandler<GetManagerPortfolioOverviewQuery, Result<PortfolioOverviewResponse>>
{
    public async Task<Result<PortfolioOverviewResponse>> Handle(
        GetManagerPortfolioOverviewQuery request, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return UserErrors.Unauthorized;

        var manager = await managerRepository.GetUserByIdAsync(currentUser.UserId, cancellationToken);
        if (manager is null)
            return ManagerErrors.NotFound;

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var portfolio = await propertyRepository.GetManagerPropertyRentsAsync(currentUser.UserId, cancellationToken);
        var reviews = await propertyRepository.GetManagerReviewTotalsAsync(currentUser.UserId, cancellationToken);
        var active = await leaseRepository.GetManagerActiveLeaseTotalsAsync(currentUser.UserId, today, cancellationToken);
        var expirations = await leaseRepository.GetManagerLeaseEndDetailsAsync(
            currentUser.UserId, today, today.AddDays(60), cancellationToken);
        var counts = await applicationRepository.CountByStatusForManagerAsync(currentUser.UserId, cancellationToken);

        var bedCounts = portfolio.Select(property => property.Beds).Distinct().ToArray();
        var market = bedCounts.Length == 0
            ? Array.Empty<PropertyRent>()
            : await propertyRepository.GetMarketRentsByBedsAsync(bedCounts, cancellationToken);

        var summary = new PortfolioSummaryResponse(
            portfolio.Count,
            active.OccupiedProperties,
            portfolio.Count - active.OccupiedProperties,
            Percentage(active.OccupiedProperties, portfolio.Count),
            active.MonthlyRent,
            portfolio.Sum(property => property.MonthlyRent),
            reviews.Count == 0 ? null : Math.Round((decimal)reviews.RatingSum / reviews.Count, 2,
                MidpointRounding.AwayFromZero),
            reviews.Count);

        var pending = counts.GetValueOrDefault(ApplicationStatus.Pending);
        var approved = counts.GetValueOrDefault(ApplicationStatus.Approved);
        var denied = counts.GetValueOrDefault(ApplicationStatus.Denied);
        var decided = approved + denied;

        var funnel = new ApplicationFunnelResponse(
            pending, approved, denied, pending + decided, Percentage(approved, decided));

        var expiringLeases = expirations
            .OrderBy(lease => lease.EndDate)
            .ThenBy(lease => lease.LeaseId)
            .Select(lease => new ExpiringLeaseResponse(
                lease.LeaseId, lease.PropertyId, lease.PropertyName, lease.TenantName,
                lease.MonthlyRent, lease.EndDate, lease.EndDate.DayNumber - today.DayNumber))
            .ToList().AsReadOnly();

        var benchmarks = BuildBenchmarks(portfolio, market);
        return new PortfolioOverviewResponse(summary, funnel, expiringLeases, benchmarks);
    }

    private static IReadOnlyList<MarketBenchmarkResponse> BuildBenchmarks(
        IReadOnlyList<PropertyRent> portfolio, IReadOnlyList<PropertyRent> market)
    {
        var marketByCity = market.ToLookup(
            property => property.City.Trim(), StringComparer.OrdinalIgnoreCase);

        return portfolio
            .GroupBy(property => property.City.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderBy(city => city.Key, StringComparer.OrdinalIgnoreCase)
            .SelectMany(city => city.GroupBy(property => property.Beds)
                .OrderBy(group => group.Key)
                .Select(group =>
                {
                    var managerAverage = group.Average(property => property.MonthlyRent);
                    var marketAverage = marketByCity[city.Key]
                        .Where(property => property.Beds == group.Key)
                        .Average(property => (decimal?)property.MonthlyRent);
                    decimal? difference = marketAverage is > 0
                        ? Percentage(managerAverage - marketAverage.Value, marketAverage.Value)
                        : null;

                    return new MarketBenchmarkResponse(
                        city.Key, group.Key, managerAverage, marketAverage, difference, group.Count());
                }))
            .ToList().AsReadOnly();
    }

    private static decimal Percentage(decimal numerator, decimal denominator) =>
        denominator == 0
            ? 0m
            : Math.Round(100m * numerator / denominator, 1, MidpointRounding.AwayFromZero);
}
