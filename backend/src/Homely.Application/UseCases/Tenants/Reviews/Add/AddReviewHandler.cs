using Homely.Application.Abstractions;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Reviews.Add;

public sealed class AddReviewHandler : IRequestHandler<AddReviewCommand, Result>
{
    private readonly ICurrentUser _currentUser;
    private readonly ITenantRepository _tenantRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILeaseRepository _leaseRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;


    public AddReviewHandler(
        ICurrentUser currentUser,
        ITenantRepository tenantRepository,
        IPropertyRepository propertyRepository,
        ILeaseRepository leaseRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _currentUser = currentUser;
        _tenantRepository = tenantRepository;
        _propertyRepository = propertyRepository;
        _leaseRepository = leaseRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<Result> Handle(AddReviewCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result.Failure(UserErrors.Unauthorized);

        if (request.PropertyId <= 0)
            return Result.Failure(ReviewErrors.InvalidPropertyId);

        var tenant = await _tenantRepository.GetUserByIdAsync(_currentUser.UserId, cancellationToken);
        if (tenant is null)
            return Result.Failure(UserErrors.ProfileNotFound);

        var property = await _propertyRepository.GetByIdToUpdateAsync(request.PropertyId, cancellationToken);
        if (property is null)
            return Result.Failure(PropertyErrors.NotFound);

        var submittedAt = _timeProvider.GetUtcNow();
        var today = DateOnly.FromDateTime(submittedAt.UtcDateTime);

        var lease = await _leaseRepository
            .GetStartedLeaseAsync(tenant.Id, request.PropertyId, today, cancellationToken);

        var result = property.SubmitTenantReview(
            lease, submittedAt, tenant.Id, request.Title,
            request.Message, request.Rating, request.UpdateOnly);

        if (result.IsFailure)
            return result;

        try
        {
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (ConcurrencyException)
        {
            return Result.Failure(ReviewErrors.ConcurrentChange);
        }
    }
}
