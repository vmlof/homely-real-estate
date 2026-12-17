using Homely.Domain.Common;
using Homely.Domain.Errors;

namespace Homely.Domain.Entities;

public sealed class Review : Entity<int>
{
    private Review()
    {
    }

    private Review(string title, string message, int rating, int tenantId,
        int propertyId, DateTime createdAt)
    {
        Title = title;
        Message = message;
        Rating = rating;
        TenantId = tenantId;
        PropertyId = propertyId;
        CreatedAt = createdAt;
    }

    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public int Rating { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public int TenantId { get; private set; }
    public Tenant Tenant { get; private set; } = null!;

    public int PropertyId { get; private set; }
    public Property Property { get; private set; } = null!;

    internal static Result<Review> Add(string title, string message, int rating, int tenantId,
        int propertyId, DateTime createdAt)
    {
        if (rating < 1 || rating > 5)
            return Result<Review>.Failure(ReviewErrors.InvalidRating);

        if (tenantId <= 0)
            return Result<Review>.Failure(ReviewErrors.InvalidTenantId);

        if (propertyId <= 0)
            return Result<Review>.Failure(ReviewErrors.InvalidPropertyId);

        var review = new Review(title, message, rating, tenantId, propertyId, createdAt);
        return Result<Review>.Success(review);
    }


    internal Result Update(string title, string message, int rating)
    {
        if (rating < 1 || rating > 5)
            return Result.Failure(ReviewErrors.InvalidRating);

        Title = title;
        Message = message;
        Rating = rating;
        return Result.Success();
    }
}
