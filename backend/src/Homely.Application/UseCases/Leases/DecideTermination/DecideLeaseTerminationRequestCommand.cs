using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Leases.DecideTerminationRequest;

public sealed record DecideLeaseTerminationRequestCommand(
    int RequestId, DateOnly? ApprovedEndDate) : IRequest<Result>;
