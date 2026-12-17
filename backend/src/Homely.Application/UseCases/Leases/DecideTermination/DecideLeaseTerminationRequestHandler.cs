using Homely.Application.Abstractions;
using Homely.Application.Abstractions.Notifications;
using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Exceptions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Leases.DecideTerminationRequest;

public sealed class DecideLeaseTerminationRequestHandler(
    ICurrentUser currentUser,
    ILeaseTerminationRequestRepository requests,
    IUnitOfWork unitOfWork,
    TimeProvider clock,
    IRealtimeNotifier notifier) : IRequestHandler<DecideLeaseTerminationRequestCommand, Result>
{
    public async Task<Result> Handle(DecideLeaseTerminationRequestCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result.Failure(UserErrors.Unauthorized);

        if (command.RequestId <= 0)
            return Result.Failure(LeaseTerminationRequestErrors.InvalidRequestId);

        if (command.ApprovedEndDate == DateOnly.MinValue)
            return Result.Failure(LeaseTerminationRequestErrors.InvalidEndDate);

        var request = await requests.GetByIdForManagerDecisionAsync(
            command.RequestId, currentUser.UserId, cancellationToken);
        
        if (request is null)
            return Result.Failure(LeaseTerminationRequestErrors.NotFound);

        var decidedAt = clock.GetUtcNow();
        
        var decision = command.ApprovedEndDate.HasValue
            ? request.Approve(request.Lease, command.ApprovedEndDate.Value, decidedAt)
            : request.Deny(decidedAt);

        if (decision.IsFailure)
            return Result.Failure(decision.Error);

        if (!decision.Value)
            return Result.Success();

        try
        {
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch (ConcurrencyException)
        {
            return Result.Failure(LeaseTerminationRequestErrors.DecisionConflict);
        }
        catch (LeaseOverlapException)
        {
            return Result.Failure(LeaseErrors.OverlappingDates);
        }

        var approved = request.Status == LeaseTerminationRequestStatus.Approved;
        await notifier.NotifyUserAsync(request.Lease.Tenant.UserId, new RealtimeNotification(
            approved ? "lease.termination.approved" : "lease.termination.denied",
            approved ? "Lease termination approved" : "Lease termination declined",
            $"Your lease termination request for {request.Lease.Property.Name} was reviewed.",
            request.LeaseId, decidedAt.UtcDateTime), cancellationToken);

        return Result.Success();
    }
}
