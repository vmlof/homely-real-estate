using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Favorites.Get;

public sealed class GetFavoritesHandler : IRequestHandler<GetFavoritesQuery, Result<List<FavoritePropertyResponse>>>
{
    private readonly IPropertyPhotoUrlProvider _storageService;
    private readonly ICurrentUser _currentUser;
    private readonly ITenantRepository _tenantRepository;
    private readonly ILeaseRepository _leaseRepository;
    private readonly TimeProvider _timeProvider;

    public GetFavoritesHandler(
        IPropertyPhotoUrlProvider storageService,
        ICurrentUser currentUser,
        ITenantRepository tenantRepository,
        ILeaseRepository leaseRepository,
        TimeProvider timeProvider)
    {
        _storageService = storageService;
        _currentUser = currentUser;
        _tenantRepository = tenantRepository;
        _leaseRepository = leaseRepository;
        _timeProvider = timeProvider;
    }


    public async Task<Result<List<FavoritePropertyResponse>>> Handle(GetFavoritesQuery request,
        CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetUserByIdAsync(_currentUser.UserId, cancellationToken);

        if (tenant is null)
            return Result<List<FavoritePropertyResponse>>.Failure(UserErrors.UserNotFound);

        var favorites = await _tenantRepository.GetFavoritesAsync(tenant.Id, cancellationToken);

        if (favorites.Count == 0)
            return Result<List<FavoritePropertyResponse>>.Success([]);

        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var propertyIds = favorites.Select(property => property.Id).ToArray();
        var reservedEndDates = await _leaseRepository.GetLatestReservedEndDatesAsync(
            propertyIds, today, cancellationToken);

        var response = favorites.Select(property =>
        {
            DateOnly? endDate = reservedEndDates.TryGetValue(property.Id, out var reservedEndDate)
                ? reservedEndDate
                : null;

            return new FavoritePropertyResponse(
                property.ToPropertyResponse(_storageService), property.GetAvailableFrom(today, endDate));
        }).ToList();

        return Result<List<FavoritePropertyResponse>>.Success(response);
    }
}