using Homely.Application.Abstractions;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Reviews.Remove;

public sealed class RemoveReviewHandler(
    ICurrentUser currentUser,
    ITenantRepository tenantRepository,
    IPropertyRepository propertyRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveReviewCommand, Result>
{
    public async Task<Result> Handle(RemoveReviewCommand request, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result.Failure(UserErrors.Unauthorized);

        if (request.PropertyId <= 0)
            return Result.Failure(ReviewErrors.InvalidPropertyId);

        var tenant = await tenantRepository.GetUserByIdAsync(currentUser.UserId, cancellationToken);
        if (tenant is null)
            return Result.Failure(UserErrors.ProfileNotFound);

        var property = await propertyRepository.GetByIdToUpdateAsync(request.PropertyId, cancellationToken);
        if (property is null)
            return Result.Failure(PropertyErrors.NotFound);

        var result = property.RemoveReview(tenant.Id);
        if (result.IsFailure)
            return result;

        try
        {
            await unitOfWork.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (ConcurrencyException)
        {
            return Result.Failure(ReviewErrors.ConcurrentChange);
        }
    }
}
