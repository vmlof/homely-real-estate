using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Xunit;

namespace Homely.Domain.UnitTests;

public sealed class PropertyTests
{
    private static readonly DateTimeOffset PostedAt = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Frequency = TimeSpan.FromMinutes(3);
    private static readonly TimeSpan ReservationDuration = TimeSpan.FromMinutes(5);

    [Fact]
    public void PropertyStartsMonitoredAndAcceptsSevenPhotos()
    {
        var property = CreateProperty(photoCount: 7).Value;
        Assert.True(property.IsMonitored);
        Assert.Null(property.LastMonitoringReportAtUtc);
        Assert.Equal(7, property.PhotoIds.Count);
        Assert.Equal(PropertyErrors.MaxPhotosExceeded, CreateProperty(photoCount: 8).Error);
    }

    [Fact]
    public void PropertyRejectsNameAndDescriptionOutsideTheExistingLimits()
    {
        Assert.Equal(PropertyErrors.InvalidName, CreateProperty(name: new string('n', 151)).Error);
        Assert.Equal(PropertyErrors.InvalidDescription, CreateProperty(description: new string('d', 2001)).Error);
        Assert.True(CreateProperty(name: new string('n', 150), description: new string('d', 2000)).IsSuccess);
    }

    [Fact]
    public void ReplacedReservationAndEarlierTimestampsCannotConfirmAReport()
    {
        var property = CreateProperty().Value;
        var first = property.ReserveMonitoringReport(PostedAt + Frequency, Frequency, ReservationDuration).Value;
        var retryAt = PostedAt + Frequency + ReservationDuration;
        var second = property.ReserveMonitoringReport(retryAt, Frequency, ReservationDuration).Value;

        Assert.Equal(PropertyErrors.MonitoringReservationLost,
            property.ConfirmMonitoringReport(first, retryAt).Error);
        Assert.Equal(PropertyErrors.MonitoringReservationLost,
            property.ConfirmMonitoringReport(second, PostedAt.AddTicks(-1)).Error);
        Assert.True(property.ConfirmMonitoringReport(second, retryAt).IsSuccess);
        Assert.Equal(retryAt, property.LastMonitoringReportAtUtc);
        Assert.Null(property.MonitoringReservationId);
    }

    [Fact]
    public void MonitoringSendRequiresTheCurrentReservationAndTimeForTheFullSend()
    {
        var property = CreateProperty().Value;
        var reservedAt = PostedAt + Frequency;
        var reservation = property.ReserveMonitoringReport(reservedAt, Frequency, ReservationDuration).Value;
        var sendTimeout = TimeSpan.FromMinutes(1);
        var lastSendCutoff = reservedAt + ReservationDuration - sendTimeout;

        Assert.True(property.EnsureMonitoringReportCanBeSent(reservation, lastSendCutoff.AddTicks(-1),
            sendTimeout).IsSuccess);
        Assert.Equal(PropertyErrors.MonitoringReservationLost,
            property.EnsureMonitoringReportCanBeSent(reservation, lastSendCutoff, sendTimeout).Error);
        Assert.Equal(PropertyErrors.MonitoringReservationLost,
            property.EnsureMonitoringReportCanBeSent(Guid.NewGuid(), reservedAt, sendTimeout).Error);
        Assert.Equal(PropertyErrors.InvalidMonitoringSchedule,
            property.EnsureMonitoringReportCanBeSent(reservation, reservedAt, TimeSpan.Zero).Error);
    }

    [Fact]
    public void EntitiesUseAssignedIdentityAndTransientEntitiesKeepReferenceIdentity()
    {
        var first = new SampleEntity(0);
        var hash = first.GetHashCode();
        Assert.Equal(first, first);
        Assert.NotEqual(first, new SampleEntity(0));

        first.AssignId(42);
        Assert.Equal(hash, first.GetHashCode());
        Assert.Equal(first, new SampleEntity(42));
    }

    private static Result<Property> CreateProperty(
        int photoCount = 0, string name = "Garden Apartment", string description = "Description")
    {
        var location = Location.Create("Main Street", "Austin", "TX", "US", "78701", 30, -97).Value;
        var photos = Enumerable.Range(0, photoCount).Select(_ => Guid.NewGuid()).ToArray();
        return Property.Create(name, description, 1200, 900, 40, false, true, 2, 1, 650,
            PropertyType.Apartment, [Amenity.Parking], [HighLight.Heating], photos, location, 1, PostedAt);
    }

    private sealed class SampleEntity : Entity<int>
    {
        public SampleEntity(int id) => Id = id;
        public void AssignId(int id) => Id = id;
    }
}
