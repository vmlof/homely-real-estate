using Homely.Application.Abstractions;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Favorites.Set;

public sealed class SetFavoriteHandler : IRequestHandler<SetFavoriteCommand, Result>
{
    private readonly ICurrentUser _currentUser;
    private readonly ITenantRepository _tenantRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SetFavoriteHandler(
        ICurrentUser currentUser,
        ITenantRepository tenantRepository,
        IPropertyRepository propertyRepository,
        IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _tenantRepository = tenantRepository;
        _propertyRepository = propertyRepository;
        _unitOfWork = unitOfWork;
    }


    public async Task<Result> Handle(SetFavoriteCommand handler, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result.Failure(UserErrors.Unauthorized);

        if (handler.PropertyId <= 0)
            return Result.Failure(PropertyErrors.InvalidId);

        var tenant = await _tenantRepository.GetUserByIdToUpdateAsync(_currentUser.UserId, cancellationToken);

        if (tenant is null)
            return Result.Failure(UserErrors.ProfileNotFound);

        var property = await _propertyRepository.GetByIdAsync(handler.PropertyId, cancellationToken);

        if (property is null)
            return Result.Failure(PropertyErrors.NotFound);

        if (handler.IsFavorite)
            tenant.AddFavoriteProperty(property.Id);
        else
            tenant.RemoveFavoriteProperty(property.Id);

        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}