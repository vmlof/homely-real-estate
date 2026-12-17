namespace Homely.Application.Abstractions.Notifications;

public sealed record RealtimeNotification(
    string Type,
    string Title,
    string Message,
    int? ReferenceId,
    DateTime OccurredAtUtc);
