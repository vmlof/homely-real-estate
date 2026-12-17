using Homely.Application.UseCases.Properties.Monitoring.SendReport;
using Homely.Application.Abstractions.Email;
using Homely.Application.Abstractions.Notifications;
using Homely.Application.UseCases.Properties.Monitoring;
using Homely.Application.UseCases.Properties.Monitoring.DailyReport;
using Homely.Application.UseCases.Alerts.Delivery;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using Xunit;

namespace Homely.Application.UnitTests;

public sealed class PropertyMonitoringTests
{
    [Fact]
    public async Task DailyReportWaitsUntilNineInBrasiliaAndSendsOnlyOnce()
    {
        var dependencies = new ReportDependencies(CreateProperty());
        dependencies.DailyProperties = [dependencies.Property, CreateProperty("Second Home")];
        var options = new DailyReportOptions { ManagerUserId = ManagerUserId };
        var links = new PropertyAlertDeliveryOptions(new Uri("https://homely.example"));
        async Task Run(DateTimeOffset now) => await new SendDailyReportHandler(
            dependencies, dependencies, dependencies, dependencies, dependencies, options, links,
            new FixedClock(now), dependencies).Handle(new SendDailyReportCommand(), CancellationToken.None);

        var scheduled = new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);
        await Run(scheduled.AddTicks(-1));
        Assert.Null(dependencies.Email);
        await Run(scheduled);
        Assert.NotNull(dependencies.Email);
        Assert.Contains("Garden Apartment", dependencies.Email.TextBody);
        Assert.Contains("Second Home", dependencies.Email.TextBody);
        Assert.Equal(2, dependencies.CommitCount);
        Assert.Single(dependencies.Notifications);
        await Run(scheduled.AddMinutes(1));
        Assert.Equal(2, dependencies.CommitCount);
        Assert.True(dependencies.Property.Manager.User.ChangeEmail("new-address@example.test").IsSuccess);
        await Run(scheduled.AddDays(1));
        Assert.Equal("new-address@example.test", dependencies.Email!.To);
        Assert.Equal(4, dependencies.CommitCount);
    }

    [Fact]
    public async Task DailyReportRetriesAfterSmtpFailureAndReservationExpiry()
    {
        var dependencies = new ReportDependencies(CreateProperty()) { SmtpFailure = true };
        var options = new DailyReportOptions { ManagerUserId = ManagerUserId };
        var links = new PropertyAlertDeliveryOptions(new Uri("https://homely.example"));
        async Task Run(DateTimeOffset now) => await new SendDailyReportHandler(
            dependencies, dependencies, dependencies, dependencies, dependencies, options, links,
            new FixedClock(now), dependencies).Handle(new SendDailyReportCommand(), CancellationToken.None);
        var scheduled = new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);
        await Assert.ThrowsAsync<IOException>(() => Run(scheduled));
        Assert.Null(dependencies.Property.Manager.LastDailyReportAtUtc);
        dependencies.SmtpFailure = false;
        await Run(scheduled.AddMinutes(1));
        Assert.Null(dependencies.Email);
        await Run(scheduled.AddMinutes(5));
        Assert.NotNull(dependencies.Email);
        Assert.Single(dependencies.Notifications);
    }
    private const int ManagerUserId = 81;
    private static readonly DateTimeOffset PostedAt = new(2026, 12, 12, 23, 58, 0, TimeSpan.Zero);
    private static readonly PropertyMonitoringSchedule Schedule = new()
    {
        ReportFrequency = TimeSpan.FromMinutes(3),
        ScanInterval = TimeSpan.FromMinutes(3)
    };
    private static readonly DateTimeOffset DueAt = PostedAt + Schedule.ReportFrequency;
    private static readonly TimeSpan ReservationDuration = PropertyMonitoringSchedule.ReservationDuration;

    [Fact]
    public async Task HandlerWaitsUntilTheExactThreeMinuteBoundary()
    {
        var property = CreateProperty();

        var dependencies = new ReportDependencies(property);

        Assert.Equal(PropertyErrors.MonitoringNotDue, (await dependencies.RunAsync(DueAt.AddTicks(-1))).Error);
        Assert.Equal(0, dependencies.CommitCount);
        Assert.Null(dependencies.Email);
        Assert.Empty(dependencies.Notifications);
        Assert.True((await dependencies.RunAsync(DueAt)).IsSuccess);
        Assert.Equal(PropertyErrors.MonitoringNotDue,
            (await dependencies.RunAsync(DueAt + Schedule.ReportFrequency - TimeSpan.FromTicks(1))).Error);
        Assert.True((await dependencies.RunAsync(DueAt + Schedule.ReportFrequency)).IsSuccess);
    }

    [Fact]
    public async Task HandlerSendsTheCurrentSummaryAndCommitsTheConfirmation()
    {
        var dependencies = new ReportDependencies(CreateProperty());

        var result = await dependencies.RunAsync(DueAt);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, dependencies.CommitCount);
        Assert.Equal(DueAt, dependencies.Property.LastMonitoringReportAtUtc);
        Assert.NotNull(dependencies.Email);
        Assert.Equal("manager@example.test", dependencies.Email.To);
        Assert.NotNull(dependencies.Report);
        Assert.False(dependencies.Report.IsAvailable);
        Assert.Equal(3, dependencies.Report.PendingApplications);
        Assert.Equal(1200, dependencies.Report.MonthlyRent);
        Assert.Equal(new DateOnly(2026, 12, 13), dependencies.AvailabilityDate);
        var (userId, notification, commits) = Assert.Single(dependencies.Notifications);
        Assert.Equal(ManagerUserId, userId);
        Assert.Equal("property.monitoring.report.generated", notification.Type);
        Assert.Equal(DueAt.UtcDateTime, notification.OccurredAtUtc);
        Assert.Equal(2, commits);
    }

    [Fact]
    public async Task HandlerDoesNotSendWhenAnotherWorkerWinsTheReservation()
    {
        var dependencies = new ReportDependencies(CreateProperty()) { ConflictingCommit = 1 };

        var result = await dependencies.RunAsync(DueAt);

        Assert.Equal(PropertyErrors.MonitoringReservationLost, result.Error);
        Assert.Null(dependencies.Email);
        Assert.Empty(dependencies.Notifications);
        Assert.Equal(1, dependencies.CommitCount);
    }

    [Fact]
    public async Task DoesNotNotifyIfTheFinalConfirmationFails()
    {
        var dependencies = new ReportDependencies(CreateProperty()) { ConflictingCommit = 2 };

        var result = await dependencies.RunAsync(DueAt);

        Assert.Equal(PropertyErrors.MonitoringReservationLost, result.Error);
        Assert.NotNull(dependencies.Email);
        Assert.Empty(dependencies.Notifications);
    }

    [Fact]
    public async Task FailedSmtpLeavesTheReportUnconfirmedAndEligibleAfterTheReservationExpires()
    {
        var dependencies = new ReportDependencies(CreateProperty()) { SmtpFailure = true };

        await Assert.ThrowsAsync<IOException>(() => dependencies.RunAsync(DueAt));

        Assert.Equal(1, dependencies.CommitCount);
        Assert.Null(dependencies.Property.LastMonitoringReportAtUtc);
        Assert.Empty(dependencies.Notifications);

        dependencies.SmtpFailure = false;
        var result = await dependencies.RunAsync(DueAt + ReservationDuration);
        Assert.True(result.IsSuccess);
        Assert.Equal(DueAt + ReservationDuration, dependencies.Property.LastMonitoringReportAtUtc);
        Assert.Single(dependencies.Notifications);
    }

    private static Property CreateProperty(string name = "Garden Apartment")
    {
        var location = Location.Create("Main Street", "Austin", "TX", "US", "78701", 30, -97).Value;
        var property = Property.Create(name, "Description", 1200, 900, 40,
            false, true, 2, 1, 650, PropertyType.Apartment, [Amenity.Parking],
            [HighLight.Heating], [], location, 1, PostedAt).Value;
        var manager = Manager.Create(ManagerUserId, "Demo Manager", "5125550100").Value;
        var user = User.Create("manager@example.test", "hash", Role.Manager).Value;
        typeof(Manager).GetProperty(nameof(Manager.User))!.SetValue(manager, user);
        typeof(Property).GetProperty(nameof(Property.Manager))!.SetValue(property, manager);
        return property;
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class ReportDependencies(Property property) :
        IPropertyMonitoringRepository, IPropertyRepository, IRentalApplicationRepository,
        IEmailSender, IPropertyMonitoringEmailRenderer, IUnitOfWork, IRealtimeNotifier, IDailyReportManagerRepository
    {
        public Property Property { get; } = property;
        public List<Property>? DailyProperties { get; set; }
        public EmailMessage? Email { get; private set; }
        public PropertyMonitoringReport? Report { get; private set; }
        public DateOnly? AvailabilityDate { get; private set; }
        public int CommitCount { get; private set; }
        public int? ConflictingCommit { get; init; }
        public bool SmtpFailure { get; set; }
        public List<(int UserId, RealtimeNotification Notification, int CommitCount)> Notifications { get; } = [];

        public Task<Result> RunAsync(DateTimeOffset now) =>
            new SendPropertyMonitoringReportHandler(this, this, this, this, this, this, Schedule, new FixedClock(now), this)
                .Handle(new SendPropertyMonitoringReportCommand(1), CancellationToken.None);

        public Task NotifyUserAsync(int userId, RealtimeNotification notification, CancellationToken cancellationToken)
        {
            Notifications.Add((userId, notification, CommitCount));
            return Task.CompletedTask;
        }

        public EmailMessage Render(PropertyMonitoringReport report)
        {
            Report = report;
            return new EmailMessage(report.RecipientEmail, "Report", report.PropertyName);
        }

        public Task<Property?> GetForMonitoringReportAsync(int id, CancellationToken ct) =>
            Task.FromResult<Property?>(Property);

        public Task<Manager?> GetByUserIdAsync(int userId, CancellationToken ct) =>
            Task.FromResult<Manager?>(userId == Property.Manager.UserId ? Property.Manager : null);

        public Task<bool> IsAvailableAsync(int id, DateOnly today, CancellationToken ct)
        {
            AvailabilityDate = today;
            return Task.FromResult(false);
        }

        public Task<int> CountPendingByPropertyIdAsync(int id, CancellationToken ct) => Task.FromResult(3);

        public Task CommitAsync(CancellationToken ct)
        {
            CommitCount++;
            return ConflictingCommit == CommitCount
                ? Task.FromException(new ConcurrencyException("Test conflict", new InvalidOperationException()))
                : Task.CompletedTask;
        }

        public Task SendAsync(EmailMessage message, CancellationToken ct)
        {
            if (SmtpFailure)
                return Task.FromException(new IOException("SMTP unavailable"));

            Email = message;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<int>> GetDuePropertyIdsAsync(
            DateTimeOffset now, DateTimeOffset threshold, int limit, CancellationToken ct) =>
            throw new NotSupportedException();
        public void Add(Property item) => throw new NotSupportedException();
        public void Add(RentalApplication item) => throw new NotSupportedException();
        public Task<List<Property>> GetAllAsync(PropertySearchFilters filters, DateOnly today, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<Property?> GetByIdAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Property?> GetByIdToUpdateAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Property?> GetAvailableByIdAsync(int id, DateOnly today, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<Property?> GetManagedPropertyAsync(int id, int managerUserId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<List<Property>> GetManagerPropertiesAsync(int id, CancellationToken ct) =>
            Task.FromResult(DailyProperties ?? new List<Property> { Property });
        public Task<IReadOnlyList<PropertyMarketSnapshot>> GetManagerPropertyMarketSnapshotsAsync(
            int managerUserId, DateOnly today, CancellationToken ct) => throw new NotSupportedException();
        public Task<Property?> GetManagedPropertyForPriceChangeAsync(int id, int managerUserId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<IReadOnlyList<PropertyRent>> GetManagerPropertyRentsAsync(
            int managerUserId, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<PropertyRent>> GetMarketRentsByBedsAsync(
            int[] bedCounts, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<ReviewTotals> GetManagerReviewTotalsAsync(int managerUserId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
        public Task<IReadOnlyDictionary<ApplicationStatus, int>> CountByStatusForManagerAsync(
            int managerUserId, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<IReadOnlyList<int>> GetFavoritingUserIdsAsync(int propertyId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<bool> HasPendingAsync(int tenantId, int propertyId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<RentalApplication?> GetByIdForManagerAsync(int id, int managerId, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<List<RentalApplication>> GetByTenantUserIdAsync(int id, CancellationToken ct) =>
            throw new NotSupportedException();
        public Task<List<RentalApplication>> GetByManagerIdAsync(int id, CancellationToken ct) =>
            throw new NotSupportedException();
    }
}
