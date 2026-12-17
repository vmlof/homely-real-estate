namespace Homely.Application.UseCases.Properties.Monitoring.DailyReport;

public sealed class DailyReportOptions
{
    public int ManagerUserId { get; init; }
    public TimeSpan SendTime { get; init; } = TimeSpan.FromHours(9);
    public string TimeZone { get; init; } = "America/Sao_Paulo";
    public TimeSpan ScanInterval { get; init; } = TimeSpan.FromMinutes(1);
}