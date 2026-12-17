using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Notifications;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Applications.Approve;

public sealed class ApproveApplicationHandler : IRequestHandler<ApproveApplicationCommand, Result>
{
    private readonly ICurrentUser _currentUser;
    private readonly IRentalApplicationRepository _applicationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly ILeaseRepository _leaseRepository;
    private readonly IRealtimeNotifier _notifier;

    public ApproveApplicationHandler(
        ICurrentUser currentUser,
        IRentalApplicationRepository applicationRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ILeaseRepository leaseRepository,
        IRealtimeNotifier notifier)
    {
        _currentUser = currentUser;
        _applicationRepository = applicationRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _leaseRepository = leaseRepository;
        _notifier = notifier;
    }

    public async Task<Result> Handle(ApproveApplicationCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated)
            return Result.Failure(UserErrors.Unauthorized);

        if (request.ApplicationId <= 0)
            return Result.Failure(ApplicationErrors.InvalidApplicationId);

        var application = await _applicationRepository.GetByIdForManagerAsync(
            request.ApplicationId, _currentUser.UserId, cancellationToken);

        if (application is null)
            return Result.Failure(ApplicationErrors.NotFound);

        var approvedAt = _timeProvider.GetUtcNow();
        var result = application.Approve(request.StartDate, request.DurationMonths, approvedAt);

        if (result.IsFailure) return Result.Failure(result.Error);

        if (!result.Value) return Result.Success();

        var lease = application.Lease!;

        if (await _leaseRepository.HasOverlappingLeaseAsync(
                lease.PropertyId, lease.StartDate, lease.EndDate, cancellationToken))
        {
            return Result.Failure(LeaseErrors.OverlappingDates);
        }

        try
        {
            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch (LeaseOverlapException)
        {
            return Result.Failure(LeaseErrors.OverlappingDates);
        }
        catch (ConcurrencyException)
        {
            return Result.Failure(ApplicationErrors.CannotApprove);
        }

        await _notifier.NotifyUserAsync(application.Tenant.UserId, new RealtimeNotification(
            "application.approved", "Application approved",
            $"Your application for {application.Property.Name} was approved.",
            ReferenceId: null, OccurredAtUtc: approvedAt.UtcDateTime), cancellationToken);

        return Result.Success();
    }
}
