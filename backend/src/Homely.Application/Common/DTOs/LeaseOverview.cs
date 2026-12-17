using Homely.Application.Common.DTOs;
using Homely.Domain.Enums;

namespace Homely.Application.Common.DTOs;

public sealed record LeaseOverview(
    int Id,
    TenantOverview Tenant,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Rent);
