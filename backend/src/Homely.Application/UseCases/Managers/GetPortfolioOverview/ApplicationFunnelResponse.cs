namespace Homely.Application.UseCases.Managers.GetPortfolioOverview;

public sealed record ApplicationFunnelResponse(
    int PendingCount, int ApprovedCount, int DeniedCount, int TotalCount, decimal ApprovalRatePercentage);
