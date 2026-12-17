using Homely.Application.Abstractions;
using Homely.Application.UseCases.Applications.Approve;
using Homely.Application.UseCases.Applications.Create;
using Homely.Application.UseCases.Applications.Deny;
using Homely.Domain.Abstractions;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using Xunit;

namespace Homely.Application.UnitTests;

public sealed class FixedTermLeaseOfferTests
{
    private static readonly DateTimeOffset SubmittedAt = new(2026, 1, 20, 12, 0, 0, TimeSpan.Zero);
    private const int TenantUserId = 29;
    private const int ManagerUserId = 81;

    [Theory]
    [InlineData(6, 1450)]
    [InlineData(12, 1300)]
    public void ApprovalUsesTheSelectedOfferAndCopiesItsTerms(int months, int rent)
    {
        var application = Apply(CreateProperty(1450, 1300), months);
        var start = new DateOnly(2026, 8, 31);

        Assert.True(application.Approve(start, months, SubmittedAt.AddDays(1)).Value);
        Assert.Equal(start.AddMonths(months).AddDays(-1), application.Lease!.EndDate);
        Assert.Equal(rent, application.Lease.Rent);
        Assert.Equal(900m, application.Lease.Deposit);
        Assert.Equal(40m, application.OfferedApplicationFee);
        Assert.Null(application.Message);
        Assert.False(application.Approve(start, months, SubmittedAt.AddDays(1)).Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(12)]
    public void PropertyWithOffersRequiresAnOfferedTerm(int? months)
    {
        var property = CreateProperty(1450, null);
        var result = RentalApplication.Create(property, 2, "Tenant", "tenant@example.test",
            "+12025550101", null, SubmittedAt, null, months, hasPendingApplication: false);

        Assert.Equal(ApplicationErrors.LeaseOfferUnavailable, result.Error);
    }

    [Fact]
    public void PendingApplicationPreventsAnotherSubmission()
    {
        var property = CreateProperty(1450, null);
        var result = RentalApplication.Create(property, 2, "Tenant", "tenant@example.test",
            "+12025550101", null, SubmittedAt, null, 6, hasPendingApplication: true);

        Assert.Equal(ApplicationErrors.AlreadyPending, result.Error);
    }

    [Fact]
    public void LegacyApplicationsUseTheManagersRequestedDurationAndBaseRent()
    {
        var property = CreateProperty(null, null);
        var application = Apply(property, null);
        Assert.Null(application.RequestedLeaseMonths);
        Assert.True(application.Approve(new DateOnly(2026, 2, 1), 9, SubmittedAt.AddDays(1)).Value);
        Assert.Equal(1200m, application.Lease!.Rent);
    }

    [Theory]
    [InlineData(6, 22, false, false, true)]
    [InlineData(12, 22, false, false, false)]
    [InlineData(6, 20, false, false, false)]
    [InlineData(6, 22, true, false, false)]
    [InlineData(6, 22, false, true, false)]
    public async Task ApprovalOnlyCommitsValidAndNonOverlappingAgreedTerms(
        int months, int startDay, bool overlaps, bool commitConflict, bool commits)
    {
        var store = new ApplicationStore(Apply(CreateProperty(1450, 1300), 6))
        {
            Overlaps = overlaps,
            CommitFailure = commitConflict ? CreateConcurrencyException() : null
        };
        var notifier = new RecordingRealtimeNotifier(() => Assert.True(store.Committed));
        var handler = new ApproveApplicationHandler(
            new CurrentUser(ManagerUserId), store, store, new ApplicationClock(), store, notifier);

        var request = new ApproveApplicationCommand(1, new DateOnly(2026, 1, startDay), months);
        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Equal(commits, result.IsSuccess);
        Assert.Equal(commits, store.Committed);
        if (commits)
        {
            Assert.True((await handler.Handle(request, CancellationToken.None)).IsSuccess);
            var (userId, notification) = Assert.Single(notifier.Calls);
            Assert.Equal(TenantUserId, userId);
            Assert.Equal("application.approved", notification.Type);
        }
        else
        {
            var expected = months != 6 ? ApplicationErrors.LeaseDurationMustMatchOffer
                : overlaps ? LeaseErrors.OverlappingDates
                : commitConflict ? ApplicationErrors.CannotApprove : ApplicationErrors.InvalidLeaseStart;
            Assert.Equal(expected, result.Error);
            Assert.Empty(notifier.Calls);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DenialNotifiesTheTenantAccountOnlyAfterCommit(bool commitConflict)
    {
        var store = new ApplicationStore(Apply(CreateProperty(1450, 1300), 6))
        {
            CommitFailure = commitConflict ? CreateConcurrencyException() : null
        };
        var notifier = new RecordingRealtimeNotifier(() => Assert.True(store.Committed));
        var handler = new DenyApplicationHandler(
            new CurrentUser(ManagerUserId), store, store, new ApplicationClock(), notifier);
        var request = new DenyApplicationCommand(1);

        var result = await handler.Handle(request, CancellationToken.None);

        if (commitConflict)
        {
            Assert.Equal(ApplicationErrors.CannotDeny, result.Error);
            Assert.Empty(notifier.Calls);
        }
        else
        {
            Assert.True(result.IsSuccess);
            Assert.True((await handler.Handle(request, CancellationToken.None)).IsSuccess);
            var (userId, notification) = Assert.Single(notifier.Calls);
            Assert.Equal(TenantUserId, userId);
            Assert.Equal("application.denied", notification.Type);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SubmissionNotifiesThePropertyManagersAccountOnlyAfterCommit(bool commitConflict)
    {
        var store = new ApplicationStore(Apply(CreateProperty(1450, 1300), 6))
        {
            CommitFailure = commitConflict
                ? new PendingApplicationConflictException(new InvalidOperationException())
                : null
        };
        var notifier = new RecordingRealtimeNotifier(() => Assert.True(store.Committed));
        var handler = new CreateApplicationHandler(new CreateApplicationValidator(),
            new CurrentUser(TenantUserId), store, store, store, store, new ApplicationClock(), notifier);

        var result = await handler.Handle(new CreateApplicationCommand(
            1, "Tenant", "tenant@example.test", "+12025550101", RequestedLeaseMonths: 6),
            CancellationToken.None);

        if (commitConflict)
        {
            Assert.Equal(ApplicationErrors.AlreadyPending, result.Error);
            Assert.Empty(notifier.Calls);
        }
        else
        {
            Assert.True(result.IsSuccess);
            var (userId, notification) = Assert.Single(notifier.Calls);
            Assert.Equal(ManagerUserId, userId);
            Assert.Equal("application.created", notification.Type);
        }
    }

    private static Property CreateProperty(decimal? sixMonths, decimal? twelveMonths)
    {
        var location = Location.Create("1 Garden Ave", "Torrance", "CA", "US", "90501", 33.8, -118.3).Value;
        var property = Property.Create("Garden Apartment", "A rental description", 1200m, 900m, 40m,
            false, true, 2, 1, 650, PropertyType.Apartment, [Amenity.SmartLock], [HighLight.Heating],
            [], location, 1, new DateTimeOffset(2026, 12, 12, 0, 0, 0, TimeSpan.Zero),
            sixMonths, twelveMonths).Value;
        typeof(Property).GetProperty(nameof(Property.Id))!.SetValue(property, 1);
        var manager = Manager.Create(ManagerUserId, "Manager", "+12025550102").Value;
        typeof(Property).GetProperty(nameof(Property.Manager))!.SetValue(property, manager);
        return property;
    }

    private static RentalApplication Apply(Property property, int? months)
    {
        var application = RentalApplication.Create(property, 2, "Tenant", "tenant@example.test",
            "+12025550101", null, SubmittedAt, null, months, hasPendingApplication: false).Value;
        var tenant = Tenant.Create(TenantUserId, "Tenant", "+12025550101").Value;
        typeof(Tenant).GetProperty(nameof(Tenant.Id))!.SetValue(tenant, 2);
        typeof(RentalApplication).GetProperty(nameof(RentalApplication.Tenant))!.SetValue(application, tenant);
        typeof(RentalApplication).GetProperty(nameof(RentalApplication.Property))!.SetValue(application, property);
        return application;
    }

    private static ConcurrencyException CreateConcurrencyException() =>
        new("Test conflict", new InvalidOperationException());

    private sealed class CurrentUser(int userId) : ICurrentUser
    {
        public int UserId => userId;
        public string Email => "user@example.test";
        public bool IsAuthenticated => true;
    }

    private sealed class ApplicationClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => SubmittedAt.AddDays(1);
    }

    private sealed class ApplicationStore(RentalApplication application)
        : IRentalApplicationRepository, ILeaseRepository, IPropertyRepository, ITenantRepository, IUnitOfWork
    {
        public bool Committed { get; private set; }
        public bool Overlaps { get; init; }
        public Exception? CommitFailure { get; init; }

        public Task<RentalApplication?> GetByIdForManagerAsync(int id, int managerId, CancellationToken token) =>
            Task.FromResult<RentalApplication?>(application);

        public Task<bool> HasOverlappingLeaseAsync(int id, DateOnly start, DateOnly end, CancellationToken token) =>
            Task.FromResult(Overlaps);

        public Task CommitAsync(CancellationToken token)
        {
            if (CommitFailure is not null)
                return Task.FromException(CommitFailure);

            Committed = true;
            return Task.CompletedTask;
        }

        public void Add(RentalApplication entity) =>
            typeof(RentalApplication).GetProperty(nameof(RentalApplication.Id))!.SetValue(entity, 3);
        public Task<bool> HasPendingAsync(int tenantId, int propertyId, CancellationToken token) => Task.FromResult(false);
        public Task<Tenant?> GetUserByIdAsync(int id, CancellationToken token) => Task.FromResult<Tenant?>(application.Tenant);
        public Task<Tenant?> GetUserByIdToUpdateAsync(int id, CancellationToken token) => throw new NotSupportedException();
        public Task AddAsync(Tenant tenant, CancellationToken token) => throw new NotSupportedException();
        public Task<List<Property>> GetFavoritesAsync(int id, CancellationToken token) => throw new NotSupportedException();
        public Task<Property?> GetAvailableByIdAsync(int id, DateOnly today, CancellationToken token) =>
            Task.FromResult<Property?>(application.Property);
        public void Add(Property property) => throw new NotSupportedException();
        public Task<List<Property>> GetAllAsync(PropertySearchFilters filters, DateOnly today, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<Property?> GetByIdAsync(int id, CancellationToken token) => throw new NotSupportedException();
        public Task<Property?> GetByIdToUpdateAsync(int id, CancellationToken token) => throw new NotSupportedException();
        public Task<bool> IsAvailableAsync(int id, DateOnly today, CancellationToken token) => throw new NotSupportedException();
        public Task<Property?> GetManagedPropertyAsync(int id, int userId, CancellationToken token) => throw new NotSupportedException();
        public Task<List<Property>> GetManagerPropertiesAsync(int id, CancellationToken token) => throw new NotSupportedException();
        public Task<IReadOnlyList<PropertyMarketSnapshot>> GetManagerPropertyMarketSnapshotsAsync(
            int managerUserId, DateOnly today, CancellationToken token) => throw new NotSupportedException();
        public Task<Property?> GetManagedPropertyForPriceChangeAsync(int id, int managerUserId, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<IReadOnlyList<PropertyRent>> GetManagerPropertyRentsAsync(
            int managerUserId, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<PropertyRent>> GetMarketRentsByBedsAsync(
            int[] bedCounts, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<ReviewTotals> GetManagerReviewTotalsAsync(int managerUserId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
        public Task<ActiveLeaseTotals> GetManagerActiveLeaseTotalsAsync(
            int managerUserId, DateOnly today, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<LeaseEndDetails>> GetManagerLeaseEndDetailsAsync(
            int managerUserId, DateOnly today, DateOnly through, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
        public Task<IReadOnlyDictionary<ApplicationStatus, int>> CountByStatusForManagerAsync(
            int managerUserId, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<IReadOnlyList<int>> GetFavoritingUserIdsAsync(int propertyId, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<int> CountPendingByPropertyIdAsync(int propertyId, CancellationToken token) =>
            throw new NotSupportedException();
        public Task<List<RentalApplication>> GetByTenantUserIdAsync(int id, CancellationToken token) => throw new NotSupportedException();
        public Task<List<RentalApplication>> GetByManagerIdAsync(int id, CancellationToken token) => throw new NotSupportedException();
        public Task<List<Lease>> GetByUserAsync(int id, int userId, CancellationToken token) => throw new NotSupportedException();
        public Task<List<Lease>> GetByPropertyAsync(int id, int userId, CancellationToken token) => throw new NotSupportedException();
        public Task<Lease?> GetByIdForTenantUserAsync(int id, int userId, CancellationToken token) => throw new NotSupportedException();
        public Task<List<Lease>> GetByTenantUserAsync(int id, CancellationToken token) => throw new NotSupportedException();
        public Task<List<Lease>> GetActiveLeasesByTenantUserAsync(int id, DateOnly date, int? preferredId, CancellationToken token) => throw new NotSupportedException();
        public Task<Lease?> GetStartedLeaseAsync(int tenantId, int propertyId, DateOnly date, CancellationToken token) => throw new NotSupportedException();
        public Task<bool> HasStartedLeaseAsync(int tenantId, int propertyId, DateOnly date, CancellationToken token) => throw new NotSupportedException();
        public Task<List<Lease>> GetStartedLeasesForPropertyAsync(int id, DateOnly date, CancellationToken token) => throw new NotSupportedException();
        public Task<IReadOnlyDictionary<int, DateOnly>> GetLatestReservedEndDatesAsync(
            int[] propertyIds, DateOnly today, CancellationToken token) => throw new NotSupportedException();
    }
}
