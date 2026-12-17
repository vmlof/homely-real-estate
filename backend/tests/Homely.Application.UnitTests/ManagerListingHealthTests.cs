using Homely.Application.Abstractions;
using Homely.Application.UseCases.Managers.GetListingHealth;
using Homely.Application.UseCases.Managers.UpdatePropertyPrice;
using Homely.Domain.Abstractions;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using Xunit;

namespace Homely.Application.UnitTests;

public sealed class ManagerListingHealthTests
{
    private const int ManagerUserId = 44;
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 2, 13, 0, TimeSpan.Zero);

    [Fact]
    public async Task ListingHealthOrdersByScoreThenPropertyName()
    {
        var repository = new PropertyRepositoryStub
        {
            Snapshots =
            [
                new(CreateProperty(21, "Alder Apartment"), "Austin", 1200m, 1, 3, 1),
                new(CreateProperty(18, "Cedar Apartment"), "Orlando", 1000m, 0, 0, 0),
                new(CreateProperty(20, "Birch Apartment"), "Austin", 1000m, 0, 0, 0)
            ]
        };
        var manager = Manager.Create(ManagerUserId, "Manager", "2125550148").Value;
        var managers = new ManagerRepositoryStub(manager);
        var handler = new GetManagerListingHealthHandler(new CurrentUser(), managers, repository, new FixedClock());

        var result = await handler.Handle(new GetManagerListingHealthQuery(), CancellationToken.None);

        Assert.True(managers.WasQueried);
        Assert.Equal(new[] { 20, 18, 21 }, result.Value.Select(item => item.PropertyId));
        Assert.Equal("Birch Apartment", result.Value[0].PropertyName);
        Assert.Equal("AboveMarket", result.Value[0].PricePositioning);
        Assert.Equal(20m, result.Value[0].PriceDifferencePercentage);
        Assert.Equal(1, result.Value[2].PendingApplicationsCount);
        Assert.Equal(3, result.Value[2].FavoritesCount);
        Assert.Equal(1, result.Value[2].ReviewsCount);
    }

    [Fact]
    public async Task ListingHealthRequiresAuthentication()
    {
        var repository = new PropertyRepositoryStub();
        var managers = new ManagerRepositoryStub(null);
        var handler = new GetManagerListingHealthHandler(new CurrentUser(false), managers, repository, new FixedClock());

        var result = await handler.Handle(new GetManagerListingHealthQuery(), CancellationToken.None);

        Assert.Equal(UserErrors.Unauthorized, result.Error);
        Assert.False(managers.WasQueried);
        Assert.False(repository.Listed);
    }

    [Fact]
    public async Task ListingHealthRequiresAManagerProfile()
    {
        var repository = new PropertyRepositoryStub();
        var managers = new ManagerRepositoryStub(null);
        var handler = new GetManagerListingHealthHandler(new CurrentUser(), managers, repository, new FixedClock());

        var result = await handler.Handle(new GetManagerListingHealthQuery(), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ManagerErrors.NotFound, result.Error);
        Assert.True(managers.WasQueried);
        Assert.False(repository.Listed);
    }

    [Fact]
    public async Task PriceDropNotifiesFavoritingAccountsOnlyAfterCommit()
    {
        var property = CreateProperty(21);
        var store = new PropertyRepositoryStub { OwnedProperty = property, FavoritingUserIds = [71, 82] };
        var unitOfWork = new UnitOfWorkStub();
        var notifier = new RecordingRealtimeNotifier(() => Assert.Equal(1, unitOfWork.Commits));

        var result = await CreatePriceHandler(store, unitOfWork, notifier)
            .Handle(new(21, 1100m), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1100m, property.PricePerMonth);
        Assert.Equal(new[] { 71, 82 }, notifier.Calls.Select(call => call.UserId));
        Assert.All(notifier.Calls, call =>
        {
            Assert.Equal("FavoritePriceDrop", call.Notification.Type);
            Assert.Equal(21, call.Notification.ReferenceId);
            Assert.Equal(Now.UtcDateTime, call.Notification.OccurredAtUtc);
        });
    }

    [Theory]
    [InlineData(1200, 0)]
    [InlineData(1250, 1)]
    public async Task SamePriceAndPriceIncreaseDoNotNotify(int newPrice, int expectedCommits)
    {
        var property = CreateProperty(21);
        var store = new PropertyRepositoryStub { OwnedProperty = property };
        var unitOfWork = new UnitOfWorkStub();
        var notifier = new RecordingRealtimeNotifier(() => throw new InvalidOperationException());

        var result = await CreatePriceHandler(store, unitOfWork, notifier)
            .Handle(new(21, newPrice), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(newPrice, property.PricePerMonth);
        Assert.Equal(expectedCommits, unitOfWork.Commits);
        Assert.False(store.FavoritesRead);
        Assert.Empty(notifier.Calls);
    }

    [Fact]
    public async Task PriceUpdateRejectsAPropertyOutsideTheManagersPortfolio()
    {
        var unitOfWork = new UnitOfWorkStub();
        var notifier = new RecordingRealtimeNotifier(() => throw new InvalidOperationException());

        var result = await CreatePriceHandler(new PropertyRepositoryStub(), unitOfWork, notifier)
            .Handle(new(21, 1100m), CancellationToken.None);

        Assert.Equal(PropertyErrors.NotFound, result.Error);
        Assert.Equal(0, unitOfWork.Commits);
        Assert.Empty(notifier.Calls);
    }

    [Fact]
    public async Task PriceUpdateRequiresAuthentication()
    {
        var store = new PropertyRepositoryStub { OwnedProperty = CreateProperty(21) };
        var unitOfWork = new UnitOfWorkStub();
        var notifier = new RecordingRealtimeNotifier(() => throw new InvalidOperationException());
        var handler = new UpdateManagerPropertyPriceHandler(new UpdateManagerPropertyPriceValidator(),
            new CurrentUser(false), store, unitOfWork, notifier, new FixedClock());

        var result = await handler.Handle(new(21, 1100m), CancellationToken.None);

        Assert.Equal(UserErrors.Unauthorized, result.Error);
        Assert.False(store.PricePropertyRead);
        Assert.Equal(0, unitOfWork.Commits);
        Assert.Empty(notifier.Calls);
    }

    [Fact]
    public async Task PriceDropWithoutFavoritesStillCommits()
    {
        var property = CreateProperty(21);
        var store = new PropertyRepositoryStub { OwnedProperty = property };
        var unitOfWork = new UnitOfWorkStub();
        var notifier = new RecordingRealtimeNotifier(() => throw new InvalidOperationException());

        var result = await CreatePriceHandler(store, unitOfWork, notifier)
            .Handle(new(21, 1100m), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1100m, property.PricePerMonth);
        Assert.Equal(1, unitOfWork.Commits);
        Assert.True(store.FavoritesRead);
        Assert.Empty(notifier.Calls);
    }

    [Fact]
    public async Task PriceUpdateRejectsInvalidInputBeforeLookingUpTheProperty()
    {
        var store = new PropertyRepositoryStub { OwnedProperty = CreateProperty(21) };
        var unitOfWork = new UnitOfWorkStub();
        var notifier = new RecordingRealtimeNotifier(() => throw new InvalidOperationException());

        var result = await CreatePriceHandler(store, unitOfWork, notifier)
            .Handle(new(21, 1100.001m), CancellationToken.None);

        Assert.Equal(PropertyErrors.InvalidPricePerMonth, result.Error);
        Assert.False(store.PricePropertyRead);
        Assert.Equal(0, unitOfWork.Commits);
        Assert.Empty(notifier.Calls);
    }

    [Fact]
    public async Task ConflictingPriceUpdateDoesNotSendNotifications()
    {
        var store = new PropertyRepositoryStub { OwnedProperty = CreateProperty(21), FavoritingUserIds = [71] };
        var unitOfWork = new UnitOfWorkStub { SimulateConflict = true };
        var notifier = new RecordingRealtimeNotifier(() => throw new InvalidOperationException());

        var result = await CreatePriceHandler(store, unitOfWork, notifier)
            .Handle(new(21, 1100m), CancellationToken.None);

        Assert.Equal(PropertyErrors.PriceUpdateConflict, result.Error);
        Assert.Empty(notifier.Calls);
    }

    private static UpdateManagerPropertyPriceHandler CreatePriceHandler(
        PropertyRepositoryStub store, UnitOfWorkStub unitOfWork, RecordingRealtimeNotifier notifier) =>
        new(new UpdateManagerPropertyPriceValidator(), new CurrentUser(), store, unitOfWork, notifier, new FixedClock());

    private static Property CreateProperty(int id, string name = "Garden Apartment")
    {
        var location = Location.Create("20 Main Street", "Austin", "TX", "US", "78701", 30, -97).Value;
        var property = Property.Create(name, "Description", 1200m, 900m, 40m, false, false, 2, 1,
            650, PropertyType.Apartment, [Amenity.Parking], [HighLight.Heating], [], location, 1, Now).Value;
        typeof(Property).GetProperty(nameof(Property.Id))!.SetValue(property, id);
        return property;
    }

    private sealed class CurrentUser(bool isAuthenticated = true) : ICurrentUser
    {
        public int UserId => ManagerUserId;
        public string Email => "manager@example.com";
        public bool IsAuthenticated => isAuthenticated;
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class ManagerRepositoryStub(Manager? manager) : IManagerRepository
    {
        public bool WasQueried { get; private set; }

        public Task<Manager?> GetUserByIdAsync(int id, CancellationToken cancellationToken)
        {
            Assert.Equal(ManagerUserId, id);
            WasQueried = true;
            return Task.FromResult(manager);
        }

        public Task<Manager?> GetUserByIdToUpdateAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task AddAsync(Manager manager, CancellationToken cancellationToken) => throw new NotSupportedException();
    }

    private sealed class UnitOfWorkStub : IUnitOfWork
    {
        public int Commits { get; private set; }
        public bool SimulateConflict { get; init; }

        public Task CommitAsync(CancellationToken cancellationToken)
        {
            if (SimulateConflict)
                throw new ConcurrencyException("Concurrent update.", new InvalidOperationException());

            Commits++;
            return Task.CompletedTask;
        }
    }

    private sealed class PropertyRepositoryStub : IPropertyRepository
    {
        public IReadOnlyList<PropertyMarketSnapshot> Snapshots { get; init; } = [];
        public IReadOnlyList<int> FavoritingUserIds { get; init; } = [];
        public Property? OwnedProperty { get; init; }
        public bool Listed { get; private set; }
        public bool FavoritesRead { get; private set; }
        public bool PricePropertyRead { get; private set; }

        public Task<IReadOnlyList<PropertyMarketSnapshot>> GetManagerPropertyMarketSnapshotsAsync(
            int managerUserId, DateOnly today, CancellationToken cancellationToken)
        {
            Assert.Equal(ManagerUserId, managerUserId);
            Assert.Equal(new DateOnly(2026, 12, 13), today);
            Listed = true;
            return Task.FromResult(Snapshots);
        }

        public Task<Property?> GetManagedPropertyForPriceChangeAsync(
            int id, int managerUserId, CancellationToken cancellationToken)
        {
            Assert.Equal(ManagerUserId, managerUserId);
            PricePropertyRead = true;
            return Task.FromResult(OwnedProperty?.Id == id ? OwnedProperty : null);
        }

        public Task<IReadOnlyList<PropertyRent>> GetManagerPropertyRentsAsync(
            int managerUserId, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<PropertyRent>> GetMarketRentsByBedsAsync(
            int[] bedCounts, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<ReviewTotals> GetManagerReviewTotalsAsync(int managerUserId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<int>> GetFavoritingUserIdsAsync(int propertyId, CancellationToken cancellationToken)
        {
            Assert.Equal(OwnedProperty!.Id, propertyId);
            FavoritesRead = true;
            return Task.FromResult(FavoritingUserIds);
        }

        public void Add(Property property) => throw new NotSupportedException();
        public Task<List<Property>> GetAllAsync(PropertySearchFilters filters, DateOnly today,
            CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<Property?> GetByIdAsync(int id, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<Property?> GetAvailableByIdAsync(int id, DateOnly today, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
        public Task<bool> IsAvailableAsync(int id, DateOnly today, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
        public Task<Property?> GetManagedPropertyAsync(int id, int managerUserId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
        public Task<Property?> GetByIdToUpdateAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
        public Task<List<Property>> GetManagerPropertiesAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
