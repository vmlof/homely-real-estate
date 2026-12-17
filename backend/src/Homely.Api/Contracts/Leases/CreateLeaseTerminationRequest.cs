namespace Homely.Api.Contracts.Leases;

public sealed record CreateLeaseTerminationRequest(
    DateOnly RequestedEndDate,
    string? Message);
