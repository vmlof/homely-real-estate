using Homely.Application.Common.DTOs;

namespace Homely.Application.UseCases.Applications.GetByManager;

public sealed record ManagerApplicationResponse(
    int Id,
    DateTime ApplicationDate,
    DateOnly? PreferredMoveInDate,
    DateTime? ApprovedAt,
    string Status,
    ApplicationPropertyResponse Property,
    ApplicantContact Applicant,
    string? Message,
    ApplicationLeaseResponse? Lease,
    int? RequestedLeaseMonths,
    decimal? OfferedSecurityDeposit,
    decimal? OfferedApplicationFee);

public sealed record ApplicantContact(
    string Name,
    string Email,
    string PhoneNumber);
