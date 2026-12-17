using Homely.Domain.Entities;
using Xunit;

namespace Homely.Domain.UnitTests;

public sealed class ManagerDailyReportTests
{
    [Fact]
    public void AllowsOnlyOneConfirmedReportPerDayAndRecoversExpiredReservations()
    {
        var manager = Manager.Create(1, "John Smith", "123").Value;
        var day = new DateTimeOffset(2026, 12, 15, 3, 0, 0, TimeSpan.Zero);
        var now = day.AddHours(9);
        var first = manager.ReserveDailyReport(now, day, TimeSpan.FromMinutes(5));
        Assert.True(first.IsSuccess);
        Assert.True(manager.ReserveDailyReport(now, day, TimeSpan.FromMinutes(5)).IsFailure);
        Assert.True(manager.ConfirmDailyReport(first.Value, now.AddMinutes(5)).IsFailure);
        var retry = manager.ReserveDailyReport(now.AddMinutes(5), day, TimeSpan.FromMinutes(5));
        Assert.True(retry.IsSuccess);
        Assert.True(manager.ConfirmDailyReport(retry.Value, now.AddMinutes(6)).IsSuccess);
        Assert.True(manager.ReserveDailyReport(now.AddHours(1), day, TimeSpan.FromMinutes(5)).IsFailure);
        Assert.True(manager.ReserveDailyReport(now.AddDays(1), day.AddDays(1), TimeSpan.FromMinutes(5)).IsSuccess);
    }
}
