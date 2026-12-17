using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Homely.Api.Hubs;

[Authorize]
public sealed class NotificationHub : Hub
{
}
