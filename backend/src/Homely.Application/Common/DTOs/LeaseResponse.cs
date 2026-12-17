namespace Homely.Application.Common.DTOs;

public sealed record LeaseResponse(
    int Id,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Rent,
    decimal Deposit,
    int PropertyId,
    int TenantId
);
