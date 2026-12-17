using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Properties.GetPhoto;

public sealed class GetPropertyPhotoHandler(
    IPropertyRepository propertyRepository,
    IPropertyPhotoUrlProvider storage,
    TimeProvider timeProvider) : IRequestHandler<GetPropertyPhotoQuery, Result<string>>
{
    public async Task<Result<string>> Handle(
        GetPropertyPhotoQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var property = await propertyRepository.GetAvailableByIdAsync(request.PropertyId, today, cancellationToken);

        if (property is null || !property.PhotoIds.Contains(request.PhotoId))
            return Result<string>.Failure(PropertyErrors.PhotoNotFound);

        return Result<string>.Success(storage.GetPreSignedUrl(request.PhotoId));
    }
}