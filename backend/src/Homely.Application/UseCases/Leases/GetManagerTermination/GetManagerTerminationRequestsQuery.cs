using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Leases.GetManagerTermination;

public sealed record GetManagerTerminationRequestsQuery
    : IRequest<Result<IReadOnlyList<ManagerTerminationRequestResponse>>>;