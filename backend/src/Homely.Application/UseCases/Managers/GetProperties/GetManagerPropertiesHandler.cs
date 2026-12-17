using Homely.Application.Common.DTOs;
using Homely.Domain.Common;
using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Managers.GetProperties;

public sealed class GetManagerPropertiesHandler
    : IRequestHandler<GetManagerPropertiesQuery, Result<List<PropertyResponse>>>
{
    private readonly IPropertyPhotoUrlProvider _storageService;
    private readonly ICurrentUser _currentUser;
    private readonly IPropertyRepository _propertyRepository;

    public GetManagerPropertiesHandler(
        IPropertyPhotoUrlProvider storageService,
        ICurrentUser currentUser,
        IPropertyRepository propertyRepository)
    {
        _storageService = storageService;
        _currentUser = currentUser;
        _propertyRepository = propertyRepository;
    }

    public async Task<Result<List<PropertyResponse>>> Handle(GetManagerPropertiesQuery request,
        CancellationToken cancellationToken)
    {
        var properties = await _propertyRepository
            .GetManagerPropertiesAsync(_currentUser.UserId, cancellationToken);

        return Result<List<PropertyResponse>>.Success(properties.ToPropertiesResponse(_storageService));
    }
}