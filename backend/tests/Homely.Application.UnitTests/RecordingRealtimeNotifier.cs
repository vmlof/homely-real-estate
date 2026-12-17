using Homely.Application.Abstractions.Notifications;

namespace Homely.Application.UnitTests;

internal sealed class RecordingRealtimeNotifier(Action beforeSend) : IRealtimeNotifier
{
    public List<(int UserId, RealtimeNotification Notification)> Calls { get; } = [];

    public Task NotifyUserAsync(
        int userId, RealtimeNotification notification, CancellationToken cancellationToken = default)
    {
        beforeSend();
        Calls.Add((userId, notification));
        return Task.CompletedTask;
    }
}
