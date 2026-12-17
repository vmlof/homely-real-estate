using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Leases.CreateTerminationRequest;

public sealed record CreateLeaseTerminationRequestCommand(
    int LeaseId,
    DateOnly RequestedEndDate,
    string? Message) : IRequest<Result<int>>;