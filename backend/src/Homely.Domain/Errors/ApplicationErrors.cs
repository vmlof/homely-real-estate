using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class ApplicationErrors
{
    public static readonly Error InvalidDenialDate = new(
        "Application.InvalidDenialDate",
        "The denial date must be after the submission date.", ErrorType.Validation);

    public static readonly Error InvalidPreferredMoveInDate = new(
        "Application.InvalidPreferredMoveInDate",
        "The preferred move-in date cannot be before the submission date.", ErrorType.Validation);

    public static readonly Error InvalidLeaseStart = new(
        "Application.InvalidLeaseStart",
        "The lease must start on or after the approval date.", ErrorType.Validation);

    public static readonly Error InvalidLeaseDuration = new(
        "Application.InvalidLeaseDuration",
        "Enter a positive duration in months with a valid end date.", ErrorType.Validation);

    public static readonly Error AlreadyPending = new(
        "Application.AlreadyPending",
        "You already have a pending application for this property.",
        ErrorType.Conflict);

    public static readonly Error InvalidPropertyId = new(
        "Application.InvalidPropertyId", "Invalid property ID.", ErrorType.Validation);

    public static readonly Error InvalidApplicationId = new(
        "Application.InvalidApplicationId", "Invalid application ID.", ErrorType.Validation);

    public static readonly Error NotFound = new(
        "Application.NotFound", "Application not found.", ErrorType.NotFound);

    public static readonly Error InvalidTenantId = new(
        "Application.InvalidTenantId", "Invalid tenant ID.", ErrorType.Validation);

    public static readonly Error InvalidName = new(
        "Application.InvalidName", "Name cannot be empty.", ErrorType.Validation);

    public static readonly Error InvalidEmail = new(
        "Application.InvalidEmail", "Email cannot be empty.", ErrorType.Validation);

    public static readonly Error InvalidPhoneNumber = new(
        "Application.InvalidPhoneNumber",
        "Phone number cannot be empty.", ErrorType.Validation);

    public static readonly Error InvalidMessage = new(
        "Application.InvalidMessage", "Message must be 1000 characters or fewer.", ErrorType.Validation);

    public static readonly Error LeaseOfferUnavailable = new(
        "Application.LeaseOfferUnavailable",
        "Choose a lease term currently offered for this property.", ErrorType.Validation);

    public static readonly Error LeaseDurationMustMatchOffer = new(
        "Application.LeaseDurationMustMatchOffer",
        "The lease duration must match the term selected in the application.", ErrorType.Validation);

    public static readonly Error CannotApprove = new(
        "Application.CannotApprove",
        "The application cannot be approved in its current state.",
        ErrorType.Conflict);

    public static readonly Error CannotDeny = new(
        "Application.CannotDeny",
        "Only a pending application can be denied.",
        ErrorType.Conflict);
}
