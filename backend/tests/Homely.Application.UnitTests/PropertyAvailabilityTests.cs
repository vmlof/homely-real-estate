using Homely.Application.Abstractions.Photos;
using Homely.Application.UseCases.Properties.GetById;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using Xunit;

namespace Homely.Application.UnitTests;

public sealed class PropertyAvailabilityTests
{
    [Theory]
    [InlineData(1, LeaseStatus.Upcoming)]
    [InlineData(2, LeaseStatus.Active)]
    [InlineData(10, LeaseStatus.Active)]
    [InlineData(11, LeaseStatus.Ended)]
    public void LeaseEndsAfterItsLastCalendarDay(int day, LeaseStatus expected)
    {
        var lease = Lease.Create(1, 1, new DateOnly(2026, 12, 2), new DateOnly(2026, 12, 10), 100, 0).Value;

        Assert.Equal(expected, lease.GetStatusOn(new DateOnly(2026, 12, day)));
    }

    [Fact]
    public async Task PublicDetailUsesTheCurrentUtcCalendarDateAndReturnsNotFoundWhenUnavailable()
    {
        var utcNow = new DateTimeOffset(2026, 12, 11, 0, 0, 0, TimeSpan.Zero);
        var repository = new UnavailablePropertyRepository();
        var handler = new GetPropertyHandler(new UnusedPhotoProvider(), repository, new FixedClock(utcNow));

        var result = await handler.Handle(new GetPropertyQuery(42), CancellationToken.None);

        Assert.Equal((42, new DateOnly(2026, 12, 11)), repository.Request);
        Assert.True(result.IsFailure);
        Assert.Equal(PropertyErrors.NotFound, result.Error);
    }

    private sealed class FixedClock(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class UnusedPhotoProvider : IPropertyPhotoUrlProvider
    {
        public string GetPreSignedUrl(Guid photoId) => throw new NotSupportedException();
    }

    private sealed class UnavailablePropertyRepository : IPropertyRepository
    {
        public (int Id, DateOnly Today) Request { get; private set; }

        public Task<Property?> GetAvailableByIdAsync(int id, DateOnly today, CancellationToken cancellationToken)
        {
            Request = (id, today);
            return Task.FromResult<Property?>(null);
        }

        public void Add(Property property) => throw new NotSupportedException();

        public Task<List<Property>> GetAllAsync(
            PropertySearchFilters filters, DateOnly today, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<Property?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<bool> IsAvailableAsync(int id, DateOnly today, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<Property?> GetManagedPropertyAsync(int id, int managerUserId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<Property?> GetByIdToUpdateAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<List<Property>> GetManagerPropertiesAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<PropertyMarketSnapshot>> GetManagerPropertyMarketSnapshotsAsync(
            int managerUserId, DateOnly today, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<Property?> GetManagedPropertyForPriceChangeAsync(
            int id, int managerUserId, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<IReadOnlyList<PropertyRent>> GetManagerPropertyRentsAsync(
            int managerUserId, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<PropertyRent>> GetMarketRentsByBedsAsync(
            int[] bedCounts, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<ReviewTotals> GetManagerReviewTotalsAsync(int managerUserId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<int>> GetFavoritingUserIdsAsync(int propertyId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
