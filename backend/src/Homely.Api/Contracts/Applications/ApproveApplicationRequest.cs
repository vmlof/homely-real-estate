namespace Homely.Api.Contracts.Applications;

public sealed record ApproveApplicationRequest(DateOnly StartDate, int DurationMonths);