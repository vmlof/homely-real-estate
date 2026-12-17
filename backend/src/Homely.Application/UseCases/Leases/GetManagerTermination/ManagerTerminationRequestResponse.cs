namespace Homely.Application.UseCases.Leases.GetManagerTermination;

public sealed record ManagerTerminationRequestResponse(
    TerminationRequestSummary Request, string PropertyName, string TenantName,
    DateOnly LeaseEndDate, TerminationDateWindow? ApprovalWindow);
