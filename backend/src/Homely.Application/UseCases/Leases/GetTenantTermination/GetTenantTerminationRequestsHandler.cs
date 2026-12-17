using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Leases.GetTenantTermination;

public sealed class GetTenantTerminationRequestsHandler(
    ICurrentUser currentUser,
    ILeaseRepository leases,
    ILeaseTerminationRequestRepository requests,
    TimeProvider clock) : IRequestHandler<GetTenantTerminationRequestsQuery, Result<TenantTerminationRequestsResponse>>
{
    public async Task<Result<TenantTerminationRequestsResponse>> Handle(
        GetTenantTerminationRequestsQuery query, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<TenantTerminationRequestsResponse>.Failure(UserErrors.Unauthorized);

        var lease = await leases
            .GetByIdForTenantUserAsync(query.LeaseId, currentUser.UserId, cancellationToken);

        if (lease is null)
            return Result<TenantTerminationRequestsResponse>
                .Failure(LeaseTerminationRequestErrors.LeaseNotFound);

        var history = await requests
            .GetByLeaseForTenantAsync(lease.Id, currentUser.UserId, cancellationToken);

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

        var lastDay = lease.GetLatestEarlyEndDate(today);
        var requestWindow = lastDay.HasValue &&
                            history.All(request => request.Status != LeaseTerminationRequestStatus.Pending)
            ? new TerminationDateWindow(today, lastDay.Value)
            : null;

        return Result<TenantTerminationRequestsResponse>.Success(
            new(
                history.Select(TerminationRequestSummary.From).ToArray(), requestWindow));
    }
}
