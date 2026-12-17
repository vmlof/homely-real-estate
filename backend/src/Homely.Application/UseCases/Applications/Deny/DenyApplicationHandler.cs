using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Notifications;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Applications.Deny;

public sealed class DenyApplicationHandler : IRequestHandler<DenyApplicationCommand, Result>
{
    private readonly ICurrentUser _currentUser;
    private readonly IRentalApplicationRepository _applicationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly IRealtimeNotifier _notifier;

    public DenyApplicationHandler(
        ICurrentUser currentUser,
        IRentalApplicationRepository applicationRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        IRealtimeNotifier notifier)
    {
        _currentUser = currentUser;
        _applicationRepository = applicationRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _notifier = notifier;
    }

    public async Task<Result> Handle(DenyApplicationCommand handler, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result.Failure(UserErrors.Unauthorized);

        if (handler.ApplicationId <= 0)
            return Result.Failure(ApplicationErrors.InvalidApplicationId);

        var application = await _applicationRepository.GetByIdForManagerAsync(
            handler.ApplicationId, _currentUser.UserId, cancellationToken);

        if (application is null)
            return Result.Failure(ApplicationErrors.NotFound);

        var deniedAt = _timeProvider.GetUtcNow();
        var result = application.Deny(deniedAt);

        if (result.IsFailure) return Result.Failure(result.Error);

        if (!result.Value) return Result.Success();

        try
        {
            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch (ConcurrencyException)
        {
            return Result.Failure(ApplicationErrors.CannotDeny);
        }
        await _notifier.NotifyUserAsync(application.Tenant.UserId, new RealtimeNotification(
            "application.denied", "Application declined",
            $"Your application for {application.Property.Name} was declined.",
            ReferenceId: null, OccurredAtUtc: deniedAt.UtcDateTime), cancellationToken);

        return Result.Success();
    }
}
