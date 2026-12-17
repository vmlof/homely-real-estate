namespace Homely.Application.UseCases.Properties.Monitoring;

public sealed record PropertyMonitoringSchedule
{
    public TimeSpan ReportFrequency { get; init; } = TimeSpan.FromHours(24);
    public TimeSpan ScanInterval { get; init; } = TimeSpan.FromMinutes(30);
    public static readonly TimeSpan ReservationDuration = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan SendTimeout = TimeSpan.FromMinutes(1);
    public const int BatchSize = 50;
}
