using Homely.Domain.ValueObjects;

namespace Homely.Application.UseCases.Properties.GetReviews;

public sealed record PublicPropertyReview(
    int Id,
    string AuthorDisplayName,
    int Rating,
    string? Title,
    string? Message,
    DateTime PublishedAt,
    string LeaseStartMonth,
    string LeaseEndMonth);

public sealed record PropertyReviewsResponse(
    ReviewRatingSummary Summary,
    IReadOnlyList<PublicPropertyReview> Reviews);
