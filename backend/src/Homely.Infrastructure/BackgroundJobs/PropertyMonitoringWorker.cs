using Homely.Application.UseCases.Properties.Monitoring.SendReport;
using Homely.Application.UseCases.Properties.Monitoring.GetDueReports;
using Homely.Application.UseCases.Properties.Monitoring;
using Homely.Domain.Errors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Homely.Infrastructure.BackgroundJobs;

public sealed class PropertyMonitoringWorker(
    IServiceScopeFactory scopeFactory,
    PropertyMonitoringSchedule schedule,
    TimeProvider timeProvider,
    ILogger<PropertyMonitoringWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            do
            {
                try
                {
                    await ProcessBatchAsync(stoppingToken);
                }
                catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(exception, "Could not scan for property monitoring reports.");
                }
                await Task.Delay(schedule.ScanInterval, timeProvider, stoppingToken);
            } while (!stoppingToken.IsCancellationRequested);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<int> propertyIds;
        await using (var scope = scopeFactory.CreateAsyncScope())
        {
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            propertyIds = await sender.Send(new GetDuePropertyMonitoringReportsQuery(), cancellationToken);
        }

        foreach (var propertyId in propertyIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                var result = await sender.Send(new SendPropertyMonitoringReportCommand(propertyId), cancellationToken);

                if (result.IsFailure && result.Error != PropertyErrors.MonitoringNotDue)
                    logger.LogWarning("Property {PropertyId} monitoring report skipped ({Code}).",
                        propertyId, result.Error.Code);
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Could not send the monitoring report for property {PropertyId}.", propertyId);
            }
        }
    }
}
