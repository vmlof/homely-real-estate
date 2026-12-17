using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Reviews.Add;

public sealed record AddReviewCommand(
    int PropertyId,
    string Title,
    string Message,
    int Rating,
    bool UpdateOnly = false) : IRequest<Result>;
