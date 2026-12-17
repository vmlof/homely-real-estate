using Homely.Application.Common.DTOs.Mappings;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Properties.GetReviews;

public sealed class GetPropertyReviewsHandler(
    IPropertyRepository propertyRepository,
    IReviewRepository reviewRepository,
    ILeaseRepository leaseRepository,
    TimeProvider timeProvider) : IRequestHandler<GetPropertyReviewsQuery, Result<PropertyReviewsResponse>>
{
    public async Task<Result<PropertyReviewsResponse>> Handle(
        GetPropertyReviewsQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        if (!await propertyRepository.IsAvailableAsync(request.PropertyId, today, cancellationToken))
            return Result<PropertyReviewsResponse>.Failure(PropertyErrors.NotFound);

        var reviews = await reviewRepository
            .GetByPropertyAsync(request.PropertyId, cancellationToken);
        
        if (reviews.Count == 0)
            return Result<PropertyReviewsResponse>.Success(
                reviews.ToPublicPropertyReviews([]));

        var leases = await leaseRepository
            .GetStartedLeasesForPropertyAsync(request.PropertyId, today, cancellationToken);
        
        return Result<PropertyReviewsResponse>.Success(reviews.ToPublicPropertyReviews(leases));
    }
}
