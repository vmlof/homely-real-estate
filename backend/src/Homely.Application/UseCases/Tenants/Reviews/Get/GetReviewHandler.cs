using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Application.Common.DTOs.Mappings;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Reviews.Get;

public sealed class GetReviewHandler : IRequestHandler<GetReviewQuery, Result<ReviewResponse>>
{
    private readonly ICurrentUser _currentUser;
    private readonly ITenantRepository _tenantRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILeaseRepository _leaseRepository;
    private readonly TimeProvider _timeProvider;

    public GetReviewHandler(
        ICurrentUser currentUser,
        ITenantRepository tenantRepository,
        IPropertyRepository propertyRepository,
        ILeaseRepository leaseRepository,
        TimeProvider timeProvider)
    {
        _currentUser = currentUser;
        _tenantRepository = tenantRepository;
        _propertyRepository = propertyRepository;
        _leaseRepository = leaseRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<ReviewResponse>> Handle(GetReviewQuery request, CancellationToken cancellationToken)
    {
        if (request.PropertyId <= 0)
            return Result<ReviewResponse>.Failure(ReviewErrors.InvalidPropertyId);

        var tenant = await _tenantRepository.GetUserByIdAsync(_currentUser.UserId, cancellationToken);
        if (tenant is null)
            return Result<ReviewResponse>.Failure(UserErrors.ProfileNotFound);

        var property = await _propertyRepository.GetByIdAsync(request.PropertyId, cancellationToken);
        if (property is null)
            return Result<ReviewResponse>.Failure(PropertyErrors.NotFound);

        var review = property.GetTenantReview(tenant.Id);
        if (review is null)
            return Result<ReviewResponse>.Failure(ReviewErrors.NotFound);

        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        
        var canEdit = await _leaseRepository
            .HasStartedLeaseAsync(tenant.Id, request.PropertyId, today, cancellationToken);

        return Result<ReviewResponse>.Success(review.ToReviewResponse(property, tenant.Name, canEdit));
    }
}