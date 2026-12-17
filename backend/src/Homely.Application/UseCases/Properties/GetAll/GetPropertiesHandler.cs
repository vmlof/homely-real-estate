using Homely.Application.Common.DTOs.Mappings;
using Homely.Domain.Common;
using Homely.Domain.Repositories;
using MediatR;
using FluentValidation;
using Homely.Application.Abstractions.Photos;
using Homely.Domain.Errors;

namespace Homely.Application.UseCases.Properties.GetAll;

public sealed class GetPropertiesHandler : IRequestHandler<GetPropertiesQuery, Result<GetPropertiesResponse>>
{
    private readonly IPropertyPhotoUrlProvider _storageService;
    private readonly IValidator<GetPropertiesQuery> _validator;
    private readonly IPropertyRepository _propertyRepository;
    private readonly TimeProvider _timeProvider;

    public GetPropertiesHandler(
        IPropertyPhotoUrlProvider storageService,
        IValidator<GetPropertiesQuery> validator,
        IPropertyRepository propertyRepository,
        TimeProvider timeProvider
    )
    {
        _storageService = storageService;
        _validator = validator;
        _propertyRepository = propertyRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Result<GetPropertiesResponse>> Handle(GetPropertiesQuery request,
        CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
            return Result<GetPropertiesResponse>.Failure(
                PropertyErrors.InvalidInput(validation.Errors[0].ErrorMessage));

        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var properties = await _propertyRepository
            .GetAllAsync(request.ToSearchFilters(), today, cancellationToken);

        return Result<GetPropertiesResponse>.Success(
            new GetPropertiesResponse(properties.ToPropertiesResponse(_storageService)));
    }
}