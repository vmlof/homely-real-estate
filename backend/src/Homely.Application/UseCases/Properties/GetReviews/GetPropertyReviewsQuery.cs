using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Properties.GetReviews;

public sealed record GetPropertyReviewsQuery(int PropertyId) : IRequest<Result<PropertyReviewsResponse>>;
