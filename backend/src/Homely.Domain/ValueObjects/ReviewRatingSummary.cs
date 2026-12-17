using Homely.Domain.Entities;

namespace Homely.Domain.ValueObjects;

public sealed record RatingCount(int Rating, int Count);

public sealed class ReviewRatingSummary
{
    private ReviewRatingSummary(int totalCount, double? averageRating, IReadOnlyList<RatingCount> distribution)
    {
        TotalCount = totalCount;
        AverageRating = averageRating;
        Distribution = distribution;
    }

    public int TotalCount { get; }
    public double? AverageRating { get; }
    public IReadOnlyList<RatingCount> Distribution { get; }

    public static ReviewRatingSummary FromReviews(IEnumerable<Review> reviews)
    {
        var counts = reviews.GroupBy(review => review.Rating)
            .ToDictionary(group => group.Key, group => group.Count());

        var distribution = Enumerable.Range(1, 5).Reverse()
            .Select(rating => new RatingCount(rating, counts.GetValueOrDefault(rating)))
            .ToList();

        var total = distribution.Sum(bucket => bucket.Count);
        var sum = distribution.Sum(bucket => (long)bucket.Rating * bucket.Count);

        return new ReviewRatingSummary(total, total == 0 ? null : (double)sum / total, distribution.AsReadOnly());
    }
}