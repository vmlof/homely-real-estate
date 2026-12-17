namespace Homely.Application.UseCases.Properties.Monitoring;

public sealed record PropertyMonitoringReport(
    string RecipientEmail,
    string RecipientName,
    string PropertyName,
    bool IsAvailable,
    decimal MonthlyRent,
    int PendingApplications);
