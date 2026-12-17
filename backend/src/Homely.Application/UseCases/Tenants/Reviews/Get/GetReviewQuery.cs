using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Reviews.Get;

public sealed record GetReviewQuery(int PropertyId) : IRequest<Result<ReviewResponse>>;
