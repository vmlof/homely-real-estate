using Homely.Application.UseCases.Alerts.Delivery;
using Homely.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Homely.Infrastructure.BackgroundJobs;

internal sealed class PropertyAlertWorker(
    IServiceScopeFactory scopes,
    PropertyAlertDeliveryOptions options,
    TimeProvider clock,
    ILogger<PropertyAlertWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.ScanInterval, clock);
        do
        {
            try
            {
                await ScanAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Could not scan for tenant property alerts.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ScanAsync(CancellationToken cancellationToken)
    {
        const int batchSize = 50;
        var afterId = 0;
        var now = clock.GetUtcNow().UtcDateTime;
        while (!cancellationToken.IsCancellationRequested)
        {
            IReadOnlyList<int> ids;
            await using (var scope = scopes.CreateAsyncScope())
            {
                var delivery = scope.ServiceProvider.GetRequiredService<IAlertDeliveryRepository>();
                ids = await delivery.GetDueIdsAsync(afterId, batchSize, now, cancellationToken);
            }

            foreach (var id in ids)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    await using var scope = scopes.CreateAsyncScope();
                    var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                    await sender.Send(new SendPropertyAlertCommand(id), cancellationToken);
                }
                catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
                {
                    logger.LogWarning(exception, "Could not deliver tenant property alert {AlertId}.", id);
                }
            }

            if (ids.Count < batchSize)
                return;

            afterId = ids[^1];
        }
    }
}
