using Homely.Application.Common.DTOs;

namespace Homely.Application.UseCases.Applications.GetByTenant;

public sealed record TenantApplicationResponse(
    int Id,
    DateTime ApplicationDate,
    DateOnly? PreferredMoveInDate,
    DateTime? ApprovedAt,
    string Status,
    ApplicationPropertyResponse Property,
    ApplicationManagerContact Manager,
    ApplicationLeaseResponse? Lease,
    int? RequestedLeaseMonths,
    decimal? OfferedSecurityDeposit,
    decimal? OfferedApplicationFee);

public sealed record ApplicationManagerContact(
    string Name,
    string Email,
    string PhoneNumber);
