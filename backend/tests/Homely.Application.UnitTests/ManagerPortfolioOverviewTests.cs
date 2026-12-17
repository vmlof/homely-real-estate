using Homely.Application.Abstractions;
using Homely.Application.UseCases.Managers.GetPortfolioOverview;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using Xunit;

namespace Homely.Application.UnitTests;

public sealed class ManagerPortfolioOverviewTests
{
    private const int ManagerUserId = 44;
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 2, 13, 0, TimeSpan.Zero);
    private static readonly DateOnly Today = DateOnly.FromDateTime(Now.UtcDateTime);

    [Fact]
    public async Task SummarizesOccupancyRevenueAndIndividualReviews()
    {
        var store = new PortfolioStore
        {
            Portfolio = [new("Austin", 2, 1000m), new("Austin", 2, 1400m)],
            ActiveLeases = new(1, 1250m),
            Reviews = new(8, 25)
        };

        var result = await CreateHandler(store).Handle(new(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(new PortfolioSummaryResponse(2, 1, 1, 50m, 1250m, 2400m, 3.13m, 8), result.Value.Summary);
    }

    [Fact]
    public async Task ApprovalRateUsesDecisionsAndKeepsPendingInTheTotal()
    {
        var store = new PortfolioStore
        {
            ApplicationCounts = new Dictionary<ApplicationStatus, int>
            {
                [ApplicationStatus.Pending] = 5,
                [ApplicationStatus.Approved] = 2,
                [ApplicationStatus.Denied] = 1
            }
        };

        var result = await CreateHandler(store).Handle(new(), CancellationToken.None);

        Assert.Equal(new ApplicationFunnelResponse(5, 2, 1, 8, 66.7m), result.Value.ApplicationFunnel);
    }

    [Fact]
    public async Task RadarRequestsSixtyDaysAndReturnsSignedDaysInOrder()
    {
        var store = new PortfolioStore
        {
            LeaseEnds =
            [
                new(20, 2, "Oak House", "Alex", 1200m, Today.AddDays(60)),
                new(10, 1, "Elm House", "Taylor", 950m, Today.AddDays(-5)),
                new(30, 3, "Cedar House", "Jordan", 1450m, Today)
            ]
        };

        var result = await CreateHandler(store).Handle(new(), CancellationToken.None);

        Assert.Equal(new[] { 10, 30, 20 }, result.Value.ExpiringLeases.Select(lease => lease.LeaseId));
        Assert.Equal(new[] { -5, 0, 60 }, result.Value.ExpiringLeases.Select(lease => lease.DaysRemaining));
        Assert.Equal(new ExpiringLeaseResponse(20, 2, "Oak House", "Alex", 1200m, Today.AddDays(60), 60),
            result.Value.ExpiringLeases[2]);
    }

    [Fact]
    public async Task BenchmarkCombinesCityVariantsAndSeparatesBedroomCounts()
    {
        var store = new PortfolioStore
        {
            Portfolio = [new("Austin", 2, 1400m), new(" AUSTIN ", 2, 1600m)],
            Market =
            [
                new("Austin", 2, 1400m), new("austin", 2, 1600m), new(" AUSTIN ", 2, 750m),
                new("Austin", 3, 2400m), new("Dallas", 2, 800m)
            ]
        };

        var result = await CreateHandler(store).Handle(new(), CancellationToken.None);

        Assert.Equal(new[] { 2 }, store.RequestedBedCounts);
        Assert.Equal(new MarketBenchmarkResponse("Austin", 2, 1500m, 1250m, 20m, 2),
            Assert.Single(result.Value.MarketBenchmarks));
    }

    [Fact]
    public async Task EmptyPortfolioAndUndecidedApplicationsHaveDefinedTotals()
    {
        var store = new PortfolioStore
        {
            ApplicationCounts = new Dictionary<ApplicationStatus, int> { [ApplicationStatus.Pending] = 3 }
        };

        var result = await CreateHandler(store).Handle(new(), CancellationToken.None);

        Assert.Equal(new PortfolioSummaryResponse(0, 0, 0, 0m, 0m, 0m, null, 0), result.Value.Summary);
        Assert.Equal(new ApplicationFunnelResponse(3, 0, 0, 3, 0m), result.Value.ApplicationFunnel);
        Assert.Empty(result.Value.ExpiringLeases);
        Assert.Empty(result.Value.MarketBenchmarks);
        Assert.Null(store.RequestedBedCounts);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RequiresAuthenticationAndAManagerProfile(bool isAuthenticated)
    {
        var store = new PortfolioStore { ManagerExists = false };

        var result = await CreateHandler(store, isAuthenticated).Handle(new(), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(isAuthenticated ? ManagerErrors.NotFound : UserErrors.Unauthorized, result.Error);
        Assert.Equal(isAuthenticated, store.ManagerLookedUp);
        Assert.False(store.PortfolioLoaded);
    }

    private static GetManagerPortfolioOverviewHandler CreateHandler(PortfolioStore store, bool isAuthenticated = true) =>
        new(new CurrentUser(isAuthenticated), store, store, store, store, new FixedClock());

    private sealed class CurrentUser(bool isAuthenticated) : ICurrentUser
    {
        public int UserId => ManagerUserId;
        public string Email => "manager@example.com";
        public bool IsAuthenticated => isAuthenticated;
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class PortfolioStore : IManagerRepository, IPropertyRepository, ILeaseRepository,
        IRentalApplicationRepository
    {
        public bool ManagerExists { get; init; } = true;
        public IReadOnlyList<PropertyRent> Portfolio { get; init; } = [];
        public IReadOnlyList<PropertyRent> Market { get; init; } = [];
        public ReviewTotals Reviews { get; init; } = new(0, 0);
        public ActiveLeaseTotals ActiveLeases { get; init; } = new(0, 0m);
        public IReadOnlyList<LeaseEndDetails> LeaseEnds { get; init; } = [];
        public IReadOnlyDictionary<ApplicationStatus, int> ApplicationCounts { get; init; } =
            new Dictionary<ApplicationStatus, int>();
        public bool ManagerLookedUp { get; private set; }
        public bool PortfolioLoaded { get; private set; }
        public int[]? RequestedBedCounts { get; private set; }

        public Task<Manager?> GetUserByIdAsync(int id, CancellationToken cancellationToken)
        {
            Assert.Equal(ManagerUserId, id);
            ManagerLookedUp = true;
            return Task.FromResult(ManagerExists ? Manager.Create(id, "Manager", "2125550148").Value : null);
        }

        public Task<IReadOnlyList<PropertyRent>> GetManagerPropertyRentsAsync(int managerUserId, CancellationToken ct)
        {
            Assert.Equal(ManagerUserId, managerUserId);
            PortfolioLoaded = true;
            return Task.FromResult(Portfolio);
        }

        public Task<IReadOnlyList<PropertyRent>> GetMarketRentsByBedsAsync(int[] bedCounts, CancellationToken ct)
        {
            RequestedBedCounts = bedCounts;
            return Task.FromResult(Market);
        }

        public Task<ReviewTotals> GetManagerReviewTotalsAsync(int managerUserId, CancellationToken ct)
        {
            Assert.Equal(ManagerUserId, managerUserId);
            return Task.FromResult(Reviews);
        }

        public Task<ActiveLeaseTotals> GetManagerActiveLeaseTotalsAsync(int managerUserId, DateOnly today, CancellationToken ct)
        {
            Assert.Equal(ManagerUserId, managerUserId);
            Assert.Equal(Today, today);
            return Task.FromResult(ActiveLeases);
        }

        public Task<IReadOnlyList<LeaseEndDetails>> GetManagerLeaseEndDetailsAsync(
            int managerUserId, DateOnly today, DateOnly through, CancellationToken ct)
        {
            Assert.Equal(ManagerUserId, managerUserId);
            Assert.Equal(Today, today);
            Assert.Equal(Today.AddDays(60), through);
            return Task.FromResult(LeaseEnds);
        }

        public Task<IReadOnlyDictionary<ApplicationStatus, int>> CountByStatusForManagerAsync(
            int managerUserId, CancellationToken ct)
        {
            Assert.Equal(ManagerUserId, managerUserId);
            return Task.FromResult(ApplicationCounts);
        }

        public Task<Manager?> GetUserByIdToUpdateAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task AddAsync(Manager manager, CancellationToken ct) => throw new NotSupportedException();
        public void Add(Property property) => throw new NotSupportedException();
        public Task<List<Property>> GetAllAsync(PropertySearchFilters filters, DateOnly today, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<Property?> GetByIdAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Property?> GetAvailableByIdAsync(int id, DateOnly today, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> IsAvailableAsync(int id, DateOnly today, CancellationToken ct) => throw new NotSupportedException();
        public Task<Property?> GetManagedPropertyAsync(int id, int managerUserId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<Property?> GetByIdToUpdateAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task<List<Property>> GetManagerPropertiesAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task<IReadOnlyList<PropertyMarketSnapshot>> GetManagerPropertyMarketSnapshotsAsync(
            int managerUserId, DateOnly today, CancellationToken ct) => throw new NotSupportedException();
        public Task<Property?> GetManagedPropertyForPriceChangeAsync(int id, int managerUserId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<IReadOnlyList<int>> GetFavoritingUserIdsAsync(int propertyId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<List<Lease>> GetByUserAsync(int id, int userId, CancellationToken ct) => throw new NotSupportedException();
        public Task<List<Lease>> GetByPropertyAsync(int id, int userId, CancellationToken ct) => throw new NotSupportedException();
        public Task<Lease?> GetByIdForTenantUserAsync(int leaseId, int tenantUserId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<List<Lease>> GetByTenantUserAsync(int tenantUserId, CancellationToken ct) => throw new NotSupportedException();
        public Task<List<Lease>> GetActiveLeasesByTenantUserAsync(
            int tenantUserId, DateOnly date, int? preferredLeaseId, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> HasOverlappingLeaseAsync(int propertyId, DateOnly startDate, DateOnly endDate, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<Lease?> GetStartedLeaseAsync(int tenantId, int propertyId, DateOnly date, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<bool> HasStartedLeaseAsync(int tenantId, int propertyId, DateOnly date, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<List<Lease>> GetStartedLeasesForPropertyAsync(int propertyId, DateOnly date, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<IReadOnlyDictionary<int, DateOnly>> GetLatestReservedEndDatesAsync(
            int[] propertyIds, DateOnly today, CancellationToken ct) => throw new NotSupportedException();
        public void Add(RentalApplication application) => throw new NotSupportedException();
        public Task<int> CountPendingByPropertyIdAsync(int propertyId, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> HasPendingAsync(int tenantId, int propertyId, CancellationToken ct) => throw new NotSupportedException();
        public Task<RentalApplication?> GetByIdForManagerAsync(int applicationId, int managerId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<List<RentalApplication>> GetByTenantUserIdAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task<List<RentalApplication>> GetByManagerIdAsync(int userId, CancellationToken ct) => throw new NotSupportedException();
    }
}
