using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Managers.GetListingHealth;

public sealed class GetManagerListingHealthHandler(
    ICurrentUser currentUser,
    IManagerRepository managerRepository,
    IPropertyRepository propertyRepository,
    TimeProvider timeProvider)
    : IRequestHandler<GetManagerListingHealthQuery, Result<IReadOnlyList<ListingHealthItemResponse>>>
{
    public async Task<Result<IReadOnlyList<ListingHealthItemResponse>>> Handle(
        GetManagerListingHealthQuery request, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<IReadOnlyList<ListingHealthItemResponse>>.Failure(UserErrors.Unauthorized);

        var manager = await managerRepository.GetUserByIdAsync(currentUser.UserId, cancellationToken);
        if (manager is null)
            return Result<IReadOnlyList<ListingHealthItemResponse>>.Failure(ManagerErrors.NotFound);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        var snapshots = await propertyRepository
            .GetManagerPropertyMarketSnapshotsAsync(currentUser.UserId, today, cancellationToken);

        var items = snapshots.Select(snapshot =>
        {
            var assessment = snapshot.Property.EvaluateListingHealth(snapshot.MarketAverageRent,
                snapshot.PendingApplicationsCount, snapshot.FavoritesCount, snapshot.ReviewsCount);

            return snapshot.ToListingHealthItemResponse(assessment);
        }).OrderBy(item => item.Score).ThenBy(item => item.PropertyName).ToList().AsReadOnly();

        return Result<IReadOnlyList<ListingHealthItemResponse>>.Success(items);
    }
}