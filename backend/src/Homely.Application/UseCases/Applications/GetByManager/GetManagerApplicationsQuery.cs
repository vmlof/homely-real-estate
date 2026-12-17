using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Applications.GetByManager;

public sealed record GetManagerApplicationsQuery
    : IRequest<Result<List<ManagerApplicationResponse>>>;
