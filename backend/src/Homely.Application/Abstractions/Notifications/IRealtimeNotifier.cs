namespace Homely.Application.Abstractions.Notifications;

public interface IRealtimeNotifier
{
    Task NotifyUserAsync(
        int userId,
        RealtimeNotification notification,
        CancellationToken cancellationToken = default);
}
