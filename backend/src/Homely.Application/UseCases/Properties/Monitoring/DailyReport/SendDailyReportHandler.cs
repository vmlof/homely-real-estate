using System.Globalization;
using System.Net;
using System.Text;
using Homely.Application.Abstractions.Email;
using Homely.Application.Abstractions.Notifications;
using Homely.Application.UseCases.Alerts.Delivery;
using Homely.Domain.Abstractions;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Properties.Monitoring.DailyReport;

public sealed record SendDailyReportCommand : IRequest;

public sealed class SendDailyReportHandler : IRequestHandler<SendDailyReportCommand>
{
    private readonly IDailyReportManagerRepository _managers;
    private readonly IPropertyRepository _properties;
    private readonly IRentalApplicationRepository _applications;
    private readonly IEmailSender _sender;
    private readonly IUnitOfWork _unitOfWork;
    private readonly DailyReportOptions _options;
    private readonly PropertyAlertDeliveryOptions _links;
    private readonly TimeProvider _clock;
    private readonly IRealtimeNotifier _notifier;

    public SendDailyReportHandler(
        IDailyReportManagerRepository managers,
        IPropertyRepository properties,
        IRentalApplicationRepository applications,
        IEmailSender sender,
        IUnitOfWork unitOfWork,
        DailyReportOptions options,
        PropertyAlertDeliveryOptions links,
        TimeProvider clock,
        IRealtimeNotifier notifier)
    {
        _managers = managers;
        _properties = properties;
        _applications = applications;
        _sender = sender;
        _unitOfWork = unitOfWork;
        _options = options;
        _links = links;
        _clock = clock;
        _notifier = notifier;
    }

    public async Task Handle(SendDailyReportCommand request, CancellationToken cancellationToken)
    {
        var now = _clock.GetUtcNow();
        var zone = TimeZoneInfo.FindSystemTimeZoneById(_options.TimeZone);
        var local = TimeZoneInfo.ConvertTime(now, zone);
        var localScheduled = DateTime.SpecifyKind(
            local.Date.Add(_options.SendTime), DateTimeKind.Unspecified);

        if (zone.IsInvalidTime(localScheduled) || zone.IsAmbiguousTime(localScheduled)) return;

        var scheduled = new DateTimeOffset(
            TimeZoneInfo.ConvertTimeToUtc(localScheduled, zone), TimeSpan.Zero);

        if (now < scheduled) return;

        var manager = await _managers.GetByUserIdAsync(_options.ManagerUserId, cancellationToken);
        if (manager is null) return;

        var listings = (await _properties.GetManagerPropertiesAsync(manager.UserId, cancellationToken))
            .Where(p => p.IsMonitored)
            .ToList();

        if (listings.Count == 0) return;

        var localStart = DateTime.SpecifyKind(local.Date, DateTimeKind.Unspecified);

        if (zone.IsInvalidTime(localStart) || zone.IsAmbiguousTime(localStart)) return;

        var dayStart = new DateTimeOffset(
            TimeZoneInfo.ConvertTimeToUtc(localStart, zone), TimeSpan.Zero);

        var reservation = manager.ReserveDailyReport(
            now, dayStart, PropertyMonitoringSchedule.ReservationDuration);

        if (reservation.IsFailure) return;

        try
        {
            await _unitOfWork.CommitAsync(cancellationToken);

            var today = DateOnly.FromDateTime(now.UtcDateTime);
            var text = new StringBuilder($"Hello {manager.Name},\n\nHere is your daily property report:\n\n");
            var html = new StringBuilder(
                $"<h1>Property monitoring report</h1><p>Hello {WebUtility.HtmlEncode(manager.Name)},</p>");

            foreach (var property in listings)
            {
                var available = await _properties
                    .IsAvailableAsync(property.Id, today, cancellationToken);

                var pending = await _applications
                    .CountPendingByPropertyIdAsync(property.Id, cancellationToken);

                var status = available ? "Available" : "Unavailable";
                var rent = property.PricePerMonth
                    .ToString("C2", CultureInfo.GetCultureInfo("en-US"));

                text.AppendLine(
                    $"{property.Name}\nAvailability: {status}\nMonthly rent: {rent} USD\nPending applications: {pending}\n");

                html.Append(
                    $"<h2>{WebUtility.HtmlEncode(property.Name)}</h2><p>Availability: {status}<br>Monthly rent: {rent} USD<br>Pending applications: {pending}</p>");
            }

            var url = new Uri(_links.FrontendBaseUrl, "/managers/properties").AbsoluteUri;

            text.AppendLine($"Manage your properties: {url}");
            html.Append($"<p><a href=\"{WebUtility.HtmlEncode(url)}\">Manage your properties</a></p>");

            using var timeout = new CancellationTokenSource(
                PropertyMonitoringSchedule.SendTimeout, _clock);

            using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                timeout.Token, cancellationToken);

            if (manager.DailyReportReservedUntilUtc - _clock.GetUtcNow() <=
                PropertyMonitoringSchedule.SendTimeout) return;

            await _sender.SendAsync(
                new EmailMessage(
                    manager.User.Email,
                    "Homely daily property report",
                    text.ToString(),
                    html.ToString()),
                linked.Token);

            var confirmedAt = _clock.GetUtcNow();

            if (manager.ConfirmDailyReport(reservation.Value, confirmedAt).IsSuccess)
            {
                await _unitOfWork.CommitAsync(cancellationToken);

                await _notifier.NotifyUserAsync(
                    manager.UserId,
                    new RealtimeNotification(
                        "property.monitoring.report.generated",
                        "Property monitoring report",
                        "Your daily property monitoring report is available.",
                        null,
                        confirmedAt.UtcDateTime),
                    cancellationToken);
            }
        }
        catch (ConcurrencyException)
        {
        }
    }
}