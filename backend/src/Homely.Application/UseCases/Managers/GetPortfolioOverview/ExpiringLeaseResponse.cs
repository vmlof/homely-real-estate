namespace Homely.Application.UseCases.Managers.GetPortfolioOverview;

public sealed record ExpiringLeaseResponse(
    int LeaseId,
    int PropertyId,
    string PropertyName,
    string TenantName,
    decimal MonthlyRent,
    DateOnly EndDate,
    int DaysRemaining);
