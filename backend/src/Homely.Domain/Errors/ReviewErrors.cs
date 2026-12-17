using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class ReviewErrors
{
    public static readonly Error ConcurrentChange = new(
        "Review.ConcurrentChange", "Reviews changed while saving. Please try again.",
        ErrorType.Conflict);

    public static readonly Error InvalidRating = new(
        "Review.InvalidRating", "The rating must be between 1 and 5.", ErrorType.Validation);

    public static readonly Error InvalidTenantId = new(
        "Review.InvalidTenantId", "Invalid tenant id.", ErrorType.Validation);

    public static readonly Error InvalidPropertyId = new(
        "Review.InvalidPropertyId", "Invalid property id.", ErrorType.Validation);

    public static readonly Error InvalidReview = new(
        "Review.InvalidReview", "Review cannot be null.", ErrorType.Validation);

    public static readonly Error DuplicateReview = new(
        "Review.DuplicateReview",
        "You have already reviewed this property.", ErrorType.Validation);

    public static readonly Error NotFound = new(
        "Review.NotFound",
        "Review not found.",
        ErrorType.NotFound);

    public static readonly Error NoStartedLease = new(
        "Review.NoStartedLease",
        "You can only write or edit a review for a property you have rented.",
        ErrorType.Forbidden);
}
