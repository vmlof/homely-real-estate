using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Common.DTOs;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Properties.GetById;

public sealed class GetPropertyHandler : IRequestHandler<GetPropertyQuery, Result<PropertyResponse>>
{
    private readonly IPropertyPhotoUrlProvider _storageService;
    private readonly IPropertyRepository _propertyRepository;
    private readonly TimeProvider _timeProvider;

    public GetPropertyHandler(
        IPropertyPhotoUrlProvider storageService,
        IPropertyRepository propertyRepository,
        TimeProvider timeProvider)
    {
        _storageService = storageService;
        _propertyRepository = propertyRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<PropertyResponse>> Handle(GetPropertyQuery request,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var property = await _propertyRepository.GetAvailableByIdAsync(request.Id, today, cancellationToken);

        if (property is null)
            return Result<PropertyResponse>.Failure(PropertyErrors.NotFound);

        return Result<PropertyResponse>.Success(property.ToPropertyResponse(_storageService));
    }
}