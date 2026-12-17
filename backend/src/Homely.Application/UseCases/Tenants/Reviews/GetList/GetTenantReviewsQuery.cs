using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Reviews.GetList;

public sealed record GetTenantReviewsQuery : IRequest<Result<List<TenantReviewItem>>>;
