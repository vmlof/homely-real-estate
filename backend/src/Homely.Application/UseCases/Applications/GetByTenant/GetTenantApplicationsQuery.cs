using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Applications.GetByTenant;

public sealed record GetTenantApplicationsQuery : IRequest<Result<List<TenantApplicationResponse>>>;
