using Homely.Domain.Enums;
using Homely.Domain.Common;
using Homely.Domain.Errors;

namespace Homely.Domain.Entities;

public sealed class RentalApplication : Entity<int>
{
    private RentalApplication()
    {
    }

    private RentalApplication(
        int propertyId,
        int tenantId,
        string name,
        string email,
        string phoneNumber,
        string? message,
        DateTimeOffset submittedAt,
        DateOnly? preferredMoveInDate)
    {
        PropertyId = propertyId;
        TenantId = tenantId;
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
        Message = message;
        ApplicationDate = submittedAt.UtcDateTime;
        PreferredMoveInDate = preferredMoveInDate;
        Status = ApplicationStatus.Pending;
    }

    public DateTime ApplicationDate { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public DateTime? DeniedAt { get; private set; }
    public DateOnly? PreferredMoveInDate { get; private set; }
    public int? RequestedLeaseMonths { get; private set; }
    public decimal? OfferedMonthlyRent { get; private set; }
    public decimal? OfferedSecurityDeposit { get; private set; }
    public decimal? OfferedApplicationFee { get; private set; }
    public ApplicationStatus Status { get; private set; }
    public int PropertyId { get; private set; }
    public Property Property { get; private set; } = null!;
    public int TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string? Message { get; private set; }
    public int? LeaseId { get; private set; }
    public Lease? Lease { get; private set; }

    public static Result<RentalApplication> Create(
        Property property,
        int tenantId,
        string name,
        string email,
        string phoneNumber,
        string? message,
        DateTimeOffset submittedAt,
        DateOnly? preferredMoveInDate,
        int? requestedLeaseMonths,
        bool hasPendingApplication)
    {
        if (hasPendingApplication)
            return Result<RentalApplication>.Failure(ApplicationErrors.AlreadyPending);

        if (property.Id <= 0)
            return Result<RentalApplication>.Failure(ApplicationErrors.InvalidPropertyId);

        if (tenantId <= 0)
            return Result<RentalApplication>.Failure(ApplicationErrors.InvalidTenantId);

        if (string.IsNullOrEmpty(name))
            return Result<RentalApplication>.Failure(ApplicationErrors.InvalidName);

        if (string.IsNullOrEmpty(email))
            return Result<RentalApplication>.Failure(ApplicationErrors.InvalidEmail);

        if (string.IsNullOrEmpty(phoneNumber))
            return Result<RentalApplication>.Failure(ApplicationErrors.InvalidPhoneNumber);

        if (message?.Length > 1000)
            return Result<RentalApplication>.Failure(ApplicationErrors.InvalidMessage);

        if (preferredMoveInDate is not null &&
            preferredMoveInDate < DateOnly.FromDateTime(submittedAt.UtcDateTime))
            return Result<RentalApplication>.Failure(ApplicationErrors.InvalidPreferredMoveInDate);

        var rent = requestedLeaseMonths is not null
            ? property
                .GetOfferedRent(requestedLeaseMonths.Value)
            : null;

        if ((property.HasLeaseOffers || requestedLeaseMonths.HasValue) && rent is null)
            return Result<RentalApplication>.Failure(ApplicationErrors.LeaseOfferUnavailable);

        var application = new RentalApplication(
            property.Id, tenantId, name, email, phoneNumber,
            string.IsNullOrWhiteSpace(message) ? null : message, submittedAt, preferredMoveInDate);

        if (rent.HasValue)
        {
            application.RequestedLeaseMonths = requestedLeaseMonths;
            application.OfferedMonthlyRent = rent;
            application.OfferedSecurityDeposit = property.SecurityDeposit;
            application.OfferedApplicationFee = property.ApplicationFee;
        }

        return Result<RentalApplication>.Success(application);
    }

    public Result<bool> Approve(DateOnly startDate, int durationMonths, DateTimeOffset approvedAt)
    {
        if (RequestedLeaseMonths is not null && durationMonths != RequestedLeaseMonths)
            return Result<bool>.Failure(ApplicationErrors.LeaseDurationMustMatchOffer);

        var remainingMonths = (9999 - startDate.Year) * 12 + 12 - startDate.Month;
        if (durationMonths <= 0 || durationMonths > remainingMonths)
            return Result<bool>.Failure(ApplicationErrors.InvalidLeaseDuration);

        var endDate = startDate.AddMonths(durationMonths).AddDays(-1);

        if (Status == ApplicationStatus.Approved && Lease?.StartDate == startDate &&
            Lease?.EndDate == endDate)
        {
            return Result<bool>.Success(false);
        }

        if (Status != ApplicationStatus.Pending || LeaseId.HasValue || Lease is not null)
            return Result<bool>.Failure(ApplicationErrors.CannotApprove);

        if (approvedAt.UtcDateTime < ApplicationDate ||
            startDate < DateOnly.FromDateTime(approvedAt.UtcDateTime))
        {
            return Result<bool>.Failure(ApplicationErrors.InvalidLeaseStart);
        }

        var lease = Entities.Lease.Create(
            PropertyId,
            TenantId,
            startDate,
            endDate,
            OfferedMonthlyRent ?? Property.PricePerMonth,
            OfferedSecurityDeposit ?? Property.SecurityDeposit);

        if (lease.IsFailure)
            return Result<bool>.Failure(lease.Error);

        Lease = lease.Value;
        ApprovedAt = approvedAt.UtcDateTime;
        Status = ApplicationStatus.Approved;
        return Result<bool>.Success(true);
    }

    public Result<bool> Deny(DateTimeOffset deniedAt)
    {
        if (Status == ApplicationStatus.Denied)
            return Result<bool>.Success(false);

        if (Status != ApplicationStatus.Pending)
            return Result<bool>.Failure(ApplicationErrors.CannotDeny);

        if (deniedAt.UtcDateTime <= ApplicationDate)
            return Result<bool>.Failure(ApplicationErrors.InvalidDenialDate);

        DeniedAt = deniedAt.UtcDateTime;
        Status = ApplicationStatus.Denied;
        return Result<bool>.Success(true);
    }
}