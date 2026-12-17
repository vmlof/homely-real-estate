using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Reviews.GetList;

public sealed class GetTenantReviewsHandler(
    ICurrentUser currentUser,
    ITenantRepository tenantRepository,
    IReviewRepository reviewRepository,
    ILeaseRepository leaseRepository,
    IPropertyPhotoUrlProvider photos,
    TimeProvider timeProvider) : IRequestHandler<GetTenantReviewsQuery, Result<List<TenantReviewItem>>>
{
    public async Task<Result<List<TenantReviewItem>>> Handle(GetTenantReviewsQuery request,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<List<TenantReviewItem>>.Failure(UserErrors.Unauthorized);

        var tenant = await tenantRepository.GetUserByIdAsync(currentUser.UserId, cancellationToken);
        if (tenant is null)
            return Result<List<TenantReviewItem>>.Failure(UserErrors.ProfileNotFound);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        var reviews = await reviewRepository
            .GetByTenantAsync(tenant.Id, cancellationToken);

        if (reviews.Count == 0)
            return Result<List<TenantReviewItem>>.Success([]);

        var leases = await leaseRepository
            .GetByTenantUserAsync(currentUser.UserId, cancellationToken);

        return Result<List<TenantReviewItem>>.Success(
            reviews.ToTenantReviewItems(leases, today, tenant.Name, photos));
    }
}