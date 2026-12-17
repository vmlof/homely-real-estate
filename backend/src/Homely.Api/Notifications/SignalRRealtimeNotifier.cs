using Homely.Api.Hubs;
using Homely.Application.Abstractions.Notifications;
using Microsoft.AspNetCore.SignalR;

namespace Homely.Api.Notifications;

public sealed class SignalRRealtimeNotifier(
    IHubContext<NotificationHub> hub,
    ILogger<SignalRRealtimeNotifier> logger) : IRealtimeNotifier
{
    public async Task NotifyUserAsync(int userId, RealtimeNotification notification,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await hub.Clients.User(userId.ToString())
                .SendAsync("ReceiveNotification", notification, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not send notification {Type} to user {UserId}.",
                notification.Type, userId);
        }
    }
}