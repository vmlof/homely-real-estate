using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class LeaseTerminationRequestErrors
{
    public static readonly Error LeaseNotFound = new(
        "LeaseTerminationRequest.LeaseNotFound", "Lease not found.", ErrorType.NotFound);

    public static readonly Error LeaseNotActive = new(
        "LeaseTerminationRequest.LeaseNotActive",
        "Only active leases can be terminated early.", ErrorType.Conflict);

    public static readonly Error AlreadyPending = new(
        "LeaseTerminationRequest.AlreadyPending",
        "This lease already has a pending termination request.", ErrorType.Conflict);

    public static readonly Error InvalidEndDate = new(
        "LeaseTerminationRequest.InvalidEndDate",
        "Choose a date from today (UTC) through the day before the lease ends.", ErrorType.Validation);

    public static readonly Error InvalidMessage = new(
        "LeaseTerminationRequest.InvalidMessage",
        "Message must be 1000 characters or fewer.", ErrorType.Validation);

    public static readonly Error InvalidRequestId = new(
        "LeaseTerminationRequest.InvalidRequestId", "Invalid termination request ID.",
        ErrorType.Validation);

    public static readonly Error NotFound = new(
        "LeaseTerminationRequest.NotFound", "Termination request not found.",
        ErrorType.NotFound);

    public static readonly Error AlreadyDecided = new(
        "LeaseTerminationRequest.AlreadyDecided",
        "This termination request has already been decided.",
        ErrorType.Conflict);

    public static readonly Error InvalidDecisionTime = new(
        "LeaseTerminationRequest.InvalidDecisionTime", "The decision cannot precede the request.",
        ErrorType.Validation);

    public static readonly Error DecisionConflict = new(
        "LeaseTerminationRequest.DecisionConflict",
        "The request or lease changed while saving the decision.",
        ErrorType.Conflict);
}