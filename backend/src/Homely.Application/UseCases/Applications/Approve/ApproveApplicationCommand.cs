using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Applications.Approve;

public sealed record ApproveApplicationCommand(
    int ApplicationId,
    DateOnly StartDate,
    int DurationMonths) : IRequest<Result>;
