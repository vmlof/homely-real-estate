using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Tenants.Favorites.Get;

public sealed record GetFavoritesQuery : IRequest<Result<List<FavoritePropertyResponse>>>;
