using System.Text.Json;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.UseCases.Tenants.Favorites.Get;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Repositories;
using Xunit;

namespace Homely.Application.UnitTests;

public sealed class GetFavoritesHandlerTests
{
    private const int TenantUserId = 44;
    private const int TenantId = 7;
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 18, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Today = DateOnly.FromDateTime(Now.UtcDateTime);
    private static readonly Guid PhotoId = Guid.Parse("d4652ad9-4a8c-476b-958a-f45176c70069");
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task KeepsExistingJsonFieldsAndAddsComparisonData()
    {
        var reserved = CreateProperty(21);
        typeof(Property).GetProperty(nameof(Property.NumberOfReviews))!.SetValue(reserved, 3);
        typeof(Property).GetProperty(nameof(Property.AverageRating))!.SetValue(reserved, 4.5f);
        var available = CreateProperty(22);
        typeof(Property).GetProperty(nameof(Property.NumberOfReviews))!.SetValue(available, null);
        var nextReservedEnd = Today.AddDays(30);
        var store = new FavoritesStore([reserved, available], new Dictionary<int, DateOnly> { [21] = nextReservedEnd });

        var result = await CreateHandler(store).Handle(new GetFavoritesQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(new[] { 21, 22 }, store.RequestedPropertyIds);
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(result.Value, JsonOptions));
        var item = json.RootElement[0];
        Assert.Equal(21, item.GetProperty("id").GetInt32());
        Assert.Equal("Garden Apartment", item.GetProperty("name").GetString());
        Assert.Equal(new PhotoUrls().GetPreSignedUrl(PhotoId), item.GetProperty("photoUrls")[0].GetString());
        Assert.Equal(1200m, item.GetProperty("pricePerMonth").GetDecimal());
        Assert.Equal(800m, item.GetProperty("securityDeposit").GetDecimal());
        Assert.Equal(45m, item.GetProperty("applicationFee").GetDecimal());
        Assert.Equal(2, item.GetProperty("beds").GetInt32());
        Assert.Equal(1.5f, item.GetProperty("baths").GetSingle());
        Assert.Equal(850, item.GetProperty("squareFeet").GetInt32());
        Assert.True(item.GetProperty("isPetsAllowed").GetBoolean());
        Assert.False(item.GetProperty("isParkingIncluded").GetBoolean());
        Assert.Equal(4.5f, item.GetProperty("averageRating").GetSingle());
        Assert.Equal(3, item.GetProperty("numberOfReviews").GetInt32());
        Assert.Equal(3, item.GetProperty("reviewsCount").GetInt32());
        Assert.Equal(nextReservedEnd.AddDays(1).ToString("yyyy-MM-dd"), item.GetProperty("availableFrom").GetString());
        var location = item.GetProperty("location");
        Assert.Equal("101 Main St", location.GetProperty("address").GetString());
        Assert.Equal("Austin", location.GetProperty("city").GetString());
        Assert.Equal("TX", location.GetProperty("state").GetString());

        var free = json.RootElement[1];
        Assert.Equal(JsonValueKind.Null, free.GetProperty("numberOfReviews").ValueKind);
        Assert.Equal(0, free.GetProperty("reviewsCount").GetInt32());
        Assert.Equal("2026-12-14", free.GetProperty("availableFrom").GetString());
    }

    [Fact]
    public async Task ALeaseEndingTodayKeepsThePropertyReservedThroughToday()
    {
        var store = new FavoritesStore([CreateProperty(21)], new Dictionary<int, DateOnly> { [21] = Today });

        var result = await CreateHandler(store).Handle(new GetFavoritesQuery(), CancellationToken.None);

        Assert.Equal(Today.AddDays(1), Assert.Single(result.Value).AvailableFrom);
    }

    [Fact]
    public async Task EmptyFavoritesDoNotRequireALeaseQuery()
    {
        var store = new FavoritesStore([], new Dictionary<int, DateOnly>());

        var result = await CreateHandler(store).Handle(new GetFavoritesQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
        Assert.Null(store.RequestedPropertyIds);
    }

    [Fact]
    public void TheSharedMapperKeepsOtherPropertyResponsesUnchanged()
    {
        var response = CreateProperty(21).ToPropertyResponse(new PhotoUrls());
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(response, JsonOptions));

        Assert.True(json.RootElement.TryGetProperty("numberOfReviews", out _));
        Assert.False(json.RootElement.TryGetProperty("reviewsCount", out _));
        Assert.False(json.RootElement.TryGetProperty("availableFrom", out _));
    }

    private static GetFavoritesHandler CreateHandler(FavoritesStore store) =>
        new(new PhotoUrls(), new CurrentUser(), store, store, new FixedClock());

    private static Property CreateProperty(int id)
    {
        var location = Location.Create("101 Main St", "Austin", "TX", "US", "78701", 30, -97).Value;
        var property = Property.Create("Garden Apartment", "Description", 1200m, 800m, 45m, true, false,
            2, 1.5f, 850, PropertyType.Apartment, [Amenity.Parking], [HighLight.Heating], [PhotoId], location, 1, Now).Value;
        typeof(Property).GetProperty(nameof(Property.Id))!.SetValue(property, id);
        return property;
    }

    private sealed class CurrentUser : ICurrentUser
    {
        public int UserId => TenantUserId;
        public string Email => "tenant@example.com";
        public bool IsAuthenticated => true;
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class PhotoUrls : IPropertyPhotoUrlProvider
    {
        public string GetPreSignedUrl(Guid id) => $"https://example.com/{id}";
    }

    private sealed class FavoritesStore(List<Property> favorites, IReadOnlyDictionary<int, DateOnly> endDates)
        : ITenantRepository, ILeaseRepository
    {
        public int[]? RequestedPropertyIds { get; private set; }

        public Task<Tenant?> GetUserByIdAsync(int id, CancellationToken ct)
        {
            Assert.Equal(TenantUserId, id);
            var tenant = Tenant.Create(id, "Tenant", "2125550148").Value;
            typeof(Tenant).GetProperty(nameof(Tenant.Id))!.SetValue(tenant, TenantId);
            return Task.FromResult<Tenant?>(tenant);
        }

        public Task<List<Property>> GetFavoritesAsync(int id, CancellationToken ct)
        {
            Assert.Equal(TenantId, id);
            return Task.FromResult(favorites);
        }

        public Task<IReadOnlyDictionary<int, DateOnly>> GetLatestReservedEndDatesAsync(
            int[] propertyIds, DateOnly today, CancellationToken ct)
        {
            RequestedPropertyIds = propertyIds;
            Assert.Equal(Today, today);
            return Task.FromResult(endDates);
        }

        public Task<Tenant?> GetUserByIdToUpdateAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task AddAsync(Tenant tenant, CancellationToken ct) => throw new NotSupportedException();
        public Task<List<Lease>> GetByUserAsync(int id, int userId, CancellationToken ct) => throw new NotSupportedException();
        public Task<List<Lease>> GetByPropertyAsync(int id, int userId, CancellationToken ct) => throw new NotSupportedException();
        public Task<Lease?> GetByIdForTenantUserAsync(int leaseId, int tenantUserId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<List<Lease>> GetByTenantUserAsync(int tenantUserId, CancellationToken ct) => throw new NotSupportedException();
        public Task<List<Lease>> GetActiveLeasesByTenantUserAsync(int tenantUserId, DateOnly date, int? preferredLeaseId,
            CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> HasOverlappingLeaseAsync(int propertyId, DateOnly startDate, DateOnly endDate,
            CancellationToken ct) => throw new NotSupportedException();
        public Task<Lease?> GetStartedLeaseAsync(int tenantId, int propertyId, DateOnly date, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<bool> HasStartedLeaseAsync(int tenantId, int propertyId, DateOnly date, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<List<Lease>> GetStartedLeasesForPropertyAsync(int propertyId, DateOnly date, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<ActiveLeaseTotals> GetManagerActiveLeaseTotalsAsync(int managerUserId, DateOnly today, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<IReadOnlyList<LeaseEndDetails>> GetManagerLeaseEndDetailsAsync(int managerUserId, DateOnly today,
            DateOnly through, CancellationToken ct) => throw new NotSupportedException();
    }
}
