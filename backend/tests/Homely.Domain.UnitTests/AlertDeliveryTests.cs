using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Xunit;

namespace Homely.Domain.UnitTests;

public sealed class AlertDeliveryTests
{
    private static readonly DateTime FirstDelivery = new(2026, 12, 12, 14, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(AlertFrequency.Daily, 1)]
    [InlineData(AlertFrequency.Weekly, 7)]
    public void FirstDeliveryIsDueImmediatelyAndLaterDeliveriesRespectFrequency(AlertFrequency frequency, int days)
    {
        var alert = CreateAlert(frequency);

        Assert.True(alert.IsDue(FirstDelivery));

        alert.MarkAsTriggered(FirstDelivery);
        var nextDelivery = FirstDelivery.AddDays(days);

        Assert.False(alert.IsDue(nextDelivery.AddTicks(-1)));
        Assert.True(alert.IsDue(nextDelivery));
    }

    [Fact]
    public void PausedAlertIsNotDueUntilResumed()
    {
        var alert = CreateAlert(AlertFrequency.Instant);
        alert.MarkAsTriggered(FirstDelivery);
        alert.Deactivate();

        Assert.False(alert.IsDue(FirstDelivery.AddMinutes(1)));

        Assert.True(alert.UpdatePreferences(null, true).IsSuccess);
        Assert.True(alert.IsDue(FirstDelivery.AddMinutes(1)));
    }

    private static Alert CreateAlert(AlertFrequency frequency) =>
        Alert.Create(1, "Pasadena", 2500m, 2, true, false, frequency, "tenant@example.test").Value;
}
