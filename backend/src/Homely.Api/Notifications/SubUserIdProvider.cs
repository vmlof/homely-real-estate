using Microsoft.AspNetCore.SignalR;

namespace Homely.Api.Notifications;

public sealed class SubUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection) =>
        connection.User?.FindFirst("sub")?.Value;
}
