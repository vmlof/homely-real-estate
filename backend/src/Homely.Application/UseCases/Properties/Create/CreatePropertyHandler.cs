using Homely.Application.Services.Photos;
using FluentValidation;
using Homely.Application.Abstractions;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Homely.Application.UseCases.Properties.Create;

public sealed class CreatePropertyHandler(
    IValidator<CreatePropertyCommand> validator,
    ICurrentUser currentUser,
    IManagerRepository managerRepository,
    IPropertyRepository propertyRepository,
    PropertyStorageService photoStorage,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<CreatePropertyHandler> logger) : IRequestHandler<CreatePropertyCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<int>.Failure(UserErrors.Unauthorized);

        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<int>.Failure(PropertyErrors.InvalidInput(validation.Errors[0].ErrorMessage));

        var latitude = request.Latitude;
        if (!latitude.HasValue)
            return Result<int>.Failure(LocationErrors.InvalidLatitude);

        var longitude = request.Longitude;
        if (!longitude.HasValue)
            return Result<int>.Failure(LocationErrors.InvalidLongitude);

        var manager = await managerRepository.GetUserByIdAsync(currentUser.UserId, cancellationToken);
        if (manager is null)
            return Result<int>.Failure(UserErrors.ProfileNotFound);

        var location = Location.Create(
            request.Address, request.City, request.State, request.Country,
            request.PostalCode, latitude.Value, longitude.Value);

        if (location.IsFailure)
            return Result<int>.Failure(location.Error);

        var prepared = await photoStorage.PrepareAsync(request.Photos, cancellationToken);
        if (prepared.IsFailure)
            return Result<int>.Failure(prepared.Error);

        var photoIds = prepared.Value.Select(photo => photo.Id).ToArray();

        var property = Property.Create(
            request.Name, request.Description, request.PricePerMonth,
            request.SecurityDeposit, request.ApplicationFee,
            request.IsPetsAllowed, request.IsParkingIncluded,
            request.Beds, request.Baths, request.SquareFeet, request.PropertyType,
            request.Amenities, request.Highlights, photoIds,
            location.Value, manager.Id, timeProvider.GetUtcNow(), request.SixMonthRent, request.TwelveMonthRent);

        if (property.IsFailure)
            return Result<int>.Failure(property.Error);

        var createdProperty = property.Value;
        propertyRepository.Add(createdProperty);

        var uploadResult = await photoStorage.UploadAsync(prepared.Value, cancellationToken);
        if (uploadResult.IsFailure)
            return Result<int>.Failure(uploadResult.Error);

        await CommitAsync(createdProperty.ManagerId, createdProperty.PhotoIds, cancellationToken);

        return Result<int>.Success(createdProperty.Id);
    }

    private async Task CommitAsync(int managerId, IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Property commit failed for manager {ManagerId}. " +
                "Verify database before deleting photos {PhotoIds}.",
                managerId,
                string.Join(", ", ids));
            throw;
        }
    }
}
