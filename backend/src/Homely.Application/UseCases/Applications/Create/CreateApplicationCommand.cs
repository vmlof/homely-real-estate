using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Applications.Create;

public sealed record CreateApplicationCommand(
    int PropertyId,
    string Name,
    string Email,
    string PhoneNumber,
    string? Message = null,
    DateOnly? PreferredMoveInDate = null,
    int? RequestedLeaseMonths = null
) : IRequest<Result<int>>;
