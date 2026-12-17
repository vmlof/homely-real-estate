using System.Globalization;
using Homely.Application.Abstractions.Photos;
using Homely.Application.UseCases.Properties.GetReviews;
using Homely.Application.UseCases.Tenants.Reviews;
using Homely.Application.UseCases.Tenants.Reviews.GetList;
using Homely.Domain.Entities;
using Homely.Domain.ValueObjects;

namespace Homely.Application.Common.DTOs.Mappings;

public static class ReviewExtensions
{
    public static ReviewResponse ToReviewResponse(
        this Review review,
        Property property,
        string tenantName,
        bool canEdit)
    {
        return new ReviewResponse(
            property.Location.Address, property.Location.City, review.Title, review.Message,
            review.Rating, review.CreatedAt, tenantName, canEdit);
    }

    public static List<TenantReviewItem> ToTenantReviewItems(
        this IEnumerable<Review> reviews,
        IEnumerable<Lease> leases,
        DateOnly today,
        string tenantName,
        IPropertyPhotoUrlProvider photos)
    {
        var leasesByProperty = leases.ToLookup(lease => lease.PropertyId);

        return reviews.Select(review =>
        {
            var property = review.Property;
            var propertyLeases = leasesByProperty[property.Id];
            var postedOn = DateOnly.FromDateTime(review.CreatedAt);
            var historicalLease = SelectLeaseForReview(propertyLeases, postedOn);

            return new TenantReviewItem(
                review.ToReviewResponse(property, tenantName, propertyLeases
                    .Any(lease => lease.HasStartedOn(today))),
                new ReviewPropertyResponse(property.Id, property.Name, property.GetPhotoUrls(photos)),
                historicalLease?.StartDate, historicalLease?.EndDate);
        }).ToList();
    }

    public static PropertyReviewsResponse ToPublicPropertyReviews(
        this IEnumerable<Review> reviews, IEnumerable<Lease> propertyLeases)
    {
        var leasesByTenant = propertyLeases.ToLookup(lease => (lease.TenantId, lease.PropertyId));
        var verified = new List<Review>();
        var cards = new List<PublicPropertyReview>();

        foreach (var review in reviews)
        {
            var postedOn = DateOnly.FromDateTime(review.CreatedAt);
            var lease = SelectLeaseForReview(leasesByTenant[(review.TenantId, review.PropertyId)], postedOn);
            if (lease is null)
                continue;

            verified.Add(review);
            cards.Add(new PublicPropertyReview(
                review.Id, AuthorDisplayName(review.Tenant.Name), review.Rating, review.Title, review.Message,
                review.CreatedAt, lease.StartDate.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                lease.EndDate.ToString("yyyy-MM", CultureInfo.InvariantCulture)));
        }

        return new PropertyReviewsResponse(ReviewRatingSummary.FromReviews(verified), cards);
    }

    private static Lease? SelectLeaseForReview(IEnumerable<Lease> leases, DateOnly postedOn)
    {
        return leases.Where(lease => lease.HasStartedOn(postedOn))
            .OrderByDescending(lease => lease.IsActiveOn(postedOn))
            .ThenByDescending(lease => lease.IsActiveOn(postedOn) ? lease.StartDate : lease.EndDate)
            .ThenBy(lease => lease.Id)
            .FirstOrDefault();
    }

    private static string AuthorDisplayName(string name)
    {
        var parts = name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "Tenant",
            1 => parts[0],
            _ => $"{parts[0]} {StringInfo.GetNextTextElement(parts[^1])}."
        };
    }
}