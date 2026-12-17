using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Reviews.Remove;

public sealed record RemoveReviewCommand(int PropertyId) : IRequest<Result>;
