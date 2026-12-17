using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Managers.GetListingHealth;

public sealed record GetManagerListingHealthQuery : IRequest<Result<IReadOnlyList<ListingHealthItemResponse>>>;
