using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;

namespace Homely.Domain.Entities;

public sealed class LeaseTerminationRequest : Entity<int>
{
    public const int MaxMessageLength = 1000;

    private LeaseTerminationRequest()
    {
    }

    public int LeaseId { get; private set; }
    public Lease Lease { get; private set; } = null!;
    public DateOnly RequestedEndDate { get; private set; }
    public DateOnly LeaseEndDateAtSubmission { get; private set; }
    public string? Message { get; private set; }
    public DateTimeOffset SubmittedAt { get; private set; }
    public LeaseTerminationRequestStatus Status { get; private set; }
    public DateOnly? ApprovedEndDate { get; private set; }
    public DateTimeOffset? DecidedAt { get; private set; }

    public static Result<LeaseTerminationRequest> Create(
        Lease lease,
        DateOnly requestedEndDate,
        string? message,
        DateTimeOffset submittedAt,
        bool hasPendingRequest)
    {
        var today = DateOnly.FromDateTime(submittedAt.UtcDateTime);

        if (lease.Id <= 0 || !lease.IsActiveOn(today))
            return Result<LeaseTerminationRequest>.Failure(LeaseTerminationRequestErrors.LeaseNotActive);

        if (hasPendingRequest)
            return Result<LeaseTerminationRequest>.Failure(LeaseTerminationRequestErrors.AlreadyPending);

        if (requestedEndDate < today || requestedEndDate >= lease.EndDate)
            return Result<LeaseTerminationRequest>.Failure(LeaseTerminationRequestErrors.InvalidEndDate);

        if (message?.Length > MaxMessageLength)
            return Result<LeaseTerminationRequest>.Failure(LeaseTerminationRequestErrors.InvalidMessage);

        return Result<LeaseTerminationRequest>.Success(new LeaseTerminationRequest
        {
            LeaseId = lease.Id,
            RequestedEndDate = requestedEndDate,
            LeaseEndDateAtSubmission = lease.EndDate,
            Message = string.IsNullOrWhiteSpace(message) ? null : message.Trim(),
            SubmittedAt = submittedAt.ToUniversalTime(),
            Status = LeaseTerminationRequestStatus.Pending,
        });
    }

    public Result<bool> Approve(Lease lease, DateOnly endDate, DateTimeOffset decidedAt)
    {
        if (lease.Id != LeaseId)
            return Result<bool>.Failure(LeaseTerminationRequestErrors.LeaseNotFound);

        if (Status == LeaseTerminationRequestStatus.Approved && ApprovedEndDate == endDate)
            return Result<bool>.Success(false);

        var validation = ValidateDecision(decidedAt);
        if (validation.IsFailure)
            return Result<bool>.Failure(validation.Error);

        var result = lease.ShortenTo(endDate, DateOnly.FromDateTime(decidedAt.UtcDateTime));
        if (result.IsFailure)
            return Result<bool>.Failure(result.Error);

        ApprovedEndDate = endDate;
        DecidedAt = decidedAt.ToUniversalTime();
        Status = LeaseTerminationRequestStatus.Approved;
        return Result<bool>.Success(true);
    }

    public Result<bool> Deny(DateTimeOffset decidedAt)
    {
        if (Status == LeaseTerminationRequestStatus.Denied)
            return Result<bool>.Success(false);

        var validation = ValidateDecision(decidedAt);
        if (validation.IsFailure)
            return Result<bool>.Failure(validation.Error);

        DecidedAt = decidedAt.ToUniversalTime();
        Status = LeaseTerminationRequestStatus.Denied;
        return Result<bool>.Success(true);
    }

    private Result ValidateDecision(DateTimeOffset decidedAt)
    {
        if (Status != LeaseTerminationRequestStatus.Pending)
            return Result.Failure(LeaseTerminationRequestErrors.AlreadyDecided);

        if (decidedAt < SubmittedAt)
            return Result.Failure(LeaseTerminationRequestErrors.InvalidDecisionTime);

        return Result.Success();
    }
}