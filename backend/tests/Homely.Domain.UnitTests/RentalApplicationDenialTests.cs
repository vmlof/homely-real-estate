using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Xunit;

namespace Homely.Domain.UnitTests;

public sealed class RentalApplicationDenialTests
{
    private static readonly DateTimeOffset SubmittedAt = new(2023, 6, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void DenialRecordsTheFirstDecisionInUtc()
    {
        var application = CreateApplication();
        var deniedAt = SubmittedAt.AddDays(1).ToOffset(TimeSpan.FromHours(-3));

        Assert.True(application.Deny(deniedAt).Value);
        Assert.False(application.Deny(deniedAt.AddDays(2)).Value);
        Assert.Equal(deniedAt.UtcDateTime, application.DeniedAt);
        Assert.Null(application.ApprovedAt);
        Assert.Equal(ApplicationStatus.Denied, application.Status);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void DenialMustFollowTheSubmission(int offsetInMinutes)
    {
        var application = CreateApplication();

        var result = application.Deny(SubmittedAt.AddMinutes(offsetInMinutes));

        Assert.Equal(ApplicationErrors.InvalidDenialDate, result.Error);
        Assert.Equal(ApplicationStatus.Pending, application.Status);
        Assert.Null(application.DeniedAt);
    }

    private static RentalApplication CreateApplication()
    {
        var location = Location.Create("1 Garden Ave", "Torrance", "CA", "US", "90501", 33.8, -118.3).Value;
        var property = Property.Create("Garden Apartment", "A rental description", 1200m, 900m, 40m,
            false, true, 2, 1, 650, PropertyType.Apartment, [Amenity.Parking],
            [HighLight.Heating], [], location, 1,
            new DateTimeOffset(2026, 12, 12, 0, 0, 0, TimeSpan.Zero)).Value;
        typeof(Property).GetProperty(nameof(Property.Id))!.SetValue(property, 1);

        return RentalApplication.Create(property, 2, "Demo Tenant", "tenant01@seed.example.test",
            "+12025550101", "I am interested in the property.", SubmittedAt, null, null,
            hasPendingApplication: false).Value;
    }
}
