using FluentValidation;
using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Notifications;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Applications.Create;

public sealed class CreateApplicationHandler
    : IRequestHandler<CreateApplicationCommand, Result<int>>
{
    private readonly IValidator<CreateApplicationCommand> _validator;
    private readonly ICurrentUser _currentUser;
    private readonly ITenantRepository _tenantRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IRentalApplicationRepository _applicationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly IRealtimeNotifier _notifier;

    public CreateApplicationHandler(
        IValidator<CreateApplicationCommand> validator,
        ICurrentUser currentUser,
        ITenantRepository tenantRepository,
        IPropertyRepository propertyRepository,
        IRentalApplicationRepository applicationRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        IRealtimeNotifier notifier)
    {
        _validator = validator;
        _currentUser = currentUser;
        _tenantRepository = tenantRepository;
        _propertyRepository = propertyRepository;
        _applicationRepository = applicationRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _notifier = notifier;
    }


    public async Task<Result<int>> Handle(CreateApplicationCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result<int>.Failure(UserErrors.Unauthorized);


        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return new Error("Application.InvalidInput", validation.Errors[0].ErrorMessage,
                ErrorType.Validation);

        var tenant = await _tenantRepository.GetUserByIdAsync(_currentUser.UserId, cancellationToken);
        if (tenant is null)
            return Result<int>.Failure(UserErrors.ProfileNotFound);


        var now = _timeProvider.GetUtcNow();
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        
        var property = await _propertyRepository.GetAvailableByIdAsync(request.PropertyId, today, cancellationToken);
        if (property is null)
            return Result<int>.Failure(PropertyErrors.NotFound);

        var hasPendingApplication = await _applicationRepository.HasPendingAsync(
            tenant.Id, property.Id, cancellationToken);

        var application = RentalApplication.Create(
            property, tenant.Id, request.Name, request.Email,
            request.PhoneNumber, request.Message, now, request.PreferredMoveInDate,
            request.RequestedLeaseMonths, hasPendingApplication);

        if (application.IsFailure)
            return Result<int>.Failure(application.Error);

        _applicationRepository.Add(application.Value);

        try
        {
            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch (PendingApplicationConflictException)
        {
            return Result<int>.Failure(ApplicationErrors.AlreadyPending);
        }

        await _notifier.NotifyUserAsync(property.Manager.UserId, new RealtimeNotification(
            "application.created", "New rental application",
            $"You received a new application for {property.Name}.",
            ReferenceId: null, OccurredAtUtc: now.UtcDateTime), cancellationToken);

        return Result<int>.Success(application.Value.Id);
    }
}
