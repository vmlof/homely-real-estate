namespace Homely.Application.UseCases.Leases.GetTenantTermination;

public sealed record TenantTerminationRequestsResponse(
    IReadOnlyList<TerminationRequestSummary> History,
    TerminationDateWindow? RequestWindow);