using Homely.Application.Common.DTOs;
using Homely.Application.Common.DTOs.Mappings;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Managers.GetProperty;

public sealed class GetManagedPropertyHandler(
    ICurrentUser currentUser,
    IPropertyRepository propertyRepository,
    IPropertyPhotoUrlProvider storage) : IRequestHandler<GetManagedPropertyQuery, Result<PropertyResponse>>
{
    public async Task<Result<PropertyResponse>> Handle(
        GetManagedPropertyQuery request, CancellationToken cancellationToken)
    {
        var property = await propertyRepository.GetManagedPropertyAsync(
            request.Id, currentUser.UserId, cancellationToken);

        if (property is null)
            return Result<PropertyResponse>.Failure(PropertyErrors.NotFound);

        return Result<PropertyResponse>.Success(property.ToPropertyResponse(storage));
    }
}