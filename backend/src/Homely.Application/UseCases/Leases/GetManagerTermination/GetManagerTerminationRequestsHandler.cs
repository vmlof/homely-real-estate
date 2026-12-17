using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Leases.GetManagerTermination;

public sealed class GetManagerTerminationRequestsHandler(
    ICurrentUser currentUser,
    ILeaseTerminationRequestRepository requests,
    TimeProvider clock)
    : IRequestHandler<GetManagerTerminationRequestsQuery, Result<IReadOnlyList<ManagerTerminationRequestResponse>>>
{
    public async Task<Result<IReadOnlyList<ManagerTerminationRequestResponse>>> Handle(
        GetManagerTerminationRequestsQuery query, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<IReadOnlyList<ManagerTerminationRequestResponse>>.Failure(UserErrors.Unauthorized);

        var rows = await requests
            .GetByManagerUserAsync(currentUser.UserId, cancellationToken);

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

        var response = rows.Select(request =>
        {
            var lastDay = request.Lease.GetLatestEarlyEndDate(today);
            return new ManagerTerminationRequestResponse(
                TerminationRequestSummary.From(request), request.Lease.Property.Name, request.Lease.Tenant.Name,
                request.Lease.EndDate,
                request.Status == LeaseTerminationRequestStatus.Pending && lastDay.HasValue
                    ? new TerminationDateWindow(today, lastDay.Value)
                    : null);
        }).ToArray();

        return Result<IReadOnlyList<ManagerTerminationRequestResponse>>.Success(response);
    }
}
