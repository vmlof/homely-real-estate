using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Leases.GetTenantTermination;

public sealed record GetTenantTerminationRequestsQuery(int LeaseId)
    : IRequest<Result<TenantTerminationRequestsResponse>>;