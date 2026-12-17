using Homely.Application.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Tenants.GetExpenses;

public sealed class GetExpensesHandler(
    ICurrentUser currentUser,
    ILeaseRepository leaseRepository,
    TimeProvider timeProvider) : IRequestHandler<GetExpensesQuery, Result<ExpensesResponse>>
{
    public async Task<Result<ExpensesResponse>> Handle(GetExpensesQuery request,
        CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
            return Result<ExpensesResponse>.Failure(UserErrors.Unauthorized);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        var leases = await leaseRepository.GetActiveLeasesByTenantUserAsync(
            currentUser.UserId, today, request.LeaseId, cancellationToken);

        var options = leases.Select(lease =>
            new ExpenseLeaseResponse(lease.Id, lease.Property.Name, lease.Rent)).ToList();

        return Result<ExpensesResponse>.Success(
            new ExpensesResponse(options, options.FirstOrDefault()));
    }
}