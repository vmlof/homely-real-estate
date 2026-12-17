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

namespace Homely.Application.UseCases.Leases.CreateTerminationRequest;

public sealed class CreateLeaseTerminationRequestHandler(
    ICurrentUser currentUser,
    ILeaseRepository leases,
    ILeaseTerminationRequestRepository requests,
    IValidator<CreateLeaseTerminationRequestCommand> validator,
    IUnitOfWork unitOfWork,
    TimeProvider clock,
    IRealtimeNotifier notifier)
    : IRequestHandler<CreateLeaseTerminationRequestCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateLeaseTerminationRequestCommand command,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<int>.Failure(UserErrors.Unauthorized);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<int>.Failure(new Error(
                "LeaseTerminationRequest.InvalidInput",
                validation.Errors[0].ErrorMessage,
                ErrorType.Validation));
        }

        var lease = await leases.GetByIdForTenantUserAsync(
            command.LeaseId, currentUser.UserId, cancellationToken);

        if (lease is null)
            return Result<int>.Failure(LeaseTerminationRequestErrors.LeaseNotFound);

        var hasPendingRequest = await requests.HasPendingAsync(
            lease.Id, cancellationToken);

        var result = LeaseTerminationRequest.Create(
            lease, command.RequestedEndDate, command.Message,
            clock.GetUtcNow(), hasPendingRequest);

        if (result.IsFailure)
            return Result<int>.Failure(result.Error);

        requests.Add(result.Value);

        try
        {
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch (PendingLeaseTerminationRequestConflictException)
        {
            return Result<int>.Failure(LeaseTerminationRequestErrors.AlreadyPending);
        }

        var saved = result.Value;
        await notifier.NotifyUserAsync(lease.Property.Manager.UserId, new RealtimeNotification(
            "lease.termination.requested", "Lease termination requested",
            $"A tenant requested early termination for {lease.Property.Name}.",
            saved.Id, saved.SubmittedAt.UtcDateTime), cancellationToken);

        return Result<int>.Success(saved.Id);
    }
}