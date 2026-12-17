using Homely.Application.Abstractions.Email;
using Homely.Application.Abstractions.Notifications;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Properties.Monitoring.SendReport;

public sealed class SendPropertyMonitoringReportHandler(
    IPropertyMonitoringRepository monitoring,
    IPropertyRepository properties,
    IRentalApplicationRepository applications,
    IEmailSender emailSender,
    IPropertyMonitoringEmailRenderer emailRenderer,
    IUnitOfWork unitOfWork,
    PropertyMonitoringSchedule schedule,
    TimeProvider timeProvider,
    IRealtimeNotifier notifier) : IRequestHandler<SendPropertyMonitoringReportCommand, Result>
{
    public async Task<Result> Handle(
        SendPropertyMonitoringReportCommand request, CancellationToken cancellationToken)
    {
        var property = await monitoring.GetForMonitoringReportAsync(request.PropertyId, cancellationToken);
        if (property is null)
            return Result.Failure(PropertyErrors.NotFound);

        var now = timeProvider.GetUtcNow();
        var reservation = property.ReserveMonitoringReport(now, schedule.ReportFrequency,
            PropertyMonitoringSchedule.ReservationDuration);
        if (reservation.IsFailure)
            return reservation;

        DateTimeOffset confirmedAt;
        try
        {
            await unitOfWork.CommitAsync(cancellationToken);

            var today = DateOnly.FromDateTime(now.UtcDateTime);
            var available = await properties.IsAvailableAsync(property.Id, today, cancellationToken);
            var pending = await applications.CountPendingByPropertyIdAsync(property.Id, cancellationToken);
            var email = emailRenderer.Render(new PropertyMonitoringReport(
                property.Manager.User.Email,
                property.Manager.Name,
                property.Name,
                available,
                property.PricePerMonth,
                pending));

            var canSend = property.EnsureMonitoringReportCanBeSent(
                reservation.Value, timeProvider.GetUtcNow(), PropertyMonitoringSchedule.SendTimeout);
            if (canSend.IsFailure)
                return canSend;

            using var timeout = new CancellationTokenSource(PropertyMonitoringSchedule.SendTimeout, timeProvider);
            using var sendCancellation = CancellationTokenSource.CreateLinkedTokenSource(
                timeout.Token, cancellationToken);
            await emailSender.SendAsync(email, sendCancellation.Token);

            confirmedAt = timeProvider.GetUtcNow();
            var confirmed = property.ConfirmMonitoringReport(reservation.Value, confirmedAt);
            if (confirmed.IsFailure)
                return confirmed;

            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch (ConcurrencyException)
        {
            return Result.Failure(PropertyErrors.MonitoringReservationLost);
        }

        await notifier.NotifyUserAsync(property.Manager.UserId, new RealtimeNotification(
            "property.monitoring.report.generated", "Property monitoring report",
            $"The monitoring report for {property.Name} is available.",
            ReferenceId: null, OccurredAtUtc: confirmedAt.UtcDateTime), cancellationToken);

        return Result.Success();
    }
}
