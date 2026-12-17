using FluentValidation;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Notifications;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Managers.UpdatePropertyPrice;

public sealed class UpdateManagerPropertyPriceHandler(
    IValidator<UpdateManagerPropertyPriceCommand> validator,
    ICurrentUser currentUser,
    IPropertyRepository propertyRepository,
    IUnitOfWork unitOfWork,
    IRealtimeNotifier notifier,
    TimeProvider timeProvider) : IRequestHandler<UpdateManagerPropertyPriceCommand, Result>
{
    public async Task<Result> Handle(UpdateManagerPropertyPriceCommand request, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result.Failure(UserErrors.Unauthorized);

        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result.Failure(validation.Errors[0].PropertyName == nameof(request.PropertyId)
                ? PropertyErrors.InvalidId
                : PropertyErrors.InvalidPricePerMonth);

        var property = await propertyRepository.GetManagedPropertyForPriceChangeAsync(
            request.PropertyId, currentUser.UserId, cancellationToken);
        if (property is null)
            return Result.Failure(PropertyErrors.NotFound);

        var previousPrice = property.PricePerMonth;
        var update = property.UpdatePricePerMonth(request.PricePerMonth);
        if (update.IsFailure)
            return Result.Failure(update.Error);

        if (previousPrice == property.PricePerMonth)
            return Result.Success();

        var favoritingUserIds = update.Value
            ? await propertyRepository.GetFavoritingUserIdsAsync(property.Id, cancellationToken)
            : [];

        try
        {
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch (ConcurrencyException)
        {
            return Result.Failure(PropertyErrors.PriceUpdateConflict);
        }

        if (favoritingUserIds.Count > 0)
        {
            var notification = new RealtimeNotification("FavoritePriceDrop", "Favorite price dropped",
                $"The monthly rent for {property.Name} has dropped.", property.Id,
                timeProvider.GetUtcNow().UtcDateTime);

            foreach (var userId in favoritingUserIds)
                await notifier.NotifyUserAsync(userId, notification, cancellationToken);
        }

        return Result.Success();
    }
}
