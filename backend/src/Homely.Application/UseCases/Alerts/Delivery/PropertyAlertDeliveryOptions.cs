namespace Homely.Application.UseCases.Alerts.Delivery;

public sealed record PropertyAlertDeliveryOptions(Uri FrontendBaseUrl)
{
    public TimeSpan ScanInterval { get; init; } = TimeSpan.FromMinutes(1);
}
